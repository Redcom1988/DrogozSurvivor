import bpy
import bmesh
import json
import math
from collections import Counter, defaultdict, deque
from mathutils import Vector
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "ExtractedPaladins" / "no_textures" / "DROGOZ_ASSETS_SF" / "SkeletalMesh3" / "skl_pc_drogoz_skin00a_3p.gltf"
OUTPUT = ROOT / "ExtractedPaladins"
DECIMATE_RATIO = 0.65
DETAIL_GUARD_MAX_FACES = 8
DETAIL_GUARD_EXTREME_ASPECT = 20.0
ZERO_AREA_THRESHOLD = 1e-9
TARGET_HEIGHT = 1.85
RUNTIME_MODEL_SCALE = 2.0
MATERIAL_RENDERERS = {
    "dummy_material_0": "DrogozWings",
    "dummy_material_1": "DrogozBody",
    "dummy_material_2": "DrogozHead",
}


def connected_components(mesh):
    adjacency = [set() for _ in mesh.vertices]
    vertex_faces = [[] for _ in mesh.vertices]
    for polygon in mesh.polygons:
        indices = list(polygon.vertices)
        for vertex_index in indices:
            vertex_faces[vertex_index].append(polygon.index)
        for index in range(len(indices)):
            a = indices[index]
            b = indices[(index + 1) % len(indices)]
            if a != b:
                adjacency[a].add(b)
                adjacency[b].add(a)
    seen = set()
    components = []
    for start in range(len(mesh.vertices)):
        if start in seen:
            continue
        queue = deque([start])
        seen.add(start)
        vertices = []
        faces = set()
        while queue:
            vertex_index = queue.popleft()
            vertices.append(vertex_index)
            faces.update(vertex_faces[vertex_index])
            for other in adjacency[vertex_index]:
                if other not in seen:
                    seen.add(other)
                    queue.append(other)
        components.append({"vertices": vertices, "faces": sorted(faces)})
    components.sort(key=lambda component: (len(component["faces"]), len(component["vertices"])), reverse=True)
    return components


def uv_area(polygon, uv_layer):
    uvs = [uv_layer.data[loop_index].uv.copy() for loop_index in polygon.loop_indices]
    area = 0.0
    for index in range(1, len(uvs) - 1):
        area += abs((uvs[index] - uvs[0]).cross(uvs[index + 1] - uvs[0])) * 0.5
    return area, uvs


def cleanup_mesh(obj):
    mesh = obj.data
    components = connected_components(mesh)
    component_face_count = {}
    for component in components:
        for vertex_index in component["vertices"]:
            component_face_count[vertex_index] = len(component["faces"])

    isolated_bad_uv_faces = []
    if mesh.uv_layers:
        uv_layer = mesh.uv_layers.active
        for polygon in mesh.polygons:
            if component_face_count.get(polygon.vertices[0], 0) != 1:
                continue
            area, uvs = uv_area(polygon, uv_layer)
            if area <= 1e-12 or any(not math.isfinite(value) for uv in uvs for value in uv):
                isolated_bad_uv_faces.append(polygon.index)

    bm = bmesh.new()
    bm.from_mesh(mesh)
    bm.faces.ensure_lookup_table()
    zero_area_faces = [face for face in bm.faces if face.calc_area() <= ZERO_AREA_THRESHOLD]
    faces_to_delete = {face.index: face for face in zero_area_faces}
    for face_index in isolated_bad_uv_faces:
        face = bm.faces[face_index]
        faces_to_delete[face.index] = face
    if faces_to_delete:
        bmesh.ops.delete(bm, geom=list(faces_to_delete.values()), context="FACES")
    empty_edges = [edge for edge in bm.edges if not edge.link_faces]
    if empty_edges:
        bmesh.ops.delete(bm, geom=empty_edges, context="EDGES")
    empty_vertices = [vertex for vertex in bm.verts if not vertex.link_faces]
    if empty_vertices:
        bmesh.ops.delete(bm, geom=empty_vertices, context="VERTS")
    bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    return {
        "zero_or_near_zero_faces_removed": len(zero_area_faces),
        "isolated_bad_uv_faces_removed": len(isolated_bad_uv_faces),
        "empty_edges_removed": len(empty_edges),
        "empty_vertices_removed": len(empty_vertices),
    }


def mesh_health(obj):
    mesh = obj.data
    world_points = [obj.matrix_world @ vertex.co for vertex in mesh.vertices]
    mins = [min(point[axis] for point in world_points) for axis in range(3)]
    maxs = [max(point[axis] for point in world_points) for axis in range(3)]
    edge_use = Counter()
    face_areas = []
    aspect_ratios = []
    degenerate_faces = 0
    material_stats = defaultdict(lambda: {
        "faces": 0, "area": 0.0, "missing_uv": 0, "nonfinite_uv": 0,
        "uv_outside_unit": 0, "zero_uv_area": 0,
    })
    uv_layer = mesh.uv_layers.active if mesh.uv_layers else None
    for polygon in mesh.polygons:
        indices = list(polygon.vertices)
        for index in range(len(indices)):
            edge_use[tuple(sorted((indices[index], indices[(index + 1) % len(indices)])))] += 1
        points = [mesh.vertices[index].co for index in indices]
        area = 0.0
        for index in range(1, len(points) - 1):
            area += (points[index] - points[0]).cross(points[index + 1] - points[0]).length * 0.5
        face_areas.append(area)
        if area <= 1e-12:
            degenerate_faces += 1
        lengths = [(points[(index + 1) % len(points)] - points[index]).length for index in range(len(points))]
        shortest = min(lengths)
        longest = max(lengths)
        if shortest > 1e-12:
            aspect_ratios.append(longest / shortest)
        material_index = polygon.material_index
        material_name = mesh.materials[material_index].name if 0 <= material_index < len(mesh.materials) and mesh.materials[material_index] else ""
        stats = material_stats[material_name]
        stats["faces"] += 1
        stats["area"] += area
        if uv_layer is None:
            stats["missing_uv"] += 1
            continue
        uv_area_value, uvs = uv_area(polygon, uv_layer)
        if any(not math.isfinite(value) for uv in uvs for value in uv):
            stats["nonfinite_uv"] += 1
        if any(uv.x < -1e-7 or uv.x > 1.0000001 or uv.y < -1e-7 or uv.y > 1.0000001 for uv in uvs):
            stats["uv_outside_unit"] += 1
        if uv_area_value <= 1e-12:
            stats["zero_uv_area"] += 1

    components = connected_components(mesh)
    used_vertices = {vertex_index for polygon in mesh.polygons for vertex_index in polygon.vertices}
    weight_histogram = Counter()
    weight_totals = []
    nonempty_groups = set()
    for vertex in mesh.vertices:
        groups = [group for group in vertex.groups if group.weight > 1e-8]
        weight_histogram[len(groups)] += 1
        weight_totals.append(sum(group.weight for group in groups))
        nonempty_groups.update(group.group for group in groups)
    sorted_areas = sorted(face_areas)
    sorted_aspects = sorted(aspect_ratios)
    return {
        "vertices": len(mesh.vertices),
        "polygons": len(mesh.polygons),
        "triangles": sum(len(polygon.vertices) - 2 for polygon in mesh.polygons),
        "materials": [material.name if material else None for material in mesh.materials],
        "height_m": maxs[2] - mins[2],
        "connected_components": len(components),
        "empty_components": sum(1 for component in components if not component["faces"]),
        "loose_vertices": sum(1 for vertex in mesh.vertices if vertex.index not in used_vertices),
        "boundary_edges": sum(1 for count in edge_use.values() if count == 1),
        "nonmanifold_edges": sum(1 for count in edge_use.values() if count > 2),
        "degenerate_faces": degenerate_faces,
        "face_area_min": min(face_areas) if face_areas else None,
        "face_area_p01": sorted_areas[int((len(sorted_areas) - 1) * 0.01)] if sorted_areas else None,
        "face_area_median": sorted_areas[len(sorted_areas) // 2] if sorted_areas else None,
        "aspect_p99": sorted_aspects[int((len(sorted_aspects) - 1) * 0.99)] if sorted_aspects else None,
        "aspect_max": max(aspect_ratios) if aspect_ratios else None,
        "faces_aspect_over_50": sum(ratio > 50 for ratio in aspect_ratios),
        "per_material": dict(material_stats),
        "weight_histogram": dict(sorted(weight_histogram.items())),
        "weight_total_min": min(weight_totals) if weight_totals else None,
        "weight_total_max": max(weight_totals) if weight_totals else None,
        "unweighted_vertices": weight_histogram.get(0, 0),
        "vertex_groups": len(obj.vertex_groups),
        "nonempty_vertex_groups": len(nonempty_groups),
    }


def model_bounds(objects):
    mins = Vector((1e9, 1e9, 1e9))
    maxs = Vector((-1e9, -1e9, -1e9))
    for obj in objects:
        if obj.type != "MESH":
            continue
        for corner in obj.bound_box:
            point = obj.matrix_world @ Vector(corner)
            for axis in range(3):
                mins[axis] = min(mins[axis], point[axis])
                maxs[axis] = max(maxs[axis], point[axis])
    return mins, maxs


def normalize_model(arm, meshes):
    mins, maxs = model_bounds(meshes)
    raw_height = maxs.z - mins.z
    scale_factor = TARGET_HEIGHT / raw_height
    arm.scale *= scale_factor
    bpy.context.view_layer.update()
    mins, maxs = model_bounds(meshes)
    arm.location.x -= (mins.x + maxs.x) * 0.5
    arm.location.y -= (mins.y + maxs.y) * 0.5
    arm.location.z -= mins.z
    bpy.context.view_layer.update()
    return raw_height, scale_factor


bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(SOURCE))
bpy.context.view_layer.update()

for obj in list(bpy.data.objects):
    if obj.type == "MESH" and obj.name == "Icosphere":
        bpy.data.objects.remove(obj, do_unlink=True)

arm = next((obj for obj in bpy.data.objects if obj.type == "ARMATURE"), None)
if not arm:
    raise RuntimeError("Paladins Drogoz armature was not found")
meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
if len(meshes) != 1:
    raise RuntimeError(f"Expected one Drogoz body mesh, found {len(meshes)}")
obj = meshes[0]
if len(arm.data.bones) != 254:
    raise RuntimeError(f"Expected 254 bones, found {len(arm.data.bones)}")

source_health = mesh_health(obj)
source_cleanup = cleanup_mesh(obj)
cleaned_source_health = mesh_health(obj)
components = connected_components(obj.data)
small_components = [component for component in components if len(component["faces"]) <= DETAIL_GUARD_MAX_FACES]
guard_vertices = {
    vertex_index
    for component in small_components
    for vertex_index in component["vertices"]
}
protected_thin_faces = 0
for polygon in obj.data.polygons:
    points = [obj.data.vertices[index].co for index in polygon.vertices]
    lengths = [(points[(index + 1) % len(points)] - points[index]).length for index in range(len(points))]
    shortest = min(lengths)
    longest = max(lengths)
    if shortest > 1e-12 and longest / shortest > DETAIL_GUARD_EXTREME_ASPECT:
        protected_thin_faces += 1
        guard_vertices.update(polygon.vertices)

guard = obj.vertex_groups.new(name="DrogozDetailGuard")
guard.add(sorted(guard_vertices), 1.0, "REPLACE")
bpy.context.view_layer.objects.active = obj
obj.select_set(True)
decimate = obj.modifiers.new("DrogozLowPoly", "DECIMATE")
decimate.ratio = DECIMATE_RATIO
decimate.use_collapse_triangulate = True
decimate.vertex_group = guard.name
decimate.invert_vertex_group = True
while obj.modifiers.find(decimate.name) > 0:
    bpy.ops.object.modifier_move_up(modifier=decimate.name)
bpy.ops.object.modifier_apply(modifier=decimate.name)
applied_guard = obj.vertex_groups.get("DrogozDetailGuard")
if applied_guard is not None:
    obj.vertex_groups.remove(applied_guard)
output_cleanup = cleanup_mesh(obj)

bpy.ops.object.vertex_group_limit_total(group_select_mode="ALL", limit=4)
bpy.ops.object.vertex_group_normalize_all(group_select_mode="ALL")
for polygon in obj.data.polygons:
    polygon.use_smooth = False
obj.select_set(False)

output_health = mesh_health(obj)
if output_health["vertex_groups"] != 254:
    raise RuntimeError(f"Expected 254 vertex groups after cleanup, found {output_health['vertex_groups']}")
if output_health["unweighted_vertices"] != 0:
    raise RuntimeError("Mesh cleanup created unweighted vertices")
if max(output_health["weight_histogram"]) > 4:
    raise RuntimeError("Mesh cleanup left more than four bone influences on a vertex")
if output_health["degenerate_faces"] != 0 or output_health["empty_components"] != 0 or output_health["loose_vertices"] != 0:
    raise RuntimeError("Mesh cleanup left degenerate or empty geometry")
if output_health["nonmanifold_edges"] != 0:
    raise RuntimeError("Mesh cleanup created non-manifold edges")
for material_name, stats in output_health["per_material"].items():
    if stats["missing_uv"] or stats["nonfinite_uv"] or stats["zero_uv_area"]:
        raise RuntimeError(f"Material {material_name} still has missing or invalid UVs")
if output_health["faces_aspect_over_50"] != 0:
    raise RuntimeError("Mesh cleanup left new extreme spike faces")

raw_height, scale_factor = normalize_model(arm, meshes)
final_height = mesh_health(obj)["height_m"]
if abs(final_height - TARGET_HEIGHT) > 1e-5:
    raise RuntimeError(f"Target height was not preserved: {final_height}")

material_comparison = {}
for material_name in MATERIAL_RENDERERS:
    source_stats = cleaned_source_health["per_material"].get(material_name, {"faces": 0, "area": 0.0})
    output_stats = output_health["per_material"].get(material_name, {"faces": 0, "area": 0.0})
    source_area = source_stats["area"]
    material_comparison[material_name] = {
        "renderer": MATERIAL_RENDERERS[material_name],
        "source_faces": source_stats["faces"],
        "output_faces": output_stats["faces"],
        "source_area": source_area,
        "output_area": output_stats["area"],
        "area_retention": output_stats["area"] / source_area if source_area else None,
        "output_uv": {key: value for key, value in output_stats.items() if key not in ("faces", "area")},
    }

report = {
    "source_path": str(SOURCE),
    "decimate_ratio": DECIMATE_RATIO,
    "detail_guard": {
        "max_component_faces": DETAIL_GUARD_MAX_FACES,
        "extreme_aspect": DETAIL_GUARD_EXTREME_ASPECT,
        "protected_small_components": len(small_components),
        "protected_thin_source_faces": protected_thin_faces,
        "protected_vertices": len(guard_vertices),
    },
    "target_height_m": TARGET_HEIGHT,
    "runtime_model_scale": RUNTIME_MODEL_SCALE,
    "runtime_height_m": TARGET_HEIGHT * RUNTIME_MODEL_SCALE,
    "runtime_scale_applied_to_fbx": False,
    "raw_height_m": raw_height,
    "scale_factor": scale_factor,
    "final_height_m": final_height,
    "armature": arm.name,
    "bones": len(arm.data.bones),
    "source_health": source_health,
    "source_cleanup": source_cleanup,
    "cleaned_source": cleaned_source_health,
    "output_cleanup": output_cleanup,
    "output": output_health,
    "material_comparison": material_comparison,
    "material_to_renderer": MATERIAL_RENDERERS,
    "notes": [
        "The source contains many valid separate armor, feather, wing, and scale islands.",
        "Only zero or near-zero faces, empty edge fragments, and isolated zero-UV triangles were removed.",
        "UV values outside 0 to 1 are valid tiling and were kept.",
        "All 254 vertex group definitions were kept. The source uses 76 of them for skin weights.",
        "The armature and its 254 bones were not changed.",
    ],
}
(OUTPUT / "drogoz_paladins_lowpoly_report.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print("PALADINS_LOWPOLY_REPORT", json.dumps({
    "vertices_before": source_health["vertices"],
    "vertices_after": output_health["vertices"],
    "polygons_before": source_health["polygons"],
    "polygons_after": output_health["polygons"],
    "bones": len(arm.data.bones),
    "vertex_groups": output_health["vertex_groups"],
    "height_m": final_height,
    "runtime_height_m": TARGET_HEIGHT * RUNTIME_MODEL_SCALE,
    "components": output_health["connected_components"],
    "empty_components": output_health["empty_components"],
    "degenerate_faces": output_health["degenerate_faces"],
    "zero_uv_faces": sum(stats["zero_uv_area"] for stats in output_health["per_material"].values()),
    "aspect_max": output_health["aspect_max"],
}, indent=2))

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT / "drogoz_paladins_lowpoly.blend"))
bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT / "drogoz_paladins_lowpoly.fbx"),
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
bpy.ops.export_scene.gltf(
    filepath=str(OUTPUT / "drogoz_paladins_lowpoly.gltf"),
    export_format="GLTF_SEPARATE",
    export_animations=False,
    export_skins=True,
    export_materials="EXPORT",
)
print("SAVED_PALADINS_LOWPOLY")

scene = bpy.context.scene
scene.render.engine = "BLENDER_EEVEE"
scene.render.resolution_x = 900
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
if scene.world is None:
    scene.world = bpy.data.worlds.new("DrogozPaladinsWorld")
scene.world.color = (0.08, 0.08, 0.08)

cam_data = bpy.data.cameras.new("DrogozPaladinsLowPolyCamera")
cam = bpy.data.objects.new("DrogozPaladinsLowPolyCamera", cam_data)
scene.collection.objects.link(cam)
cam.location = (3.5, -6.0, 2.6)
target = Vector((0.0, 0.0, 0.95))
cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
cam_data.lens = 55
scene.camera = cam

light_data = bpy.data.lights.new("DrogozPaladinsKey", type="AREA")
light_data.energy = 900
light_data.shape = "DISK"
light_data.size = 5
light = bpy.data.objects.new("DrogozPaladinsKey", light_data)
scene.collection.objects.link(light)
light.location = (3.0, -4.0, 5.0)
light.rotation_euler = (target - light.location).to_track_quat("-Z", "Y").to_euler()

fill_data = bpy.data.lights.new("DrogozPaladinsFill", type="AREA")
fill_data.energy = 500
fill_data.shape = "DISK"
fill_data.size = 4
fill = bpy.data.objects.new("DrogozPaladinsFill", fill_data)
scene.collection.objects.link(fill)
fill.location = (-4.0, -2.0, 3.0)
fill.rotation_euler = (target - fill.location).to_track_quat("-Z", "Y").to_euler()

scene.render.filepath = str(OUTPUT / "drogoz_paladins_lowpoly_preview.png")
bpy.ops.render.render(write_still=True)
print("SAVED_PALADINS_LOWPOLY_PREVIEW")
