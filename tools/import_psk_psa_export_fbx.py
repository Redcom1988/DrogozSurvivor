"""Import Paladins PSK + PSA into Blender and export one FBX.

Run with:
  "C:\\Program Files\\Blender Foundation\\Blender 5.3\\blender.exe" -b --python tools/import_psk_psa_export_fbx.py

Needs the add-on "Unreal PSK/PSA (.psk/.psa)" (io_scene_psk_psa) and the
PSK/PSA files from UE Viewer. See ExtractedPaladins/ueviewer/.
"""

import os
import sys

import bpy

PSK = r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\ueviewer\DROGOZ_ASSETS_SF\SkeletalMesh3\skl_pc_drogoz_skin00a_3p.psk"
PSA = r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\ueviewer\DROGOZ_ASSETS_SF\AnimSet\as_pc_drogoz_skin00a_3p.psa"
OUT_DIR = os.path.dirname(PSK)
FBX = os.path.join(OUT_DIR, "drogoz_psk_psa.fbx")


def fail(message):
    print("ERROR:", message)
    sys.exit(1)


def main():
    if not os.path.isfile(PSK):
        fail("PSK not found: " + PSK)
    if not os.path.isfile(PSA):
        fail("PSA not found: " + PSA)

    try:
        bpy.ops.preferences.addon_enable(module="bl_ext.user_default.io_scene_psk_psa")
    except Exception:
        try:
            bpy.ops.preferences.addon_enable(module="io_scene_psk_psa")
        except Exception as exc:
            fail("PSK/PSA add-on is not installed: %s" % exc)

    bpy.ops.wm.read_homefile(use_empty=True)

    print("Importing PSK ...")
    result = bpy.ops.psk.import_file(filepath=PSK)
    if "FINISHED" not in result:
        fail("PSK import failed: %s" % result)

    armature = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
    if armature is None:
        fail("PSK import made no armature")

    for obj in bpy.data.objects:
        obj.select_set(False)
    bpy.context.view_layer.objects.active = armature
    armature.select_set(True)

    print("Importing PSA ...")
    result = bpy.ops.psa.import_all(filepath=PSA)
    if "FINISHED" not in result:
        fail("PSA import failed: %s" % result)

    print("Bones:", len(armature.data.bones))
    print("Actions:", len(bpy.data.actions))

    # Blender 5 does not export loose actions. Put each action in its own
    # NLA track so the FBX exporter writes one animation per action.
    animation_data = armature.animation_data_create()
    animation_data.action = None
    start_frame = int(min(a.frame_range[0] for a in bpy.data.actions))
    for action in bpy.data.actions:
        track = animation_data.nla_tracks.new()
        track.name = action.name
        strip = track.strips.new(action.name, start_frame, action)
        strip.name = action.name
    print("NLA tracks:", len(animation_data.nla_tracks))

    print("Exporting FBX ...")
    bpy.ops.export_scene.fbx(
        filepath=FBX,
        use_selection=False,
        add_leaf_bones=False,
        bake_anim=True,
        bake_anim_use_nla_strips=True,
        bake_anim_use_all_actions=False,
    )
    print("Wrote:", FBX)
    print("Size:", os.path.getsize(FBX))


main()
