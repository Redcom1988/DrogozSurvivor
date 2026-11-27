import bpy
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "ExtractedPaladins" / "drogoz_paladins_master.blend"
OUTPUTS = [
    ROOT / "Assets" / "Models" / "drogoz_paladins_master.fbx",
    ROOT / "DrogozSurvivorUnityProject" / "Assets" / "DrogozAssets" / "drogoz_paladins_master.fbx",
]

bpy.ops.wm.open_mainfile(filepath=str(SOURCE))
bpy.context.view_layer.update()
for output in OUTPUTS:
    output.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=str(output),
        use_selection=False,
        object_types={"ARMATURE", "MESH", "EMPTY"},
        apply_unit_scale=True,
        global_scale=1.0,
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        use_mesh_modifiers=True,
        mesh_smooth_type="FACE",
        use_custom_props=False,
        add_leaf_bones=False,
        primary_bone_axis="Y",
        secondary_bone_axis="X",
        use_armature_deform_only=True,
        bake_anim=True,
        bake_anim_use_all_actions=True,
        bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=1.0,
        path_mode="STRIP",
        embed_textures=False,
    )
    print("REEXPORTED", output)
