import bpy
from mathutils import Vector

source = r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\firespit\DROGOZ_ASSETS_SF\StaticMesh3\sm_loogie_a.gltf"
output = r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\firespit\drogoz_firespit.fbx"

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=source)
meshes = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
if len(meshes) != 1:
    raise RuntimeError(f"Expected one Fire Spit mesh, found {len(meshes)}")
mesh = meshes[0]
mesh.name = "DrogozFireSpit"
bpy.ops.object.select_all(action="DESELECT")
mesh.select_set(True)
bpy.context.view_layer.objects.active = mesh
bpy.ops.object.origin_set(type="ORIGIN_GEOMETRY", center="BOUNDS")
mesh.rotation_euler[1] = -1.5707963267948966
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

for polygon in mesh.data.polygons:
    polygon.use_smooth = True

bpy.ops.export_scene.fbx(
    filepath=output,
    use_selection=True,
    object_types={"MESH"},
    apply_unit_scale=True,
    global_scale=1.0,
    apply_scale_options="FBX_SCALE_UNITS",
    axis_forward="-Z",
    axis_up="Y",
    use_mesh_modifiers=True,
    mesh_smooth_type="FACE",
    path_mode="COPY",
    embed_textures=False,
)
print("FIRESPIT_FBX", output)
