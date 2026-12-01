import bpy
from pathlib import Path
from mathutils import Vector

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.blend"
OUTPUT = ROOT / "docs" / "measurements" / "blender_idle_wings_folded.png"

bpy.ops.wm.open_mainfile(filepath=str(BLEND))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
arm.animation_data.action = None
for pose_bone in arm.pose.bones:
    pose_bone.matrix_basis.identity()
bpy.context.view_layer.update()

for side, sign in [("l", 1.0), ("r", -1.0)]:
    root_name = side + "_wing_01_bn"
    tip_name = side + "_wing_04_bn"
    root_bone = arm.data.bones[root_name]
    tip_bone = arm.data.bones[tip_name]
    root_rest = arm.matrix_world @ root_bone.matrix_local
    root_head = root_rest.translation
    tip_head = arm.matrix_world @ tip_bone.matrix_local.translation
    rest_direction = (tip_head - root_head).normalized()
    desired_direction = Vector((sign * 0.22, 0.65, -0.48)).normalized()
    rotation = rest_direction.rotation_difference(desired_direction)
    rotated = rotation.to_matrix().to_4x4() @ root_rest
    arm.pose.bones[root_name].matrix = arm.matrix_world.inverted() @ rotated
    print("WING_FOLD", root_name, "rest", list(rest_direction), "desired", list(desired_direction))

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
print("WINGS_FOLDED_RENDER", OUTPUT)
