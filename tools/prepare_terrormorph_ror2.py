import bpy
import hashlib
import json
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "AltAssets" / "drogoz_terrormorph.blend"
OUTPUT = ROOT / "AltAssets" / "drogoz_terrormorph.fbx"
REPORT = ROOT / "AltAssets" / "drogoz_terrormorph_report.json"
DESTINATIONS = [
    ROOT / "Assets" / "Models" / "drogoz_terrormorph.fbx",
]

# Terrormorph body materials. Split by material like the base skin.
MATERIAL_OBJECTS = {
    "mic_pc_drogoz_id1_skin01a": "DrogozBody",
    "mic_pc_drogoz_id2_skin01a": "DrogozHead",
}
EXPECTED = {"DrogozBody", "DrogozHead", "Drogoz_TerrormorphMaw"}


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
    track.mute = False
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
        obj.data.materials.clear()
        obj.data.materials.append(material)
        print("SPLIT", name, len(obj.data.vertices), len(obj.data.polygons))

meshes = [obj for obj in bpy.data.objects if obj.type == "MESH" and not obj.hide_render]
got = {obj.name for obj in meshes}
if got != EXPECTED:
    raise RuntimeError(f"Unexpected meshes: {sorted(got)} expected {sorted(EXPECTED)}")

bpy.ops.object.select_all(action="DESELECT")
arm.select_set(True)
for obj in meshes:
    obj.select_set(True)
bpy.context.view_layer.objects.active = arm

bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT),
    use_selection=True,
    add_leaf_bones=False,
    bake_anim=True,
    bake_anim_use_nla_strips=True,
    bake_anim_use_all_actions=False,
)

copies = []
for dest in DESTINATIONS:
    dest.parent.mkdir(parents=True, exist_ok=True)
    dest.write_bytes(OUTPUT.read_bytes())
    copies.append({"path": str(dest), "sha256": sha256(dest), "bytes": dest.stat().st_size})

report = {
    "source_blend": str(SOURCE),
    "fbx": str(OUTPUT),
    "meshes": sorted(got),
    "bones": len(arm.data.bones),
    "actions": len(bpy.data.actions),
    "nla_tracks": len(arm.animation_data.nla_tracks),
    "bytes": OUTPUT.stat().st_size,
    "sha256": sha256(OUTPUT),
    "copies": copies,
}
REPORT.write_text(json.dumps(report, indent=2), encoding="utf-8")
print("WROTE", OUTPUT, report["bytes"])
