import importlib.util
import json
import struct
import sys
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
PACKAGE = ROOT / "tools/ueexplorer_output/unpacked/DROGOZ_ASSETS_SF.upk"
OUTPUT = ROOT / "tools/paladins_animation_objects/parsed_nodes.json"

spec = importlib.util.spec_from_file_location("ue3raw", ROOT / "tools/verify_paladins_raw.py")
ue3raw = importlib.util.module_from_spec(spec)
sys.modules["ue3raw"] = ue3raw
spec.loader.exec_module(ue3raw)

data = PACKAGE.read_bytes()
names, _ = ue3raw.parse_names(data)

OBJECTS = {
    "at_pc_drogoz_3p": (1321, 8513106, 1765),
    "tganimnodeaimoffset": (19778, 36556697, 65950),
    "tganimnodeblendanimsbydirection": (19795, 37743839, 1212),
    "tganimnodeblendbydrogozflying_11": (19799, 37748372, 809),
    "tganimnodechannelfire_2": (19811, 37757768, 650),
    "tganimnodesequence_10": (19823, 37762072, 207),
    "tganimnodesequence_7": (19857, 37768936, 254),
    "tganimnodeslot_5": (19860, 37769598, 766),
}


def align4(value):
    return (value + 3) & ~3


def parse_object(offset, size):
    blob = data[offset:offset + size]
    pos = 4
    rows = []
    while pos + 16 <= len(blob):
        tag_offset = pos
        try:
            name, name_index, pos = ue3raw.read_name(blob, pos, names)
        except ValueError:
            break
        if name_index == 0:
            break
        try:
            type_name, _, pos = ue3raw.read_name(blob, pos, names)
            value_size, array_index = struct.unpack_from("<ii", blob, pos)
            pos += 8
        except (ValueError, struct.error):
            break
        if value_size < 0 or value_size > len(blob) - pos:
            break
        struct_name = None
        enum_name = None
        inner_name = None
        bool_value = None
        kind = type_name.lower()
        if kind == "structproperty":
            struct_name, _, pos = ue3raw.read_name(blob, pos, names)
        elif kind == "byteproperty":
            enum_name, _, pos = ue3raw.read_name(blob, pos, names)
        elif kind == "boolproperty":
            bool_value = blob[pos] != 0
            pos += 1
        value_offset = pos
        raw = blob[pos:pos + value_size]
        if len(raw) != value_size:
            break
        pos += value_size
        decode_type = {"structproperty": "StructProperty",
                       "byteproperty": "ByteProperty",
                       "boolproperty": "BoolProperty",
                       "arrayproperty": "ArrayProperty",
                       "nameproperty": "NameProperty",
                       "objectproperty": "ObjectProperty",
                       "floatproperty": "FloatProperty",
                       "intproperty": "IntProperty"}.get(kind, type_name)
        decoded = ue3raw.decode_value(decode_type, raw, struct_name, enum_name, names)
        if kind == "boolproperty":
            decoded = "true" if bool_value else "false"
        rows.append({
            "tag_offset": tag_offset,
            "name": name,
            "type": type_name,
            "size": value_size,
            "array_index": array_index,
            "struct": struct_name,
            "enum": enum_name,
            "inner": inner_name,
            "bool": bool_value,
            "value_offset": value_offset,
            "raw": raw.hex(),
            "decoded": decoded,
        })
    return rows, pos


report = {}
for label, (index, offset, size) in OBJECTS.items():
    rows, end = parse_object(offset, size)
    report[label] = {"index": index, "offset": offset, "size": size, "parsed_end": end, "properties": rows}
    print(label, "properties", len(rows), "parsed_end", end, "size", size)
    for row in rows:
        if row["name"] in {"AnimSeqName", "Children", "Anims", "TargetWeight", "NodeName", "bAutoPlay", "bPlaying", "bSynchronize", "Rate", "ActiveChildIndex", "m_EquipPoint"}:
            print(" ", row["name"], row["type"], row["inner"], row["decoded"], row["raw"][:160])
OUTPUT.write_text(json.dumps(report, indent=2), encoding="utf-8")
print("PARSED_NODES", OUTPUT)
