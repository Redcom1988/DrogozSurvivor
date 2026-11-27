import bpy
import bmesh
import json
import math
import sys
from collections import Counter, defaultdict, deque
from pathlib import Path
from mathutils import Vector

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
REPORT = ROOT / "ExtractedPaladins" / "drogoz_mesh_health_report.json"


def percentile(values, fraction):
    if not values:
        return None
    values = sorted(values)
    index = min(len(values) - 1, max(0, int((len(values) - 1) * fraction)))
    return values[index]


def component_report(mesh):
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bm.verts.ensure_lookup_table()
    bm.edges.ensure_lookup_table()
    bm.faces.ensure_lookup_table()
    seen = set()
    components = []
    for start in bm.verts:
        if start.index in seen:
            continue
        queue = deque([start])
        seen.add(start.index)
        vertices = []
        faces = []
        while queue:
            vertex = queue.popleft()
            vertices.append(vertex)
            for edge in vertex.link_edges:
                other = edge.other_vert(vertex)
                if other.index not in seen:
                    seen.add(other.index)
                    queue.append(other)
            faces.extend(face for face in vertex.link_faces)
        unique_faces = {face.index: face for face in faces}
        points = [mesh.vertices[v.index].co.copy() for v in vertices]
        if not points:
            continue
        mins = [min(p[axis] for p in points) for axis in range(3)]
        maxs = [max(p[axis] for p in points) for axis in range(3)]
        material_faces = Counter()
        component_area = 0.0
        for face in unique_faces.values():
            component_area += face.calc_area()
            material_index = face.material_index
            material_name = mesh.materials[material_index].name if 0 <= material_index < len(mesh.materials) and mesh.materials[material_index] else ""
            material_faces[material_name] += 1
        components.append({
            "vertices": len(vertices),
            "faces": len(unique_faces),
            "area": component_area,
            "materials": dict(material_faces),
            "bounds_min": mins,
            "bounds_max": maxs,
            "size": [maxs[axis] - mins[axis] for axis in range(3)],
            "volume_proxy": (maxs[0] - mins[0]) * (maxs[1] - mins[1]) * (maxs[2] - mins[2]),
            "vertex_indices": [v.index for v in vertices],
        })
    components.sort(key=lambda item: (item["vertices"], item["faces"]), reverse=True)
    loose_vertices = [v.index for v in bm.verts if not v.link_edges]
    bm.free()
    return components, loose_vertices


def mesh_report(obj):
    mesh = obj.data
    world_points = [obj.matrix_world @ vertex.co for vertex in mesh.vertices]
    mins = [min(p[axis] for p in world_points) for axis in range(3)] if world_points else [0, 0, 0]
    maxs = [max(p[axis] for p in world_points) for axis in range(3)] if world_points else [0, 0, 0]
    areas = []
    degenerate_faces = []
    aspect_ratios = []
    per_material = defaultdict(lambda: {"faces": 0, "area": 0.0, "missing_uv": 0, "nonfinite_uv": 0, "uv_outside_unit": 0, "invalid_uv": 0, "zero_uv_area": 0})
    missing_uv = 0
    nonfinite_uv = 0
    uv_outside_unit = 0
    invalid_uv = 0
    zero_uv_area = 0
    zero_uv_faces = []
    extreme_faces = []
    components, loose_vertices = component_report(mesh)
    vertex_component = {}
    for component_index, component in enumerate(components):
        for vertex_index in component["vertex_indices"]:
            vertex_component[vertex_index] = component_index
    for polygon in mesh.polygons:
        points = [mesh.vertices[index].co for index in polygon.vertices]
        if len(points) < 3:
            continue
        area = 0.0
        for index in range(1, len(points) - 1):
            area += (points[index] - points[0]).cross(points[index + 1] - points[0]).length * 0.5
        areas.append(area)
        if area <= 1e-12:
            degenerate_faces.append(polygon.index)
        lengths = [(points[(index + 1) % len(points)] - points[index]).length for index in range(len(points))]
        shortest = min(lengths)
        longest = max(lengths)
        aspect = longest / shortest if shortest > 1e-12 else None
        if aspect is not None:
            aspect_ratios.append(aspect)
            if aspect > 20:
                world_face_points = [obj.matrix_world @ mesh.vertices[index].co for index in polygon.vertices]
                center = sum(world_face_points, Vector((0, 0, 0))) / len(world_face_points)
                extreme_faces.append({
                    "face": polygon.index,
                    "aspect": aspect,
                    "area_m2": area,
                    "component": vertex_component.get(polygon.vertices[0]),
                    "material": mesh.materials[polygon.material_index].name if 0 <= polygon.material_index < len(mesh.materials) and mesh.materials[polygon.material_index] else "",
                    "vertices": list(polygon.vertices),
                    "center_m": list(center),
                })
        material_index = polygon.material_index
        material_name = mesh.materials[material_index].name if 0 <= material_index < len(mesh.materials) and mesh.materials[material_index] else ""
        data = per_material[material_name]
        data["faces"] += 1
        data["area"] += area
        if not mesh.uv_layers:
            data["missing_uv"] += 1
            missing_uv += 1
            continue
        uv_layer = mesh.uv_layers.active
        uv_points = [uv_layer.data[loop_index].uv.copy() for loop_index in polygon.loop_indices]
        has_nonfinite_uv = any(not math.isfinite(value) for uv in uv_points for value in uv)
        has_uv_outside_unit = any(uv.x < -1e-7 or uv.x > 1.0000001 or uv.y < -1e-7 or uv.y > 1.0000001 for uv in uv_points)
        if has_nonfinite_uv:
            data["nonfinite_uv"] += 1
            nonfinite_uv += 1
        if has_uv_outside_unit:
            data["uv_outside_unit"] += 1
            uv_outside_unit += 1
        if has_nonfinite_uv or has_uv_outside_unit:
            data["invalid_uv"] += 1
            invalid_uv += 1
        uv_area = 0.0
        for index in range(1, len(uv_points) - 1):
            uv_area += abs((uv_points[index] - uv_points[0]).cross(uv_points[index + 1] - uv_points[0])) * 0.5
        if uv_area <= 1e-12:
            data["zero_uv_area"] += 1
            zero_uv_area += 1
            center = sum((obj.matrix_world @ mesh.vertices[index].co for index in polygon.vertices), Vector((0, 0, 0))) / len(polygon.vertices)
            zero_uv_faces.append({
                "face": polygon.index,
                "material": material_name,
                "area_m2": area,
                "vertices": list(polygon.vertices),
                "uvs": [list(uv) for uv in uv_points],
                "center_m": list(center),
            })

    edge_use = Counter()
    for polygon in mesh.polygons:
        indices = list(polygon.vertices)
        for index in range(len(indices)):
            edge = tuple(sorted((indices[index], indices[(index + 1) % len(indices)])))
            edge_use[edge] += 1
    boundary_edges = sum(1 for count in edge_use.values() if count == 1)
    nonmanifold_edges = sum(1 for count in edge_use.values() if count > 2)

    incident_edges = defaultdict(list)
    for (a, b), count in edge_use.items():
        length = (world_points[a] - world_points[b]).length
        incident_edges[a].append(length)
        incident_edges[b].append(length)
    max_edge_lengths = [max(lengths) for lengths in incident_edges.values() if lengths]
    edge_median = percentile(max_edge_lengths, 0.5)
    long_edge_vertices = []
    if edge_median and edge_median > 0:
        for index, lengths in incident_edges.items():
            maximum = max(lengths)
            if maximum > edge_median * 5:
                long_edge_vertices.append({"vertex": index, "max_edge_m": maximum, "ratio": maximum / edge_median})

    weights = Counter()
    unweighted = 0
    weight_total_min = None
    weight_total_max = None
    for vertex in mesh.vertices:
        groups = [group for group in vertex.groups if group.weight > 1e-8]
        weights[len(groups)] += 1
        if not groups:
            unweighted += 1
        total = sum(group.weight for group in groups)
        weight_total_min = total if weight_total_min is None else min(weight_total_min, total)
        weight_total_max = total if weight_total_max is None else max(weight_total_max, total)

    uv_ranges = []
    if mesh.uv_layers:
        uv_layer = mesh.uv_layers.active
        uv_ranges = [
            [min(uv.uv.x for uv in uv_layer.data), max(uv.uv.x for uv in uv_layer.data),
             min(uv.uv.y for uv in uv_layer.data), max(uv.uv.y for uv in uv_layer.data)]
        ]

    return {
        "name": obj.name,
        "vertices": len(mesh.vertices),
        "polygons": len(mesh.polygons),
        "triangles": sum(len(polygon.vertices) - 2 for polygon in mesh.polygons),
        "materials": [material.name if material else None for material in mesh.materials],
        "bounds_min": mins,
        "bounds_max": maxs,
        "height_m": maxs[2] - mins[2],
        "connected_components": len(components),
        "component_sizes": [{key: value for key, value in component.items() if key != "vertex_indices"} for component in components],
        "loose_vertices": loose_vertices,
        "boundary_edges": boundary_edges,
        "nonmanifold_edges": nonmanifold_edges,
        "degenerate_faces": degenerate_faces,
        "face_area": {
            "min": min(areas) if areas else None,
            "p01": percentile(areas, 0.01),
            "p05": percentile(areas, 0.05),
            "median": percentile(areas, 0.5),
            "max": max(areas) if areas else None,
        },
        "aspect_ratio": {
            "p95": percentile(aspect_ratios, 0.95),
            "p99": percentile(aspect_ratios, 0.99),
            "max": max(aspect_ratios) if aspect_ratios else None,
            "over_20": sum(ratio > 20 for ratio in aspect_ratios),
            "over_50": sum(ratio > 50 for ratio in aspect_ratios),
        },
        "long_edge_vertices": long_edge_vertices,
        "uv_ranges": uv_ranges,
        "faces_missing_uv": missing_uv,
        "faces_nonfinite_uv": nonfinite_uv,
        "faces_uv_outside_unit": uv_outside_unit,
        "faces_invalid_uv": invalid_uv,
        "faces_zero_uv_area": zero_uv_area,
        "zero_uv_faces": zero_uv_faces,
        "empty_components": [component for component in components if component["faces"] == 0],
        "extreme_faces": sorted(extreme_faces, key=lambda item: item["aspect"], reverse=True),
        "per_material": dict(per_material),
        "weight_histogram": dict(sorted(weights.items())),
        "unweighted_vertices": unweighted,
        "weight_total_min": weight_total_min,
        "weight_total_max": weight_total_max,
        "vertex_groups": len(obj.vertex_groups),
    }


def inspect(path, kind):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    if path.suffix.lower() == ".gltf":
        bpy.ops.import_scene.gltf(filepath=str(path))
    elif path.suffix.lower() == ".fbx":
        bpy.ops.import_scene.fbx(filepath=str(path))
    elif path.suffix.lower() == ".blend":
        bpy.ops.wm.open_mainfile(filepath=str(path))
    else:
        raise ValueError(path)
    bpy.context.view_layer.update()
    meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
    armatures = [{"name": obj.name, "bones": len(obj.data.bones)} for obj in bpy.data.objects if obj.type == "ARMATURE"]
    return {
        "path": str(path),
        "kind": kind,
        "actions": len(bpy.data.actions),
        "armatures": armatures,
        "meshes": [mesh_report(obj) for obj in meshes],
    }


def main():
    args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    if args:
        targets = [(Path(value), "custom") for value in args]
    else:
        targets = [
            (ROOT / "ExtractedPaladins" / "no_textures" / "DROGOZ_ASSETS_SF" / "SkeletalMesh3" / "skl_pc_drogoz_skin00a_3p.gltf", "source"),
            (ROOT / "ExtractedPaladins" / "drogoz_paladins_lowpoly.blend", "lowpoly"),
            (ROOT / "ExtractedPaladins" / "drogoz_paladins_master_split.blend", "split"),
            (ROOT / "Assets" / "Models" / "drogoz_paladins_master.fbx", "packaged_fbx"),
        ]
    results = [inspect(path, kind) for path, kind in targets]
    REPORT.write_text(json.dumps(results, indent=2), encoding="utf-8")
    print("DROGOZ_MESH_HEALTH_REPORT", REPORT)
    for result in results:
        print(result["kind"], result["path"])
        for mesh in result["meshes"]:
            print(json.dumps({key: mesh[key] for key in (
                "name", "vertices", "polygons", "materials", "height_m", "connected_components",
                "loose_vertices", "boundary_edges", "nonmanifold_edges", "degenerate_faces",
                "faces_nonfinite_uv", "faces_uv_outside_unit", "faces_zero_uv_area", "weight_histogram"
            )}, indent=2))


if __name__ == "__main__":
    main()
