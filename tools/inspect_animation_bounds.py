import bpy
from mathutils import Vector

path = r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\drogoz_paladins_animated_test.blend"
bpy.ops.wm.open_mainfile(filepath=path)
arm = next(obj for obj in bpy.data.objects if obj.type == "ARMATURE")
scene = bpy.context.scene
print("ARMATURE", arm.name, "location", list(arm.location), "scale", list(arm.scale))
for frame in (0, 8, 16, 24, 32):
    scene.frame_set(frame)
    bpy.context.view_layer.update()
    print("FRAME", frame)
    for name in ("root", "pelvis", "l_thigh", "r_upperarm"):
        bone = arm.pose.bones.get(name)
        if bone:
            print(name, "loc", list(bone.location), "head", list(bone.head), "tail", list(bone.tail))
    mins = Vector((1e9, 1e9, 1e9))
    maxs = Vector((-1e9, -1e9, -1e9))
    for obj in bpy.data.objects:
        if obj.type != "MESH":
            continue
        for corner in obj.bound_box:
            p = obj.matrix_world @ Vector(corner)
            for i in range(3):
                mins[i] = min(mins[i], p[i])
                maxs[i] = max(maxs[i], p[i])
    print("BOUNDS", list(mins), list(maxs), "SIZE", list(maxs - mins))
