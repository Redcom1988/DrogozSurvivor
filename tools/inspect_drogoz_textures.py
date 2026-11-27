import bpy
from pathlib import Path

blend = Path(r"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\drogoz_paladins_master_split.blend")
bpy.ops.wm.open_mainfile(filepath=str(blend))
print("IMAGE_COUNT", len(bpy.data.images))
for image in bpy.data.images:
    print("IMAGE", image.name, "size", tuple(image.size), "source", image.source,
          "packed", bool(image.packed_file), "filepath", image.filepath)
print("MATERIAL_COUNT", len(bpy.data.materials))
for material in bpy.data.materials:
    print("MATERIAL", material.name, "use_nodes", material.use_nodes)
    if material.use_nodes and material.node_tree:
        for node in material.node_tree.nodes:
            if node.type == "TEX_IMAGE":
                image = node.image
                print("  TEX_IMAGE", image.name if image else None,
                      tuple(image.size) if image else None,
                      bool(image.packed_file) if image else None)
