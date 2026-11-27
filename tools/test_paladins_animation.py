import addon_utils
import bpy
import json
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE_BLEND = ROOT / "ExtractedPaladins" / "drogoz_paladins_lowpoly.blend"
PSA = ROOT / "ExtractedPaladins" / "no_textures" / "DROGOZ_ASSETS_SF" / "AnimSet" / "as_pc_drogoz_skin00a_3p.psa"
OUTPUT = ROOT / "ExtractedPaladins"

addon_utils.enable("io_scene_psk_psa", default_set=True, persistent=True)
bpy.ops.wm.open_mainfile(filepath=str(SOURCE_BLEND))
arm = next((obj for obj in bpy.data.objects if obj.type == "ARMATURE"), None)
if not arm:
    raise RuntimeError("Drogoz armature not found")
bpy.context.view_layer.objects.active = arm
arm.select_set(True)

result = bpy.ops.psa.import_all(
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
print("PSA_IMPORT_RESULT", result)

actions = []
for action in bpy.data.actions:
    actions.append({
        "name": action.name,
        "frame_start": action.frame_range[0],
        "frame_end": action.frame_range[1],
        "frames": action.frame_range[1] - action.frame_range[0] + 1,
    })
print("IMPORTED_ACTIONS", len(actions))
print("FIRST_ACTIONS", json.dumps(actions[:12], indent=2))

# Use the first non-empty clip as a proof that the PSA drives this skeleton.
test_action = next((action for action in bpy.data.actions if action.name == "booster_run_f"), None)
if test_action is None:
    test_action = next((action for action in bpy.data.actions if action.frame_range[1] > action.frame_range[0]), None)
if not test_action:
    raise RuntimeError("No usable PSA animation was imported")
arm.animation_data_create()
arm.animation_data.action = test_action
scene = bpy.context.scene
scene.frame_start = int(test_action.frame_range[0])
scene.frame_end = int(test_action.frame_range[1])
test_frame = (scene.frame_start + scene.frame_end) // 2
scene.frame_set(test_frame)
bpy.context.view_layer.update()

# Count vertices with more than four bone influences before cleanup.
def influence_histogram(meshes):
    histogram = {}
    for obj in meshes:
        for vertex in obj.data.vertices:
            count = sum(1 for group in vertex.groups if group.weight > 0.0001)
            histogram[count] = histogram.get(count, 0) + 1
    return histogram

meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
before_weights = influence_histogram(meshes)
for obj in meshes:
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.vertex_group_limit_total(group_select_mode="ALL", limit=4)
    bpy.ops.object.vertex_group_normalize_all(group_select_mode="ALL")
    obj.select_set(False)
after_weights = influence_histogram(meshes)

report = {
    "psa": str(PSA),
    "import_result": list(result),
    "action_count": len(actions),
    "actions": actions,
    "test_action": test_action.name,
    "test_frame": test_frame,
    "weight_histogram_before": before_weights,
    "weight_histogram_after": after_weights,
    "armature": arm.name,
    "bones": len(arm.data.bones),
}
(OUTPUT / "drogoz_paladins_animation_test_report.json").write_text(
    json.dumps(report, indent=2), encoding="utf-8"
)
print("ANIMATION_TEST_REPORT", json.dumps({
    "action_count": len(actions),
    "test_action": test_action.name,
    "test_frame": test_frame,
    "weight_histogram_before": before_weights,
    "weight_histogram_after": after_weights,
}, indent=2))

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT / "drogoz_paladins_animated_test.blend"))
bpy.ops.export_scene.fbx(
    filepath=str(OUTPUT / "drogoz_paladins_animated_test.fbx"),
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
    bake_anim_use_all_actions=False,
    path_mode="COPY",
    embed_textures=True,
)

scene.render.engine = "BLENDER_EEVEE"
scene.render.resolution_x = 900
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world.color = (0.08, 0.08, 0.08)
cam_data = bpy.data.cameras.new("DrogozAnimationTestCamera")
cam = bpy.data.objects.new("DrogozAnimationTestCamera", cam_data)
scene.collection.objects.link(cam)
cam.location = (3.5, -6.0, 2.6)
from mathutils import Vector
target = Vector((0.0, 0.0, 0.95))
cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
cam_data.lens = 55
scene.camera = cam
light_data = bpy.data.lights.new("DrogozAnimationTestKey", type="AREA")
light_data.energy = 900
light_data.shape = "DISK"
light_data.size = 5
light = bpy.data.objects.new("DrogozAnimationTestKey", light_data)
scene.collection.objects.link(light)
light.location = (3.0, -4.0, 5.0)
light.rotation_euler = (target - light.location).to_track_quat("-Z", "Y").to_euler()
scene.render.filepath = str(OUTPUT / "drogoz_paladins_animation_test.png")
bpy.ops.render.render(write_still=True)
print("SAVED_ANIMATION_TEST")
