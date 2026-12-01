import bpy
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.blend"
BONES = [
    "root", "pelvis", "spine", "spine1", "spine2", "neck", "neck1", "head",
    "l_clavicle", "l_upperarm", "l_forearm", "l_hand",
    "r_clavicle", "r_upperarm", "r_forearm", "r_hand",
    "l_thigh", "l_calf", "l_foot", "r_thigh", "r_calf", "r_foot",
    "l_wing_01_bn", "l_wing_02_bn", "l_wing_03_bn", "l_wing_04_bn",
    "r_wing_01_bn", "r_wing_02_bn", "r_wing_03_bn", "r_wing_04_bn"
]

bpy.ops.wm.open_mainfile(filepath=str(BLEND))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
arm.animation_data.action = None
for pose_bone in arm.pose.bones:
    pose_bone.matrix_basis.identity()
bpy.context.view_layer.update()
for name in BONES:
    bone = arm.data.bones.get(name)
    if not bone:
        continue
    head = arm.matrix_world @ bone.head_local
    tail = arm.matrix_world @ bone.tail_local
    direction = (tail - head).normalized()
    print(name, "head", [round(v, 4) for v in head], "dir", [round(v, 4) for v in direction])
