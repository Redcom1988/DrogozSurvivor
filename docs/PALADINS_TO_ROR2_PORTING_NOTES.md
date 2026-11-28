# Drogoz Paladins-to-Risk-of-Rain 2 porting notes

Date: 2026-11-28

Purpose: give another developer or AI a clear plan to port the Paladins Drogoz model, weapon, skeleton, and animations into Risk of Rain 2 with the least loss.

## 1. Short answer

A 1:1-looking port is possible. A raw transform copy is not.

The correct method is:

1. Normalize the source model in Blender.
2. Keep one 254-bone Drogoz rig.
3. Split the body into one renderer per material.
4. Weld the weapon to the Paladins hand socket in Blender.
5. Export one combined FBX.
6. Do not trust FBX animation import without validation.
7. Compare every imported pose with the Blender source pose.
8. Use a custom aim rig or measured muzzle axis if the weapon does not track the crosshair.

RiskofDeadlock uses this general method. It does not copy Unreal transforms directly into Unity.

## 2. Engine and coordinate differences

| System | Up axis | Forward axis | Handedness | Units |
|---|---|---|---|---|
| Unreal Engine | Z | X | Left-handed | Centimeters |
| Blender | Z | -Y by default | Right-handed | Meters |
| glTF | Y | +Z | Right-handed | Meters |
| Unity | Y | +Z | Left-handed | Meters |
| Risk of Rain 2 | Y | +Z | Left-handed | Meters |

Important points:

- Unreal and Unity are both left-handed, but their up and forward axes differ.
- Blender and glTF are right-handed.
- FBX import can add a hidden root rotation.
- A model can look correct in Blender and still be twisted in Unity.
- A weapon exported separately can receive a different root rotation from the character.
- centimeters and meters must be converted once, not at every step.

RiskofDeadlock converts glTF to Unity with these rules in `extractor/DlmWriter.cs`:

```text
position: (x, y, z) -> (-x, y, z)
normal:  (x, y, z) -> (-x, y, z)
quaternion: (x, y, z, w) -> (x, -y, -z, w)
UV: v -> 1 - v
triangle winding: reverse
```

Those rules are for glTF input. Do not apply them blindly to our Blender FBX input. Our FBX exporter already applies an axis conversion. We must verify the final Unity result.

## 3. How Risk of Rain 2 renders a survivor

RoR2 uses these main parts:

- `ModelLocator` finds the model transform and model base.
- `CharacterDirection` turns the model with the character.
- `Animator` plays the animation controller.
- `CharacterModel` manages renderers, materials, overlays, skins, item displays, and elite affixes.
- `AimAnimator` can turn the model or upper body toward the aim direction.
- `SkinnedMeshRenderer` deforms the mesh with the bone rig.
- `Material` and a Hopoo shader draw the mesh.

### 3.1 One material per renderer

RoR2 `CharacterModel.RendererInfo` stores one `defaultMaterial`.

It does not store a full material array for one renderer.

A raw Unity `SkinnedMeshRenderer` can have several material slots. RoR2 can still draw it in some cases, but `CharacterModel` material replacement, skins, shields, and overlays can break.

RiskofDeadlock states this directly in `plugin/Runtime/ModelBuilder.cs`:

> one skinned renderer per material: RoR2's CharacterModel drives exactly one material per renderer

Our Drogoz body must therefore use:

- `DrogozBody` with `matDrogozBody`
- `DrogozHead` with `matDrogozHead`
- `DrogozWings` with `matDrogozBody`
- `DrogozWeaponMain` with `matDrogozWeapon`
- `DrogozWeaponGlass` with `matDrogozWeapon`

Do not merge these into one multi-material renderer.

### 3.2 CharacterModel needs a live body

Vanilla `CharacterModel.InstanceUpdate` calls affix update methods. Some methods assume that `body` and `body.inventory` exist.

A display prefab or an unused prefab model may have no live body. If that model is active at startup, it can spam null-reference errors.

The correct display setup is:

- Store the display as a real prefab asset in the asset bundle.
- Do not create it as an active runtime `GameObject` during plugin load.
- Add `CharacterSelectSurvivorPreviewDisplayController` at runtime.
- Let the game instantiate the display when needed.

Do not disable `CharacterModel` to hide the error. That also hides the model.

### 3.3 Model root transform

The body setup resets the model root:

```text
localPosition = zero
localRotation = identity
```

The display setup must do the same.

Our first bundled display kept the raw FBX root rotation. The loadout model lay on its side. We fixed this in `CreateDisplayPrefab` in `DrogozAssetBuilder.cs`.

### 3.4 Materials and lighting

RoR2 uses Hopoo shaders. Our character materials are converted to `HGStandard`.

The material setup also needs:

- Correct main texture.
- Correct normal texture.
- Controlled specular strength.
- Controlled normal strength.
- No dark or over-reflective result.

A missing material can look like a missing body part. A dummy material can be invisible.

## 4. How RiskofDeadlock ports Source 2 models

Relevant files:

- `extractor/DlmWriter.cs`
- `plugin/Runtime/ModelBuilder.cs`
- `plugin/Runtime/DeadlockAnimator.cs`
- `plugin/States/Guns.cs`
- `docs/01-DEADLOCK-ASSETS.md`

Its pipeline is:

1. Read the Source 2 model with ValveResourceFormat.
2. Export a glTF/GLB with animations.
3. Convert glTF to Unity space in `DlmWriter`.
4. Build the skeleton at runtime from local bone transforms.
5. Build one mesh and renderer per material.
6. Build legacy `AnimationClip` objects from sampled local bone tracks.
7. Remove root motion because RoR2 moves the body.
8. Fold root rotation into child bones when needed.
9. Capture an aim pose.
10. Measure the gun offset inside the hand.
11. Measure the hand-to-muzzle direction.
12. Turn the spine and gun toward the crosshair with a custom gun rig.

Important detail: RiskofDeadlock does not rely on the raw FBX animation importer. It samples each bone in local space at 30 fps and writes Unity animation curves itself.

This avoids several problems:

- Quaternion component order errors.
- Quaternion sign flips.
- Root motion drift.
- Additive clips that collapse the pose.
- Hidden root rotations between clips.
- Gun bones that slide during ability animations.

## 5. Our current Drogoz pipeline

### 5.1 Source files

- Character source glTF:
  `ExtractedPaladins/no_textures/DROGOZ_ASSETS_SF/SkeletalMesh3/skl_pc_drogoz_skin00a_3p.gltf`
- Character animation source:
  `ExtractedPaladins/no_textures/DROGOZ_ASSETS_SF/AnimSet/as_pc_drogoz_skin00a_3p.psa`
- Repaired character blend:
  `ExtractedPaladins/drogoz_paladins_master.blend`
- Split character blend:
  `ExtractedPaladins/drogoz_paladins_master_split.blend`
- Weapon blend:
  `Converted/drogoz_weapon.blend`
- Weapon collection blend:
  `Converted/drogoz_weapon_collection.blend`
- Combined character and weapon blend:
  `ExtractedPaladins/drogoz_paladins_master_combined.blend`

### 5.2 Scripts

- `tools/reexport_repaired_master_split.py`
  - Splits body, head, and wings by material.
  - Exports a Unity-safe FBX.
- `tools/combine_drogoz_weapon_baked.py`
  - Appends the weapon collection.
  - Clears the active character pose.
  - Aligns the weapon armature with `r_wep_root_bn`.
  - Bakes both rigid weapon meshes onto the hand bone.
  - Exports one combined FBX.
- `DrogozSurvivorUnityProject/Assets/Editor/DrogozAssetBuilder.cs`
  - Builds the model prefab.
  - Builds the bundled display prefab.
  - Builds materials, effects, projectiles, and the asset bundle.

### 5.3 Current FBX checks

The combined FBX has:

- One 254-bone character rig.
- 74 animation actions.
- Five meshes:
  - `DrogozBody`
  - `DrogozHead`
  - `DrogozWings`
  - `DrogozWeaponMain`
  - `DrogozWeaponGlass`

The runtime model scale is `2.0`.

The source character FBX height is about `1.85m`. The runtime height is about `3.70m`.

### 5.4 Current material checks

The bundle currently has:

```text
DrogozBody        -> matDrogozBody
DrogozHead        -> matDrogozHead
DrogozWings       -> matDrogozBody
DrogozWeaponMain  -> matDrogozWeapon
DrogozWeaponGlass -> matDrogozWeapon
```

## 6. Bugs we already hit

### 6.1 Body invisible, weapon visible

Symptom:

- Only the weapon rendered.
- The body was missing in game and loadout.

Cause:

- The body was one renderer with three material slots.
- Only slot 0 had a valid material.
- Slots 1 and 2 still used `dummy_material_1` and `dummy_material_2`.
- RoR2 `CharacterModel` expects one material per renderer.

Fix:

- Split the body into `DrogozBody`, `DrogozHead`, and `DrogozWings`.

Do not repeat the one-renderer export.

### 6.2 Loadout model sideways

Symptom:

- The loadout model lay horizontally.

Cause:

- The display prefab kept the raw FBX root rotation.
- The body setup reset the root rotation, but the display setup did not.

Fix:

- Reset display model local position, rotation, and scale in `CreateDisplayPrefab`.

### 6.3 Startup null-reference spam

Symptom:

- Repeated `CharacterModel.UpdatePoisonAffix`, `UpdateHauntedAffix`, or `InstanceUpdate` errors.

Cause:

- The display was created as an active runtime `GameObject`.
- Its `CharacterModel` ran before it had a live body or inventory.

Fix:

- Load a real display prefab asset from the bundle.
- Remove the global affix guard hooks.
- Keep `CharacterModel` enabled so the model renders.

### 6.4 Weapon across the body or facing backward

Symptom:

- Body faced one way.
- Weapon faced the other way.
- Weapon sat too high or too far from the hand.

Cause:

- Character and weapon were exported as separate FBX files.
- Each FBX received its own root conversion.
- Manual Unity offsets tried to correct the mismatch.
- The weapon `Root` bone bind offset and rotation were applied twice or in the wrong space.

Fix:

- Weld and bake the weapon in Blender source space.
- Export character and weapon in one FBX.
- Remove the separate Unity weapon attachment.

### 6.5 Weapon baked to the wrong place

Symptom:

- Weapon appeared far above or beside the character.

Causes found:

- The character blend had an active pose.
- Each weapon mesh was appended separately, so Blender created two weapon armatures.
- `Matrix.decompose()` return order was used incorrectly. It returns position, rotation, scale.
- The weapon armature was aligned in pose space instead of rest pose.

Fix:

- Clear the character action and reset pose bones.
- Append one weapon collection so both meshes share one armature.
- Use `position, rotation, scale = matrix.decompose()`.
- Verify the weapon bounds near the hand socket before export.

### 6.6 Head and feet looked twisted

The visible problem was not a bind-pose or quaternion conversion error.

Measurements showed:

- Blender FBX rest round trip: exact.
- Unity bind positions: Blender positions with X mirrored.
- Unity `idle_com` delta angles: Blender angles within `0.3°`.

The real cause was clip selection. Paladins `idle_com` is a low combat-ready pose. Frame 0 and frame 47 are both crouched. It is not a normal standing idle.

Fix:

- Create a clean RoR2 idle from the verified Drogoz bind pose.
- Use that clip for the Idle state and the idle child of the run blend tree.
- Keep all other Paladins clips unchanged.

## 7. Resolved animation investigation

The imported animation data is correct. Do not replace the FBX animation pipeline only because the old idle looked wrong.

Use these measurement rules:

- Reconstruct Unity bind transforms from mesh bind poses.
- Compare local delta angles, not raw prefab Transform state.
- `Animator.Rebind()` applies the controller pose. It is not a true rest-pose dump.
- Compare the exact clip and frame used by the game.
- A source clip can be technically correct but wrong for a RoR2 locomotion state.

The new `clipDrogozIdle.anim` is a static bind-pose idle. It keeps the head forward, feet planted, and weapon in the hand. A subtle breathing loop can be added later if needed.

## 8. Recommended 1:1-style port plan

### Phase A: Validate the static model

1. Use the combined FBX with one rig.
2. Keep five renderers.
3. Confirm each renderer has one valid material.
4. Confirm the weapon bounds are near `r_wep_root_bn`.
5. Confirm the model faces Unity `+Z`.
6. Confirm the head, feet, and tail have the same orientation as Blender.

### Phase B: Validate the bind pose

1. Instantiate the model with no animation playing.
2. Compare the Unity bind pose with the Blender rest pose.
3. If the bind pose is wrong, fix the FBX root or bone transforms.
4. Do not continue to animation tuning until the bind pose matches.

### Phase C: Replace or validate animation import

Preferred method:

1. Sample every clip in Blender at 30 fps.
2. Store each bone's local position and quaternion.
3. Convert the sampled data to Unity space with an explicit, tested matrix.
4. Build legacy `AnimationClip` objects in Unity.
5. Set quaternion keys with continuity checks.
6. Remove root motion.
7. Fold root rotation into child bones when a clip needs it.
8. Keep the source clip names and frame rates.

This is the RiskofDeadlock method.

Fallback method:

1. Keep the FBX clips.
2. Compare source and imported local quaternions.
3. Correct the conversion in the export step.
4. Rebuild and compare again.

### Phase D: Validate animation poses

For each important clip, compare at least:

- Frame 0.
- Middle frame.
- Last frame.

Check:

- Head direction.
- Foot direction.
- Pelvis direction.
- Hand direction.
- Weapon direction.
- Model up axis.
- Root position.

Important clips:

- `idle_com`
- `run_com_f`
- `run_com_b`
- `run_com_l`
- `run_com_r`
- `booster_idle`
- `booster_run_f`
- `fire`
- `reload`
- `ability_03_jetpack`
- `ability_03_loop`

### Phase E: Aim and weapon rig

RiskofDeadlock does not trust the gun bind direction. It measures the real muzzle direction.

For Drogoz:

1. Pick the source aim clip.
2. Find the hand bone and a muzzle or barrel-tip bone.
3. Compute the hand-to-muzzle vector in hand space.
4. Store that vector as the weapon forward axis.
5. Turn the chest or weapon so that this vector matches the RoR2 aim ray.
6. Keep the weapon welded to the hand.

First test with `AimAnimator` disabled. If the head and body pose become correct, add a controlled aim rig after that.

## 9. Tests to add

Add automated checks for:

- FBX renderer count is five.
- Each renderer has one material.
- Character rig bone count is 254.
- Animation action count is 74.
- No parentless weapon bones remain.
- Weapon mesh bounds are within a set distance of `r_wep_root_bn`.
- Model forward is Unity `+Z`.
- Model up is Unity `+Y`.
- Display root rotation is identity.
- Body root rotation is identity.
- Imported `idle_com` head and foot rotations match the source within a small tolerance.
- Salvo weapon forward matches the aim direction.

## 10. Questions to give Claude or another porter

1. What is the exact local-quaternion conversion from our Blender source to Unity for this FBX export setup?
2. Should we stop using Unity's FBX animation importer and build clips from sampled Blender data?
3. How should we remove root motion and fold root rotation into the pelvis and hand socket?
4. Why do the head and feet twist while the root remains upright?
5. Does `AimAnimator` add rotation on top of the imported head pose?
6. What is the best muzzle-forward source for Drogoz: `muzzleflash_bn`, a weapon bone, or a measured mesh point?
7. How should the weapon be aimed without breaking the Paladins idle and run poses?
8. Can the same sampled-animation pipeline preserve all 74 clips without a large runtime cost?

## 11. Current build state

- Mod version: `0.1.12`
- Latest commit before this note: `ee5d70e`
- Installed Gale path:
  `C:\Users\adika\AppData\Roaming\com.kesomannen.gale\riskofrain2\profiles\modtest\BepInEx\plugins\DrogozSurvivor`
- Gale zip:
  `C:\Personal\projects\DrogozSurvivor\DrogozSurvivor-0.1.12.zip`

Fixed:

- Multi-material body renderer.
- Missing body materials.
- Sideways loadout display.
- Startup `CharacterModel` null-reference spam.
- Separate-FBX weapon attachment.
- Weapon bake position.
- Crouched Paladins idle replaced with a clean bind-pose idle.

Still needs verification in game:

- Final weapon aim behavior.
- Optional subtle idle breathing.
