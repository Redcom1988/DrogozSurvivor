#!/usr/bin/env python3
"""Decode the Paladins Drogoz UE3 AnimTree into JSON and Markdown.

The package uses native UE3 objects followed by tagged property serialization.
This parser reads the property tags, nested animation child records, object
references, blend weights, sequence names, and controller arrays.
"""

from __future__ import annotations

import importlib.util
import json
import re
import struct
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PACKAGE = ROOT / "tools/ueexplorer_output/unpacked/DROGOZ_ASSETS_SF.upk"
MANIFEST = ROOT / "tools/paladins_animation_objects/manifest.txt"
OUT_JSON = ROOT / "tools/paladins_animation_objects/drogoz_animtree.json"
OUT_MD = ROOT / "tools/paladins_animation_objects/drogoz_animtree.md"

RAW_PATH = ROOT / "tools/verify_paladins_raw.py"
spec = importlib.util.spec_from_file_location("ue3raw", RAW_PATH)
ue3raw = importlib.util.module_from_spec(spec)
sys.modules["ue3raw"] = ue3raw
spec.loader.exec_module(ue3raw)

DATA = PACKAGE.read_bytes()
NAMES, _ = ue3raw.parse_names(DATA)
ACTION_NAMES = {
    row["action"]
    for row in json.loads((ROOT / "docs/measurements/animation_pose_heights.json").read_text(encoding="utf-8"))
}

TYPE_MAP = {
    "structproperty": "StructProperty",
    "byteproperty": "ByteProperty",
    "boolproperty": "BoolProperty",
    "arrayproperty": "ArrayProperty",
    "nameproperty": "NameProperty",
    "objectproperty": "ObjectProperty",
    "classproperty": "ClassProperty",
    "componentproperty": "ComponentProperty",
    "floatproperty": "FloatProperty",
    "intproperty": "IntProperty",
    "strproperty": "StrProperty",
}


def read_name(blob: bytes, pos: int):
    return ue3raw.read_name(blob, pos, NAMES)


def decode(kind: str, raw: bytes, struct_name, enum_name):
    return ue3raw.decode_value(TYPE_MAP.get(kind, kind), raw, struct_name, enum_name, NAMES)


def parse_properties(blob: bytes, start: int = 0):
    pos = start
    rows = []
    while pos + 16 <= len(blob):
        tag_offset = pos
        try:
            name, name_index, pos = read_name(blob, pos)
        except ValueError:
            break
        # UE3 uses an implicit zero name index in some packages and an explicit
        # "None" name in others. Nested structs use the explicit None terminator.
        if name_index == 0 or name.lower() == "none":
            break
        try:
            type_name, _, pos = read_name(blob, pos)
            value_size, array_index = struct.unpack_from("<ii", blob, pos)
            pos += 8
        except (ValueError, struct.error):
            break
        if value_size < 0 or value_size > len(blob) - pos:
            break

        kind = type_name.lower()
        struct_name = None
        enum_name = None
        bool_value = None
        try:
            if kind == "structproperty":
                struct_name, _, pos = read_name(blob, pos)
            elif kind == "byteproperty":
                enum_name, _, pos = read_name(blob, pos)
            elif kind == "boolproperty":
                bool_value = blob[pos] != 0
                pos += 1
        except (ValueError, IndexError):
            break

        value_offset = pos
        raw = blob[pos:pos + value_size]
        if len(raw) != value_size:
            break
        pos += value_size
        decoded = decode(kind, raw, struct_name, enum_name)
        if kind == "boolproperty":
            decoded = bool_value
        row = {
            "tag_offset": tag_offset,
            "name": name,
            "type": type_name,
            "size": value_size,
            "array_index": array_index,
            "struct": struct_name,
            "enum": enum_name,
            "value_offset": value_offset,
            "raw_hex": raw.hex(),
            "decoded": decoded,
        }
        if kind == "structproperty":
            nested, _ = parse_properties(raw, 0)
            if nested:
                row["nested"] = nested
        rows.append(row)
    return rows, pos


def parse_object(index: int, offset: int, size: int):
    blob = DATA[offset:offset + size]
    rows, end = parse_properties(blob, 4)
    return rows, end


def property_map(rows):
    result = {}
    for row in rows:
        result.setdefault(row["name"].lower(), []).append(row)
    return result


def first(rows, name):
    values = property_map(rows).get(name.lower())
    return values[0] if values else None


def int_array(raw):
    if len(raw) < 4:
        return []
    count = struct.unpack_from("<i", raw, 0)[0]
    return [struct.unpack_from("<i", raw, 4 + i * 4)[0] for i in range(count)]


def float_array(raw):
    if len(raw) < 4:
        return []
    count = struct.unpack_from("<i", raw, 0)[0]
    return [struct.unpack_from("<f", raw, 4 + i * 4)[0] for i in range(count)]


def nested_array(raw):
    if len(raw) < 4:
        return []
    count = struct.unpack_from("<i", raw, 0)[0]
    data = raw[4:]
    pos = 0
    elements = []
    for _ in range(count):
        rows, end = parse_properties(data, pos)
        if not rows or end <= pos:
            break
        elements.append(rows)
        pos = end
    return elements


def simple_value(row):
    if not row:
        return None
    return row["decoded"]


def object_ref(row):
    if not row or len(bytes.fromhex(row["raw_hex"])) != 4:
        return None
    return struct.unpack_from("<i", bytes.fromhex(row["raw_hex"]), 0)[0]


def node_class(name):
    base = re.sub(r"_\d+$", "", name)
    classes = {
        "tganimnodeaimoffset": "TgAnimNodeAimOffset",
        "tganimnodeaimoffset_charge": "TgAnimNodeAimOffsetCharge",
        "tganimnodeblendanimsbydirection": "TgAnimNodeBlendAnimsByDirection",
        "tganimnodeblendbyabilitydragonslam": "TgAnimNodeBlendByAbilityDragonSlam",
        "tganimnodeblendbydrogozflying": "TgAnimNodeBlendByDrogozFlying",
        "tganimnodechannelfire": "TgAnimNodeChannelFire",
        "tganimnodeemotesequence": "TgAnimNodeEmoteSequence",
        "tganimnodefittoduration": "TgAnimNodeFitToDuration",
        "tganimnodesequence": "TgAnimNodeSequence",
        "tganimnodeslot": "TgAnimNodeSlot",
    }
    return classes.get(base.lower(), base)


def scan_animation_names(blob):
    hits = []
    for pos in range(0, max(0, len(blob) - 7)):
        name_index, stored_number = struct.unpack_from("<ii", blob, pos)
        if not (0 <= name_index < len(NAMES) and 0 <= stored_number <= 1):
            continue
        name = NAMES[name_index] + (f"_{stored_number - 1}" if stored_number else "")
        if name in ACTION_NAMES:
            hits.append({"offset": pos, "name": name})
    return hits


def parse_manifest():
    objects = {}
    for line in MANIFEST.read_text(encoding="utf-8").splitlines():
        if not line.startswith("OBJECT|"):
            continue
        fields = dict(part.split("=", 1) for part in line.split("|")[1:])
        try:
            index = int(fields["index"])
            offset = int(fields["offset"])
            size = int(fields["size"])
        except (KeyError, ValueError):
            continue
        if index >= 0:
            objects[index] = {
                "index": index,
                "name": fields["name"],
                "uelt_type": fields["type"],
                "offset": offset,
                "size": size,
            }
    return objects


OBJECTS = parse_manifest()
CONTROLLER = OBJECTS[1321]
controller_rows, controller_end = parse_object(1321, CONTROLLER["offset"], CONTROLLER["size"])
controller_props = property_map(controller_rows)

anim_tick_row = first(controller_rows, "AnimTickArray")
anim_tick_array = int_array(bytes.fromhex(anim_tick_row["raw_hex"])) if anim_tick_row else []

nodes = []
node_by_index = {}
for index in anim_tick_array:
    meta = OBJECTS.get(index)
    if not meta:
        continue
    rows, end = parse_object(index, meta["offset"], meta["size"])
    props = property_map(rows)
    node_name = simple_value(first(rows, "NodeName")) or meta["name"]
    sequence = simple_value(first(rows, "AnimSeqName"))
    children = []
    for child_rows in nested_array(bytes.fromhex(first(rows, "Children")["raw_hex"])) if first(rows, "Children") else []:
        children.append({
            "name": simple_value(first(child_rows, "Name")),
            "anim_index": object_ref(first(child_rows, "Anim")),
            "weight": simple_value(first(child_rows, "Weight")),
            "mirror": simple_value(first(child_rows, "bMirrorSkeleton")),
            "additive": simple_value(first(child_rows, "bIsAdditive")),
        })
    directional_anims = []
    anims_row = first(rows, "Anims")
    direction_labels = ["forward", "back", "left", "right", "forward_right", "forward_left", "back_right", "back_left"]
    for anim_index, anim_rows in enumerate(nested_array(bytes.fromhex(anims_row["raw_hex"])) if anims_row else []):
        info_row = first(anim_rows, "AnimInfo")
        info_props = property_map(info_row["nested"]) if info_row and info_row.get("nested") else {}
        directional_anims.append({
            "name": simple_value(first(anim_rows, "AnimName")),
            "direction": direction_labels[anim_index] if anim_index < len(direction_labels) else None,
            "weight": simple_value(info_props.get("weight", [None])[0]) if info_props.get("weight") else None,
            "raw_info": info_row["raw_hex"] if info_row else None,
        })
    node = {
        "index": index,
        "name": node_name,
        "object_name": meta["name"],
        "class": node_class(meta["name"]),
        "offset": meta["offset"],
        "size": meta["size"],
        "parsed_end": end,
        "sequence": sequence,
        "rate": simple_value(first(rows, "Rate")),
        "playing": simple_value(first(rows, "bPlaying")),
        "looping": simple_value(first(rows, "bLooping")),
        "synchronize": simple_value(first(rows, "bSynchronize")),
        "current_time": simple_value(first(rows, "CurrentTime")),
        "active_child_index": simple_value(first(rows, "ActiveChildIndex")),
        "target_weights": float_array(bytes.fromhex(first(rows, "TargetWeight")["raw_hex"])) if first(rows, "TargetWeight") else [],
        "children": children,
        "parents": int_array(bytes.fromhex(first(rows, "ParentNodes")["raw_hex"])) if first(rows, "ParentNodes") else [],
        "directional_anims": directional_anims,
        "native_animation_names": scan_animation_names(DATA[meta["offset"]:meta["offset"] + meta["size"]]),
        "properties": rows,
    }
    nodes.append(node)
    node_by_index[index] = node

for node in nodes:
    for child in node["children"]:
        child["anim_name"] = node_by_index.get(child["anim_index"], {}).get("name")


def parse_controller_array(name):
    row = first(controller_rows, name)
    return nested_array(bytes.fromhex(row["raw_hex"])) if row else []


anim_groups = []
for group_rows in parse_controller_array("AnimGroups"):
    anim_groups.append({
        "group_name": simple_value(first(group_rows, "GroupName")),
        "rate_scale": simple_value(first(group_rows, "RateScale")),
        "sequence_nodes": int_array(bytes.fromhex(first(group_rows, "SeqNodes")["raw_hex"])) if first(group_rows, "SeqNodes") else [],
        "properties": group_rows,
    })

skel_controls = []
for control_rows in parse_controller_array("SkelControlLists"):
    skel_controls.append({
        "bone_name": simple_value(first(control_rows, "BoneName")),
        "control_index": object_ref(first(control_rows, "ControlHead")),
        "control_name": OBJECTS.get(object_ref(first(control_rows, "ControlHead")), {}).get("name"),
        "draw_y": simple_value(first(control_rows, "DrawY")),
        "properties": control_rows,
    })

root_children = []
for child_rows in nested_array(bytes.fromhex(first(controller_rows, "Children")["raw_hex"])) if first(controller_rows, "Children") else []:
    root_children.append({
        "name": simple_value(first(child_rows, "Name")),
        "anim_index": object_ref(first(child_rows, "Anim")),
        "weight": simple_value(first(child_rows, "Weight")),
    })
for child in root_children:
    child["anim_name"] = node_by_index.get(child["anim_index"], {}).get("name")

referenced_animations = set()
for node in nodes:
    if node["sequence"]:
        referenced_animations.add(node["sequence"])
    for anim in node["directional_anims"]:
        if anim["name"]:
            referenced_animations.add(anim["name"])
    for hit in node["native_animation_names"]:
        referenced_animations.add(hit["name"])

report = {
    "package": str(PACKAGE),
    "controller": {
        "name": CONTROLLER["name"],
        "index": CONTROLLER["index"],
        "offset": CONTROLLER["offset"],
        "size": CONTROLLER["size"],
        "parsed_end": controller_end,
        "root_children": root_children,
        "anim_tick_array": anim_tick_array,
        "anim_groups": anim_groups,
        "skel_controls": skel_controls,
        "properties": controller_rows,
    },
    "nodes": nodes,
    "animation_references": {
        "exported_action_count": len(ACTION_NAMES),
        "controller_unique_clip_count": len(referenced_animations),
        "exported_actions_referenced": sorted(referenced_animations & ACTION_NAMES),
        "controller_clips_missing_from_export": sorted(referenced_animations - ACTION_NAMES),
        "exported_actions_not_referenced_by_this_controller": sorted(ACTION_NAMES - referenced_animations),
    },
}
OUT_JSON.write_text(json.dumps(report, indent=2), encoding="utf-8")

lines = [
    "# Drogoz Paladins AnimTree dump",
    "",
    f"Package: `{PACKAGE}`",
    f"Controller: `{CONTROLLER['name']}` (index {CONTROLLER['index']}, {CONTROLLER['size']} bytes)",
    f"Nodes: {len(nodes)}",
    "",
    "## Root children",
    "",
]
for child in root_children:
    lines.append(f"- `{child['name']}` -> `{child['anim_name']}` (index {child['anim_index']}, weight {child['weight']})")
lines += ["", "## Animation groups", ""]
for group in anim_groups:
    lines.append(f"- `{group['group_name']}` rate {group['rate_scale']} nodes {group['sequence_nodes']}")
lines += ["", "## Skeleton controls", ""]
for control in skel_controls:
    lines.append(f"- Bone `{control['bone_name']}` -> `{control['control_name'] or control['control_index']}`")
lines += ["", "## Nodes in evaluation order", ""]
for order, node in enumerate(nodes):
    lines.append(f"### {order + 1}. `{node['name']}` — {node['class']}")
    lines.append("")
    lines.append(f"- Object: `{node['object_name']}` (index {node['index']})")
    if node["sequence"]:
        lines.append(f"- Sequence: `{node['sequence']}`")
    if node["rate"] is not None:
        lines.append(f"- Rate: {node['rate']}")
    if node["active_child_index"] is not None:
        lines.append(f"- Active child: {node['active_child_index']}")
    if node["target_weights"]:
        lines.append(f"- Target weights: {node['target_weights']}")
    if node["directional_anims"]:
        lines.append("- Directional animations:")
        for anim in node["directional_anims"]:
            lines.append(f"  - `{anim['name']}` direction {anim['direction']} weight {anim['weight']}")
    if node["children"]:
        lines.append("- Children:")
        for child in node["children"]:
            lines.append(f"  - `{child['name']}` -> `{child['anim_name']}` (index {child['anim_index']}, weight {child['weight']})")
    lines.append("")
OUT_MD.write_text("\n".join(lines), encoding="utf-8")

MAP_MD = ROOT / "tools/paladins_animation_objects/drogoz_animation_map.md"
map_lines = [
    "# Drogoz Paladins animation map for RoR2",
    "",
    "This map comes from the decoded `at_pc_drogoz_3p` controller.",
    "Use it to choose clips. It does not prove that every source clip looks good in RoR2.",
    "",
    "## Main state chain",
    "",
    "`AnimTree` -> `TurnInPlaceRotator` -> `FullBody` slot -> `BlendByPosture` -> `BlendBySpeed` -> `TurnInPlace` -> `BlendByPaladinsCharacter`",
    "",
    "The character-state node exposes these branches:",
    "",
    "- `idle_0`",
    "- `fire inhand_1`",
    "- `fire alt_2`",
    "- `fire ability_3`",
    "- `fire movement_4`",
    "- `fire ult_5`",
    "- `reload_6`",
    "- `retrieve_7`",
    "- `emote_8`",
    "- `fire supporting device_9`",
    "",
    "## Suggested RoR2 mapping",
    "",
    "| RoR2 state | Paladins clip or node |",
    "|---|---|",
    "| Idle | `idle_com` |",
    "| Run forward/back/left/right | `run_com_f/b/l/r` |",
    "| Run diagonals | `run_com_fr/fl/br/bl` |",
    "| Jump start | `jump_com_prejump` |",
    "| Jump up | `jump_com_upstate` |",
    "| Jump down | `jump_com_downstate` |",
    "| Land | `jump_com_land` |",
    "| Booster idle | `booster_idle` |",
    "| Booster directional flight | `booster_run_f/b/l/r/fr/fl/br/bl` |",
    "| Rocket fire | `fire` |",
    "| Fire Spit | `ability_02` |",
    "| Thrust start | `ability_03_jetpack` |",
    "| Thrust loop | `ability_03_loop` |",
    "| Salvo arm | `ability_04_preload` |",
    "| Salvo fire | `ability_04_fire` |",
    "| Salvo last rocket | `ability_04_fire_last_round` |",
    "| Reload | `reload` |",
    "| Stun | `stunned` |",
    "| Fear | `feared` |",
    "| Hook pull | `hookedpull` |",
    "| Turn right | `turn_com_r90` |",
    "",
    "## Aim poses",
    "",
    "Ground aim node: `aim_com_lu/lc/ld/cu/cc/cd/ru/rc/rd`.",
    "Booster aim node: `booster_aim_lu/lc/ld/cu/cc/cd/ru/rc/rd`.",
    "",
    "The suffix means left/center/right plus up/center/down.",
    "",
    "## Directional blend order",
    "",
    "The directional nodes store clips in this order:",
    "",
    "1. forward",
    "2. back",
    "3. left",
    "4. right",
    "5. forward-right",
    "6. forward-left",
    "7. back-right",
    "8. back-left",
    "",
    "## Clip coverage",
    "",
    f"Exported Blender actions: {len(ACTION_NAMES)} (includes helper actions)",
    f"Unique clip names referenced by controller: {len(referenced_animations)}",
    f"Exported actions referenced by controller: {len(referenced_animations & ACTION_NAMES)}",
    "",
    "Controller clips missing from the current export:",
    "",
]
for name in sorted(referenced_animations - ACTION_NAMES):
    map_lines.append(f"- `{name}`")
map_lines += ["", "Exported actions not referenced by this controller:", ""]
for name in sorted(ACTION_NAMES - referenced_animations):
    map_lines.append(f"- `{name}`")
MAP_MD.write_text("\n".join(map_lines) + "\n", encoding="utf-8")

print("ANIMTREE_JSON", OUT_JSON)
print("ANIMTREE_MD", OUT_MD)
print("ANIMATION_MAP", MAP_MD)
print("ROOT", root_children)
print("NODES", len(nodes))
