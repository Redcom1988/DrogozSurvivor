# Terrormorph skin for Risk of Rain 2

Everything about the Terrormorph Drogoz skin: what was built and how it is wired into the mod.

---

## 1. Status

| Item | Path | State |
| --- | --- | --- |
| Blender source | `AltAssets/drogoz_terrormorph.blend` | done, Maw swapped in |
| FBX | `AltAssets/drogoz_terrormorph.fbx` | done, split and with the Maw |
| Textures | `AltAssets/Textures/drogoz_terrormorph_*.png` and `drogoz_maw_*.png` | done, 64x64 |
| Maw weapon mesh | `DEVICE13325_LOBBY_ASSETS_SF.upk` -> `skl_wep_drogoz_skin01a_lobby` | **swapped in** |
| Mesh split for RoR2 | `DrogozBody` + `DrogozHead` in the FBX | **done** |
| Split/export script | `tools/prepare_terrormorph_ror2.py` | done |
| Unity import | `DrogozSurvivorUnityProject/Assets/DrogozAssets/drogoz_terrormorph.fbx` | done |
| SkinDef | `Characters/Survivors/Drogoz/DrogozSurvivor.cs` | done |

Section 5 records the required material split. The current FBX is ready for the Unity prefab and skin mappings in section 6.

---

## 2. Which skin it is

Terrormorph is mesh `skl_pc_drogoz_skin01a`.

How that was established:

1. `DROGOZ_UI_ASSETS_SF` lists `collection_drogoz_terrormorph` and `collection_drogoz_terrormorphb`.
2. Only the skin01 group has exactly two texture variants (`id1_skin01a`, `id1_skin01b`), matching those two collections.
3. A textured render of `skin01a` shows the segmented tail, spiked wings, clawed hands and skull head from the collection icon.

`terrormorphb` is the same mesh with the `01b` textures. Textures only, no second model.

---

## 3. How the model was built

The blend was made by **swapping the body mesh inside the existing skin00 file**, not by a fresh import.

Steps that were run:

1. Open `drogoz_psk_psa.blend`.
2. Import `skl_pc_drogoz_skin01a.psk`.
3. Unparent its mesh, keep transform.
4. Point its Armature modifier at the **existing** armature.
5. Reparent it to the existing armature.
6. Delete the old body mesh, the old flame, and the new armature.
7. Rename the new mesh object to `skl_pc_drogoz_skin00a_3p.001`.

Why the rename: `tools/prepare_altassets_for_ror2.py` looks the body up by that exact name. Keeping it means the script still works.

### What carried over untouched

| Thing | Why it still works |
| --- | --- |
| 78 animations | the armature was never replaced |
| 78 NLA tracks | same armature |
| Frame rate | 30 fps |
| Booster flame | split off again into `Drogoz_BoosterFlame`, hidden |

Both skins use the same 254 bones, so the body swap needed no rig work at all.

The launcher was a placeholder at this stage. It was later replaced by the real Terrormorph's Maw. See section 6.7.

---

## 4. Why the shared skeleton matters for skins

Terrormorph reports exactly the same skeleton as the base skin:

- 254 bones
- identical names
- zero missing, zero extra

Because the body mesh was reparented to the **same armature object** before export, the bone order in the FBX is guaranteed identical too. That is what makes a mesh swap safe in Unity: `SkinnedMeshRenderer.sharedMesh` binds by bone index, and those indices line up.

If the bone order differed, the mesh would collapse or twist when animated.

---

## 5. The mesh split (done)

RoR2 skins replace renderers one at a time, so the body must be split by material, exactly like the base skin.

The script is:

```
tools/prepare_terrormorph_ror2.py
```

It opens `AltAssets/drogoz_terrormorph.blend`, splits the body, renames the parts, exports the FBX, and writes a checksum report.

```python
MATERIAL_OBJECTS = {
    "mic_pc_drogoz_id1_skin01a": "DrogozBody",
    "mic_pc_drogoz_id2_skin01a": "DrogozHead",
}
EXPECTED = {"DrogozBody", "DrogozHead", "Drogoz_TerrormorphMaw"}
```

### Result

```
skl_pc_drogoz_skin00a_3p   armature, 254 bones
|- DrogozBody              13,157 verts, 25,630 tris   mic_pc_drogoz_id1_skin01a
|- DrogozHead                 995 verts,  1,812 tris   mic_pc_drogoz_id2_skin01a
`- Drogoz_TerrormorphMaw   11,907 verts, 20,361 tris   mic_wep_drogoz_skin01a_lobby
```

78 animation clips, 3 materials, 102 MB.

Note the difference from the base skin: the base has **four** meshes (body, head, launcher, glass). Terrormorph has **three**, because the Maw replaces both the launcher and the glass.

### Re-run it

```
"C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" --background --factory-startup ^
  --python "C:\Personal\projects\DrogozSurvivor\tools\prepare_terrormorph_ror2.py"
```

It takes about 5 minutes and overwrites:

- `AltAssets/drogoz_terrormorph.fbx`
- `AltAssets/drogoz_terrormorph_report.json`
- `Assets/Models/drogoz_terrormorph.fbx`

---

## 6. Wiring it as an RoR2 skin

This mod already creates skins in code, with `Modules/Skins.cs` and `ModelSkinController`. Terrormorph follows the same path.

### 6.1 Import

1. Copy `drogoz_terrormorph.fbx` into `DrogozSurvivorUnityProject/Assets/DrogozAssets/`.
2. Set `Rig > Animation Type` to `Generic`.
3. Do **not** import its animations. Untick `Import Animation`, or delete the 78 clips after import. You only want the meshes.
4. Copy the body, head, and Maw diffuse and normal PNGs into `Assets/DrogozAssets/Textures/`.

### 6.2 Materials

Create three materials, mirroring the base ones:

| Material | Diffuse | Normal |
| --- | --- | --- |
| `matDrogozTerrormorphBody` | `drogoz_terrormorph_body.png` | `drogoz_terrormorph_body_normal.png` |
| `matDrogozTerrormorphHead` | `drogoz_terrormorph_head.png` | `drogoz_terrormorph_head_normal.png` |
| `matDrogozTerrormorphMaw` | `drogoz_maw_body.png` | `drogoz_maw_normal.png` |

Use the same shader as `matDrogozBody.mat` so the skin matches the rest of the character.

### 6.3 The SkinDef

`Modules/Skins.CreateSkinDef` already clones the default renderer infos for you. You only need to add the mesh replacements.

```csharp
// Target renderers come from the base Drogoz model.
SkinnedMeshRenderer targetBody = FindRenderer(modelRoot, "DrogozBody");
SkinnedMeshRenderer targetHead = FindRenderer(modelRoot, "DrogozHead");
SkinnedMeshRenderer targetLauncher = FindRenderer(modelRoot, "40_MICWEPDrogozV2_1_0_0");
SkinnedMeshRenderer targetGlass = FindRenderer(modelRoot, "7_MICGlass_1_0_0");

// Source renderers come from mdlDrogozTerrormorph.
SkinnedMeshRenderer sourceBody = FindRenderer(sourcePrefab.transform, "DrogozBody");
SkinnedMeshRenderer sourceHead = FindRenderer(sourcePrefab.transform, "DrogozHead");
SkinnedMeshRenderer sourceMaw = FindRenderer(sourcePrefab.transform, "Drogoz_TerrormorphMaw");

// Set defaultMaterial on the matching rendererInfos entries.
// Body uses sourceBody.sharedMaterial.
// Head uses sourceHead.sharedMaterial.
// Launcher uses sourceMaw.sharedMaterial.

skin.skinDefParams.meshReplacements = new[]
{
    new SkinDefParams.MeshReplacement { renderer = targetBody, mesh = sourceBody.sharedMesh },
    new SkinDefParams.MeshReplacement { renderer = targetHead, mesh = sourceHead.sharedMesh },
    new SkinDefParams.MeshReplacement { renderer = targetLauncher, mesh = sourceMaw.sharedMesh }
};

skin.skinDefParams.gameObjectActivations = new[]
{
    new SkinDefParams.GameObjectActivation
    {
        gameObject = targetGlass.gameObject,
        shouldActivate = false
    }
};
```

The Default skin uses the current base meshes for all four renderers and sets the glass active again. This makes skin switching reversible.

### 6.4 Register it

In `SetupBodySkin`, add a second entry:

```csharp
SkinDef defaultSkin     = Modules.Skins.CreateSkinDef("DrogozDefault", defaultSkinIcon,
    prefabCharacterModel.baseRendererInfos, prefabCharacterModel.gameObject);
defaultSkin.nameToken   = TokenPrefix + "SKIN_DEFAULT";

SkinDef terrormorphSkin = BuildTerrormorphSkin(terrormorphIcon);

skinController.skins = new[] { defaultSkin, terrormorphSkin };
```

Order matters. Index 0 is the skin the game uses by default.

### 6.5 Localization

Add one language line:

```
DROGOZ_SURVIVOR_SKIN_TERRORMORPH=Terrormorph
```

Use whatever token prefix `TokenPrefix` already resolves to.

### 6.6 Icons

`Modules.Skins.CreatePaletteIcon` builds a diamond icon from four colours. For Terrormorph use the measured palette:

```csharp
Sprite terrormorphIcon = Modules.Skins.CreatePaletteIcon(
    new Color(0.80f, 0.05f, 0.05f),   // red
    new Color(0.35f, 0.02f, 0.03f),   // maroon red
    new Color(0.45f, 0.45f, 0.45f),   // gray
    new Color(0.12f, 0.12f, 0.12f));  // dark gray
```

Or ship the real collection art. `collection_drogoz_terrormorph` is a 256 px portrait in `DROGOZ_UI_ASSETS_SF`.

### 6.7 The weapon: Terrormorph's Maw

`drogoz_terrormorph.fbx` ships the real weapon:

| Mesh | Verts | Skinned to |
| --- | --- | --- |
| `Drogoz_TerrormorphMaw` | 11,907 | 10 weapon bones, root `r_wep_base_bn` |

It needs no scaling. Its size is 37 x 77 x 43 units, which matches the source PSK.

#### Correction: the real weapon does exist

An earlier version of this file said the Maw was not in the game copy. **That was wrong.** It is there, in a package that a filename search could not find.

| Property | Value |
| --- | --- |
| Display name | **Terrormorph's Maw** |
| Package | `DEVICE13325_LOBBY_ASSETS_SF.upk` |
| Object | `skl_wep_drogoz_skin01a_lobby` |
| Type | skeletal mesh, 35 bones |
| Verts / tris | 11,907 / 20,361 |
| Size | 40 x 76 x 43 Unreal units |
| Material | `mic_wep_drogoz_skin01a_lobby` |
| Exported PSK | 751 KB |

The same package holds a weapon mesh for every skin:

```
skl_wep_drogoz_skin00a_lobby ... skl_wep_drogoz_skin06a_lobby
```

The Maw is skin01.

**Why it was missed:** the package is named `DEVICE13325_...`, not `WEP_...` or `DROGOZ_...`. Searching filenames for weapon names found nothing, and listing the `DROGOZ_*` packages found nothing. What found it was a byte search for the string `wep_drogoz` across all `.upk` files.

#### The bone names match the character rig

This is what makes it usable. The weapon skeleton reuses the character's weapon bone names:

```
r_wep_root_bn     r_wep_com_bn      r_wep_base_bn
recoilmain_bn     recoilsec_bn      magazine_bn
ammorocket01..04_bn                 ammochain01..04
ventbutton_bn     tophose_bn
```

So the Maw can be skinned to the existing character skeleton by bone name, exactly like the current launcher is skinned to `r_wep_root_bn`.

`muzzleflash_bn` also exists on the character rig, parented under `recoilsec_bn`, so the muzzle logic keeps working if the Maw moves.

#### The placeholder is gone

The FBX used to ship the old placeholder launcher. That mesh was identical to the base skin's, which the hashes proved:

| Mesh | Verts | Vertex hash |
| --- | --- | --- |
| `40_MICWEPDrogozV2_1_0_0` in the base blend | 15,662 | `08dddf67cc953b9f` |
| `40_MICWEPDrogozV2_1_0_0` in the Terrormorph blend | 15,662 | `08dddf67cc953b9f` |
| `7_MICGlass_1_0_0` in the base blend | 576 | `c6e199b8b71d6132` |
| `7_MICGlass_1_0_0` in the Terrormorph blend | 576 | `c6e199b8b71d6132` |

Those two objects are now deleted from the Terrormorph blend. The Maw replaced them.

Resulting muzzle box:

```
min (-45.8, -128.6, 83.2)
max ( -8.6,  -51.5, 126.0)
size  37.2 x 77.1 x 42.9
```

That matches the PSK's own size of 40 x 76 x 43, so no scaling was applied. The real weapon needs none.

#### How the swap was done

Recorded so another skin can repeat it.

1. Import `skl_wep_drogoz_skin01a_lobby.psk`. It brings a 35-bone armature and an 11,907-vert mesh.
2. Unparent the mesh, keep transform, apply location, rotation and scale. The vertices are now in world space.
3. Move them into the Maw armature's space: `mesh.transform(maw_armature.matrix_world.inverted())`.
4. Build one rigid transform that maps the Maw's skeleton onto the character's:

   ```python
   T = char.data.bones["r_wep_root_bn"].matrix_local @ maw_arm.data.bones["r_wep_root_bn"].matrix_local.inverted()
   ```

5. Apply `T` to the mesh data.
6. Set the object matrix to the character armature's matrix.
7. Remove the Maw armature modifier, add a new one that points at `skl_pc_drogoz_skin00a_3p`.
8. Parent the mesh to that armature, keep transform.
9. Rebuild the material with `drogoz_maw_body.png` and `drogoz_maw_normal.png`.
10. Delete `40_MICWEPDrogozV2_1_0_0`, `7_MICGlass_1_0_0`, and the Maw armature.
11. Rename the mesh to `Drogoz_TerrormorphMaw`.

#### Why one transform is enough

Every bone in the Maw skeleton maps onto the character skeleton by the same matrix, so the weapon is rigid relative to the rig. Measured across all 35 bones, the delta against `r_wep_root_bn` was **0.00** in both position and rotation, for every bone except `secondhandik_bn`, which is a character helper bone and not part of the weapon.

That is why the whole mesh can be moved with a single `T` instead of per-bone bind corrections.

### What the skin replaces

The FBX now ships the Maw, so the skin needs four entries: body, head, maw, and hiding the base glass.

| Entry | Target renderer | Mesh | Material |
| --- | --- | --- | --- |
| 1 | `DrogozBody` | `DrogozBody` | `matDrogozTerrormorphBody` |
| 2 | `DrogozHead` | `DrogozHead` | `matDrogozTerrormorphHead` |
| 3 | `Drogoz_TerrormorphMaw` | `Drogoz_TerrormorphMaw` | `matDrogozTerrormorphMaw` |
| 4 | glass object | none | `gameObjectActivations`, `shouldActivate = false` |

The Maw has no glass, so the base glass renderer must be switched off. Otherwise a floating glass piece stays on the placeholder position.

---

## 7. Verification checklist

1. **Bone order.** In the Unity prefab, temporarily assign the Terrormorph body mesh to `DrogozBody` and play `idle_com`. Limbs must move correctly, not collapse.
2. **Split.** `DrogozBody` and `DrogozHead` both appear, and no body mesh has two materials.
3. **Maw.** The Maw sits in the right hand and follows `idle_com` and `fire` without drifting. It is skinned through the weapon bones, so it follows the recoil chain too.
4. **Flame.** `Drogoz_BoosterFlame` must not appear. It is excluded from the export.
5. **Skin switch.** Cycle skins in game. The body, head and weapon must all change together, and the base glass must disappear.
6. **Texture.** Nothing may be pink. Pink means a missing material.

Test 1 is the one that catches a bind-pose mismatch. Do it before anything else.

---

## 8. Terrormorph B

Same mesh, `01b` textures. To add it:

1. Export `t_pc_drogoz_id1_skin01b_diff` and `t_pc_drogoz_id2_skin01b_diff`.
2. Build two materials from them.
3. Copy `BuildTerrormorphSkin` and point it at the same meshes with the new materials.

No new mesh needed.

---

## 9. Texture quality

Terrormorph textures are **64x64**. The default skin uses 2048 px from a Source-engine rip.

Cause: the game stores full-size textures in a cache file named `automated.tfc`, which is not in this Paladins copy. Only the smallest mip is available.

If higher-resolution files appear later, drop them into `AltAssets/Textures` under the same names and re-export. Nothing else changes.

---

## 10. File map

| Thing | Path |
| --- | --- |
| Blender source | `AltAssets/drogoz_terrormorph.blend` |
| FBX | `AltAssets/drogoz_terrormorph.fbx` |
| FBX copy | `Assets/Models/drogoz_terrormorph.fbx` |
| Export report | `AltAssets/drogoz_terrormorph_report.json` |
| Textures | `AltAssets/Textures/drogoz_terrormorph_*.png`, `drogoz_maw_*.png` |
| Split and export script | `tools/prepare_terrormorph_ror2.py` |
| Base skin split script | `tools/prepare_altassets_for_ror2.py` |
| Skin helper | `Modules/Skins.cs` |
| Skin registration | `Characters/Survivors/Drogoz/DrogozSurvivor.cs`, `SetupBodySkin` |
| Main model guide | `AltAssets/UNITY_ANIMATION_SETUP.md` |
| Transition timings | `AltAssets/TRANSITIONS_AND_STATE_FLOW.md` |
| Muzzle shooting | `AltAssets/PROJECTILE_MUZZLE_AIM.md` |
