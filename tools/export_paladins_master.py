import addon_utils
import bpy
import json
from collections import Counter
from mathutils import Vector
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE_BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_lowpoly.blend"
PSA = ROOT / "ExtractedPaladins" / "no_textures" / "DROGOZ_ASSETS_SF" / "AnimSet" / "as_pc_drogoz_skin00a_3p.psa"
OUTPUT = ROOT / "ExtractedPaladins"
MASTER_BLEND = OUTPUT / "drogoz_paladins_master.blend"
MASTER_FBX = OUTPUT / "drogoz_paladins_master.fbx"

addon_utils.enable("io_scene_psk_psa", default_set=True, persistent=True)
bpy.ops.wm.open_mainfile(filepath=str(SOURCE_BLEND))
arm = next((obj for obj in bpy.data.objects if obj.type == "ARMATURE"), None)
if not arm:
    raise RuntimeError("Drogoz armature not found")
bpy.context.view_layer.objects.active = arm
arm.select_set(True)

bpy.ops.psa.import_all(
    filepath=str(PSA),
    should_use_fake_user=True,
    should_use_config_file=False,
    should_stash=False,
    should_use_action_name_prefix=False,
    should_overwrite=False,
    should_write_keyframes=True,
    should_write_metadata=True,
    should_write_scale_keys=True,
    should_convert_to_samples=False,
    bone_mapping_is_case_sensitive=False,
    bone_mapping_should_ignore_trailing_whitespace=True,
    fps_source="SEQUENCE",
    translation_scale=0.01,
)

meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
for obj in meshes:
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.vertex_group_limit_total(group_select_mode="ALL", limit=4)
    bpy.ops.object.vertex_group_normalize_all(group_select_mode="ALL")
    obj.select_set(False)

arm.animation_data_create()
arm.animation_data.action = None
scene = bpy.context.scene
scene.frame_start = 0
scene.frame_end = 1
scene.render.fps = 30

actions = sorted([action for action in bpy.data.actions], key=lambda action: action.name.lower())
usable_actions = [action for action in actions if action.frame_range[1] > action.frame_range[0]]
single_frame_actions = [action for action in actions if action.frame_range[1] <= action.frame_range[0]]
lowpoly_report = json.loads((OUTPUT / "drogoz_paladins_lowpoly_report.json").read_text(encoding="utf-8"))
mesh_reports = []
for obj in meshes:
    weight_histogram = Counter()
    for vertex in obj.data.vertices:
        weight_histogram[sum(1 for group in vertex.groups if group.weight > 1e-8)] += 1
    mesh_reports.append({
        "name": obj.name,
        "vertices": len(obj.data.vertices),
        "polygons": len(obj.data.polygons),
        "materials": [material.name if material else None for material in obj.data.materials],
        "vertex_groups": len(obj.vertex_groups),
        "weight_histogram": dict(sorted(weight_histogram.items())),
    })
report = {
    "source_blend": str(SOURCE_BLEND),
    "psa": str(PSA),
    "translation_scale": 0.01,
    "target_height_m": lowpoly_report["target_height_m"],
    "runtime_model_scale": lowpoly_report["runtime_model_scale"],
    "runtime_height_m": lowpoly_report["runtime_height_m"],
    "runtime_scale_applied_to_fbx": False,
    "action_count": len(actions),
    "usable_action_count": len(usable_actions),
    "single_frame_actions_excluded_from_fbx": [action.name for action in single_frame_actions],
    "actions": [{
        "name": action.name,
        "frame_start": action.frame_range[0],
        "frame_end": action.frame_range[1],
    } for action in actions],
    "bones": len(arm.data.bones),
    "meshes": mesh_reports,
}
(OUTPUT / "drogoz_paladins_master_report.json").write_text(
    json.dumps(report, indent=2), encoding="utf-8"
)
print("MASTER_REPORT", json.dumps({
    "action_count": len(actions),
    "usable_action_count": len(usable_actions),
    "bones": len(arm.data.bones),
    "meshes": len(meshes),
}, indent=2))

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(MASTER_BLEND))
bpy.ops.export_scene.fbx(
    filepath=str(MASTER_FBX),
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
    bake_anim=True,
    bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,
    bake_anim_simplify_factor=1.0,
    path_mode="COPY",
    embed_textures=True,
)
print("SAVED_MASTER_FBX", MASTER_FBX)

# Verify the FBX by re-importing it into an empty scene.
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(MASTER_FBX))
bpy.context.view_layer.update()
imported_actions = [action.name for action in bpy.data.actions]
imported_armatures = [{
    "name": obj.name,
    "bones": len(obj.data.bones),
} for obj in bpy.data.objects if obj.type == "ARMATURE"]
imported_meshes = []
for obj in bpy.data.objects:
    if obj.type != "MESH":
        continue
    world_points = [obj.matrix_world @ vertex.co for vertex in obj.data.vertices]
    weight_histogram = Counter()
    for vertex in obj.data.vertices:
        weight_histogram[sum(1 for group in vertex.groups if group.weight > 1e-8)] += 1
    imported_meshes.append({
        "name": obj.name,
        "vertices": len(obj.data.vertices),
        "polygons": len(obj.data.polygons),
        "materials": [material.name if material else None for material in obj.data.materials],
        "height_m": max(point.z for point in world_points) - min(point.z for point in world_points),
        "vertex_groups": len(obj.vertex_groups),
        "weight_histogram": dict(sorted(weight_histogram.items())),
    })
if len(imported_actions) != 74:
    raise RuntimeError(f"Expected 74 usable FBX clips, found {len(imported_actions)}")
if not imported_armatures or imported_armatures[0]["bones"] != 254:
    raise RuntimeError("FBX re-import did not preserve 254 bones")
verification = {
    "fbx": str(MASTER_FBX),
    "target_height_m": lowpoly_report["target_height_m"],
    "runtime_model_scale": lowpoly_report["runtime_model_scale"],
    "runtime_height_m": lowpoly_report["runtime_height_m"],
    "runtime_scale_applied_to_fbx": False,
    "imported_action_count": len(imported_actions),
    "imported_actions": imported_actions,
    "imported_armatures": imported_armatures,
    "imported_meshes": imported_meshes,
}
(OUTPUT / "drogoz_paladins_master_fbx_verification.json").write_text(
    json.dumps(verification, indent=2), encoding="utf-8"
)
print("FBX_VERIFICATION", json.dumps({
    "imported_action_count": len(imported_actions),
    "imported_armatures": imported_armatures,
    "imported_meshes": imported_meshes,
}, indent=2))
