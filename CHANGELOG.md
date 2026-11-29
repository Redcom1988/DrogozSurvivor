# Changelog

## 0.1.12

- Rocket Launcher radius and explosion VFX scale are now both 6m. The VFX scale is 1:1 with the radius.
- Fire Spit detonation now deals 1200% damage in a 15m radius and uses a smaller hitbox.
- Fire Spit now shows the vanilla omni explosion with a skin-specific gradient flash. Default uses muted orange; Terrormorph uses green. The flash starts first, has a bright center and transparent edges, fades over 0.15 seconds, and is 5% smaller than the omni effect. Terrormorph particles are tighter and can be disabled with `FireSpit -> TerrormorphParticles`.
- Salvo now deals 330% damage per rocket.
- Salvo cooldown now starts when the barrage is released, not when Salvo is activated.
- Combustible knockback is now 1800 for grounded targets and stays 1200 for airborne targets.
- Combustible now shows the Ignite keyword and states that Fire Spit detonations ignite hit enemies.
- Thrust now grants Afterburner for 5 seconds. Afterburner uses the CloakSpeed icon, increases movement speed by 20%, and keeps the 20% Booster fuel-drain reduction.
- Only enemies hit by a Fire Spit detonation now refund 1.5 seconds of Thrust cooldown each.
- Wyrm Jets now uses the description "Booster overall speed and thrust is increased".
- Agile now appears at the start of Rocket Launcher, Fire Spit, Thrust, and Salvo barrage descriptions.
- Booster now shows the Easy Target tag. Airborne player Drogoz gets the Easy Target debuff with the MercExpose icon.
- Fixed flash shader errors when a material does not have `_EmissionColor`.
- Airborne Drogoz now has a subtle configurable target bias. TauntAggroFix is not required.
- The main hurtbox is now centered on the body and head, not the launcher bounds.

- Fixed the alternate FBX scale. Unity imported the armature at 100x, which made the player gigantic.
- Normalized the model prefab to meters before the fixed runtime scale of 2.0.
- Moved all Drogoz sound effects to Wwise and R2API SoundAPI.
- Added 117 Wwise events with 3D attenuation and authored sound levels.
- Wwise audio now follows the game master and SFX volume settings.
- All Drogoz custom audio now uses a default 0.75 volume multiplier. This is 25% quieter.
- Generated the matching Wwise 2023.1.8 bank with version 150.
- Fixed a startup crash caused by internal DamageTypeCombo fields.
- Fixed startup access to the default crosshair and skill family fields.
- Replaced private ChildLocator transform-pair access with public lookup methods.
- Replaced private NetworkStateMachine state-machine access with controlled reflection.
- Removed unnecessary private SkillTransformationController skill-locator assignment.
- Replaced the internal ContentPack identifier setter with controlled reflection.
- Replaced hidden CharacterBody transform access with gameObject.transform.
- Added an animation state logger for movement, look direction, Booster, and layer timers.
- Added an explicit Shoot-to-empty reset when the rocket shot ends.
- Fixed Fire Spit damage type access and added an explicit Fire Spit animation reset.
- Animation logs now show state names, active Base clip names and weights, and attack timers. The logger is controlled by `General -> DebugLogging`.
- Added a silent Body compatibility layer for the game's main-state animation calls.
- Override layers now drop to zero weight in BufferEmpty so attack poses cannot freeze.
- Drogoz now faces the camera direction every frame. Side and back input drives the directional locomotion clips. The Aim layer controls vertical pitch with a 6 degree dead zone and a 70 degree full-blend range.
- The loadout display now plays Intro and then returns to Idle.
- Camera facing now runs late in Update and again in LateUpdate. It also drives CharacterDirection. Movement input is calculated from the crosshair yaw, so diagonal input stays correct.
- Booster aim now gets a +0.25 vertical blend offset so the launcher does not sit lower than normal aim.
- A ground jump waits 0.20s before Booster starts if jump is still held. A new air press starts Booster instantly.
- Holding jump now resumes Booster automatically when fuel reaches 15% after empty.
- Booster lift acceleration is now 40m/s². Horizontal acceleration is now 17m/s².
- `General -> UseRoR2Facing` enables normal Risk of Rain 2 movement-facing. It is off by default.
- Booster base fuel now lasts 3.2 seconds. Default refill takes about 2.92 seconds in both air and on the ground.
- Air and ground refill multipliers now both default to 1.0.
- Booster refill delay now defaults to 0. The config remains available.
- Normal mid-air movement now conserves momentum. Booster keeps 10% air control while active for a slight momentum loss. Ground movement restores normal air control.
- Booster horizontal acceleration now checks speed along the input direction. The player can steer or add force in a new direction even when total speed is above 24m/s.
- Booster now applies a gentle overspeed drag while active. It starts at 0.5m/s² near the cap and rises smoothly to 12m/s² at 48m/s.
- After reaching zero fuel, Booster must recharge to 15% before it can restart.
- Feather and Earthbound Vessel now add Booster fuel instead of extra jumps. Each converted jump adds 25 fuel.
- Rocket Launcher, Fire Spit, Thrust, and the Salvo barrage are Agile. Normal Salvo is not.
- Override layers now fade to zero weight instead of dropping at once. This smooths the Thrust-to-booster handoff.
- Fixed the missing thigh texture. The FBX uses tiled UVs above 1.0, so Unity textures now use Repeat wrap mode.
- Thrust force is now 30% stronger.
- Each Thrust activation restores 25% of maximum booster fuel.
- Fire Spit ground impacts now play a burst and disappear at once, with no damage.
- Fire Spit detonation VFX now has a larger guaranteed flash and a debug spawn line.
- Rocket splash still detonates Fire Spit. A rocket that directly touches Fire Spit now explodes and is deleted.
- A rocket that touches Fire Spit now explodes and is deleted.
- Fire Spit detonation and rocket-splash trigger radii are now 20m.
- Fire Spit hitbox scale is now 1.5.
- Fire Spit explosion VFX is larger and much more transparent.
- Normal reload now plays the full reload animation while vanilla recharge runs. It blends in over 0.15s and out over 0.02s.
- Airborne primary shots now use the booster fire animation.
- Rocket Launcher and Salvo now fire from `muzzleflash_bn` and aim from that origin to the crosshair target, using the EnforcerAlts method.
- Fire Spit now fires from the head bone and aims from that origin to the crosshair target.
- Rocket Launcher waits 0.12s and Fire Spit waits 0.15s before reading the settled pose. Salvo delays its first rocket by 0.12s.
- The Gesture mask lets the Aim layer control the spine and launcher during shots.
- Shoot, reload, and Salvo now use upper-body masks. The Base walk or booster legs keep playing underneath.
- Thrust now blends into booster flight over 0.18s. Fire Spit uses its measured 0.10s exit blend.
- Close-range rocket and Fire Spit impact audio now has a hard Wwise volume cap and a stronger near-character fade.
- Removed the body scale config. The scale is fixed at 2.0.
- Updated Drogoz's overview with the `< ! >` skill summaries in Rocket Survivor style. The individual skill descriptions use the original concise text.
- Renamed the Fire Spit debuff to Draconic Brand and added its skill keyword. The status icon is unchanged.
- Added a Wwise bank version check and a Unity audio fallback.
- Removed all C# build warnings. One targeted suppress remains for a runtime-created projectile ghost.

- Integrated the alternate Paladins Drogoz model and all 78 trimmed animation clips.
- Added separate body, head, launcher, and glass renderers.
- Kept the launcher baked to `r_wep_root_bn`. The build no longer adds a second weapon.
- Replaced the bind-pose idle with the Paladins `idle_com` clip.
- Added Freeform Directional ground and Booster movement blend trees.
- Added masked upper-body aim layers for ground and flight.
- Removed the manual Run-state restart after fixing the imported loops.
- Set Booster horizontal acceleration to 20m/s² and maximum added speed to 24m/s.
- Replaced Fire Spit with a transparent green-yellow amorphous blob on both the live projectile and ghost.
- Added pulsing and rotation to the Fire Spit blob.
- Fixed Fire Spit visual scaling on the live projectile.
- Added nine extracted Paladins explosion variants and the Paladins impact sound.
- Added extracted Paladins Rocket Launcher shoot, impact, and explosion audio.
- Added extracted Paladins Thrust, Salvo arm, and Fire Spit shoot audio.
- Rocket Launcher now uses vanilla stock recharge instead of a custom reload state.
- Smoothed movement direction and corrected forward, side, and diagonal run speeds.
- Booster flight now uses directional animations.
- Added a guaranteed vanilla explosion effect to Fire Spit detonation.
- Added extracted Paladins walking and third-person Booster flight audio.
- Reworked audio to direct 3D one-shots, added load/play logs, and lowered volumes.
- Brightened the HGStandard character materials and reduced specular highlights.
- Normal Salvo now arms the current magazine and waits for Primary.
- Salvo now uses SkillTransformationController overrides like the EnforcerAlts pattern.
- Combustible Burn and knockback now apply only to Fire Spit detonations.
- Increased Fire Spit detonation force and Combustible upward knockback.
- Kept CharacterModel rendering enabled and moved the display prefab into the asset bundle so it does not run startup updates.
- Held vanilla Rocket Launcher recharge until the six-round magazine is empty.
- Added a direct Primary Salvo override field so SubSkillsDisplay can list the transformation.
- Fire Spit can be detonated by rockets or rocket splash before it hits a surface.
- Set Rocket Launcher damage to 480%, Salvo damage to 250%, and Fire Spit detonation damage to 540%.
- Set full reload time to 2.5 seconds and rocket self-damage to 15%.
- Doubled Fire Spit explosion effect scale.
- Fire Spit direct hits now apply Draconic Brand for 4 seconds and increase all incoming damage by 30%.
- Normal Salvo now arms over 1 second. Reign of Terror stays instant.
- Salvo rockets now use a 9.5m AOE with QuarterLinear falloff. Rocket Launcher keeps its 8m HalfLinear AOE.
- Salvo now uses its preload, repeating rocket, and final rocket clips.
- Removed the old custom reload-state path.

## 0.1.11

- Rebuilt the loadout display with a wrapper root and a grounded child model.
- The loadout model no longer depends on its root position to stay on the floor.
- Uses the supplied Champion Drogoz icon for survivor select.
- Uses the supplied Rain of Fire icon for Reign of Terror.
- Added a dedicated root Assets folder for final models, textures, icons, and previews.
- Moved OriginalAsset to Assets/Source/Paladins and updated the source tools.

## 0.1.10

- Increased the Fire Spit model scale from 1.25 to 1.75.
- Added a separate Fire Spit VisualScale setting.

## 0.1.9

- Replaced the rendered portrait with the official Paladins Drogoz thumbnail.
- Added real Paladins Rocket Launcher, Fire Spit, Thrust, and Salvo icons.
- Added real Paladins Combustible, Fusillade, and Wyrm Jets talent icons.
- Reign of Terror uses the Paladins Salvo icon because it is a custom talent.

## 0.1.8

- Locomotion clips now loop, so walking no longer stops after two steps.
- The loadout model now uses the first idle pose.
- The loadout model is grounded to the floor.

## 0.1.7

- Restored controlled Booster horizontal acceleration.
- Booster horizontal acceleration is 18m/s² with a 30m/s cap.
- Booster keeps momentum above the cap without adding more speed.
- Added an expanding Fire Spit blast flash to guarantee a visible explosion.

## 0.1.6

- Slowed Fire Spit from 35m/s to 20m/s.
- Increased Fire Spit detonation radius from 8m to 12m.
- Added a custom Paladins-style Fire Spit explosion effect.
- Increased default Combustible Burn stacks from 1 to 8.
- Increased Drogoz model scale from 1.25 to 1.875.

## 0.1.5

- Booster no longer adds horizontal speed by default.
- Booster only maintains existing horizontal momentum.
- Added hard clamps to prevent Booster speed overshoot.
- Vertical Booster speed remains capped.

## 0.1.4

- Added Wyrm Jets and Reign of Terror to the Talent row.
- Combined all four selectable passives into DrogozMiscComponent.
- Wyrm Jets doubles Booster vertical speed and raises vertical acceleration by 57%.
- Reign of Terror makes Salvo instant, refills 6 rockets, and reduces Salvo cooldown by 5 seconds.
- Reign of Terror transforms Primary into an automatic six-rocket barrage, then starts reload.
- Added a rendered Drogoz portrait for character select and loadouts.
- Restored the RocketSurvivor-style primary rocket and trail.

## 0.1.3

- Booster now preserves horizontal momentum while flying.
- Booster no longer uses the normal walk-speed air-control cap.
- Added Booster horizontal acceleration and maximum added speed settings.
- Existing momentum above the Booster speed setting is kept.

## 0.1.2

- Applied real Paladins body, head, wing, and weapon textures.
- Renamed the head renderer correctly.
- Added a 25% model size increase with a config option.
- Enabled gradual rocket splash falloff by default.
- Enabled gradual Fire Spit detonation falloff by default.
- Kept direct rocket hits at full damage.
- Cleared display body overlays in the loadout screen.
- Ported the real Paladins Fire Spit projectile mesh and texture.
- Disabled Fire Spit gravity by default.
- Enlarged the Fire Spit hitbox by 2.5 times.
- Ported the real Paladins rocket mesh and textures.
- Reduced enemy rocket knockback from 1200 to 600 force.
- Changed Booster to add upward force without replacing velocity.
- Increased Booster lift acceleration by 30%.
- Increased Thrust upward and forward travel.

## 0.1.1

- Added Booster fuel, flight, air refill, and a fuel HUD.
- Added Thrust launch and cooldown refunds.
- Added Fire Spit, Mark, and rocket-triggered detonation.
- Added Salvo with stock consumption and automatic reload.
- Added Combustible and Fusillade talents.
- Added test commands for Thrust refunds and Booster fuel.
- Added R2API Networking for client cooldown refunds.
- Extracted Paladins package values with UE Explorer's UELib.
- Verified 441 raw package values with 0 mismatches.
- Applied the verified Loogie gravity scale of 0.7.
- Added reload recovery after interrupted reloads.
- Fixed Fusillade direct-hit detection and direct-hit AOE resistance.
- Limited rocket self-damage to the blast radius.
- Blocked Salvo when the primary has no ammo.
- Routed Fire Spit direct hits through the normal overlap damage pipeline.
- Fixed the Fire Spit direct-hit box position and gravity scale.
- Added per-source Mark tracking for co-op.
- Added server-side refund message checks.
- Bumped the network protocol version to 0.1.1.

## 0.1.0

- Added the Drogoz survivor shell.
- Added the animated low-poly Drogoz model.
- Added 74 animation clips and a custom AnimatorController.
- Added movement animation driving.
- Added Rocket Launcher with 6 stocks.
- Added 340% rocket damage and 8m splash.
- Added a 1.8-second full reload.
- Added direct-hit splash marking for the future Fusillade talent.
- Added configurable rocket-jump self-knockback.
- Rockets deal 25% self damage by default.
- Added default body and display skins.
- Fixed the loadout skin-row crash.
- Moved the talent row above Primary.
- Split the model into wings, body, and gun renderers.
- Disabled the display Animator to keep the default bind pose.
- Added a neutral unlit placeholder material.
