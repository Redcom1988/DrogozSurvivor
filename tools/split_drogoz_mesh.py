import bpy
import hashlib
import json
import shutil
import sys
from pathlib import Path
from mathutils import Vector

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
TOOLS = ROOT / "tools"
sys.path.insert(0, str(TOOLS))
from inspect_drogoz_mesh_health import mesh_report

SOURCE = ROOT / "ExtractedPaladins" / "drogoz_paladins_master.blend"
OUTPUT = ROOT / "ExtractedPaladins"
SPLIT_BLEND = OUTPUT / "drogoz_paladins_master_split.blend"
SPLIT_FBX = OUTPUT / "drogoz_paladins_master_split.fbx"
FINAL_FBX = OUTPUT / "drogoz_paladins_master.fbx"
ASSET_FBX = ROOT / "Assets" / "Models" / "drogoz_paladins_master.fbx"
UNITY_FBX = ROOT / "DrogozSurvivorUnityProject" / "Assets" / "DrogozAssets" / "drogoz_paladins_master.fbx"
PREVIEW_DIR = ROOT / "Assets" / "Previews"
LOWPOLY_REPORT = json.loads((OUTPUT / "drogoz_paladins_lowpoly_report.json").read_text(encoding="utf-8"))
TARGET_HEIGHT = LOWPOLY_REPORT["target_height_m"]
RUNTIME_MODEL_SCALE = LOWPOLY_REPORT["runtime_model_scale"]
MATERIAL_OBJECTS = {
    "dummy_material_0": "DrogozWings",
    "dummy_material_1": "DrogozBody",
    "dummy_material_2": "DrogozHead",
}
EXPECTED_RENDERERS = set(MATERIAL_OBJECTS.values())


def compact_health(obj):
    report = mesh_report(obj)
    return {
        "name": obj.name,
        "vertices": report["vertices"],
        "polygons": report["polygons"],
        "triangles": report["triangles"],
        "materials": report["materials"],
        "height_m": report["height_m"],
        "connected_components": report["connected_components"],
        "empty_components": len(report["empty_components"]),
        "loose_vertices": len(report["loose_vertices"]),
        "boundary_edges": report["boundary_edges"],
        "nonmanifold_edges": report["nonmanifold_edges"],
        "degenerate_faces": len(report["degenerate_faces"]),
        "faces_missing_uv": report["faces_missing_uv"],
        "faces_nonfinite_uv": report["faces_nonfinite_uv"],
        "faces_uv_outside_unit": report["faces_uv_outside_unit"],
        "faces_zero_uv_area": report["faces_zero_uv_area"],
        "aspect_p99": report["aspect_ratio"]["p99"],
        "aspect_max": report["aspect_ratio"]["max"],
        "faces_aspect_over_50": report["aspect_ratio"]["over_50"],
        "weight_histogram": report["weight_histogram"],
        "unweighted_vertices": report["unweighted_vertices"],
        "weight_total_min": report["weight_total_min"],
        "weight_total_max": report["weight_total_max"],
        "vertex_groups": report["vertex_groups"],
    }


def assert_healthy(report):
    if report["empty_components"] or report["loose_vertices"] or report["degenerate_faces"]:
        raise RuntimeError(f"{report['name']} has empty or degenerate geometry")
    if report["nonmanifold_edges"]:
        raise RuntimeError(f"{report['name']} has non-manifold edges")
    if report["faces_missing_uv"] or report["faces_nonfinite_uv"] or report["faces_zero_uv_area"]:
        raise RuntimeError(f"{report['name']} has missing or invalid UVs")
    if report["unweighted_vertices"]:
        raise RuntimeError(f"{report['name']} has unweighted vertices")
    if max(int(key) for key in report["weight_histogram"]) > 4:
        raise RuntimeError(f"{report['name']} has more than four bone influences")
    if report["faces_aspect_over_50"]:
        raise RuntimeError(f"{report['name']} has extreme spike faces")


def overall_height(meshes):
    points = [obj.matrix_world @ vertex.co for obj in meshes for vertex in obj.data.vertices]
    return max(point.z for point in points) - min(point.z for point in points)


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for block in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def configure_preview_materials():
    texture_dir = OUTPUT / "textures"
    texture_sets = {
        "dummy_material_0": ("drogoz_body.png", "drogoz_body_normal.png"),
        "dummy_material_1": ("drogoz_body.png", "drogoz_body_normal.png"),
        "dummy_material_2": ("drogoz_head.png", "drogoz_head_normal.png"),
    }
    for material in bpy.data.materials:
        if material.name not in texture_sets:
            continue
        diffuse_name, normal_name = texture_sets[material.name]
        material.use_nodes = True
        nodes = material.node_tree.nodes
        nodes.clear()
        output = nodes.new("ShaderNodeOutputMaterial")
        shader = nodes.new("ShaderNodeBsdfPrincipled")
        shader.inputs["Roughness"].default_value = 0.75
        shader.inputs["Metallic"].default_value = 0.1
        diffuse = nodes.new("ShaderNodeTexImage")
        diffuse.image = bpy.data.images.load(str(texture_dir / diffuse_name), check_existing=True)
        diffuse.image.colorspace_settings.name = "sRGB"
        diffuse.extension = "REPEAT"
        normal_texture = nodes.new("ShaderNodeTexImage")
        normal_texture.image = bpy.data.images.load(str(texture_dir / normal_name), check_existing=True)
        normal_texture.image.colorspace_settings.name = "Non-Color"
        normal_texture.extension = "REPEAT"
        normal_map = nodes.new("ShaderNodeNormalMap")
        normal_map.inputs["Strength"].default_value = 1.0
        material.node_tree.links.new(diffuse.outputs["Color"], shader.inputs["Base Color"])
        material.node_tree.links.new(normal_texture.outputs["Color"], normal_map.inputs["Color"])
        material.node_tree.links.new(normal_map.outputs["Normal"], shader.inputs["Normal"])
        material.node_tree.links.new(shader.outputs["BSDF"], output.inputs["Surface"])


def render_previews(meshes):
    configure_preview_materials()
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 900
    scene.render.resolution_y = 900
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.film_transparent = False
    if scene.world is None:
        scene.world = bpy.data.worlds.new("DrogozMasterWorld")
    scene.world.color = (0.08, 0.08, 0.08)
    PREVIEW_DIR.mkdir(parents=True, exist_ok=True)

    key_data = bpy.data.lights.new("DrogozMasterKey", type="AREA")
    key_data.energy = 900
    key_data.shape = "DISK"
    key_data.size = 5
    key = bpy.data.objects.new("DrogozMasterKey", key_data)
    scene.collection.objects.link(key)
    key.location = (3.0, -4.0, 5.0)
    fill_data = bpy.data.lights.new("DrogozMasterFill", type="AREA")
    fill_data.energy = 500
    fill_data.shape = "DISK"
    fill_data.size = 4
    fill = bpy.data.objects.new("DrogozMasterFill", fill_data)
    scene.collection.objects.link(fill)
    fill.location = (-4.0, -2.0, 3.0)

    views = [
        ("hero", (3.5, -6.0, 2.6), (0.0, 0.0, 0.95), 55,
         OUTPUT / "drogoz_paladins_master_preview.png", PREVIEW_DIR / "drogoz_paladins_master.png"),
        ("thigh", (2.0, -2.4, 0.2), (0.0, -0.1, 0.65), 65,
         OUTPUT / "drogoz_paladins_master_thigh_preview.png", PREVIEW_DIR / "drogoz_paladins_master_thigh.png"),
    ]
    for name, location, target, lens, extracted_path, asset_path in views:
        cam_data = bpy.data.cameras.new(f"DrogozMasterCamera_{name}")
        cam = bpy.data.objects.new(f"DrogozMasterCamera_{name}", cam_data)
        scene.collection.objects.link(cam)
        target = Vector(target)
        cam.location = location
        cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
        cam_data.lens = lens
        scene.camera = cam
        key.rotation_euler = (target - key.location).to_track_quat("-Z", "Y").to_euler()
        fill.rotation_euler = (target - fill.location).to_track_quat("-Z", "Y").to_euler()
        scene.render.filepath = str(extracted_path)
        bpy.ops.render.render(write_still=True)
        shutil.copyfile(extracted_path, asset_path)
        bpy.data.objects.remove(cam, do_unlink=True)


bpy.ops.wm.open_mainfile(filepath=str(SOURCE))
bpy.ops.object.select_all(action="DESELECT")
mesh_objects = [obj for obj in bpy.data.objects if obj.type == "MESH"]
if len(mesh_objects) != 1:
    raise RuntimeError(f"Expected one Drogoz mesh, found {len(mesh_objects)}")
mesh = mesh_objects[0]
source_weighted_bone_groups = sorted({
    mesh.vertex_groups[group.group].name
    for vertex in mesh.data.vertices
    for group in vertex.groups
    if group.weight > 1e-8
})
mesh.select_set(True)
bpy.context.view_layer.objects.active = mesh
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.separate(type="MATERIAL")
bpy.ops.object.mode_set(mode="OBJECT")

split_objects = [obj for obj in bpy.data.objects if obj.type == "MESH"]
if len(split_objects) != 3:
    raise RuntimeError(f"Expected 3 split meshes, found {len(split_objects)}")
for obj in split_objects:
    material = obj.data.materials[0] if obj.data.materials else None
    material_name = material.name if material else ""
    if material_name not in MATERIAL_OBJECTS:
        raise RuntimeError(f"Unexpected split material: {material_name}")
    obj.name = MATERIAL_OBJECTS[material_name]
    obj.data.name = obj.name
    print("SPLIT_MESH", obj.name, "material", material_name,
          "vertices", len(obj.data.vertices), "polygons", len(obj.data.polygons),
          "groups", len(obj.vertex_groups))

split_objects = [obj for obj in bpy.data.objects if obj.type == "MESH"]
if {obj.name for obj in split_objects} != EXPECTED_RENDERERS:
    raise RuntimeError("Split renderer names do not match the material map")
split_reports = [compact_health(obj) for obj in split_objects]
for report in split_reports:
    assert_healthy(report)
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
if len(arm.data.bones) != 254:
    raise RuntimeError("Split operation changed the 254-bone rig")
split_height = overall_height(split_objects)
if abs(split_height - TARGET_HEIGHT) > 1e-5:
    raise RuntimeError(f"Split height changed to {split_height}")

split_report = {
    "source_blend": str(SOURCE),
    "target_height_m": TARGET_HEIGHT,
    "measured_height_m": split_height,
    "runtime_model_scale": RUNTIME_MODEL_SCALE,
    "runtime_height_m": TARGET_HEIGHT * RUNTIME_MODEL_SCALE,
    "runtime_scale_applied_to_fbx": False,
    "bones": len(arm.data.bones),
    "blend_vertex_group_definitions": len(mesh.vertex_groups),
    "source_weighted_bone_group_count": len(source_weighted_bone_groups),
    "source_weighted_bone_groups": source_weighted_bone_groups,
    "actions_in_blend": len(bpy.data.actions),
    "material_to_renderer": MATERIAL_OBJECTS,
    "meshes": split_reports,
}
(OUTPUT / "drogoz_paladins_split_report.json").write_text(json.dumps(split_report, indent=2), encoding="utf-8")

bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(SPLIT_BLEND))
bpy.ops.export_scene.fbx(
    filepath=str(SPLIT_FBX),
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
for destination in (FINAL_FBX, ASSET_FBX, UNITY_FBX):
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(SPLIT_FBX, destination)
render_previews(split_objects)
print("SAVED_SPLIT_FBX", SPLIT_FBX)

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(FINAL_FBX))
bpy.context.view_layer.update()
imported_actions = sorted([action.name for action in bpy.data.actions])
imported_armatures = [{
    "name": obj.name,
    "bones": len(obj.data.bones),
} for obj in bpy.data.objects if obj.type == "ARMATURE"]
imported_meshes = [obj for obj in bpy.data.objects if obj.type == "MESH"]
if len(imported_actions) != 74:
    raise RuntimeError(f"Expected 74 usable FBX clips, found {len(imported_actions)}")
if len(imported_armatures) != 1 or imported_armatures[0]["bones"] != 254:
    raise RuntimeError("FBX re-import did not preserve the 254-bone rig")
if {obj.name for obj in imported_meshes} != EXPECTED_RENDERERS:
    raise RuntimeError("FBX re-import did not preserve the three renderer names")
imported_reports = [compact_health(obj) for obj in imported_meshes]
imported_weighted_bone_groups = sorted({
    obj.vertex_groups[group.group].name
    for obj in imported_meshes
    for vertex in obj.data.vertices
    for group in vertex.groups
    if group.weight > 1e-8
})
imported_action_ranges = [{
    "name": action.name,
    "frame_start": action.frame_range[0],
    "frame_end": action.frame_range[1],
} for action in sorted(bpy.data.actions, key=lambda action: action.name.lower())]
if imported_weighted_bone_groups != source_weighted_bone_groups:
    raise RuntimeError("FBX re-import did not preserve every source weighted bone group")
for report in imported_reports:
    assert_healthy(report)
    expected_material = next(name for name, renderer in MATERIAL_OBJECTS.items() if renderer == report["name"])
    if report["materials"] != [expected_material]:
        raise RuntimeError(f"{report['name']} has the wrong FBX material: {report['materials']}")
measured_height = overall_height(imported_meshes)
if abs(measured_height - TARGET_HEIGHT) > 1e-5:
    raise RuntimeError(f"FBX re-import height changed to {measured_height}")

copy_paths = [FINAL_FBX, ASSET_FBX, UNITY_FBX]
verification = {
    "fbx": str(FINAL_FBX),
    "copies": [{
        "path": str(path),
        "bytes": path.stat().st_size,
        "sha256": sha256(path),
    } for path in copy_paths],
    "source_blend": str(SOURCE),
    "target_height_m": TARGET_HEIGHT,
    "measured_height_m": measured_height,
    "runtime_model_scale": RUNTIME_MODEL_SCALE,
    "runtime_height_m": TARGET_HEIGHT * RUNTIME_MODEL_SCALE,
    "runtime_scale_applied_to_fbx": False,
    "usable_clip_count": len(imported_actions),
    "all_74_usable_clips": len(imported_actions) == 74,
    "actions": imported_actions,
    "action_ranges": imported_action_ranges,
    "source_weighted_bone_group_count": len(source_weighted_bone_groups),
    "fbx_weighted_bone_group_count": len(imported_weighted_bone_groups),
    "fbx_weighted_bone_groups": imported_weighted_bone_groups,
    "armatures": imported_armatures,
    "renderer_count": len(imported_meshes),
    "renderers": [report["name"] for report in imported_reports],
    "material_to_renderer": MATERIAL_OBJECTS,
    "meshes": imported_reports,
    "checks": {
        "three_renderers": len(imported_meshes) == 3,
        "material_mapping": True,
        "bones_254": imported_armatures[0]["bones"] == 254,
        "all_source_weighted_bone_groups_preserved": imported_weighted_bone_groups == source_weighted_bone_groups,
        "no_unweighted_vertices": all(report["unweighted_vertices"] == 0 for report in imported_reports),
        "max_four_bone_influences": all(max(int(key) for key in report["weight_histogram"]) <= 4 for report in imported_reports),
        "no_loose_vertices": all(report["loose_vertices"] == 0 for report in imported_reports),
        "no_empty_components": all(report["empty_components"] == 0 for report in imported_reports),
        "no_degenerate_faces": all(report["degenerate_faces"] == 0 for report in imported_reports),
        "no_nonmanifold_edges": all(report["nonmanifold_edges"] == 0 for report in imported_reports),
        "no_missing_or_zero_area_uv_faces": all(
            report["faces_missing_uv"] == 0 and report["faces_nonfinite_uv"] == 0 and report["faces_zero_uv_area"] == 0
            for report in imported_reports
        ),
        "no_new_extreme_spike_faces": all(report["faces_aspect_over_50"] == 0 for report in imported_reports),
        "copies_match": len({sha256(path) for path in copy_paths}) == 1,
    },
}
(OUTPUT / "drogoz_paladins_master_fbx_verification.json").write_text(json.dumps(verification, indent=2), encoding="utf-8")
print("FBX_VERIFICATION", json.dumps({
    "usable_clip_count": len(imported_actions),
    "bones": imported_armatures[0]["bones"],
    "weighted_bone_groups": len(imported_weighted_bone_groups),
    "renderers": verification["renderers"],
    "height_m": measured_height,
    "runtime_height_m": TARGET_HEIGHT * RUNTIME_MODEL_SCALE,
    "checks": verification["checks"],
}, indent=2))
