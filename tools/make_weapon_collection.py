import bpy
from pathlib import Path

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
SOURCE = ROOT / "Converted" / "drogoz_weapon.blend"
OUTPUT = ROOT / "Converted" / "drogoz_weapon_collection.blend"

bpy.ops.wm.open_mainfile(filepath=str(SOURCE))
old = bpy.data.collections.get("DrogozWeapon")
if old:
    bpy.data.collections.remove(old)
collection = bpy.data.collections.new("DrogozWeapon")
bpy.context.scene.collection.children.link(collection)
for obj in bpy.data.objects:
    if obj.name not in collection.objects:
        collection.objects.link(obj)
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT))
print("WEAPON_COLLECTION", OUTPUT)
