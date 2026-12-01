import bpy
import mathutils
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
CHARACTER = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_split.blend"
WEAPON = ROOT / "Converted" / "drogoz_weapon_collection.blend"
OUTPUT = ROOT / "ExtractedPaladins" / "drogoz_separate_weapon_preview.blend"

bpy.ops.wm.open_mainfile(filepath=str(CHARACTER))
character_arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
character_arm.animation_data.action = None
for pose_bone in character_arm.pose.bones:
    pose_bone.matrix_basis.identity()
bpy.context.view_layer.update()

bpy.ops.wm.append(
    directory=str(WEAPON) + "/Collection/",
    filename="DrogozWeapon",
    link=False,
)
weapon_arm = bpy.data.objects.get("Drogoz_Weapon_ARM")
if not weapon_arm:
    raise RuntimeError("Weapon armature was not appended")

socket = character_arm.data.bones["r_wep_root_bn"]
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

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT))
print("SEPARATE_WEAPON_PREVIEW", OUTPUT)
print("CHARACTER_ARM", character_arm.name, len(character_arm.data.bones))
print("WEAPON_ARM", weapon_arm.name, len(weapon_arm.data.bones))
print("WEAPON_ACTIONS", [action.name for action in bpy.data.actions if action.name.startswith("paladins/drogoz_weapon")])
