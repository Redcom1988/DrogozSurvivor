import addon_utils
import json
from pathlib import Path

import bpy

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
MODEL = ROOT / "Assets" / "Source" / "Paladins" / "models" / "paladins" / "drogoz_weapon" / "drogoz_weapon.mdl"
OUTPUT = ROOT / "Converted"
OUTPUT.mkdir(parents=True, exist_ok=True)
SCALE_FACTOR = 0.3202380755362719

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

removed = []
for obj in list(bpy.data.objects):
    if obj.type == "MESH" and obj.hide_render:
        removed.append(obj.name)
        bpy.data.objects.remove(obj, do_unlink=True)
for obj in bpy.data.objects:
    if obj.name.endswith(".smd"):
        obj.name = obj.name[:-4]
    # SourceIO already scales weapon meshes to 0.320238.
    # Only normalize the armature; scaling the meshes again makes the weapon 3.125x too small.
    if obj.type == "ARMATURE":
        obj.scale = (SCALE_FACTOR, SCALE_FACTOR, SCALE_FACTOR)

bpy.context.view_layer.update()
summary = {
    "source": str(MODEL),
    "scale_factor": SCALE_FACTOR,
    "removed_hidden_meshes": removed,
    "objects": [],
    "images": [],
    "materials": [],
}
for obj in bpy.data.objects:
    summary["objects"].append({
        "name": obj.name,
        "type": obj.type,
        "dimensions": list(obj.dimensions),
        "bones": len(obj.data.bones) if obj.type == "ARMATURE" else 0,
    })
for image in bpy.data.images:
    summary["images"].append({"name": image.name, "size": list(image.size)})
for material in bpy.data.materials:
    summary["materials"].append(material.name)

(OUTPUT / "drogoz_weapon_report.json").write_text(
    json.dumps(summary, indent=2), encoding="utf-8"
)
print("WEAPON_SUMMARY", json.dumps(summary, indent=2))

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT / "drogoz_weapon.blend"))
bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT / "drogoz_weapon.fbx"),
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
print("SAVED_WEAPON", OUTPUT / "drogoz_weapon.fbx")
