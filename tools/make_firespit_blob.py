import bpy
import math
from pathlib import Path
from mathutils import Vector

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
OUTPUT = ROOT / "Assets" / "Models" / "drogoz_firespit.fbx"
UNITY_OUTPUT = ROOT / "DrogozSurvivorUnityProject" / "Assets" / "DrogozAssets" / "drogoz_firespit.fbx"

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3, radius=0.45)
blob = bpy.context.object
blob.name = "DrogozFireSpitBlob"

# Push the sphere into a soft, uneven shape. No tips or bullet-like ends.
lobes = [
    (Vector((1.0, 0.2, 0.1)).normalized(), 0.10, 0.16),
    (Vector((-0.7, 0.6, -0.2)).normalized(), 0.08, 0.18),
    (Vector((0.2, -0.8, 0.5)).normalized(), 0.07, 0.15),
    (Vector((-0.1, 0.1, 1.0)).normalized(), 0.06, 0.20),
    (Vector((0.4, -0.2, -1.0)).normalized(), 0.05, 0.18),
]
for vertex in blob.data.vertices:
    point = vertex.co.copy()
    direction = point.normalized()
    radius = 0.45
    radius *= 1.0 + 0.055 * math.sin(direction.x * 9.0 + direction.y * 5.0)
    radius *= 1.0 + 0.045 * math.sin(direction.z * 11.0 - direction.x * 4.0)
    for lobe_direction, strength, width in lobes:
        alignment = max(0.0, direction.dot(lobe_direction))
        radius += strength * math.exp(-(1.0 - alignment) / width)
    vertex.co = direction * radius
    vertex.co.z *= 1.08

for polygon in blob.data.polygons:
    polygon.use_smooth = True

subdivision = blob.modifiers.new("SoftBlob", "SUBSURF")
subdivision.levels = 1
subdivision.render_levels = 1
bpy.context.view_layer.objects.active = blob
bpy.ops.object.modifier_apply(modifier=subdivision.name)

bpy.ops.object.origin_set(type="ORIGIN_GEOMETRY", center="BOUNDS")
bpy.ops.object.select_all(action="DESELECT")
blob.select_set(True)

for target in (OUTPUT, UNITY_OUTPUT):
    target.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=str(target),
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
    print("FIRESPIT_BLOB_FBX", target)

print("FIRESPIT_BLOB_VERTICES", len(blob.data.vertices))
print("FIRESPIT_BLOB_POLYGONS", len(blob.data.polygons))
