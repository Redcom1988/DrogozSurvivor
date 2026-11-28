import bpy
import json
import math
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_split.blend"
FBX = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.fbx"
OUTPUT = ROOT / "docs" / "measurements" / "fbx_rest_pose_roundtrip.json"
BONES = ["pelvis", "neck", "neck1", "head", "l_calf", "r_calf", "l_foot", "r_foot", "r_wep_root_bn"]


def normalized(q):
    if q.w < 0.0:
        q.negate()
    q.normalize()
    return q


def local_matrix(arm, name):
    bone = arm.data.bones[name]
    if bone.parent:
        return bone.parent.matrix_local.inverted() @ bone.matrix_local
    return bone.matrix_local.copy()


def dump(arm):
    result = {}
    for name in BONES:
        matrix = local_matrix(arm, name)
        q = normalized(matrix.to_quaternion())
        result[name] = {
            "position": list(matrix.translation),
            "wxyz": [q.w, q.x, q.y, q.z],
        }
    return result


bpy.ops.wm.open_mainfile(filepath=str(SOURCE))
source_arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
source = dump(source_arm)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(FBX))
bpy.context.view_layer.update()
fbx_arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
fbx = dump(fbx_arm)
report = {"source": str(SOURCE), "fbx": str(FBX), "bones": {}}
for name in BONES:
    source_q = source[name]["wxyz"]
    fbx_q = fbx[name]["wxyz"]
    dot = abs(sum(a * b for a, b in zip(source_q, fbx_q)))
    angle = math.degrees(2.0 * math.acos(max(-1.0, min(1.0, dot))))
    position_distance = math.sqrt(sum((a - b) ** 2 for a, b in zip(source[name]["position"], fbx[name]["position"])))
    report["bones"][name] = {
        "source_position": source[name]["position"],
        "fbx_position": fbx[name]["position"],
        "position_distance": position_distance,
        "rotation_difference_deg": angle,
    }
OUTPUT.parent.mkdir(parents=True, exist_ok=True)
OUTPUT.write_text(json.dumps(report, indent=2), encoding="utf-8")
print("FBX_REST_ROUNDTRIP", OUTPUT)
for name in BONES:
    item = report["bones"][name]
    print(name, "pos_dist", round(item["position_distance"], 6), "rot_diff", round(item["rotation_difference_deg"], 6))
