import bpy
import json
from mathutils import Vector
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "Converted" / "drogoz.blend"
OUTPUT = ROOT / "Converted"
TARGET_HEIGHT = 1.85

bpy.ops.wm.open_mainfile(filepath=str(SOURCE))
arm = bpy.data.objects.get("Drogoz_ARM")
if not arm:
    raise RuntimeError("Drogoz armature was not found")

# Keep only the default visible skin for the first RoR2 version.
removed = []
for obj in list(bpy.data.objects):
    if obj.type == "MESH" and obj.hide_render:
        removed.append(obj.name)
        bpy.data.objects.remove(obj, do_unlink=True)

# Remove the SourceIO importer suffix from object names.
for obj in bpy.data.objects:
    if obj.name.endswith(".smd"):
        obj.name = obj.name[:-4]

bpy.context.view_layer.update()
mins = Vector((1e9, 1e9, 1e9))
maxs = Vector((-1e9, -1e9, -1e9))
for obj in bpy.data.objects:
    if obj.type != "MESH":
        continue
    for corner in obj.bound_box:
        p = obj.matrix_world @ Vector(corner)
        for i in range(3):
            mins[i] = min(mins[i], p[i])
            maxs[i] = max(maxs[i], p[i])

# SourceIO's imported model is tallest on Blender's Y axis.
raw_height = maxs.y - mins.y
scale_factor = TARGET_HEIGHT / raw_height
arm.scale = (scale_factor, scale_factor, scale_factor)
bpy.context.view_layer.update()

mins = Vector((1e9, 1e9, 1e9))
maxs = Vector((-1e9, -1e9, -1e9))
for obj in bpy.data.objects:
    if obj.type != "MESH":
        continue
    for corner in obj.bound_box:
        p = obj.matrix_world @ Vector(corner)
        for i in range(3):
            mins[i] = min(mins[i], p[i])
            maxs[i] = max(maxs[i], p[i])

# Put the model's center over the origin and its lowest point at ground level.
arm.location.x -= (mins.x + maxs.x) * 0.5
arm.location.z -= (mins.z + maxs.z) * 0.5
arm.location.y -= mins.y
bpy.context.view_layer.update()

report = {
    "source": str(SOURCE),
    "target_height_m": TARGET_HEIGHT,
    "raw_height_m": raw_height,
    "scale_factor": scale_factor,
    "removed_hidden_skin_meshes": removed,
    "kept_meshes": [obj.name for obj in bpy.data.objects if obj.type == "MESH"],
    "armature": arm.name,
    "bone_count": len(arm.data.bones),
    "materials": [mat.name for mat in bpy.data.materials],
}
(OUTPUT / "drogoz_ror2_report.json").write_text(
    json.dumps(report, indent=2), encoding="utf-8"
)
print("ROR2_REPORT", json.dumps(report, indent=2))

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT / "drogoz_ror2.blend"))

bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT / "drogoz_ror2.fbx"),
    use_selection=False,
    object_types={"ARMATURE", "MESH", "EMPTY"},
    apply_unit_scale=True,
    global_scale=1.0,
    apply_scale_options="FBX_SCALE_UNITS",
    axis_forward="-Z",
    axis_up="Y",
    use_mesh_modifiers=True,
    mesh_smooth_type="FACE",
    use_custom_props=True,
    add_leaf_bones=False,
    primary_bone_axis="Y",
    secondary_bone_axis="X",
    use_armature_deform_only=True,
    bake_anim=False,
    path_mode="COPY",
    embed_textures=True,
)
print("SAVED_ROR2_FBX", OUTPUT / "drogoz_ror2.fbx")

# Preview render.
scene = bpy.context.scene
scene.render.engine = "BLENDER_EEVEE"
scene.render.resolution_x = 900
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world.color = (0.08, 0.08, 0.08)

cam_data = bpy.data.cameras.new("DrogozPreviewCamera")
cam = bpy.data.objects.new("DrogozPreviewCamera", cam_data)
scene.collection.objects.link(cam)
cam.location = (4.2, -7.0, 2.8)
target = Vector((0.0, 0.95, 0.0))
cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
cam_data.lens = 55
scene.camera = cam

light_data = bpy.data.lights.new("DrogozPreviewKey", type="AREA")
light_data.energy = 900
light_data.shape = "DISK"
light_data.size = 5
light = bpy.data.objects.new("DrogozPreviewKey", light_data)
scene.collection.objects.link(light)
light.location = (3.0, -4.0, 5.0)
light.rotation_euler = (target - light.location).to_track_quat("-Z", "Y").to_euler()

fill_data = bpy.data.lights.new("DrogozPreviewFill", type="AREA")
fill_data.energy = 500
fill_data.shape = "DISK"
fill_data.size = 4
fill = bpy.data.objects.new("DrogozPreviewFill", fill_data)
scene.collection.objects.link(fill)
fill.location = (-4.0, -2.0, 3.0)
fill.rotation_euler = (target - fill.location).to_track_quat("-Z", "Y").to_euler()

scene.render.filepath = str(OUTPUT / "drogoz_preview.png")
bpy.ops.render.render(write_still=True)
print("SAVED_PREVIEW", OUTPUT / "drogoz_preview.png")
