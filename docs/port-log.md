# Drogoz port log

## Round 1 — `idle_com` measurement and Unity axis-conversion test

### What I changed

- Added `tools/dump_blender_animation_deltas.py`.
- Added `DrogozSurvivorUnityProject/Assets/Editor/DumpUnityAnimationDeltas.cs`.
- Measured Blender and Unity local bone deltas for `idle_com`.
- Tested Unity `ModelImporter.bakeAxisConversion = true`.
- Reverted `bakeAxisConversion` to the previous value.

### Measurement

Delta angles in degrees. Unity axis 0 is the baseline. Unity axis 1 is the `bakeAxisConversion` test.

| Bone | Frame | Blender | Unity axis 0 | Unity axis 1 | Axis 1 minus Blender |
|---|---:|---:|---:|---:|---:|
| pelvis | 0 | 109.56 | 50.21 | 50.21 | -59.35 |
| neck | 0 | 40.60 | 18.99 | 18.99 | -21.62 |
| neck1 | 0 | 14.18 | 12.79 | 12.79 | -1.40 |
| head | 0 | 81.93 | 20.33 | 20.33 | -61.61 |
| l_calf | 0 | 117.05 | 14.64 | 14.64 | -102.41 |
| r_calf | 0 | 131.77 | 27.60 | 27.60 | -104.17 |
| l_foot | 0 | 47.36 | 57.76 | 57.76 | +10.40 |
| r_foot | 0 | 59.88 | 27.05 | 27.05 | -32.83 |

The same broad mismatch appears at frames 47 and 95.

`bakeAxisConversion` only mirrored X and Z. It did not change any delta angle.

### Conclusion

The mismatch is not caused by Unity's `bakeAxisConversion` setting.

The raw Unity FBX bind transforms do not match the Blender rest transforms. Example:

```text
pelvis Blender rest local position: [-0.220143, 0.601560, 0.000000]
pelvis Unity raw FBX local position: [0.928493, -0.061486, 0.481145]
```

This is not a fixed axis permutation. The bind-pose conversion is still wrong or measured against different spaces.

The Step 4 table cannot be applied to animation curves yet. We must fix or explain the bind pose first.

### Next step

Test the Blender FBX armature export setting `use_armature_deform_only`. Change it from `true` to `false`, rebuild, and repeat the same measurement.

### Doubts

- Blender delta angles are large. This may be correct because `idle_com` frame 0 is far from the rest pose.
- Unity `Animator.Rebind()` applies the controller's Idle pose. It is not a true rest-pose reset.
- The Unity dump now uses the raw FBX with no controller, but its bind transforms still differ from Blender.
- No in-game test was run.

## Round 2 — `use_armature_deform_only` test

### What I changed

- Exported the combined FBX with `use_armature_deform_only = false`.
- Kept Unity `bakeAxisConversion = false`.
- Repeated the `idle_com` dump.
- Reverted the export setting to `true`.

### Measurement

The clean comparison showed no change:

| Bone | Frame | Baseline Unity | Deform-false Unity | Difference |
|---|---:|---:|---:|---:|
| pelvis | 0 | 50.21 | 50.21 | 0.00 |
| head | 0 | 20.33 | 20.33 | 0.00 |
| l_calf | 0 | 14.64 | 14.64 | 0.00 |
| r_foot | 0 | 27.05 | 27.05 | 0.00 |

The same result appeared at frames 47 and 95.

### Conclusion

`use_armature_deform_only` does not affect this model's imported transforms or animation deltas.

### Next step

Validate the FBX rest-pose round trip and reconstruct the true Unity bind pose from mesh bind poses.

### Doubts

The first deform-false test was contaminated by `bakeAxisConversion = true` in the Unity `.meta` file. The result above is the clean repeat with `bakeAxisConversion = false`.

## Round 3 — true bind-pose reconstruction

### What I changed

- Added `tools/compare_fbx_rest_pose.py`.
- Re-imported the combined FBX into Blender and compared rest transforms with the source blend.
- Changed the Unity dump to reconstruct bind transforms from `SkinnedMeshRenderer.sharedMesh.bindposes` and the bone hierarchy.
- Repeated the `idle_com` comparison.

### Measurement

Blender FBX round trip:

| Bone | Position distance | Rotation difference |
|---|---:|---:|
| pelvis | 0.000000 | 0.00° |
| head | 0.000000 | 0.00° |
| l_foot | 0.000001 | 0.00° |
| r_foot | 0.000001 | 0.00° |

Unity versus Blender `idle_com` delta angles:

| Bone | Frame | Blender | Unity | Difference |
|---|---:|---:|---:|---:|
| pelvis | 0 | 109.56 | 109.56 | 0.00 |
| neck | 0 | 40.60 | 40.60 | 0.00 |
| head | 0 | 81.93 | 81.94 | +0.01 |
| l_calf | 0 | 117.05 | 117.05 | 0.00 |
| r_calf | 0 | 131.77 | 131.77 | 0.00 |
| l_foot | 0 | 47.36 | 47.36 | 0.00 |
| r_foot | 0 | 59.88 | 59.88 | 0.00 |

Worst difference across all measured bones and frames: about `0.3°`.

Reconstructed bind positions match Blender with X mirrored. Example:

```text
pelvis Blender: [-0.220143, 0.601560, 0.000000]
pelvis Unity:  [ 0.220143, 0.601560, 0.000000]
```

### Conclusion

The FBX exporter preserves the rest pose. Unity's mesh bind poses preserve the rest pose. The imported `idle_com` animation also matches Blender within `0.3°`.

The twisted head and feet are not caused by the FBX animation import.

The next likely cause is `AimAnimator`, or the game screenshot was captured during a run, jump, or attack pose.

### Next step

Disable `AimAnimator` only. Play `idle_com` in a fixed front-side view and compare the head and feet with Blender.

### Doubts

- The gameplay screenshot may not show `idle_com`.
- `AimAnimator` can rotate the model or upper body on top of the clip.
- The preview cameras are different, so image comparison alone is not enough.

## Round 4 — idle clip selection

### What I changed

- Re-enabled `AimAnimator` after the isolation test.
- Rendered Blender and Unity `idle_com` at frames 0 and 47 with the same relative camera.
- Rendered the rest pose.
- Tested rotation-only and hybrid arm poses.
- Measured all source pose heights.
- Created `clipDrogozIdle.anim` from the verified bind pose.
- Assigned it to the Idle state and the idle child of the run blend tree.

### Measurement

`idle_com` is crouched at both sampled frames.

| Pose | Head above feet | Pelvis above feet | Foot height difference |
|---|---:|---:|---:|
| `idle_com` frame 0 | 0.763 | 0.339 | 0.007 |
| `idle_com` frame 47 | similar crouched pose | similar | similar |
| `aim_com_cu` frame 0 | 0.882 | 0.339 | 0.007 |
| Rest pose | upright | upright | planted |

The new Unity idle preview shows:

- Upright body.
- Head forward.
- Both feet down.
- Weapon in hand.

### Conclusion

The head and feet were not twisted by conversion. The game was using a Paladins crouched combat clip as the RoR2 idle.

The new idle uses the verified bind pose. No individual bone offsets were added.

### Next step

Install the new idle build and verify it in game while standing still.

### Doubts

- The bind-pose idle is static. It has no breathing motion yet.
- The wings remain spread because that is the source rest pose.
- Final weapon aim still needs a controlled aim rig or aim pose.

## Round 5 — alternate model and controller integration

### What I changed

- Used `AltAssets/drogoz_psk_psa.blend` as the animation source.
- Split the body into `DrogozBody` and `DrogozHead`.
- Kept the launcher and glass as separate renderers.
- Kept the launcher baked to `r_wep_root_bn`.
- Removed the separate Unity weapon attachment.
- Restored `idle_com` and the full 78-clip set.
- Added ground and Booster Freeform Directional blend trees.
- Added ground and flight Freeform Cartesian aim trees.
- Added a 139-bone upper-body Avatar Mask.
- Removed the manual Run restart.
- Added Salvo preload, repeating rocket, and final rocket states.

### Measurement

| Check | Result |
|---|---:|
| FBX meshes | 4 |
| FBX bones | 254 |
| FBX actions | 78 |
| Unity imported clips | 78 |
| Upper-body mask bones | 139 |
| Model prefab renderers | 4 |

All three FBX copies have SHA-256:

```text
91787c5f786bd57cafa11af0aa1d73c489eecd9f93976ca2d6c1e42c8cc2dcd7
```

The Unity asset bundle built successfully. The front-side preview shows the full model and one baked launcher.

### Conclusion

The alternate model and animation set now drive the mod. The rejected bind-pose idle and separate weapon attachment are not used.

### Next step

Install the build and verify movement, aim, Booster, Fire Spit, reload, and Salvo in game.

### Doubts

- No game was launched.
- In-game animation smoothness and network playback still need a live test.

## Round 6 — model unit scale and Wwise audio

### What I changed

- Measured the imported model transforms.
- Set the model prefab root scale to `0.01`.
- Preserved that scale in the display prefab.
- Created a Wwise project with 117 events.
- Added four attenuation settings.
- Authored per-group volume in Wwise.
- Switched one-shots and the Booster loop to Wwise.
- Loaded the bank with R2API SoundAPI.
- Removed all C# warnings except one targeted obsolete-API suppress.

### Measurement

| Check | Before | After |
|---|---:|---:|
| Preview height | 151.39 units | 1.51 units |
| Model root local scale | 1.0 | 0.01 |
| Runtime height with ModelScale 2.0 | 302.78 units | 3.02 units |
| Wwise events | 0 | 117 |
| Wwise bank size | None | 17,457,165 bytes |
| C# warnings | 24 | 0 |

### Conclusion

The gigantic player size came from the 100x FBX armature import. The prefab now converts the source units to meters before the gameplay scale is applied.

Raw Unity AudioSource playback bypassed the game's Wwise volume controls. The mod now uses Wwise events like RocketSurvivor.

### Next step

Install the build and verify model size, Wwise playback, global volume, pause, and Booster audio in game.

### Doubts

- The bank was generated with Wwise 2026.1.4. Live game loading still needs a test.
- No game was launched.

## Round 7 — live startup crash and audio fallback

### What I changed

- Replaced internal `DamageTypeCombo.GenericPrimary` and `GenericSecondary` fields with public constructors.
- Added a Wwise bank version check.
- Added a Unity AudioSource fallback with master and SFX volume scaling.
- Added fallback support for the Booster loop.

### Measurement

The live game log showed:

```text
Wwise SDK Version 2023.1.8 Build 8601
FieldAccessException: DamageTypeCombo.GenericPrimary is inaccessible
```

The Wwise 2026 bank header contains version `176`. The RocketSurvivor Wwise 2023 bank contains version `150`.

### Conclusion

The inaccessible internal field stopped plugin startup before the model was created. The public constructor fixes that path.

The Wwise 2026 bank is not compatible with the game's Wwise 2023 runtime. The fallback keeps audio working until a version 150 bank is generated.

A new project was generated with Wwise 2023.1.8. Its bank header is version `150` and its size is `17,470,095` bytes.

### Next step

Install the version 150 bank and retest startup, scale, Wwise playback, global volume, pause, and Booster audio in game.

### Doubts

- The fallback has not been tested in game yet.

## Round 8 — remaining internal-field startup crashes

### What I changed

- Replaced `CharacterBody._defaultCrosshairPrefab` with `defaultCrosshairPrefab`.
- Replaced direct access to `GenericSkill._skillFamily` with a cached reflection setter.
- Scanned the mod for other direct accesses to private game fields.

### Measurement

The live log showed:

```text
FieldAccessException: CharacterBody._defaultCrosshairPrefab is inaccessible
```

The C# build now has zero warnings and zero errors.

### Conclusion

The reference assembly exposed internal fields that the live game blocks. Public APIs or controlled reflection are required.

### Next step

Restart and verify that character creation completes.

### Doubts

- No game was launched by the assistant.

## Round 9 — ChildLocator private-field crash

### What I changed

- Replaced `ChildLocator.transformPairs` access with `FindChildGameObject`.
- Removed the private case-insensitive helper methods.
- Scanned the remaining game-type member accesses for private fields.

### Measurement

The live log showed:

```text
FieldAccessException: ChildLocator.transformPairs is inaccessible
```

The C# build has zero warnings and zero errors.

### Conclusion

The public ChildLocator lookup methods provide the required hurtbox objects without private-field access.

### Next step

Restart and verify that character creation completes.

### Doubts

- No game was launched by the assistant.

## Round 10 — NetworkStateMachine private-field crash

### What I changed

- Replaced direct `NetworkStateMachine.stateMachines` access with cached reflection helpers.
- Audited the remaining game-type member accesses for private fields.

### Measurement

The live log showed:

```text
FieldAccessException: NetworkStateMachine.stateMachines is inaccessible
```

The C# build has zero warnings and zero errors.

### Conclusion

The live game blocks direct access to the private state-machine array. Controlled reflection is required because no public setter exists.

### Next step

Restart and verify that character creation completes.

### Doubts

- No game was launched by the assistant.

## Round 11 — SkillTransformationController private-field crash

### What I changed

- Removed the private `skillLocator` assignment.
- Confirmed that `SkillTransformationController.Awake` sets the field itself.
- Compared the last working commit with the current source. The private-field lines already existed in `9b3c9dd`.

### Measurement

The live log showed:

```text
FieldAccessException: SkillTransformationController.skillLocator is inaccessible
```

The C# build has zero warnings and zero errors.

### Conclusion

The assignment was redundant. The component's own `Awake` method initializes the field.

The current live game assembly marks several template fields private. The last working source used the same lines, so the likely difference is the game build or assembly accessibility.

### Next step

Restart and verify that character creation completes.

### Doubts

- No game was launched by the assistant.

## Round 12 — ContentPack identifier access crash

### What I changed

- Replaced the internal `ContentPack.identifier` setter with a cached reflection setter for `_identifier`.
- Audited the ContentPack member accesses.

### Measurement

The live log showed:

```text
MethodAccessException: ContentPack.set_identifier(string) is inaccessible
```

The C# build has zero warnings and zero errors.

### Conclusion

The current game makes the identifier setter internal. Controlled reflection is required because no public setter exists.

### Next step

Restart and verify that content loading completes.

### Doubts

- No game was launched by the assistant.

## Round 13 — CharacterBody hidden transform crash

### What I changed

- Replaced `characterBody.transform` with `characterBody.gameObject.transform` in movement and aim code.
- Confirmed that the live `CharacterBody` class hides the inherited `Component.transform` field.

### Measurement

The live log showed repeated errors:

```text
FieldAccessException: CharacterBody.transform is inaccessible
```

The same log confirmed:

```text
Grounded Drogoz model at scale 0.02.
Drogoz audio mode: Wwise.
Registered the Drogoz survivor and skill loadout.
```

The C# build has zero warnings and zero errors.

### Conclusion

Character creation and content loading now complete. The per-frame error stopped movement and aim updates, which also broke animation driving.

### Next step

Restart and verify movement, aim, and animation playback.

### Doubts

- No game was launched by the assistant.

## Round 14 — Shoot animation diagnostics

### What I changed

- Added `DrogozAnimationLogger`.
- Logs every Animator layer state change.
- Logs movement input, local movement, look direction, local look, velocity, grounded state, and Booster state.
- Logs attack-state timers once per second while an attack state is active.
- Added an explicit `Shoot` to `BufferEmpty` reset when Rocket Launcher ends.

### Measurement

The Shoot state has a valid exit-time transition to `BufferEmpty` at `0.9`.

The C# build has zero warnings and zero errors.

### Conclusion

The logger will show whether the state timer advances, whether the layer weight changes, and whether movement or look input stops after the shot.

### Next step

Restart, fire one rocket, and send the new Drogoz animation log lines.

### Doubts

- No game was launched by the assistant.

## Round 15 — Fire Spit access fix and animation warnings

### What I changed

- Replaced the inaccessible `DamageTypeCombo.GenericSecondary` field with the public constructor.
- Added an explicit Fire Spit reset to `BufferEmpty`.
- Changed the animation log to show state names and short state hashes.
- Limited timer reports to active attack states.
- Added a zero-weight `Body` layer with empty Idle and jump states.

### Measurement

The live log showed:

```text
Gesture, Override:835562107 t=0.00
Gesture, Override:-1382219612 t=0.00
Gesture, Override:-1382219612 t=0.12
```

This confirms that Shoot starts and then returns to `BufferEmpty`.

The same log showed:

```text
Animator.GotoState: State could not be found
Invalid Layer Index '-1'
FieldAccessException: DamageTypeCombo.GenericSecondary is inaccessible
```

The C# build has zero warnings and zero errors.

Unity rebuilt the bundle with 78 clips, four renderers, and five layers. The `Body` layer has zero weight. The existing 26 states and 37 transitions stayed the same. Four empty compatibility states were added.

Installed SHA-256 values:

```text
DLL    c9627931c21d87eb8455a294b9b597d3b07cef50c70ace793aca83f6b9d22371
Bundle fcaee5c3c38aeb87d2a7b5bb94fb86b2a0bad81944106e4fe345215025499c11
Bank   397a830c7d6bd35b84eeeddf963310cf82c51090ab701828e6612b13b3b54df2
```

### Conclusion

The Shoot state machine is not stuck. Fire Spit now uses the public damage type constructor. The game's main state now has the `Body` layer it requires, without a visible animation change.

The DLL, bundle, and bank are installed in Gale `modtest`. The release zip passed its file check.

### Next step

Restart and test Fire Spit, reload, Salvo, aim, and Booster. Check the log for the two animation warnings and any new access errors.

### Doubts

- No game was launched by the assistant.

## Round 16 — Override layers hold the last attack pose

### What I changed

- Added `DrogozAnimationLayerController`.
- Sets `FullBody, Override` and `Gesture, Override` to weight zero in `BufferEmpty`.
- Keeps weight one during attack states and during blends.
- Added the component before the logger so the log shows the new weight in the same frame.

### Measurement

The live log contained 82 animation lines. Shoot, Fire Spit, Thrust, Salvo, SalvoAlt, SalvoLast, Booster, and aim states all appeared.

The old warnings and access errors were absent:

```text
Animator.GotoState: 0
Invalid Layer: 0
FieldAccessException: 0
MethodAccessException: 0
```

The state changed back to empty, but both override layers stayed at weight one:

```text
Gesture, Override:Shoot(...) w=1.00
Gesture, Override:BufferEmpty(...) w=1.00
FullBody, Override:BufferEmpty(...) w=1.00
```

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
fe227509961d8980937a188ccd530692912e847bb5a8008eae7d80f0cbeb6413
```

### Conclusion

The state machine exits the attack states. The visible freeze comes from the override layers keeping weight one while their state is empty. Zero weight removes their contribution and lets the Base and Aim layers control the pose.

### Next step

Restart, fire one rocket, finish one Salvo, and confirm that `BufferEmpty` logs with `w=0.00`.

### Doubts

- No game was launched by the assistant.

## Round 17 — Aim reference, Thrust tuning, and Fire Spit impact

### What I changed

- Movement and aim now use `ModelLocator.modelBaseTransform`. This is the transform that turns with the character.
- The animation log now includes the model-base facing yaw.
- Added a Thrust force multiplier with a default of 1.3.
- Each Thrust activation restores 25% of maximum booster fuel.
- Fire Spit resets its lifetime when it settles, so it remains for 5s after ground impact.
- Replaced the empty Fire Spit impact prefab with an 18-particle impact burst.
- Increased the impact effect lifetime to 0.6s.

### Measurement

The old aim code transformed world input through `CharacterBody.gameObject.transform`. `CharacterDirection` rotates `ModelLocator.modelBaseTransform`, not that body root.

The Fire Spit config already had a 5s lifetime. The timer started at launch, so flight time reduced the ground time.

The old `fxDrogozFireSpitImpact.prefab` contained only an empty transform.

Unity rebuilt the bundle with 78 clips and four renderers. The new impact prefab contains a ParticleSystem. The C# build has zero warnings and zero errors.

Installed SHA-256 values:

```text
DLL    4a7fd574edebe83615af06969015d14dc09d1953dbec5ff0ce178438ee45fc3c
Bundle f08e3d7bf34abbf2ad8d713cf06ae55449eeb4ec6845f6c017ab0be1126180bb
Bank   397a830c7d6bd35b84eeeddf963310cf82c51090ab701828e6612b13b3b54df2
```

### Conclusion

The aim and movement directions now use the same facing transform as the character turn controller. Thrust is 30% stronger and restores 25% booster fuel per activation. Fire Spit keeps its full ground lifetime and has a visible impact effect.

### Next step

Install the new DLL and bundle. Restart and test aim, Thrust fuel, and Fire Spit ground impact.

### Doubts

- No game was launched by the assistant.

## Round 18 — Crosshair facing, reload, booster shot, and audio

### What I changed

- Removed the body scale config. The runtime scale is now a fixed constant of 2.0.
- Drogoz now follows the crosshair yaw through `CharacterDirection.moveVector`.
- The Aim layer now controls vertical pitch only.
- Added a Gesture avatar mask. It leaves the spine and launcher under Aim control during shots.
- Added the `booster_fire` clip as `BoosterShoot`. Airborne primary shots use it.
- Added a vanilla-recharge watcher that starts the FullBody reload animation when the magazine reaches zero.
- Added reload playback-rate control so the clip matches the 2.5s recharge.
- Added explicit override resets on Thrust and Fire Spit exits.
- Fire Spit now consumes on the first surface hit. It plays the impact burst and deals no ground damage.
- Removed cloned vanilla projectile start sounds.
- Added close-range Wwise output scaling for impact and explosion sounds.

### Measurement

The old Gesture layer had no mask. Its full-body shoot clip replaced the Aim layer during every shot.

The old magazine component only held the recharge timer. It never started an animation.

The cloned Toolbot projectile kept its vanilla start sound.

Unity rebuilt the bundle with 78 clips, four renderers, and 260 gesture-mask bones. The controller now has `BoosterShoot`, FullBody reload states, and the Gesture mask. The C# build has zero warnings and zero errors.

Installed SHA-256 values:

```text
DLL    863d2047a7f8abdffaf4734e3f35aeff0d95e581c4a9fde24e89694d3a22afb1
Bundle 7e8b78d98a0360330e6fa4caba15b0cccfeb3f65e444208c171427bdf67b2030
Bank   397a830c7d6bd35b84eeeddf963310cf82c51090ab701828e6612b13b3b54df2
```

### Conclusion

Drogoz faces the crosshair directly. The Aim layer can still pitch the launcher during Shoot because the Gesture mask leaves those bones open. Airborne shots use the booster clip. Reload now plays during vanilla recharge. Fire Spit no longer remains on the ground.

### Next step

Install the DLL and bundle. Restart and test crosshair facing, ground and air shots, reload, Thrust exit, Fire Spit impact, and close-range audio.

### Doubts

- No game was launched by the assistant.

## Round 19 — Salvo AOE and falloff

### What I changed

- Added a separate `DrogozSalvoRocketProjectile` prefab clone.
- Set Salvo radius to 9.5m. Rocket Launcher stays at 8m.
- Set Salvo falloff to `QuarterLinear`. Rocket Launcher keeps `HalfLinear`.
- Salvo now fires the new prefab. All other rocket behavior stays shared.

### Measurement

The live `BlastAttack.FalloffModel` enum provides `QuarterLinear`, which drops damage faster than `HalfLinear`.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
b36e1ab6c0c7d5d4c8ddf915d3d111a8fe16a68b497edf3570af06576e2305e3
```

### Conclusion

Salvo now has a slightly larger AOE and worse damage falloff than Rocket Launcher.

### Next step

Install the DLL and compare Rocket Launcher and Salvo at the edge of their AOE.

### Doubts

- No game was launched by the assistant.

## Round 20 — Overview text and Draconic Brand

### What I changed

- Replaced the survivor overview and all five skill descriptions with the requested text.
- Added `PERSONAL_DROGOZ_KEYWORD_DRACONIC_BRAND` to Fire Spit.
- Added the Draconic Brand keyword text and buff name token.
- Replaced the direct vanilla buff reference with a custom Draconic Brand BuffDef.
- Copied the vanilla Soul Branded icon and color to the custom buff.
- Kept the same 30% damage increase, 4s duration, and per-source tracking.
- Updated the README and changelog names.

### Measurement

The custom buff uses `DLC4Content.Buffs.SoulBranded.iconSprite`. The damage hook still checks the mod's buff index, so the gameplay effect is unchanged.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
716a9009f2e679fb8820ad0af4165c15fcf6a84fa7c76447eed2f87200ca14d8
```

### Conclusion

Drogoz now has the requested overview and skill text. Fire Spit shows Draconic Brand in text and uses a keyword entry. The status icon stays the same.

### Next step

Install the DLL and check the survivor select overview, skill descriptions, keyword panel, and debuff icon.

### Doubts

- No game was launched by the assistant.

## Round 21 — Draconic Brand text style

### What I changed

- Fire Spit now names the debuff as `<style=cIsHealth>Draconic Brand</style>`.
- The keyword entry keeps `<style=cKeywordName>Draconic Brand</style>`.

### Measurement

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
9ab920decbb9a836d76f03210436094ff60b609d2c46ab65d48074b5da344c2a
```

### Conclusion

The Fire Spit description uses the health color. The keyword panel keeps the standard keyword style.

### Next step

Restart and check the Fire Spit description and keyword panel.

### Doubts

- No game was launched by the assistant.

## Round 22 — Overview skill summaries

### What I changed

- Added all five `< ! >` skill summaries to Drogoz's main overview.
- Matched Rocket Survivor's `<style=cSub>` overview format.
- Restored the original concise passive and skill descriptions.

### Measurement

Rocket Survivor stores its skill summaries inside `MOFFEIN_ROCKET_BODY_DESCRIPTION` with `<style=cSub>` and `< ! >` separators.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
288712dfa11920529f91e3104d40d57e05d67f71f97480f01bd612bad12e80e2
```

### Conclusion

Drogoz's overview now uses the same layout as Rocket Survivor. The individual passive and skill fields keep their original concise descriptions.

### Next step

Restart and check the full survivor overview.

### Doubts

- No game was launched by the assistant.

## Round 23 — Hard Wwise volume cap

### What I changed

- Added a hard Wwise one-shot cap of 0.25 for close-range impact and explosion sounds.
- Changed the minimum close-range scale from 0.12 to 0.01.
- Added the applied volume scale to the Wwise debug log.

### Measurement

At zero distance, the output scale is 0.01. It rises to the 0.25 cap over 6m for impacts and 8m for explosions. The cap stays at 0.25 beyond that range.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
d4175d43a34b5cb0e155e358f1b7749bdcdadcccc037d50ba9484b59942cd45d
```

### Conclusion

Close explosions can no longer use full Wwise output volume. The log now shows the exact scale used for each one-shot.

### Next step

Install the DLL and test an explosion directly next to Drogoz.

### Doubts

- No game was launched by the assistant.

## Round 24 — Default soundbank volume

### What I changed

- Added `Audio.VolumeScale` with a default of 0.75.
- Applied the default scale to every custom Wwise one-shot.
- Applied the default scale to the Wwise Booster loop.
- Applied the default scale to the Unity audio fallback.
- Kept the game's master and SFX volume settings.

### Measurement

The close explosion cap is now 0.25 x 0.75 = 0.1875. The zero-distance scale is 0.01 x 0.75 = 0.0075. Normal one-shots and the Booster loop use 0.75 before distance attenuation.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
fd8204ff4545b3d94328da64731d6d5c021fc0fd367a17b2d5425839525990c7
```

### Conclusion

Every sound from the Drogoz soundbank is 25% quieter by default. The value remains configurable.

### Next step

Install the DLL and check overall custom audio volume.

### Doubts

- No game was launched by the assistant.

## Round 25 — Camera-facing body and gentler pitch aim

### What I changed

- Added `DrogozCameraFacing`.
- The component sets the model-base yaw directly from the camera aim direction every LateUpdate.
- Added a 6 degree vertical aim dead zone.
- Changed full vertical aim blend from 35 degrees to 70 degrees.
- Reduced aim smoothing speed from 6 to 4.

### Measurement

The old code relied on `CharacterDirection` smoothing. The new component runs after normal Update calls and directly aligns the model base with the crosshair direction.

The old pitch mapping reached full up or down animation at 35 degrees. The new mapping stays neutral inside 6 degrees and reaches full blend at 70 degrees.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
e64f4456f68ca68ab1a381fc34ba78b784cde4cc05daee58460a6622b008e0e4
```

### Conclusion

Drogoz now keeps facing the camera direction like Paladins. Small vertical aim changes no longer trigger the full up or down pose.

### Next step

Install the DLL and test camera-facing movement and small up or down aim changes.

### Doubts

- No game was launched by the assistant.

## Round 26 — Paladins transition rules

### What I changed

- Kept forced camera facing. Side and back input now drives local strafe and back locomotion.
- Thrust now forces the booster animation state while airborne.
- Removed the abrupt Thrust exit reset. The ignition clip now reaches its end and blends out over 0.18s.
- Thrust entry keeps the 0.10s default blend.
- Reload keeps the 0.15s entry blend and now uses a 0.02s exit blend at the exact clip end.
- Shoot and BoosterShoot now reach the exact clip end and use a 0.02s exit blend.
- Booster idle and run transitions use 0.10s. Ground and air transitions use 0.10s. Booster entry uses 0.15s.

### Measurement

The rules match `AltAssets/TRANSITIONS_AND_STATE_FLOW.md`: reload and fire end on the aim pose, so only a 0.02s exit is used. The ignition clip ends far from the booster hover pose, so it uses a 0.18s handoff.

The C# build has zero warnings and zero errors.

### Conclusion

Drogoz keeps camera-facing movement and directional locomotion. Thrust now hands off to booster flight instead of snapping to a ground jump pose. Reload uses the measured Paladins entry and exit timings.

### Next step

Rebuild the Unity bundle, install the DLL and bundle, then test directional movement, Thrust handoff, and reload return.

### Doubts

- No game was launched by the assistant.

## Round 27 — Every active ability uses crossfades

### What I changed

- Replaced instant `PlayAnimation` calls with `PlayCrossfade` for Rocket Launcher, BoosterShoot, Fire Spit, Thrust, Salvo, and SalvoBarrage.
- Set ability entries to 0.10s. Reload entries stay at 0.15s. Salvo shot changes use 0.05s.
- Removed early Shoot, Fire Spit, and Salvo resets so their clips reach the measured end pose.
- Set Fire Spit and melee exits to 0.10s.
- Set Salvo preload, Salvo rockets, and final Salvo exits to 0.02s.

### Measurement

The live `EntityState.PlayAnimation` method uses `Animator.PlayInFixedTime`, which is instant. `PlayCrossfade` uses `Animator.CrossFadeInFixedTime`.

The rebuilt controller has exact-end exits. Fire Spit uses 0.10s. Shoot, reload, and Salvo use 0.02s. Thrust uses 0.18s.

Unity rebuilt 78 clips and four renderers after the generated cache was cleared.

### Conclusion

Every active Drogoz ability now has an entry crossfade and the documented exit timing. Dragon Punch is not implemented, so it has no mod transition yet.

### Next step

Install the DLL and bundle and test all ability entries and exits.

### Doubts

- No game was launched by the assistant.

## Round 28 — Fire Spit VFX and rocket assist

### What I changed

- Raised the minimum Fire Spit explosion effect scale from 2.0 to 2.5.
- Added a debug line when the detonation VFX is spawned.
- Added a 12m rocket-splash detonation assist radius.
- Added a 2.5m flying-rocket proximity detonation assist.
- Fire Spit radius checks now use both collider distance and center distance.

### Measurement

The live log contains `Play_drogoz_firespit_explosion_*` lines. This confirms that detonation runs and reaches the sound and effect code.

The custom explosion prefab contains ParticleSystems and a flash mesh. The vanilla explosion fallback is also configured.

The C# build has zero warnings and zero errors.

Installed SHA-256 values:

```text
DLL    2ca4d4bc79fffe21907d4c708c5feaf88e650cb3df603956f6f1245b37df3cde
Bundle e90991a3a0bdaa29cf44afd14bbf3e03b8a5c525981d8f1f1e7fe72872c92850
Bank   397a830c7d6bd35b84eeeddf963310cf82c51090ab701828e6612b13b3b54df2
```

### Conclusion

The detonation VFX is now larger and has a guaranteed vanilla fallback. Rockets can detonate Fire Spit from a direct near pass or from a generous splash radius.

### Next step

Install the DLL and bundle, then test Fire Spit VFX and rocket detonation assist.

### Doubts

- No game was launched by the assistant.

## Round 29 — Tiled UVs, booster aim, and layer fade

### What I changed

- Changed Drogoz texture wrap mode from Clamp to Repeat.
- Added `Booster.AimPitchOffset` with a default of 0.25.
- Added the booster offset only while the Boosting animation parameter is true.
- Changed override-layer release from an instant weight drop to a 0.18s weight fade.

### Measurement

The integrated FBX SHA-256 is `91787c5f786bd57cafa11af0aa1d73c489eecd9f93976ca2d6c1e42c8cc2dcd7`. It exactly matches `AltAssets/drogoz_unity_ror2.fbx`.

The clean Unity UV audit found:

```text
DrogozBody: 2766 UVs outside 0..1, max X 3.80
DrogozHead: 217 UVs outside 0..1, max X 1.99
Launcher: 15672 UVs outside 0..1, Y range 1..2
Glass: 576 UVs outside 0..1, Y range 1..2
```

Clamp made those coordinates sample the atlas edge. Repeat wraps them back over the atlas.

The live log also showed FullBody Thrust at weight 1.00 followed by BufferEmpty at weight 0.00. The new fade removes that instant drop.

The C# build has zero warnings and zero errors.

### Conclusion

The thigh texture issue came from Unity wrap mode after the clean reimport, not from a different model. Booster aim is raised slightly. Thrust now fades into the booster pose instead of snapping.

### Next step

Rebuild the Unity bundle, install the DLL and bundle, then check the thigh texture, booster aim height, and Thrust handoff.

### Doubts

- No game was launched by the assistant.

## Round 30 — Booster jump delay

### What I changed

- Added `Booster.ActivationDelay` with a default of 0.25 seconds.
- The first jump now sets a release requirement.
- Booster cannot activate until jump is released and pressed again in the air.
- Booster also waits for the activation delay after leaving the ground.

### Measurement

The old Booster code could activate on the same held jump input that left the ground.

The new code tracks the grounded-to-airborne transition, sets `jumpReleaseRequired`, and checks both the release state and the delay.

The C# build has zero warnings and zero errors.

Installed SHA-256 values:

```text
DLL    d196bff9d8eaad997cd981412dacee42458ac390bd434178fb24e8e84333ce9a
Bundle c53e042717771b085ce277b85e1a6464c0e3b51e9ec49586375fcd2d87bcaacf
Bank   397a830c7d6bd35b84eeeddf963310cf82c51090ab701828e6612b13b3b54df2
```

### Conclusion

The first jump now behaves like a normal jump. It does not consume Booster fuel. A fresh air press starts Booster after the short delay.

### Next step

Install the DLL and bundle, then test a ground jump followed by a release and new air press.

### Doubts

- No game was launched by the assistant.

## Round 31 — Jump items become fuel and skills become Agile

### What I changed

- Drogoz now keeps one base jump.
- Feather now adds 25 Booster fuel per stack instead of an extra jump.
- Earthbound Vessel now converts its extra jumps into 25 fuel per jump.
- Fuel capacity and current fuel increase together when these items are picked up.
- Rocket Launcher, Fire Spit, Thrust, and SalvoBarrage now have `cancelSprintingOnActivation = false`.
- Those skills now use `KEYWORD_AGILE`.
- Fire Spit keeps both the Agile keyword and Draconic Brand keyword.
- Normal Salvo stays non-Agile.

### Measurement

Feather uses `RoR2Content.Items.Feather`. Earthbound Vessel uses `DLC4Content.Items.RechargeableJump` and grants 3 extra jumps for the first stack, then 2 more per additional stack.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
43bd01da3efe5fc615a18edbe8b2659dcabc51e38af54631627857cb0218e891
```

### Conclusion

Jump-count items now strengthen Booster instead of changing Drogoz's jump count. Four skills can be used while sprinting and show the Agile keyword.

### Next step

Install the DLL and test Feather, Earthbound Vessel, sprinting with each Agile skill, and normal Salvo while sprinting.

### Doubts

- No game was launched by the assistant.

## Round 32 — Ground-jump Booster delay

### What I changed

- Removed the release-and-repress requirement.
- Removed the configurable activation delay.
- Added a fixed 0.10s delay only when jump starts from the ground.
- If jump stays held, Booster starts after 0.10s.
- If jump is pressed while already airborne, Booster starts instantly.
- Releasing jump clears the ground-jump delay.

### Measurement

The old code set `jumpReleaseRequired` on takeoff and used a 0.25s configurable delay.

The new code sets `boosterDelayUntil = Time.time + 0.10f` only on the grounded-to-airborne transition. Air presses use a zero delay.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
cdd3cb3e80cdeeafea2391a81045b089b91f21dd506c62d2591c9c1d183ecef9
```

### Conclusion

A held ground jump starts Booster after 0.10s. A separate air press starts Booster immediately.

### Next step

Install the DLL and test both input cases.

### Doubts

- No game was launched by the assistant.

## Round 33 — Ground-only Booster recharge and exact timing

### What I changed

- Booster now recharges only while grounded.
- Removed the air refill multiplier.
- Added a 15% fuel lockout after the tank reaches zero.
- Tuned base fuel drain to 31.25 per second.
- Tuned base ground refill to 34.2 per second with the 1.5 ground multiplier.
- Updated the installed modtest config to the new drain and refill values.

### Measurement

Base flight time:

```text
100 / 31.25 = 3.20 seconds
```

Base ground recharge time:

```text
0.75 + 100 / (34.2 x 1.5) = 2.70 seconds
```

The old values gave 3.125 seconds of flight and about 2.42 seconds of ground recharge.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
d8d4866fc9f74c08582d4b92c9af6dd0ba7cec2d1ea96ac09bc69455c38aba88
```

### Conclusion

The base Booster now matches the requested 3.2s flight and 2.7s ground recharge. It does not recharge in the air. After empty, it must reach 15% fuel before restarting.

### Next step

Install the DLL and measure flight and ground recharge in game.

### Doubts

- No game was launched by the assistant.

## Round 34 — Small momentum loss and zero refill delay

### What I changed

- Added `Booster.AirControlMultiplier` with a default of 0.1.
- Booster now keeps 10% of normal motor air control while active.
- Booster still applies its own input-based horizontal acceleration.
- Changed `Booster.FuelRefillDelay` default to 0.
- Kept the refill delay config.
- Updated the installed modtest config to use zero delay.

### Measurement

Booster still uses `inputBank.moveVector` to apply horizontal force at 20m/s², capped at 24m/s. The air-control multiplier only changes the motor's generic air steering.

Base flight time stays:

```text
100 / 31.25 = 3.20 seconds
```

Base ground recharge time is now:

```text
100 / (34.2 x 1.5) = 1.95 seconds
```

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
999c905a7c7b79cc62d0ddf6b8ddb57b50170c58894f37d470e0ad32f8b808c9
```

### Conclusion

Booster keeps directional thrust, loses a small amount of extra momentum, and refills immediately on the ground. The delay remains configurable.

### Next step

Install the DLL and test steering, momentum loss, and immediate ground refill.

### Doubts

- No game was launched by the assistant.

## Round 35 — Equal air and ground refill defaults

### What I changed

- Restored the air refill multiplier config.
- Set both air and ground refill multipliers to 1.0 by default.
- Kept the refill delay at 0 by default.
- Updated the installed modtest config to use 1.0 for both multipliers.

### Measurement

Base flight time stays:

```text
100 / 31.25 = 3.20 seconds
```

Base refill time is now the same in air and on the ground:

```text
100 / (34.2 x 1.0) = 2.92 seconds
```

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
17dc98b63221cb9d70bdb3ff1dfb0118d13b5835626011f9116168457e12ea65
```

### Conclusion

Booster refills at the same default rate in the air and on the ground. Both multipliers remain configurable.

### Next step

Install the DLL and compare air and ground refill times.

### Doubts

- No game was launched by the assistant.

## Round 36 — Directional Booster speed cap

### What I changed

- Replaced total horizontal speed checks with velocity projection along the input direction.
- Booster can add force in a new direction even when total speed is above 24m/s.
- The 24m/s cap now applies only to speed along the current input direction.
- Removed the global horizontal magnitude clamp.
- Kept diagonal and redirected momentum.

### Measurement

The old code compared the full horizontal velocity magnitude with 24m/s. This blocked new-direction force at high total speed.

The new code uses `Vector3.Dot(horizontalVelocity, moveDirection)`. Force is allowed while that directional speed is below 24m/s.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
4383df8445099744e1c5ec0c3843636fa636a33cbb9f5806da128895e2767108
```

### Conclusion

The player can steer, brake, or add a new velocity direction during Booster. Only speed along the active input direction is capped.

### Next step

Install the DLL and test high-speed turns, opposite input, and diagonal flight.

### Doubts

- No game was launched by the assistant.

## Round 37 — Air control only during Booster

### What I changed

- Normal mid-air movement now sets motor air control to zero.
- Booster keeps 10% air control while active.
- Ground movement restores the original air control.
- Disabling the component restores the original air control.

### Measurement

The old code restored normal air control as soon as Booster stopped. That allowed normal mid-air steering and momentum loss.

The new code keeps zero air control for all airborne movement unless Booster is active. Active Booster uses the configured 0.1 multiplier.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
6a8752f67ab8b43a45f1100c6c97e95d9d397f8dc96246f8a876f6512e327d86
```

### Conclusion

Momentum is conserved during normal mid-air movement. Only active Booster adds a small amount of air control and momentum loss.

### Next step

Install the DLL and compare normal jump air control with active Booster air control.

### Doubts

- No game was launched by the assistant.

## Round 38 — Muzzle-origin rocket firing

### What I changed

- Added `DrogozProjectileAim.GetMuzzleAim`.
- Uses `muzzleflash_bn` as the rocket origin.
- Falls back to `r_wep_root_bn`, then to the camera aim origin.
- Raycasts the camera aim ray to find the crosshair target.
- Points the projectile from the muzzle to that target.
- Applied the method to Rocket Launcher and every Salvo rocket.
- Rocket shoot audio now starts at the muzzle.

### Measurement

The method matches EnforcerAlts `BreacherSlug`: muzzle position for origin, camera ray for target, then direction from origin to target.

The Drogoz rig contains `muzzleflash_bn` under the launcher bone hierarchy.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
8d1dd10b336e0f3b34994be37b21aaabdc1c245cb9e3aa5921a5330cef5e119f
```

### Conclusion

Rockets now leave the launcher instead of the character center. The offset no longer changes where the crosshair aims.

### Next step

Install the DLL and test close-range, long-range, aerial, and Salvo shots.

### Doubts

- No game was launched by the assistant.

## Round 39 — Base blend-clip logging

### What I changed

- Added active Base-layer clip names and weights to the animation log.
- Added clip-signature change detection, so directional clip changes create a log line.

### Measurement

The old log showed only the `BoosterFlight` state hash and `MoveX`/`MoveY`. It could not prove whether `booster_l`, `booster_r`, or `booster_bl` was the active child clip.

The new log includes entries such as `BaseClips=booster_run_r(1.00)`.

The C# build has zero warnings and zero errors.

### Conclusion

The next log can directly confirm each directional Booster clip.

### Next step

Install the DLL and fly left, right, and back-left.

### Doubts

- No game was launched by the assistant.

## Round 40 — Delayed muzzle firing and head-origin Fire Spit

### What I changed

- Rocket Launcher now waits 0.12s before firing.
- Fire Spit now waits 0.15s before firing.
- Salvo delays its first rocket by 0.12s.
- Camera aim is read again at fire time.
- Muzzle or head position is read after the animation pose settles.
- Added a wall linecast guard and a behind-player aim guard.
- Fire Spit uses the head bone, not the launcher muzzle.

### Measurement

The first muzzle implementation fired in `OnEnter`. That read the previous animation pose.

The new state code schedules the animation first, waits, then calls the aim helper. Rocket Launcher and Salvo use `muzzleflash_bn`. Fire Spit uses `head`, with a core-position fallback.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
8b46817762e48a72097681ac5d70646f30696c1dee5a3795659b2a92fe0fac60
```

### Conclusion

Rockets spawn from the settled launcher pose. Fire Spit spawns from the settled head pose. Both aim from their origin to the current crosshair target.

### Next step

Install the DLL and test running, aerial, reload-to-fire, wall, and head-origin Fire Spit shots.

### Doubts

- No game was launched by the assistant.

## Round 41 — Upper-body action masks

### What I changed

- Added `DrogozUpperBodyAction.mask`.
- Applied it to the FullBody override layer used by Thrust, SalvoArm, SalvoFull, and reload.
- Changed the Gesture mask to exclude the pelvis and legs.
- Shoot, Fire Spit, Salvo, and melee now leave the Base legs free to walk or fly.

### Measurement

The action mask includes the spine branch, arms, hands, head, wings, and launcher. It excludes the root, pelvis, legs, tail, and pouch branch.

Unity rebuilt 78 clips and four renderers. Both masks contain 260 bone entries.

The live Base-clip log contains `booster_run_bl` 41 times. `booster_run_b` has no sample.

The C# build has zero warnings and zero errors.

### Conclusion

Weapon and reload actions no longer replace the walk or booster leg animation. Back-left booster flight is confirmed active. Pure back booster flight was not observed.

### Next step

Install the DLL and bundle, then test walking while shooting, reloading, and arming Salvo.

### Doubts

- No game was launched by the assistant.

## Round 42 — Booster overspeed drag and configurable logger

### What I changed

- Added `Booster.OverspeedDrag` with a default of 10m/s².
- Active Booster now gently reduces total horizontal speed toward 24m/s.
- Directional acceleration remains available below the cap.
- Added `General.DebugLogging`, default false, matching EnforcerAlts.
- The animation logger now checks this config before writing logs.
- Enabled the logger in the installed modtest config.

### Measurement

The live log showed Booster speeds up to about 48m/s after directional flight. The old cap blocked new acceleration but did not reduce existing speed.

The new drag reduces overspeed by up to 10m/s each second while Booster is active. Setting it to zero restores pure momentum conservation.

The C# build has zero warnings and zero errors.

Installed SHA-256 values:

```text
DLL    fb20040754f36ecbdb46649ba8feaf19d45bec94b5b5074372183739cc69ea4c
Bundle 969f5b56124f9f5e5affbd5325849affcd6307ea43097e26d56264132ef131ac
Bank   397a830c7d6bd35b84eeeddf963310cf82c51090ab701828e6612b13b3b54df2
```

### Conclusion

Holding Booster now settles high speed toward 24m/s instead of preserving all excess speed. Animation logging can be turned on or off without a code change.

### Next step

Install the DLL and bundle, then test Thrust into held Booster and toggle DebugLogging.

### Doubts

- No game was launched by the assistant.

## Round 43 — Speed-scaled Booster drag

### What I changed

- Changed `Booster.OverspeedDrag` to a gentle 1.5m/s² minimum.
- Added `Booster.OverspeedDragMax` with a 12m/s² maximum.
- Drag now scales with the squared overspeed ratio.
- Near 24m/s, drag stays close to the minimum.
- Near 48m/s and above, drag approaches the maximum.

### Measurement

For a 24m/s cap:

```text
25m/s -> about 1.52m/s²
30m/s -> about 1.88m/s²
36m/s -> about 4.50m/s²
48m/s -> 12.00m/s²
```

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
20a1b18faacd407bd4eb5aae4f34de4e7142bc9339a37a8d8b297f5de664cfc8
```

### Conclusion

Booster now removes very little speed just above the cap. The drag becomes stronger only at high overspeed.

### Next step

Install the DLL and test low overspeed and high-speed Booster flight.

### Doubts

- No game was launched by the assistant.

## Round 44 — Gentler minimum drag and explicit high-speed threshold

### What I changed

- Lowered `Booster.OverspeedDrag` from 1.5 to 0.5m/s².
- Added `Booster.OverspeedDragFullSpeed` with a 48m/s default.
- Drag reaches its 12m/s² maximum at 48m/s.
- The curve remains squared, so low overspeed changes very slowly.

### Measurement

For a 24m/s cap and 48m/s full-drag speed:

```text
25m/s -> about 0.51m/s²
30m/s -> about 0.63m/s²
36m/s -> about 2.00m/s²
48m/s -> 12.00m/s²
```

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
b7d04aecb6919d428c85b1b4ad46ea0b856b736a48a3629de8becd6e3d14f6ce
```

### Conclusion

The drag is now very gentle near the cap. High speed is explicitly defined as 48m/s, twice the directional cap.

### Next step

Install the DLL and test low and high overspeed again.

### Doubts

- No game was launched by the assistant.

## Round 45 — Early camera facing and stable directional input

### What I changed

- Camera facing now runs in Update with execution order -100.
- It sets `CharacterDirection.moveVector` to the crosshair direction before normal updates.
- It aligns the model base before locomotion calculations.
- This removes movement-based model oversteer.
- Back input now stays relative to the crosshair instead of drifting into left or right.

### Measurement

The old logger had no `BoosterFlight` sample with `MoveY < -0.85`. That means the back input was being converted into a side direction before the blend tree saw it.

The camera-facing component now runs before `DrogozMainState`, so local movement uses the crosshair-facing rotation.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
79b8f4cd2c0d328dc3a1e0c08eead805ef11b589bd2d52a03a6fa8def7efe472
```

### Conclusion

The model should stay aligned with the crosshair during mouse turns and strafing. Holding S should select `booster_run_b` instead of briefly blending into a side clip.

### Next step

Install the DLL and test fast mouse turns, left and right movement, and held S during Booster.

### Doubts

- No game was launched by the assistant.

## Round 46 — Final camera-facing correction

### What I changed

- Camera facing now runs in both early Update and LateUpdate.
- LateUpdate reapplies the crosshair yaw after CharacterDirection.
- Movement input now uses a quaternion built directly from the crosshair yaw.
- Diagonal and side input no longer depend on the model's temporary rotation.

### Measurement

The early update fixes input calculation. The late update fixes the final visible pose. Using the crosshair quaternion also prevents a one-frame model turn from changing the selected locomotion clip.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
c2f7004073af3265bf2af906668b2d68c71a10218bfe02b9b376effb5ddbfe8c
```

### Conclusion

Forward-left, forward-right, full-right, and back input should remain relative to the crosshair. The model should also stay aligned after all normal updates.

### Next step

Install the DLL and test diagonal movement, fast mouse turns, and held S during Booster.

### Doubts

- No game was launched by the assistant.

## Round 47 — Optional RoR2 facing and Booster tuning

### What I changed

- Added `General.UseRoR2Facing`, default false.
- When enabled, forced camera facing stops.
- Movement input then uses the model's actual facing, like normal RoR2.
- The Aim layer uses local yaw in this mode, so the upper body can still aim at the crosshair.
- Ground-jump Booster delay increased from 0.10s to 0.20s.
- Reaching 15% fuel after empty now clears the jump-release lockout.
- Holding jump can therefore restart Booster without releasing and pressing again.
- Booster lift acceleration lowered from 58.5 to 40m/s².
- Booster horizontal acceleration lowered from 20 to 17m/s².

### Measurement

The old lockout cleared `fuelLockout` at 15% but left `jumpReleaseRequired` true. Held jump could not restart.

The new code clears both flags at the threshold.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
69b5af0af8eea8f445c30358f481ab0862be40833010b842615b0c1a454f2851
```

### Conclusion

The mod keeps crosshair-facing by default. `UseRoR2Facing=true` restores normal movement-facing. Held jump now resumes at 15% fuel. Booster lift and horizontal force are lower.

### Next step

Install the DLL and test held-jump recovery, 0.20s takeoff delay, lower flight force, and the optional RoR2 facing mode.

### Doubts

- No game was launched by the assistant.

## Round 48 — Direct rocket impact and clearer Fire Spit VFX

### What I changed

- Direct rocket contact now detonates Fire Spit and calls the rocket's normal explosion.
- The rocket is deleted after that explosion.
- Rocket splash still detonates Fire Spit with the 20m assist radius.
- Removed the separate flying-rocket proximity assist.
- Lowered Fire Spit hitbox scale from 2.5 to 1.5.
- Increased the custom explosion effect scale to match the 20m AOE.
- Lowered particle and flash alpha for a much more transparent explosion.
- Increased the flash sphere size.

### Measurement

`ProjectileImpactExplosion.Detonate()` runs the normal rocket blast and destroys the rocket. The direct-contact path calls it once and sets the handled flag.

The splash path remains in `HandleExplosion`, so one rocket can damage an enemy and detonate nearby Fire Spit.

The C# build has zero warnings and zero errors.

Installed SHA-256 values:

```text
DLL    93e264851f74e7281bc28e1d99f97f609094df83881560a7b55034d9b7ce1b62
Bundle 2a52756ba72ae248db16919ba07cdac79f3d26f93a9099ae21b8c1d08ab7e559
Bank   397a830c7d6bd35b84eeeddf963310cf82c51090ab701828e6612b13b3b54df2
```

### Conclusion

Direct rocket hits now consume both objects. Rocket splash still triggers Fire Spit. The smaller hitbox reduces accidental direct contacts, and the explosion VFX is larger and clearer.

### Next step

Install the DLL and bundle, then test direct hits, splash combos, VFX size, and transparency.

### Doubts

- No game was launched by the assistant.

## Round 49 — Late crosshair lock and loadout Intro

### What I changed

- Moved camera-facing execution from order -100 to order 100.
- The model yaw is now corrected after normal movement and animation updates.
- Added a final LateUpdate correction.
- Added `DrogozDisplayAnimation`.
- The loadout display now plays Intro on the FullBody layer when enabled.
- The Base layer stays on Idle under the Intro.
- Intro uses the controller's existing exit transition back to BufferEmpty.

### Measurement

The previous early correction could be followed by another movement turn later in the frame. The new late order removes that overwrite window.

The display setup previously forced Idle and disabled the Animator. The new component re-enables it and starts Intro each time the display is enabled.

The C# build has zero warnings and zero errors.

Installed DLL SHA-256:

```text
1551eaa9111aa0e5005ff1a377091f1df0c861dd1449adb7e0e0752078847c0f
```

### Conclusion

Crosshair-facing now applies after movement updates. The loadout preview plays Intro and then idles.

### Next step

Install the DLL and test diagonal facing plus the loadout Intro transition.

### Doubts

- No game was launched by the assistant.


