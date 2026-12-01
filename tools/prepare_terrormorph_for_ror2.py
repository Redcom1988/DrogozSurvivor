import bpy
import hashlib
import json
import shutil
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "AltAssets" / "drogoz_terrormorph.blend"
OUTPUT = ROOT / "AltAssets" / "drogoz_terrormorph_ror2.fbx"
UNITY_OUTPUT = ROOT / "DrogozSurvivorUnityProject" / "Assets" / "DrogozAssets" / "drogoz_terrormorph.fbx"
REPORT = ROOT / "AltAssets" / "drogoz_terrormorph_ror2_report.json"
MATERIAL_OBJECTS = {
    "mic_pc_drogoz_id1_skin01a": "DrogozBody",
    "mic_pc_drogoz_id2_skin01a": "DrogozHead",
}
EXPECTED = {"DrogozBody", "DrogozHead", "40_MICWEPDrogozV2_1_0_0", "7_MICGlass_1_0_0"}


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for block in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


bpy.ops.wm.open_mainfile(filepath=str(SOURCE))
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
arm.animation_data.action = None
for track in arm.animation_data.nla_tracks:
    track.mute = True
    track.is_solo = False

body = bpy.data.objects.get("skl_pc_drogoz_skin00a_3p.001")
if not body:
    raise RuntimeError("Terrormorph body mesh was not found")

bpy.ops.object.select_all(action="DESELECT")
body.select_set(True)
bpy.context.view_layer.objects.active = body
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.separate(type="MATERIAL")
bpy.ops.object.mode_set(mode="OBJECT")

for obj in list(bpy.data.objects):
    if obj.type != "MESH":
        continue
    material = obj.data.materials[0] if obj.data.materials else None
    name = MATERIAL_OBJECTS.get(material.name if material else "")
    if name:
        obj.name = name
        obj.data.name = name
        print("SPLIT", name, len(obj.data.vertices), len(obj.data.polygons))

meshes = [obj for obj in bpy.data.objects if obj.type == "MESH" and not obj.hide_render]
if {obj.name for obj in meshes} != EXPECTED:
    raise RuntimeError(f"Unexpected Terrormorph meshes: {[obj.name for obj in meshes]}")

bpy.context.view_layer.update()
bpy.ops.object.select_all(action="DESELECT")
arm.select_set(True)
for obj in meshes:
    obj.select_set(True)
bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT),
    use_selection=True,
    add_leaf_bones=False,
    bake_anim=False,
    use_mesh_modifiers=True,
)
UNITY_OUTPUT.parent.mkdir(parents=True, exist_ok=True)
shutil.copyfile(OUTPUT, UNITY_OUTPUT)

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(OUTPUT))
bpy.context.view_layer.update()
imported_meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
imported_arms = [obj for obj in bpy.data.objects if obj.type == "ARMATURE"]
actions = list(bpy.data.actions)
if {obj.name for obj in imported_meshes} != EXPECTED:
    raise RuntimeError(f"FBX re-import mesh mismatch: {[obj.name for obj in imported_meshes]}")
if len(imported_arms) != 1 or len(imported_arms[0].data.bones) != 254:
    raise RuntimeError("FBX re-import rig mismatch")
if actions:
    raise RuntimeError(f"Expected no animation actions, found {len(actions)}")

report = {
    "source_blend": str(SOURCE),
    "fbx": str(OUTPUT),
    "unity_fbx": str(UNITY_OUTPUT),
    "meshes": sorted(obj.name for obj in imported_meshes),
    "bones": len(imported_arms[0].data.bones),
    "actions": len(actions),
    "copies": [
        {"path": str(path), "sha256": sha256(path), "bytes": path.stat().st_size}
        for path in [OUTPUT, UNITY_OUTPUT]
    ],
}
REPORT.write_text(json.dumps(report, indent=2), encoding="utf-8")
print("TERRORMORPH_FBX_VERIFIED", json.dumps(report, indent=2))
