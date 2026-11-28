import bpy
import json
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.blend"
OUTPUT = ROOT / "docs" / "measurements" / "animation_pose_heights.json"
BONES = ["pelvis", "head", "l_foot", "r_foot"]

bpy.ops.wm.open_mainfile(filepath=str(BLEND))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
rows = []
for action in sorted(bpy.data.actions, key=lambda item: item.name.lower()):
    arm.animation_data.action = action
    frame = int(action.frame_range[0])
    bpy.context.scene.frame_set(frame)
    bpy.context.view_layer.update()
    positions = {}
    for name in BONES:
        pose_bone = arm.pose.bones[name]
        positions[name] = list(arm.matrix_world @ pose_bone.head)
    foot_min = min(positions["l_foot"][2], positions["r_foot"][2])
    rows.append({
        "action": action.name,
        "frame": frame,
        "head_height_above_feet": positions["head"][2] - foot_min,
        "pelvis_height_above_feet": positions["pelvis"][2] - foot_min,
        "foot_height_difference": abs(positions["l_foot"][2] - positions["r_foot"][2]),
        "positions": positions,
    })
OUTPUT.parent.mkdir(parents=True, exist_ok=True)
OUTPUT.write_text(json.dumps(rows, indent=2), encoding="utf-8")
for row in sorted(rows, key=lambda item: item["head_height_above_feet"], reverse=True)[:25]:
    print(row["action"], "head", round(row["head_height_above_feet"], 3),
          "pelvis", round(row["pelvis_height_above_feet"], 3),
          "footdiff", round(row["foot_height_difference"], 3))
