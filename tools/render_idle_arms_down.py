import bpy
from pathlib import Path
from mathutils import Vector

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.blend"
OUTPUT = ROOT / "docs" / "measurements" / "blender_idle_arms_down.png"

bpy.ops.wm.open_mainfile(filepath=str(BLEND))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
arm.animation_data.action = None
for pose_bone in arm.pose.bones:
    pose_bone.matrix_basis.identity()
bpy.context.view_layer.update()

for side, sign in [("l", -1.0), ("r", 1.0)]:
    upper_name = side + "_upperarm"
    fore_name = side + "_forearm"
    upper_bone = arm.data.bones[upper_name]
    fore_bone = arm.data.bones[fore_name]
    upper_rest = arm.matrix_world @ upper_bone.matrix_local
    upper_head = upper_rest.translation
    fore_head = arm.matrix_world @ fore_bone.matrix_local.translation
    rest_direction = (fore_head - upper_head).normalized()
    desired_direction = Vector((sign * 0.18, -0.25, -1.0)).normalized()
    rotation = rest_direction.rotation_difference(desired_direction)
    rotated = rotation.to_matrix().to_4x4() @ upper_rest
    pose_bone = arm.pose.bones[upper_name]
    pose_bone.matrix = arm.matrix_world.inverted() @ rotated
    print("ARM_DOWN", upper_name, "rest", list(rest_direction), "desired", list(desired_direction))

bpy.context.view_layer.update()
scene = bpy.context.scene
scene.render.engine = "BLENDER_EEVEE"
scene.render.resolution_x = 900
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world.color = (0.06, 0.06, 0.06)
camera_data = bpy.data.cameras.new("DrogozComparisonCamera")
camera = bpy.data.objects.new("DrogozComparisonCamera", camera_data)
scene.collection.objects.link(camera)
camera.location = (3.5, -6.0, 2.6)
target = Vector((0.0, 0.0, 0.95))
camera.rotation_euler = (target - camera.location).to_track_quat("-Z", "Y").to_euler()
camera_data.lens = 55
scene.camera = camera
key_data = bpy.data.lights.new("DrogozComparisonKey", type="AREA")
key_data.energy = 900
key_data.shape = "DISK"
key_data.size = 5
key = bpy.data.objects.new("DrogozComparisonKey", key_data)
scene.collection.objects.link(key)
key.location = (3.0, -4.0, 5.0)
key.rotation_euler = (target - key.location).to_track_quat("-Z", "Y").to_euler()
OUTPUT.parent.mkdir(parents=True, exist_ok=True)
scene.render.filepath = str(OUTPUT)
bpy.ops.render.render(write_still=True)
print("ARMS_DOWN_RENDER", OUTPUT)
