import bpy
import json
import sys
from pathlib import Path
from mathutils.kdtree import KDTree

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
sys.path.insert(0, str(ROOT / "tools"))
from inspect_drogoz_mesh_health import component_report

source = ROOT / "ExtractedPaladins" / "no_textures" / "DROGOZ_ASSETS_SF" / "SkeletalMesh3" / "skl_pc_drogoz_skin00a_3p.gltf"
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(source))
obj = next(obj for obj in bpy.data.objects if obj.type == "MESH" and obj.name != "Icosphere")
components, _ = component_report(obj.data)
results = []
for component in components:
    if len(component["faces"]) > 2:
        continue
    own = set(component["vertex_indices"])
    points = [(index, obj.data.vertices[index].co.copy()) for index in range(len(obj.data.vertices)) if index not in own]
    tree = KDTree(len(points))
    for index, point in points:
        tree.insert(point, index)
    tree.balance()
    nearest = min(
        tree.find(obj.data.vertices[index].co)[2]
        for index in own
    )
    results.append({
        "vertices": component["vertices"],
        "faces": component["faces"],
        "area": component["area"],
        "materials": component["materials"],
        "bounds_min": component["bounds_min"],
        "bounds_max": component["bounds_max"],
        "nearest_other_surface_raw_m": nearest,
    })
results.sort(key=lambda item: (item["faces"], item["area"]))
out = ROOT / "ExtractedPaladins" / "drogoz_small_island_diagnosis.json"
out.write_text(json.dumps(results, indent=2), encoding="utf-8")
for item in results:
    if item["faces"] == 1:
        print(json.dumps(item))
