# Drogoz projectiles and VFX

This file covers everything that is **not** the character model: the rocket, the Fire Spit, and the thruster flame.

For the character model and the animations, read `UNITY_ANIMATION_SETUP.md` and `ANIMATION_BINDINGS.md`.

---

## 1. Status at a glance

| Thing | Model | Texture | Unity prefab | Status |
| --- | --- | --- | --- | --- |
| Rocket | `wep_drogoz_launcher_projectile` | `drogoz_rocket.png` | `mdlDrogozRocket.prefab` | done |
| Fire Spit | `sm_loogie_a` | `drogoz_firespit.png` | `mdlDrogozFireSpit.prefab` | done |
| Fire Spit explosion | none | `drogoz_firespit_blob.png` | `fxDrogozFireSpitExplosion.prefab` | done |
| Fire Spit impact | none | same | `fxDrogozFireSpitImpact.prefab` | done |
| Thruster flame | **does not exist** | `drogoz_thruster_flame.png` | `fxDrogozThrust.prefab` | script ready, not run |
| Rocket trail | none | `drogoz_firework.png` | none | texture only |

---

## 2. Why the thruster has no model

Drogoz has no thruster geometry anywhere in the game files. The thrusters are **particles only**.

`DROGOZ_ASSETS_SF.upk` holds **187 particle systems**, including:

```
fx_thruster_a
fx_thruster_b
fx_thruster_c
fx_thruster_wings
fx_thruster_jumpidle_a
fx_thruster_ultidle_a
fx_thruster_ultbuild_a
fx_thruster_ultbuild_b
fx_thruster_emotehover_a
fx_thruster_emotespin_a
```

### UE Viewer cannot export them

Tested. This command writes **zero files**:

```
umodel_64.exe -path="..." -game=smite -export -out="..." DROGOZ_ASSETS_SF fx_thruster_a
```

UE3 stores a particle system as an emitter graph. That graph has no FBX form, so there is nothing to import. Do not expect a mesh from `fx_thruster_a`.

What you *can* take from it is the material and its textures. That is enough to rebuild the effect by hand.

---

## 3. What was extracted, and where

All four textures came from `DROGOZ_ASSETS_SF`, so they are 64x64 for the same reason as the body: the full-size texture cache (`automated.tfc`) is missing from this game copy.

| Umodel name | New file | Size | Use |
| --- | --- | --- | --- |
| `t_drogoxwing_a` | `drogoz_thruster_flame.png` | 64x64 | thruster flame sheet |
| `t_drogozwing_mecha_a` | `drogoz_thruster_flame_mecha.png` | 64x64 | mecha skin flame |
| `t_drogoz_firework_a` | `drogoz_firework.png` | 64x64 | rocket trail |
| `t_mecha_explosmoke_a` | `drogoz_smoke.png` | 64x64 | smoke puffs |
| `t_drogoz_loogie_a` | *(not copied)* | 64x64 | identical to `drogoz_firespit.png` |

The loogie texture was checked with MD5. It is byte-for-byte the same as the existing `drogoz_firespit.png` (`f5b742a1d4a18d731f1c828f55748608`), so no duplicate was added.

### The files went to three places

```
Assets/Textures/
DrogozSurvivorUnityProject/Assets/DrogozAssets/Textures/
AltAssets/Textures/
```

Nothing was overwritten.

---

## 4. The flame sheet is a 2x2 atlas

`drogoz_thruster_flame.png` is 64x64, but it holds **4 different flames** in a 2x2 grid. Each tile is 32x32.

That is what Unity's `Texture Sheet Animation` module wants:

- Tiles: `2 x 2`
- Animation: `Whole Sheet`
- Frame over time: `0 -> 1`
- Cycle count: `1`

Randomising the start frame gives 4 flame variants per emitter, which kills the repeat.

---

## 5. The real material values

From `fx_drogoz/mat_drogozwings_a`:

| Setting | Value |
| --- | --- |
| BlendMode | `BLEND_Translucent` |
| Opacity texture | `t_drogoxwing_a` |
| Diffuse texture | `t_gen_distort_pack_a` |
| flamecolor1 | `(24, 6, 0.75)` |
| flamecolor2 | `(6, 0.6, 0.025)` |
| TwoSided | true |

`flamecolor1` and `flamecolor2` are above 1.0. That means HDR fire. In a built-in pipeline without bloom they will clip to white, so the Unity build scales them down by about 4 to `(6.0, 1.5, 0.19)` and `(1.5, 0.15, 0.02)`.

---

## 6. The 6 flame bones

The rig has three flame bones on each wing. This matches the three flame panels in the sheet.

```
l_wingfx_01_bn   l_wingfx_02_bn   l_wingfx_03_bn
r_wingfx_01_bn   r_wingfx_02_bn   r_wingfx_03_bn
```

To use the effect, spawn one prefab instance per bone, and align the prefab `+Z` with the bone `+Z`.

There is no node called `thruster`, `jet`, `nozzle`, or `exhaust` in the rig. `wingfx` is the correct name.

---

## 7. Building the thruster FX

Unity is at `DrogozSurvivorUnityProject`, version **2021.3.45f2**, built-in render pipeline.

### The script

```
DrogozSurvivorUnityProject/Assets/Editor/BuildDrogozThrust.cs
```

Menu: **Tools > Drogoz > Build Thrust FX**

It builds:

| Asset | Content |
| --- | --- |
| `Assets/DrogozAssets/fxDrogozThrust.prefab` | `ThrustFlame` particle system, plus a `ThrustSmoke` child |
| `Assets/DrogozAssets/matDrogozThrust.mat` | additive flame material |
| `Assets/DrogozAssets/matDrogozThrustSmoke.mat` | fade smoke material |

### Why a script and not a prefab

A prefab is YAML full of file IDs and GUIDs. One wrong number gives a pink or empty prefab. The script uses the real Unity API, so it cannot produce a malformed file.

### Settings it uses

| Setting | Flame |
| --- | --- |
| Lifetime | 0.20 to 0.32 s |
| Speed | 2.4 to 3.6 |
| Size | 0.45 to 0.75 |
| Rate | 70 per second |
| Shape | cone, 11 degrees |
| Simulation space | World, so the flame trails |
| Color over life | hot, then cool, then dark, alpha out |
| Size over life | 0.35, up to 1.0 at 18 percent, down to 0 at the end |
| Noise | on, for flicker |
| Max particles | 250 |

The smoke child runs slower, darker, and grows over its life.

### Rules

1. It **overwrites** the two materials and the prefab on every run. Tune the constants in the script, not in the Inspector.
2. `Hot` and `Cool` are at the top of the file if the flame is too bright or too dim.
3. The shader is `Particles/Standard Unlit` with `_Mode = 4` (additive). If that shader is missing it falls back to `Legacy Shaders/Particles/Additive`.
4. It does **not** add an `EffectComponent`. That needs the RoR2 assembly reference and would break the compile if the reference is absent. Add it by hand after the first build if your spawn code uses `EffectManager`.

### Not yet verified

The script has not been compiled. Unity was closed when it was written. If the console shows an error, the likely causes are:

- `renderer.alignment`
- `Particles/Standard Unlit` not found
- `PrefabUtility.SaveAsPrefabAsset` overload

---

## 8. Re-extracting a texture

`-game=smite` is required. Without it, Paladins packages fail with unknown compression flags.

One object per call. Passing several object names at once returns exit code 2 and writes nothing.

```
cd "C:\Personal\software\UEViewer"

.\umodel_64.exe ^
  -path="C:\Games\Tempest\8.1 (2)" ^
  -game=smite ^
  -png -export ^
  -out="C:\Users\adika\AppData\Local\Temp\opencode\fxtex" ^
  DROGOZ_ASSETS_SF t_drogoxwing_a
```

The PNG lands in:

```
<out>\DROGOZ_ASSETS_SF\Texture2D\<name>.png
```

Use `-dds` instead of `-png` if you want the raw compressed format. Both give the same 64x64 result here.

---

## 9. How the rocket and Fire Spit were made

### Rocket

| Step | Detail |
| --- | --- |
| Source | `wep_drogoz_launcher_projectile` |
| glTF | `ExtractedPaladins/rocket/DROGOZ_ASSETS_SF/StaticMesh3/` |
| Script | `tools/prepare_rocket.py` |
| Transform | origin to bounds, scale `4.0`, smooth shading |
| Export | FBX, `-Z` forward, `Y` up, no embedded textures |
| FBX | `Assets/Models/drogoz_rocket.fbx`, 33 KB |
| Unity | `mdlDrogozRocket.prefab`, `matDrogozRocket.mat` |

### Fire Spit

| Step | Detail |
| --- | --- |
| Source | `sm_loogie_a` |
| glTF | `ExtractedPaladins/firespit/DROGOZ_ASSETS_SF/StaticMesh3/` |
| Script | `tools/prepare_firespit.py` |
| Transform | origin to bounds, rotate Y by `-90` degrees, smooth shading |
| FBX | `Assets/Models/drogoz_firespit.fbx`, 57 KB |
| Unity | `mdlDrogozFireSpit.prefab`, `matDrogozFireSpit.mat` |

The rotation matters. `sm_loogie_a` faces sideways in the source. Without the `-90` degree Y rotation the projectile flies on its side.

---

## 10. Open items

| # | Item | Where | What to do |
| --- | --- | --- | --- |
| 1 | Thruster prefab not built | Unity | Open Unity, run **Tools > Drogoz > Build Thrust FX**. |
| 2 | Spawn code for the thrust | C# | Spawn the prefab on the 6 `wingfx` bones. Nothing does this yet. |
| 3 | `drogoz_firework.png` unused | project | Good for a rocket trail. No prefab uses it. |
| 4 | `drogoz_thruster_flame_mecha.png` unused | project | Only needed for the mecha skin. |
| 5 | All FX textures are 64x64 | game copy | Cannot be fixed. The texture cache file is missing. Fine for soft particles. |
| 6 | Rocket and spit textures are 64x64 | game copy | Same cause. They will look soft up close. |

---

## 11. File map

| Thing | Path |
| --- | --- |
| Rocket FBX | `Assets/Models/drogoz_rocket.fbx` |
| Fire Spit FBX | `Assets/Models/drogoz_firespit.fbx` |
| Rocket script | `tools/prepare_rocket.py` |
| Fire Spit script | `tools/prepare_firespit.py` |
| Thruster FX builder | `DrogozSurvivorUnityProject/Assets/Editor/BuildDrogozThrust.cs` |
| Extracted FX textures | `AltAssets/Textures/`, `Assets/Textures/`, Unity `DrogozAssets/Textures/` |
