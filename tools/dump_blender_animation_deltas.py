import bpy
import json
import math
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.blend"
OUTPUT = ROOT / "docs" / "measurements" / "blender_idle_com_deltas.json"
BONES = ["pelvis", "neck", "neck1", "head", "l_calf", "r_calf", "l_foot", "r_foot", "r_wep_root_bn"]
ACTION = "idle_com"


def normalized(q):
    if q.w < 0.0:
        q.negate()
    q.normalize()
    return q


def rest_local(bone):
    if bone.parent:
        return bone.parent.matrix_local.inverted() @ bone.matrix_local
    return bone.matrix_local.copy()


def posed_local(pose_bone):
    if pose_bone.parent:
        return pose_bone.parent.matrix.inverted() @ pose_bone.matrix
    return pose_bone.matrix.copy()


bpy.ops.wm.open_mainfile(filepath=str(BLEND))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
action = bpy.data.actions.get(ACTION)
if not action:
    raise RuntimeError(f"Missing action {ACTION}")
arm.animation_data.action = action
f0 = int(action.frame_range[0])
f1 = int(action.frame_range[1])
frames = [f0, (f0 + f1) // 2, f1]
result = {
    "source_blend": str(BLEND),
    "action": ACTION,
    "frame_range": [f0, f1],
    "frames": frames,
    "bones": {},
}
for frame in frames:
    bpy.context.scene.frame_set(frame)
    bpy.context.view_layer.update()
    for name in BONES:
        bone = arm.data.bones.get(name)
        pose_bone = arm.pose.bones.get(name)
        if not bone or not pose_bone:
            raise RuntimeError(f"Missing bone {name}")
        rest_matrix = rest_local(bone)
        posed_matrix = posed_local(pose_bone)
        rest_q = normalized(rest_matrix.to_quaternion())
        posed_q = normalized(posed_matrix.to_quaternion())
        delta = normalized(rest_q.inverted() @ posed_q)
        result["bones"].setdefault(name, {})[str(frame)] = {
            "rest_wxyz": [rest_q.w, rest_q.x, rest_q.y, rest_q.z],
            "posed_wxyz": [posed_q.w, posed_q.x, posed_q.y, posed_q.z],
            "delta_wxyz": [delta.w, delta.x, delta.y, delta.z],
            "delta_angle_deg": math.degrees(delta.angle),
            "rest_position": list(rest_matrix.translation),
            "posed_position": list(posed_matrix.translation),
        }
OUTPUT.parent.mkdir(parents=True, exist_ok=True)
OUTPUT.write_text(json.dumps(result, indent=2), encoding="utf-8")
print("BLENDER_DELTAS", OUTPUT)
for name in BONES:
    values = [result["bones"][name][str(frame)]["delta_angle_deg"] for frame in frames]
    print(name, [round(value, 4) for value in values])
