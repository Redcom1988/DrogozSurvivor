from pathlib import Path
import math
import random
from PIL import Image, ImageFilter

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
OUTPUT = ROOT / "Assets" / "Textures" / "drogoz_firespit_blob.png"
UNITY_OUTPUT = ROOT / "DrogozSurvivorUnityProject" / "Assets" / "DrogozAssets" / "Textures" / "drogoz_firespit_blob.png"
SIZE = 512

random.seed(340)
image = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
pixels = image.load()

for y in range(SIZE):
    ny = (y + 0.5) / SIZE * 2.0 - 1.0
    for x in range(SIZE):
        nx = (x + 0.5) / SIZE * 2.0 - 1.0
        radius = math.sqrt(nx * nx + ny * ny)
        angle = math.atan2(ny, nx)
        edge = 0.88 + 0.055 * math.sin(angle * 5.0 + 0.8) + 0.035 * math.sin(angle * 9.0 - 1.2)
        if radius >= edge:
            pixels[x, y] = (0, 0, 0, 0)
            continue

        falloff = max(0.0, 1.0 - radius / edge)
        alpha = int(255 * min(1.0, falloff * 1.45) ** 0.7)
        swirl = math.sin(radius * 18.0 - angle * 3.0 + math.sin(angle * 4.0) * 1.4)
        fine = math.sin(nx * 31.0 + ny * 17.0) * math.cos(ny * 27.0 - nx * 13.0)
        core = max(0.0, 1.0 - radius * 2.3)
        vein = max(0.0, swirl * 0.5 + 0.5) * max(0.0, fine * 0.5 + 0.5)

        r = int(90 + 145 * core + 65 * vein)
        g = int(170 + 85 * core + 55 * vein)
        b = int(10 + 110 * core + 45 * vein)
        pixels[x, y] = (min(255, r), min(255, g), min(255, b), alpha)

image = image.filter(ImageFilter.GaussianBlur(1.2))
for target in (OUTPUT, UNITY_OUTPUT):
    target.parent.mkdir(parents=True, exist_ok=True)
    image.save(target)
    print("FIRESPIT_BLOB_TEXTURE", target)
