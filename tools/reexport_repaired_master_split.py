import bpy
import hashlib
import json
import shutil
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "ExtractedPaladins" / "drogoz_paladins_master.blend"
OUTPUT = ROOT / "ExtractedPaladins"
SPLIT_BLEND = OUTPUT / "drogoz_paladins_master_split.blend"
SPLIT_FBX = OUTPUT / "drogoz_paladins_master_split.fbx"
DESTINATIONS = [
    OUTPUT / "drogoz_paladins_master.fbx",
    ROOT / "Assets" / "Models" / "drogoz_paladins_master.fbx",
    ROOT / "DrogozSurvivorUnityProject" / "Assets" / "DrogozAssets" / "drogoz_paladins_master.fbx",
]
MATERIAL_OBJECTS = {
    "dummy_material_0": "DrogozWings",
    "dummy_material_1": "DrogozBody",
    "dummy_material_2": "DrogozHead",
}
EXPECTED = set(MATERIAL_OBJECTS.values())


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for block in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


bpy.ops.wm.open_mainfile(filepath=str(SOURCE))
bpy.ops.object.select_all(action="DESELECT")
meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
if len(meshes) != 1:
    raise RuntimeError(f"Expected one source mesh, found {len(meshes)}")
mesh = meshes[0]
mesh.select_set(True)
bpy.context.view_layer.objects.active = mesh
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.separate(type="MATERIAL")
bpy.ops.object.mode_set(mode="OBJECT")

split_meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
if len(split_meshes) != 3:
    raise RuntimeError(f"Expected three split meshes, found {len(split_meshes)}")
for obj in split_meshes:
    material = obj.data.materials[0] if obj.data.materials else None
    material_name = material.name if material else ""
    if material_name not in MATERIAL_OBJECTS:
        raise RuntimeError(f"Unexpected split material: {material_name}")
    obj.name = MATERIAL_OBJECTS[material_name]
    obj.data.name = obj.name
    print("SPLIT", obj.name, material_name, len(obj.data.vertices), len(obj.data.polygons))

if {obj.name for obj in split_meshes} != EXPECTED:
    raise RuntimeError("Split renderer names do not match the material map")

bpy.ops.wm.save_as_mainfile(filepath=str(SPLIT_BLEND))
bpy.ops.export_scene.fbx(
    filepath=str(SPLIT_FBX),
    use_selection=False,
    object_types={"ARMATURE", "MESH", "EMPTY"},
    apply_unit_scale=True,
    global_scale=1.0,
    apply_scale_options="FBX_SCALE_UNITS",
    axis_forward="-Z",
    axis_up="Y",
    use_mesh_modifiers=True,
    mesh_smooth_type="FACE",
    use_custom_props=False,
    add_leaf_bones=False,
    primary_bone_axis="Y",
    secondary_bone_axis="X",
    use_armature_deform_only=True,
    bake_anim=True,
    bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,
    bake_anim_simplify_factor=1.0,
    path_mode="STRIP",
    embed_textures=False,
)
for destination in DESTINATIONS:
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(SPLIT_FBX, destination)

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(SPLIT_FBX))
bpy.context.view_layer.update()
imported_meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
imported_armatures = [obj for obj in bpy.data.objects if obj.type == "ARMATURE"]
actions = list(bpy.data.actions)
if {obj.name for obj in imported_meshes} != EXPECTED:
    raise RuntimeError(f"FBX re-import renderer mismatch: {[obj.name for obj in imported_meshes]}")
if len(imported_armatures) != 1 or len(imported_armatures[0].data.bones) != 254:
    raise RuntimeError("FBX re-import did not preserve the 254-bone rig")
if len(actions) != 74:
    raise RuntimeError(f"Expected 74 animation actions, found {len(actions)}")

report = {
    "source_blend": str(SOURCE),
    "split_blend": str(SPLIT_BLEND),
    "fbx": str(SPLIT_FBX),
    "renderers": sorted(obj.name for obj in imported_meshes),
    "renderer_count": len(imported_meshes),
    "bones": len(imported_armatures[0].data.bones),
    "animation_actions": len(actions),
    "material_to_renderer": MATERIAL_OBJECTS,
    "copies": [{"path": str(path), "sha256": sha256(path), "bytes": path.stat().st_size} for path in DESTINATIONS],
}
(OUTPUT / "drogoz_paladins_master_split_reexport_report.json").write_text(
    json.dumps(report, indent=2), encoding="utf-8")
print("VERIFIED", json.dumps(report, indent=2))
