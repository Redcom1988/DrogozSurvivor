import bpy
import json
from pathlib import Path

path = Path(r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\no_textures\DROGOZ_ASSETS_SF\SkeletalMesh3\skl_pc_drogoz_skin00a_3p.gltf")
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(path))
report = {
    "file": str(path),
    "objects": [],
    "meshes": [],
    "armatures": [],
    "actions": [action.name for action in bpy.data.actions],
}
for obj in bpy.data.objects:
    report["objects"].append({"name": obj.name, "type": obj.type})
    if obj.type == "MESH":
        report["meshes"].append({
            "name": obj.name,
            "vertices": len(obj.data.vertices),
            "polygons": len(obj.data.polygons),
            "materials": [mat.name for mat in obj.data.materials if mat],
        })
    elif obj.type == "ARMATURE":
        report["armatures"].append({"name": obj.name, "bones": len(obj.data.bones)})
out = Path(r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\drogoz_gltf_report.json")
out.write_text(json.dumps(report, indent=2), encoding="utf-8")
print(json.dumps({
    "objects": len(report["objects"]),
    "meshes": len(report["meshes"]),
    "armatures": report["armatures"],
    "actions": report["actions"],
}, indent=2))
