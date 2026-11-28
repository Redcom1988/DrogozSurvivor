import bpy
import hashlib
import json
import mathutils
import shutil
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
CHARACTER_BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_split.blend"
WEAPON_BLEND = ROOT / "Converted" / "drogoz_weapon_collection.blend"
OUTPUT = ROOT / "ExtractedPaladins"
COMBINED_BLEND = OUTPUT / "drogoz_paladins_master_combined.blend"
COMBINED_FBX = OUTPUT / "drogoz_paladins_master_combined.fbx"
DESTINATIONS = [
    OUTPUT / "drogoz_paladins_master.fbx",
    ROOT / "Assets" / "Models" / "drogoz_paladins_master.fbx",
    ROOT / "DrogozSurvivorUnityProject" / "Assets" / "DrogozAssets" / "drogoz_paladins_master.fbx",
]
WEAPON_OBJECTS = [
    "40_MICWEPDrogozV2_1_0_0",
    "7_MICGlass_1_0_0",
]
BAKED_NAMES = {
    "40_MICWEPDrogozV2_1_0_0": "DrogozWeaponMain",
    "7_MICGlass_1_0_0": "DrogozWeaponGlass",
}


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for block in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


bpy.ops.wm.open_mainfile(filepath=str(CHARACTER_BLEND))
character_arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
character_arm.animation_data.action = None
for pose_bone in character_arm.pose.bones:
    pose_bone.matrix_basis = mathutils.Matrix.Identity(4)
socket = character_arm.data.bones.get("r_wep_root_bn")
if not socket:
    raise RuntimeError("Character rig has no r_wep_root_bn socket")

bpy.ops.wm.append(
    directory=str(WEAPON_BLEND) + "/Collection/",
    filename="DrogozWeapon",
    link=False,
)

weapon_arm = bpy.data.objects.get("Drogoz_Weapon_ARM")
if not weapon_arm:
    raise RuntimeError("Weapon armature was not appended")

bpy.context.view_layer.update()
socket_world = character_arm.matrix_world @ socket.matrix_local
position, rotation, scale = socket_world.decompose()
weapon_source_scale = weapon_arm.matrix_world.to_scale().x
desired_world = mathutils.Matrix.Translation(position) @ rotation.to_matrix().to_4x4()
desired_world = desired_world @ mathutils.Matrix.Scale(weapon_source_scale, 4)
weapon_arm.parent = character_arm
weapon_arm.parent_type = "BONE"
weapon_arm.parent_bone = "r_wep_root_bn"
weapon_arm.matrix_world = desired_world
bpy.context.view_layer.update()

baked = []
for source_name, baked_name in BAKED_NAMES.items():
    source = bpy.data.objects.get(source_name)
    if not source or source.type != "MESH":
        raise RuntimeError(f"Missing weapon mesh {source_name}")
    bpy.context.view_layer.update()
    evaluated = source.evaluated_get(bpy.context.evaluated_depsgraph_get())
    evaluated_mesh = evaluated.to_mesh()
    mesh = evaluated_mesh.copy()
    mesh.name = baked_name
    character_inverse = character_arm.matrix_world.inverted()
    for vertex in mesh.vertices:
        world = evaluated.matrix_world @ vertex.co
        vertex.co = character_inverse @ world
    evaluated.to_mesh_clear()

    obj = bpy.data.objects.new(baked_name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.parent = character_arm
    obj.matrix_parent_inverse = character_arm.matrix_world.inverted()
    group = obj.vertex_groups.new(name="r_wep_root_bn")
    group.add(list(range(len(mesh.vertices))), 1.0, "REPLACE")
    modifier = obj.modifiers.new("DrogozHandSkin", "ARMATURE")
    modifier.object = character_arm
    modifier.use_deform_preserve_volume = True
    baked.append(obj)

for obj in list(bpy.data.objects):
    if obj.name in WEAPON_OBJECTS or obj.name == "Drogoz_Weapon_ARM" or obj.name.startswith("Drogoz_Weapon_ARM."):
        bpy.data.objects.remove(obj, do_unlink=True)

bpy.context.view_layer.update()
print("BAKED_WEAPON", [(obj.name, len(obj.data.vertices), len(obj.data.polygons)) for obj in baked])
print("SOCKET_WORLD", [round(v, 6) for v in socket_world.translation],
      [round(v, 6) for v in socket_world.to_euler()],
      [round(v, 6) for v in socket_world.to_scale()])

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(COMBINED_BLEND))
bpy.ops.export_scene.fbx(
    filepath=str(COMBINED_FBX),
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
    shutil.copyfile(COMBINED_FBX, destination)

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(COMBINED_FBX))
bpy.context.view_layer.update()
meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
armatures = [obj for obj in bpy.data.objects if obj.type == "ARMATURE"]
actions = list(bpy.data.actions)
expected_meshes = {"DrogozBody", "DrogozHead", "DrogozWings",
                   "DrogozWeaponMain", "DrogozWeaponGlass"}
if not expected_meshes.issubset({obj.name for obj in meshes}):
    raise RuntimeError(f"Combined FBX mesh mismatch: {[obj.name for obj in meshes]}")
if len(actions) != 74:
    raise RuntimeError(f"Expected 74 animation actions, found {len(actions)}")
if len(armatures) != 1 or len(armatures[0].data.bones) != 254:
    raise RuntimeError(f"Combined FBX rig mismatch: {[(a.name, len(a.data.bones)) for a in armatures]}")

report = {
    "character_blend": str(CHARACTER_BLEND),
    "weapon_blend": str(WEAPON_BLEND),
    "combined_blend": str(COMBINED_BLEND),
    "combined_fbx": str(COMBINED_FBX),
    "meshes": sorted(obj.name for obj in meshes),
    "armatures": [{"name": arm.name, "bones": len(arm.data.bones)} for arm in armatures],
    "animation_actions": len(actions),
    "weapon_source_scale": weapon_source_scale,
    "copies": [{"path": str(path), "sha256": sha256(path), "bytes": path.stat().st_size} for path in DESTINATIONS],
}
(OUTPUT / "drogoz_paladins_master_combined_report.json").write_text(
    json.dumps(report, indent=2), encoding="utf-8")
print("COMBINED_VERIFIED", json.dumps(report, indent=2))
