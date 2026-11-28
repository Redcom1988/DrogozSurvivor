import bpy
from pathlib import Path
from mathutils import Vector

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.blend"
OUTPUT = ROOT / "docs" / "measurements" / "blender_aim_com_cu_frame0.png"

bpy.ops.wm.open_mainfile(filepath=str(BLEND))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
action = bpy.data.actions["aim_com_cu"]
arm.animation_data.action = action
bpy.context.scene.frame_set(0)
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
fill_data = bpy.data.lights.new("DrogozComparisonFill", type="AREA")
fill_data.energy = 500
fill_data.shape = "DISK"
fill_data.size = 4
fill = bpy.data.objects.new("DrogozComparisonFill", fill_data)
scene.collection.objects.link(fill)
fill.location = (-4.0, -2.0, 3.0)

OUTPUT.parent.mkdir(parents=True, exist_ok=True)
scene.render.filepath = str(OUTPUT)
bpy.ops.render.render(write_still=True)
print("BLENDER_IDLE_RENDER", OUTPUT)
