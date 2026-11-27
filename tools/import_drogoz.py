import addon_utils
import json
from pathlib import Path

import bpy

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
MODEL = ROOT / "Assets" / "Source" / "Paladins" / "models" / "paladins" / "drogoz" / "drogoz.mdl"
OUTPUT = ROOT / "Converted"
OUTPUT.mkdir(parents=True, exist_ok=True)

addon_utils.enable("SourceIO", default_set=True, persistent=True)

bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
for collection in list(bpy.data.collections):
    if collection.name != "Collection":
        bpy.data.collections.remove(collection)

result = bpy.ops.sourceio.mdl(
    filepath=str(MODEL),
    directory=str(MODEL.parent) + "\\",
    files=[{"name": MODEL.name}],
    discover_resources=True,
    import_textures=True,
    import_animations=False,
    import_physics=False,
    load_refpose=False,
    create_flex_drivers=False,
    generate_wrinkle_map_node_group=False,
)
print("SOURCEIO_RESULT", result)

summary = {
    "objects": [],
    "meshes": [],
    "armatures": [],
    "images": [],
    "materials": [],
    "actions": [],
}
for obj in bpy.data.objects:
    summary["objects"].append({
        "name": obj.name,
        "type": obj.type,
        "parent": obj.parent.name if obj.parent else None,
        "dimensions": list(obj.dimensions),
    })
    if obj.type == "MESH":
        summary["meshes"].append({
            "name": obj.name,
            "vertices": len(obj.data.vertices),
            "polygons": len(obj.data.polygons),
            "materials": [mat.name for mat in obj.data.materials if mat],
            "vertex_groups": [group.name for group in obj.vertex_groups],
        })
    elif obj.type == "ARMATURE":
        summary["armatures"].append({
            "name": obj.name,
            "bones": [bone.name for bone in obj.data.bones],
        })
for image in bpy.data.images:
    summary["images"].append({
        "name": image.name,
        "size": list(image.size),
        "source": image.source,
        "packed": bool(image.packed_file),
    })
for material in bpy.data.materials:
    summary["materials"].append(material.name)
for action in bpy.data.actions:
    summary["actions"].append(action.name)

(OUTPUT / "drogoz_import_report.json").write_text(
    json.dumps(summary, indent=2), encoding="utf-8"
)
print("IMPORT_SUMMARY", json.dumps({
    "objects": len(summary["objects"]),
    "meshes": len(summary["meshes"]),
    "armatures": len(summary["armatures"]),
    "images": len(summary["images"]),
    "materials": len(summary["materials"]),
}, indent=2))

bpy.ops.file.pack_all()
blend_path = OUTPUT / "drogoz.blend"
bpy.ops.wm.save_as_mainfile(filepath=str(blend_path))
print("SAVED_BLEND", blend_path)

bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT / "drogoz.fbx"),
    use_selection=False,
    object_types={"ARMATURE", "MESH", "EMPTY"},
    apply_unit_scale=True,
    global_scale=1.0,
    apply_scale_options="FBX_SCALE_UNITS",
    axis_forward="-Z",
    axis_up="Y",
    use_mesh_modifiers=True,
    mesh_smooth_type="FACE",
    use_custom_props=True,
    add_leaf_bones=False,
    primary_bone_axis="Y",
    secondary_bone_axis="X",
    use_armature_deform_only=True,
    bake_anim=False,
    path_mode="COPY",
    embed_textures=True,
)
print("SAVED_FBX", OUTPUT / "drogoz.fbx")
