import addon_utils
import json
from pathlib import Path

import bpy

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
OUTPUT = ROOT / "Converted"
MODELS = [
    ROOT / "Assets" / "Source" / "Paladins" / "models" / "paladins" / "drogoz" / "drogoz.mdl",
    ROOT / "Assets" / "Source" / "Paladins" / "models" / "paladins" / "drogoz_poseable" / "drogoz_poseable.mdl",
]

addon_utils.enable("SourceIO", default_set=True, persistent=True)
report = {}

for model in MODELS:
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for collection in list(bpy.data.collections):
        if collection.name != "Collection":
            bpy.data.collections.remove(collection)
    for action in list(bpy.data.actions):
        bpy.data.actions.remove(action)

    result = bpy.ops.sourceio.mdl(
        filepath=str(model),
        directory=str(model.parent) + "\\",
        files=[{"name": model.name}],
        discover_resources=True,
        import_textures=False,
        import_animations=True,
        import_include_animations=False,
        compact_animations=True,
        import_physics=False,
        load_refpose=False,
        create_flex_drivers=False,
        generate_wrinkle_map_node_group=False,
    )

    actions = []
    for action in bpy.data.actions:
        actions.append({
            "name": action.name,
            "frame_start": action.frame_range[0],
            "frame_end": action.frame_range[1],
            "layers": len(action.layers),
            "slots": len(action.slots),
        })
    armatures = []
    for obj in bpy.data.objects:
        if obj.type != "ARMATURE":
            continue
        tracks = []
        if obj.animation_data:
            for track in obj.animation_data.nla_tracks:
                strips = []
                for strip in track.strips:
                    strips.append({
                        "name": strip.name,
                        "action": strip.action.name if strip.action else None,
                        "frame_start": strip.frame_start,
                        "frame_end": strip.frame_end,
                    })
                tracks.append({"name": track.name, "strips": strips})
        armatures.append({
            "name": obj.name,
            "bones": len(obj.data.bones),
            "action": obj.animation_data.action.name if obj.animation_data and obj.animation_data.action else None,
            "nla_tracks": tracks,
        })
    report[model.stem] = {
        "result": list(result),
        "actions": actions,
        "armatures": armatures,
        "objects": len(bpy.data.objects),
        "meshes": sum(1 for obj in bpy.data.objects if obj.type == "MESH"),
    }
    print("ANIMATION_REPORT", model.stem, json.dumps(report[model.stem], indent=2))

(OUTPUT / "drogoz_animation_report.json").write_text(
    json.dumps(report, indent=2), encoding="utf-8"
)
