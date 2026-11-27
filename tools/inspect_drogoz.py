import bpy
from mathutils import Vector

path = r"C:\Personal\projects\DrogozSurvivor\Converted\drogoz.blend"
bpy.ops.wm.open_mainfile(filepath=path)
arm = bpy.data.objects.get("Drogoz_ARM")
print("ARMATURE_PROPS", {k: arm[k] for k in arm.keys()} if arm else None)
print("ARMATURE_LOCATION", list(arm.location) if arm else None)
print("ARMATURE_SCALE", list(arm.scale) if arm else None)
mins = Vector((1e9, 1e9, 1e9))
maxs = Vector((-1e9, -1e9, -1e9))
visible = 0
for obj in bpy.data.objects:
    if obj.type != "MESH":
        continue
    print("MESH", obj.name, "hide_render", obj.hide_render, "hide_viewport", obj.hide_viewport,
          "props", {k: obj[k] for k in obj.keys()}, "location", list(obj.location))
    if obj.hide_render:
        continue
    visible += 1
    for corner in obj.bound_box:
        p = obj.matrix_world @ Vector(corner)
        for i in range(3):
            mins[i] = min(mins[i], p[i])
            maxs[i] = max(maxs[i], p[i])
print("VISIBLE_MESHES", visible)
print("VISIBLE_BOUNDS_MIN", list(mins))
print("VISIBLE_BOUNDS_MAX", list(maxs))
print("VISIBLE_BOUNDS_SIZE", list(maxs - mins))
