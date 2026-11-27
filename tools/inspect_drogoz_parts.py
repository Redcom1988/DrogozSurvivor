import bpy
from mathutils import Vector

bpy.ops.wm.open_mainfile(filepath=r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\drogoz_paladins_master_split.blend")
for obj in bpy.data.objects:
    if obj.type != 'MESH':
        continue
    corners = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    mins = [min(c[i] for c in corners) for i in range(3)]
    maxs = [max(c[i] for c in corners) for i in range(3)]
    sizes = [maxs[i] - mins[i] for i in range(3)]
    counts = {}
    for v in obj.data.vertices:
        if v.groups:
            g = v.groups[0].group
            name = obj.vertex_groups[g].name
            counts[name] = counts.get(name, 0) + 1
    top = sorted(counts.items(), key=lambda x: x[1], reverse=True)[:12]
    print(obj.name, 'verts', len(obj.data.vertices), 'polys', len(obj.data.polygons),
          'min', mins, 'max', maxs, 'size', sizes, 'top_groups', top)
