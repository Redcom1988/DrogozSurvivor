import bpy
import json
from mathutils import Vector
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "Converted" / "drogoz_ror2.blend"
OUTPUT = ROOT / "Converted"
DECIMATE_RATIO = 0.35

bpy.ops.wm.open_mainfile(filepath=str(SOURCE))

before_vertices = 0
before_polygons = 0
mesh_reports = []
for obj in bpy.data.objects:
    if obj.type != "MESH":
        continue
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    old_vertices = len(obj.data.vertices)
    old_polygons = len(obj.data.polygons)
    before_vertices += old_vertices
    before_polygons += old_polygons

    decimate = obj.modifiers.new("DrogozLowPoly", "DECIMATE")
    decimate.ratio = DECIMATE_RATIO
    decimate.use_collapse_triangulate = True
    bpy.ops.object.modifier_apply(modifier=decimate.name)

    for polygon in obj.data.polygons:
        polygon.use_smooth = False
    mesh_reports.append({
        "name": obj.name,
        "vertices_before": old_vertices,
        "vertices_after": len(obj.data.vertices),
        "polygons_before": old_polygons,
        "polygons_after": len(obj.data.polygons),
        "materials": [mat.name for mat in obj.data.materials if mat],
        "vertex_groups": len(obj.vertex_groups),
    })
    obj.select_set(False)

after_vertices = sum(len(obj.data.vertices) for obj in bpy.data.objects if obj.type == "MESH")
after_polygons = sum(len(obj.data.polygons) for obj in bpy.data.objects if obj.type == "MESH")
arm = bpy.data.objects.get("Drogoz_ARM")
report = {
    "source": str(SOURCE),
    "decimate_ratio": DECIMATE_RATIO,
    "vertices_before": before_vertices,
    "vertices_after": after_vertices,
    "polygons_before": before_polygons,
    "polygons_after": after_polygons,
    "bones": len(arm.data.bones) if arm else 0,
    "meshes": mesh_reports,
}
(OUTPUT / "drogoz_lowpoly_report.json").write_text(
    json.dumps(report, indent=2), encoding="utf-8"
)
print("LOWPOLY_REPORT", json.dumps({
    "vertices_before": before_vertices,
    "vertices_after": after_vertices,
    "polygons_before": before_polygons,
    "polygons_after": after_polygons,
    "bones": report["bones"],
}, indent=2))

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT / "drogoz_lowpoly.blend"))
bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT / "drogoz_lowpoly.fbx"),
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
print("SAVED_LOWPOLY_FBX", OUTPUT / "drogoz_lowpoly.fbx")

scene = bpy.context.scene
scene.render.engine = "BLENDER_EEVEE"
scene.render.resolution_x = 900
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world.color = (0.08, 0.08, 0.08)

cam_data = bpy.data.cameras.new("DrogozLowPolyCamera")
cam = bpy.data.objects.new("DrogozLowPolyCamera", cam_data)
scene.collection.objects.link(cam)
cam.location = (4.2, -7.0, 2.8)
target = Vector((0.0, 0.95, 0.0))
cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
cam_data.lens = 55
scene.camera = cam

light_data = bpy.data.lights.new("DrogozLowPolyKey", type="AREA")
light_data.energy = 900
light_data.shape = "DISK"
light_data.size = 5
light = bpy.data.objects.new("DrogozLowPolyKey", light_data)
scene.collection.objects.link(light)
light.location = (3.0, -4.0, 5.0)
light.rotation_euler = (target - light.location).to_track_quat("-Z", "Y").to_euler()

fill_data = bpy.data.lights.new("DrogozLowPolyFill", type="AREA")
fill_data.energy = 500
fill_data.shape = "DISK"
fill_data.size = 4
fill = bpy.data.objects.new("DrogozLowPolyFill", fill_data)
scene.collection.objects.link(fill)
fill.location = (-4.0, -2.0, 3.0)
fill.rotation_euler = (target - fill.location).to_track_quat("-Z", "Y").to_euler()

scene.render.filepath = str(OUTPUT / "drogoz_lowpoly_preview.png")
bpy.ops.render.render(write_still=True)
print("SAVED_LOWPOLY_PREVIEW", OUTPUT / "drogoz_lowpoly_preview.png")
