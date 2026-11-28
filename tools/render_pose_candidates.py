import bpy
from pathlib import Path
from mathutils import Vector

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_master_combined.blend"
OUTDIR = ROOT / "docs" / "measurements" / "pose_candidates"
ACTIONS = ["intro", "mountsummon", "ability_02", "stasis", "stunned", "feared", "hookedgrab", "hookedpull", "ability_01_prehit", "ability_01_posthit"]

bpy.ops.wm.open_mainfile(filepath=str(BLEND))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
scene = bpy.context.scene
scene.render.engine = "BLENDER_EEVEE"
scene.render.resolution_x = 512
scene.render.resolution_y = 512
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world.color = (0.06, 0.06, 0.06)
camera_data = bpy.data.cameras.new("DrogozPoseCamera")
camera = bpy.data.objects.new("DrogozPoseCamera", camera_data)
scene.collection.objects.link(camera)
camera.location = (3.5, -6.0, 2.6)
target = Vector((0.0, 0.0, 0.95))
camera.rotation_euler = (target - camera.location).to_track_quat("-Z", "Y").to_euler()
camera_data.lens = 55
scene.camera = camera
key_data = bpy.data.lights.new("DrogozPoseKey", type="AREA")
key_data.energy = 900
key_data.shape = "DISK"
key_data.size = 5
key = bpy.data.objects.new("DrogozPoseKey", key_data)
scene.collection.objects.link(key)
key.location = (3.0, -4.0, 5.0)
key.rotation_euler = (target - key.location).to_track_quat("-Z", "Y").to_euler()
OUTDIR.mkdir(parents=True, exist_ok=True)
for name in ACTIONS:
    action = bpy.data.actions.get(name)
    if not action:
        continue
    arm.animation_data.action = action
    bpy.context.scene.frame_set(int(action.frame_range[0]))
    bpy.context.view_layer.update()
    scene.render.filepath = str(OUTDIR / (name + ".png"))
    bpy.ops.render.render(write_still=True)
    print("POSE_RENDER", name)
