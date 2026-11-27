import bpy
import json
import sys
from collections import defaultdict
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "ExtractedPaladins" / "no_textures" / "DROGOZ_ASSETS_SF" / "SkeletalMesh3" / "skl_pc_drogoz_skin00a_3p.gltf"
args = sys.argv[sys.argv.index("--") + 1:]
if len(args) != 2:
    raise SystemExit("Usage: old.blend new.blend")
old_path = Path(args[0]).resolve()
new_path = Path(args[1]).resolve()


def load_source():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(SOURCE))
    bpy.context.view_layer.update()
    for obj in list(bpy.data.objects):
        if obj.type == "MESH" and obj.name == "Icosphere":
            bpy.data.objects.remove(obj, do_unlink=True)
    obj = next(obj for obj in bpy.data.objects if obj.type == "MESH")
    arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
    mins = Vector((1e9, 1e9, 1e9))
    maxs = Vector((-1e9, -1e9, -1e9))
    for corner in obj.bound_box:
        point = obj.matrix_world @ Vector(corner)
        for axis in range(3):
            mins[axis] = min(mins[axis], point[axis])
            maxs[axis] = max(maxs[axis], point[axis])
    scale = 1.85 / (maxs.z - mins.z)
    arm.scale *= scale
    bpy.context.view_layer.update()
    mins = Vector((1e9, 1e9, 1e9))
    maxs = Vector((-1e9, -1e9, -1e9))
    for corner in obj.bound_box:
        point = obj.matrix_world @ Vector(corner)
        for axis in range(3):
            mins[axis] = min(mins[axis], point[axis])
            maxs[axis] = max(maxs[axis], point[axis])
    arm.location.x -= (mins.x + maxs.x) * 0.5
    arm.location.y -= (mins.y + maxs.y) * 0.5
    arm.location.z -= mins.z
    bpy.context.view_layer.update()
    return obj


def build_tree(obj):
    vertices = [obj.matrix_world @ vertex.co for vertex in obj.data.vertices]
    polygons = [list(polygon.vertices) for polygon in obj.data.polygons]
    return BVHTree.FromPolygons(vertices, polygons, all_triangles=False), vertices


def compare(candidate_path):
    source_obj = load_source()
    source_tree, source_vertices = build_tree(source_obj)
    source_polygons = [
        (list(polygon.vertices), source_obj.data.materials[polygon.material_index].name)
        for polygon in source_obj.data.polygons
    ]
    bpy.ops.wm.open_mainfile(filepath=str(candidate_path))
    bpy.context.view_layer.update()
    candidate_obj = next(obj for obj in bpy.data.objects if obj.type == "MESH")
    candidate_tree, candidate_vertices = build_tree(candidate_obj)
    source_to_candidate = []
    candidate_to_source = []
    by_height = defaultdict(list)
    by_material = defaultdict(list)
    worst = []
    for index, vertex in enumerate(source_vertices):
        point = candidate_tree.find_nearest(vertex)
        if point[0] is None:
            continue
        distance = (Vector(point[0]) - vertex).length
        source_to_candidate.append(distance)
        band = int(vertex.z * 10) / 10
        by_height[band].append(distance)
        if distance > 0.01:
            worst.append((distance, index, list(vertex)))
    for indices, material in source_polygons:
        center = sum((source_vertices[index] for index in indices), Vector((0, 0, 0))) / len(indices)
        point = candidate_tree.find_nearest(center)
        if point[0] is not None:
            by_material[material].append((Vector(point[0]) - center).length)
    for vertex in candidate_vertices:
        point = source_tree.find_nearest(vertex)
        if point[0] is not None:
            candidate_to_source.append((Vector(point[0]) - vertex).length)
    def stats(values):
        values = sorted(values)
        if not values:
            return None
        return {
            "count": len(values),
            "median": values[len(values) // 2],
            "p95": values[int((len(values) - 1) * 0.95)],
            "p99": values[int((len(values) - 1) * 0.99)],
            "max": values[-1],
            "over_5mm": sum(value > 0.005 for value in values),
            "over_10mm": sum(value > 0.01 for value in values),
        }
    worst.sort(reverse=True)
    return {
        "candidate": str(candidate_path),
        "source_vertices_to_candidate": stats(source_to_candidate),
        "candidate_vertices_to_source": stats(candidate_to_source),
        "source_to_candidate_by_height": {str(key): stats(value) for key, value in sorted(by_height.items())},
        "source_to_candidate_by_material": {key: stats(value) for key, value in by_material.items()},
        "worst_source_vertices": [{"distance": item[0], "vertex": item[1], "position": item[2]} for item in worst[:100]],
    }


results = [compare(old_path), compare(new_path)]
out = ROOT / "ExtractedPaladins" / "drogoz_surface_comparison.json"
out.write_text(json.dumps(results, indent=2), encoding="utf-8")
print(json.dumps(results, indent=2))
