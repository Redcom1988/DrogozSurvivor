# Changelog

## 0.3.1

- Version 0.3.1.
- Fixed high attack speed. The Rocket Launcher state could end before its fire delay, so no rocket spawned. The fire delay now scales with attack speed and always fits inside the state duration.
- Fixed the same high attack speed case for Fire Spit. Its cast delay now scales with attack speed.
- The shot and reload animation crossfades now shorten with the state duration. Reload playback rate is capped.
- Fixed the Rocket Launcher, Fire Spit, Reload, and EnterReload states on clients. These states now exit on their duration instead of staying active until interrupted.
- Guarded the attack speed math against zero and NaN values.
- Restored the Death animation. The Base layer now has a Death state, and the death guard no longer hides all renderers on death.

## 0.3.0

- Version 0.3.0.
- Enhanced Salvo (Reign of Terror): removed the 400% damage bonus at 20 hits.
- Salvo now supports hold-to-charge for all modes.
- Default Salvo: tap fires now (1x loaded rockets), hold charges up to 2x rockets, release to fire.
- Reign of Terror Enhanced Salvo: tap fires 2x magazine instantly, hold charges up to 4x rockets, release to fire.
- Reign of Terror Enhanced Salvo refills from primary max stock, so it always arms 2x max rockets even when the magazine is low; holding doubles that again.
- Terrormorph weapon: the Maw launcher now uses a dedicated `matDrogozTerrormorphSkin01BWeapon` with the same material setup as the body and head.
- Added config `Skins -> MawLookForAllSkins` (off by default). It applies the Maw material setup (low gloss and emission) to every skin and to the body, head, and launcher.
- Fixed a brief wrong pose (it looked like Thrust) when the reload animation started. The full-body buffer state now uses a real idle pose instead of a null motion that kept the last pose.
- Added a simple Salvo charge bar (above the booster fuel HUD).
- Removed the Reign of Terror cooldown reduction config. Enhanced Salvo hits now refund `0.25s` of Salvo cooldown per hit (`Salvo.ReignHitCooldownRefund`).
- Added config: `Salvo.ChargeMaxTime` (2s), `Salvo.ChargeMaxMultiplier` (2x), `Salvo.ReignMultiplier` (2x; hold can double).
- Salvo arming animation now stretches to the full charge time.
- Salvo arming time for Reign of Terror scales with barrage size (0.25s per extra rocket; 12 -> 24 rockets = 3s).
- Starting a sprint cancels Salvo charging and refunds the Special charge, so the player cannot sprint and charge at the same time.
- Added config: `Salvo.CooldownOnArm` (off by default). When on, the cooldown starts when arming finishes instead of when the barrage ends.
- Config schema version bumped to 0.3.0 (old/missing config will rebuild once).
- In-game model scale set to 5% above normal (`ModelScale` 2.1).
- Fixed rocket/salvo projectile proc setup: set `ProjectileController.procCoefficient` on rocket and salvo projectile prefabs (Maldamba-style prefab proc setup).
- Fusillade lifesteal changed: every other rocket heals for 10% of damage dealt (instead of bottom-half magazine).
- Utility/skill bonus stocks: set `dontAllowPastMaxStocks = false` for created skills (fixes Hardlight-style bonus stocks being blocked).
- Extra jump fuel bonus increased to `+50%` base fuel per extra jump stat (`BoosterFuelPerExtraJump` default 50).

## 0.2.8

- Enhanced Salvo (Reign of Terror): removed the 400% damage bonus at 20 hits.
- Salvo now supports hold-to-charge for all modes.
- Default Salvo: tap fires now (1x loaded rockets), hold charges up to 2x rockets, release to fire.
- Reign of Terror Enhanced Salvo: tap fires 2x magazine instantly, hold charges up to 4x rockets, release to fire.
- Added a simple Salvo charge bar (above the booster fuel HUD).
- Removed Reign of Terror cooldown reduction (config + skill cooldown reduction removed).
- Added config: `Salvo.ChargeMaxTime` (1.5s), `Salvo.ChargeMaxMultiplier` (2x), `Salvo.ReignMultiplier` (2x), `Salvo.ReignOverchargeMaxMultiplier` (4x).
- Config schema version bumped to 0.2.8 (old/missing config will rebuild once).
- In-game model scale set to 5% above normal (`ModelScale` 2.1).
- Fixed rocket/salvo projectile proc setup: set `ProjectileController.procCoefficient` on rocket and salvo projectile prefabs (Maldamba-style prefab proc setup).

## 0.2.7

- Configs now apply live when changed (skill and projectile values refresh on config change).
- Config descriptions now show tags: `[Restart required | Host/Server]`, `[Host/Server | Live]`, `[Local | Live]`.
- Removed `AllowTwoTalents`. Drogoz now uses one Talent row.
- `LoadoutCardsEnabled` is still restart-required, and its UI now waits for startup value (no live popup before restart).
- Loadout UI hook now catches vanilla rebuild errors to avoid hard crashes when old saved loadout data does not match.
- Character select display scale increased to 1.45x.
- In-game model scale increased by 25% (`ModelScale` 2.0 -> 2.5).
- Config now stores `Internal.ConfigVersion`. If missing or different from mod config schema version, config is rebuilt to defaults.
- Removed old base Salvo cooldown-refund text from the Salvo description (base refund was already removed).

## 0.2.6

- Dragon Punch (non-Reign of Terror) now stuns the target for 2 seconds on hit.
- Dragon Punch channel start now creates a no-damage outward knockback shockwave (BootShockwave VFX) to push nearby enemies away.
- Dragon Punch voiceline volume reduced by 15% in Wwise playback.
- Removed Unity audio playback/setup; Drogoz audio now uses Wwise only. Wwise event durations use a hardcoded metadata map, so audio clips are not needed in the asset bundle for playback or destroy timers.
- Skin01A/Skin01B high-res textures are now included in `drogozassetbundle`; loose Skin01A/Skin01B PNG folders removed from the zip to reduce package size. Runtime still falls back to plugin-folder PNGs if present.
- Fire Spit now requires a key press (`mustKeyPress = true`) to prevent accidental double casts when holding the button with extra stocks.
- Combustible tuned to 5 hits over 2.5 seconds, 2 Ignite stacks per hit, 600% total damage.
- Drogoz now has 10 base armor and takes 50% less knockback from enemy hits by default.

## 0.2.4

- Combustible now reduces Fire Spit detonation damage to 900% and adds successive hits for 540% total damage while Igniting enemies.

## 0.2.3

- Loadout Cards: 4 slots, 12 points total, max rank 5 per card. Old saves are migrated/clamped when possible.

## 0.2.2

- Combustible Fire Spit now deals 3 quick hits in succession instead of a single burn burst, applying 3 Ignite stacks per hit (9 total) with the same proc coefficient. Each hit also procs Thrust cooldown refund.
- Fusillade now grants 10% lifesteal on rockets fired from the bottom half of the magazine.
- Wyrm Jets airborne Heat Shielding increased to 33% damage reduction.
- Ironclad now grants 20% damage reduction in addition to crowd-control immunity. Removed Heat Shielding from Dragon Punch channeling and removed the Heat Shielding keyword from Dragon Punch.
- Enhanced Dragon Punch (Reign of Terror): kill cooldown refund is 4s; kill duration bonus is 1.25s with 75% effectiveness per subsequent kill. Ironclad grants 33% damage reduction during Enhanced Dragon Punch.
- Enhanced Salvo (Reign of Terror): cooldown reduction is 10s; each Salvo hit reduces its own cooldown, 20 hits fully reset Salvo and boost Salvo rocket damage to 400%.
- Removed base Salvo hit cooldown refund. Spitfire loadout card now refunds 0.75s per hit (cap 12s per barrage).
- Updated Combustible/Fire Spit descriptions.

## 0.2.1

- Renamed skin01a `DrogozTerrormorph` to `DrogozDreadhunter`. Added `DrogozDreadhunterAchievement`, `SKIN_DREADHUNTER`, `DreadhunterUnlockable`, and `Skins.DrogozSurvivor.Dreadhunter`. This corrects the 0.2.0 Terrormorph naming.
- Added `DrogozTerrormorph` as the skin01b recolor. It reuses the `mdlDrogozTerrormorph` mesh/skeleton (same as Dreadhunter), including the Maw mesh and glass disabled. Body/head/weapon use skin01b materials. `SKIN_TERRORMORPH`.
- Dreadhunter and Terrormorph can use high-res runtime textures from `<plugin>/DrogozSurvivor/Skin01A/` and `<plugin>/DrogozSurvivor/Skin01B/` when bundle textures are low-res or missing. Skin01b also falls back to runtime materials if `matDrogozTerrormorphSkin01BBody/Head/Weapon` are missing from the bundle.
- Added high-res skin texture files in package (extracted with `UEViewer_hirez`, Smite mode, `MergedFileIndexCache`): Skin01A body/head/weapon and Skin01B body/head/weapon diff/spc PNGs.
- Updated skin icons: Dreadhunter uses green/dark green/gray/dark gray; Terrormorph uses the previous red/dark red/gray/dark gray palette.
- Added Terrormorph skin01b to the character select display model.
- Added Dragon Punch ultimate voice hook. `DrogozSounds.PlayDragonPunchVoice` plays `Play_ultvoiceline_default` for default skin and `Play_ultvoiceline_terrormorph` for Dreadhunter/Terrormorph (skin index >= 1) on `DragonPunch.OnEnter`. No `RoR2.VoiceBase`.
- Updated `DrogozSoundbank.bnk` with `DrogozVoice` events (`Play_ultvoiceline_default`, `Play_ultvoiceline_terrormorph`). Wwise 2023.1.8.8601, BKHD v150.
- Fixed Terrormorph skin01b runtime texture loading. `LoadTextureFromPluginFolder` now also checks `DrogozSurvivorPlugin.instance.Info.Location` and `BepInEx.Paths.PluginPath` known Drogoz folders, so Skin01B PNGs load even when `Assembly.Location` is not the plugin folder.
- Fixed Dragon Punch voiceline playback. Voicelines are Wwise events in `DrogozSoundbank.bnk`; code now plays them by event name when needed. Audio playback default is now Unity `AudioClip` first, with Wwise as fallback. Voiceline wavs were added to `drogozassetbundle` for AudioClip fallback.
- Rebuilt `drogozassetbundle` to include Skin01B body/head materials, Skin01B textures, and voiceline wavs (`ultvoiceline_default.wav`, `ultvoiceline_terrormorph.wav`).
- Tuned Dreadhunter/Terrormorph skin materials: always clone skin materials, darken Terrormorph emission to `0.2x` while keeping emission map, add Hopoo emission/rim property handling, improve runtime texture filtering/sRGB, and add a small color sharpness boost.
- Reworked Loadout Cards to quality-over-quantity: 4 slots, 16 points, max rank 4 (was 5/15/5). Old 5-slot saves are migrated when possible; invalid old saves are cleared.
- Buffed all loadout cards for higher impact. Highlights: Survival gives 10% DR for 8s per rank; Emergency Flare heals 6% max health per rank; Lung Capacity heals 3% per hit (20% cap); Bask heals 3%/20% Salvo and 4%/20% Dragon Punch per rank; Scent Trail refunds 0.6s per hit (8s cap, 4s cooldown); Hot Swap 10% per rank with up to 10 extra Salvo rockets; Concussive Round 12% per rank, 1.0s stun, 3s cooldown; Adrenaline triggers below 40% for 15% speed per rank for 4s (6s cooldown).
- Checked card healing paths: Emergency Flare, Lung Capacity, Bask, and Dragon Punch heals run on server/authority paths; `DrogozHealOverTime` heals on `NetworkServer.active`. No missing heal application found in code; amounts were increased because they felt too small.

## 0.2.0

- Thrust now uses its own state machine. It can be used during reloading, firing, Fire Spit, Salvo, and Booster without interrupting them. It cannot start while Dragon Punch is channeling or ongoing.
- Thrust redirect turn angle default raised from 75 to 135 degrees.
- Interrupted reloads now finish if the recharge is at least 90% done, instead of resetting from 0. New `RocketLauncher` config `ReloadCancelGrace`.
- Rocket direct-hit detection now uses a short sphere cast along the rocket path. Small targets no longer fall back to ground splash when the ground collider is hit first. New `RocketLauncher` config `DirectHitAssistRadius`.
- Dragon Punch damage reduction now applies while channeling, using the same `WyrmJets -> AirDamageReduction` value (15% by default).
- Added a survivor unlock achievement, `Dragon Rocketman`. Reach stage 3 to unlock Drogoz.
- Added a Terrormorph skin unlock achievement, `Apex Predator`. Complete a run as Drogoz on Monsoon or higher, or on Eclipse. It needs the Drogoz unlock first.
- Dragon Punch impact now has hit stop and camera shake. New configs: `DragonPunchImpactHitStop`, `DragonPunchImpactShakeAmplitude`, `DragonPunchImpactShakeDuration`, `DragonPunchImpactShakeRadius`.
- Added a direct-hit hitmarker sound for the owner when a Rocket Launcher or Salvo rocket hits a target directly. New config: `RocketLauncher -> DirectHitHitmarker` (default true).
- Tightened rocket direct-hit assist. Path assist radius default is now 0.15m (capped at 0.35m), and path-assist direct hits require the blast hit point to be close to the explosion.
- Added AI Drogoz support. The Vengeance/doppelganger master now uses custom AI drivers for Rocket Launcher, Fire Spit, Thrust, Salvo, Dragon Punch, chase, and aim. Dragon Punch AI triggers when the target is at or below 50% health in range. Added simple projectile lead for AI aim.
- Made Rocket Launcher and Fire Spit more snappy. After the shot fires, other skills can interrupt them earlier. Rocket Launcher still keeps its fire-rate gate so it cannot fire faster than `RocketFireInterval`. Salvo and Dragon Punch stay non-interruptible.
- Rocket shoot and reload animations are lower priority than Fire Spit. Reload animation is deferred while important full-body animations (Thrust, Salvo arm, Dragon Punch) are active, and reload progress can continue during Dragon Punch.
- Thrust and Dragon Punch suppress `Gesture, Override` and `Aim` while active to reduce other animation influence. Thrust is still limited by the current `FullBody, Override` upper-body mask in the built controller; a true full-body visual override needs a Unity controller/bundle rebuild.
- Sitting Duck aggro is now channel-only. It stops when the punch flight starts.
- Dragon Punch now applies its 8000% damage first, then executes if the target is at or below `DragonPunchExecuteThreshold` after the hit. This matches vanilla execute timing.
- Dragon Punch execute is a zero-proc follow-up, so it does not double item procs. `ImmuneToExecutes` still blocks it.
- Dragon Punch critical hits now stay critical in multiplayer.
- `manifest.json` now links the GitHub repository.

## 0.1.40

- Reworked Drogoz death to the standard RoR2 death flow, matching RocketSurvivor. Removed the custom `DrogozDeathState`. `GenericCharacterDeath` with `shouldAutoDestroy=true`. No manual model or equipment disabling.
- Added `DrogozModelRestorer`. On `CharacterBody.onBodyAwakeGlobal`, restores `mdlDrogoz`, `CharacterModel`, renderers, animator, `invisibilityCount=0`, and `MainHurtbox`. Uses `body.gameObject.transform`, not `body.transform`. Never throws in `CharacterBody.Awake`. Fixes `FieldAccessException`, `KeyNotFoundException`, post-death camera NRE, equipment use while dead, invisible-after-revive, and `TeammateRevival` setup failure.
- Added `DrogozCharacterModelGuard` on `mdlDrogoz`. On `OnDisable`/`OnDestroy`/`LateUpdate` when body not alive, disables `CharacterModel`, clears private `hurtBoxInfos`, disables renderers. Fixes `CharacterModel.GetNearestHurtBoxDistance` NRE spam from `SceneCamera.OnPreRender`.
- Dragon Punch damage is now server-authoritative. On a client, the hit is sent to the server as `SyncDragonPunchDamage`; the server applies `TakeDamage`. Fixes `[Server] TakeDamage called on client` in multiplayer.

## 0.1.38

- SubSkillsDisplay no longer lists the internal Cancel Dragon Punch skill as an extra Salvo skill.
- Dragon Punch hit detection now skips friendly hurtboxes. The normal punch no longer ends on an ally with no damage.
- Dragon Punch ignores hurtboxes without a CharacterBody (props) and uses at least 1 base damage, so it cannot end on a prop or deal zero damage.
- Normal Dragon Punch now uses the same damage helper as the Reign ram. It still ends after one hit.
- Added an Abilities debug line for Dragon Punch damage.

## 0.1.37

- Fixed post-death camera NullReferenceException spam and equipment use while dead.

## 0.1.36

- Added Dragon Punch as an alternate Special: 2s channel, 4s flight, 35 m/s speed, 8000% base damage, executes below 35% health, cancel/timeout refunds 30% cooldown.
- Added Sitting Duck during Dragon Punch: enemies strongly retarget Drogoz while channeling or flying.
- Reign of Terror now adapts to the equipped Special: Salvo keeps its old behavior; Dragon Punch becomes a 3000% base-damage cone blast with no execute and full cooldown reset on kill.
- Added Dragon Punch/Sitting Duck config entries and embedded buff icons (`sittingduck.png`, `easytarget.png`, `ccimmune.png`, `dragonpunch.png`).
- Fixed Dragon Punch cooldown/refund reset to use `GetFinalRechargeInterval()`.
- Dragon Punch now uses a forward flight loop animation.
- Wired Dragon Punch audio hooks: launch on channel, loop during flight, impact on hit, shutdown on cancel/timeout. Added Wwise missing-event fallback to Unity audio.
- Dragon Punch flight now uses `ability_01_aim_*` aim blend on FullBody Override so aiming works during the punch.
- Dragon Punch cancel now also checks direct Special input and no longer uses a cancel override that can interrupt the punch state.
- Dragon Punch now enables thruster VFX for the full ability duration.
- Removed Dragon Punch runtime skill override swapping that caused the base Special to restock immediately after the punch. Reign of Terror cone now spawns visible blast VFX.
- Dragon Punch now grants <style=cIsUtility>Ironclad</style> (CC immunity) and shows a gold shield overlay while Ironclad is active.
- Easy Target and Sitting Duck now use only their embedded debuff icons (`easytargetdebuff.png`, `sittingduckdebuff.png`) with no fallback.
- Fixed Easy Target / Sitting Duck icons being tinted by their buff color. Both buff colors are now white, so the blue Easy Target icon and red Sitting Duck icon show their true colors.
- Dragon Punch cancel is locked during channel and for 0.5s after channeling (`DragonPunchCancelLockout`, default 0.5).
- Dragon Punch now force-updates aim during channel/flight and disables the Aim layer while active to avoid aim-lock/double-aim issues. Added Abilities debug logs for Dragon Punch aim.
- Rebuilt the asset bundle with the Dragon Punch aim blend tree. Reign of Terror Dragon Punch cone is now 75° / 10m, spawns larger explosion VFX, and each kill reduces Dragon Punch cooldown by 10s (no full reset).
- Dragon Punch cooldown now starts only after the punch ends (hit, cancel, or timeout) via `beginSkillCooldownOnSkillEnd`.
- Dragon Punch now turns the model toward the aim direction during channel and flight.
- Dragon Punch flight now plays a full-body `ability_01_moving` base layer, with the `ability_01_aim_*` poses blended on the upper body.
- SubSkillsDisplay now shows the Primary-to-Salvo Barrage transformation only when Salvo is the selected Special.
- Reign of Terror Dragon Punch is now a ram: it no longer ends on hit. Base flight is 6s, and each kill adds 1s with 0.5 diminishing returns.
- Reign ram hits stop the punch for 0.05s on impact. The same enemy can be hit again after 0.5s, so bosses can be hit multiple times.
- Reign ram damage starts at 2200% and grows 15% per hit, up to 3x. Each hit spawns the normal Dragon Punch impact explosion. Only kills refund cooldown (3s each).
- Reign ram starts at 0.75x speed and speeds up with each hit, using the same 15% growth as damage, capped at 1.5x base speed.
- Reign ram hit radius grows with each hit, up to 2.5x base radius, and the impact explosion scales with it.
- Dragon Punch flight now uses a full-body `ability_01_aim_*` layer. All other aim layers and the moving base are off during the punch, so the full-body aim pose drives the model.
- Reign of Terror now uses a generic description and two keywords: `Enhanced Salvo` and `Enhanced Dragon Punch`. Removed the conditional description hook that showed the wrong text in character select.
- Salvo loadout cards now have Dragon Punch effects: Spitfire grants movement speed after Dragon Punch ends, Bask heals per Dragon Punch kill, and Hyper Boost grants damage reduction while channeling.
- Dragon Punch flight now uses the Aim layer for vertical aim (`ability_01_aim_*`) over the `ability_01_moving` base.
- Added the missing `Sitting Duck` buff name token. Easy Target uses the blue icon; Sitting Duck uses the red icon.
- Dragon Punch impact and Reign cone now use the visible Omni explosion VFX instead of the mostly-hidden custom flash.
- Normal Dragon Punch impact now spawns a small single explosion (scale 1.8). Reign of Terror uses only the cone blast.
- Reign cone VFX now fills the actual cone area: 4 radial rows and 5 lateral explosions per row, out to the configured range and angle.

## 0.1.35

- Attack speed now improves Rocket Launcher recharge speed. It also affects Rocket Launcher reload animation and auto reload timing.
- Updated Rocket Launcher descriptions to use actual config values.
- Reduced vanilla airborne speed dampening by another 50%, then 10% more. Normal air control is 0.036; Booster air control is 0.054. Movement-speed bonuses reduce the remaining dampening further.
- Increased base Salvo cooldown refund and cap by 50%: 0.225s per hit and 4.5s per barrage.
- Death animation now plays fully and fades the model before cleanup.
- Fixed a body-root relative `MainHurtbox` so shield bubbles and effects no longer lag behind or beside Drogoz.

## 0.1.34

- Partial magazines auto reload after `RocketLauncher -> AutoReloadDelay` (1.5s without shooting). Auto reload uses vanilla `GenericSkill` recharge. Primary, Fire Spit, Salvo, and Salvo barrage can interrupt it. If interrupted with ammo remaining, it stops and waits for the next auto-reload timer.
- Wyrm Jets keeps its talent icon. A separate airborne Heat Shielding buff uses `thermalshielding.png`. It provides 15% damage reduction while airborne.
- Fire Spit detonation damage is toned down to 1500%.
- Salvo proc coefficient is 0.5 for splash hits and 0.65 for direct hits.

## 0.1.32

- Fire Spit direct hit damage increased from 60% to 120%.
- Fire Spit detonation damage increased from 1200% to 1800%.
- Salvo damage increased from 330% to 350% per rocket.
- Base Salvo cooldown refund: every Salvo hit reduces cooldown by 0.15s, capped at 3s per barrage. This is separate from, and adds to, Spitfire.
- Wyrm Jets now gives 15% damage reduction while airborne. `WyrmJets -> AirDamageReduction` controls it and uses `Assets/Icons/thermalshielding.png`, embedded in the DLL.

## 0.1.31

- Added death-state debug logs. After the death clip, the mod hides every model renderer, disables `CharacterModel`, and cleans up the body.

## 0.1.30

- Set normal airborne air control directly to 0.08 and Booster air control directly to 0.12. The original value is restored on landing.

## 0.1.29

- Separated airborne control. Normal airborne air control is 0.08. Booster air control is 0.12. `Booster -> NormalAirControlMultiplier` and `Booster -> AirControlMultiplier` control them.

## 0.1.28

- Removed the inaccessible `CharacterBody.OnModelChanged` call. `overrideCoreTransform` remains set.
- Removed known-bad MercExpose `.tif` and addressables fallback attempts. Easy Target uses the bundled PNG first where available and otherwise uses `drogozassetbundle:texBuffMercExposeIcon`.

## 0.1.27

- Restored 0.12 airborne air control. Added `Booster -> AirControlMultiplier`, defaulting to 0.12.
- Raised custom audio output. `Audio -> VolumeScale` defaults to 1.0. Louder Wwise close-range behavior uses 0.12-0.5 scaling.
- Moved Drogoz camera 1m farther back with `cameraParamsDepth = -11`.
- Added Drogoz death animation, a dedicated death state, stopped death animation drivers, and preserved body preservation before destruction.
- Reduced host-side cost. Local-only debug animation logging, early-outs, no allocations before reports, soundbank fallback, cached audio volume, cached projectile aim bones, throttled rocket-to-spit checks, and safer air-aggro checks.
- Added fallback for flat Aryax soundbank installs.
- Added Ignition Tank support through vanilla `StrengthenBurnUtils.CheckDotForUpgrade`.
- Backup Magazine can now add Fire Spit stocks.
- Lysate Cell can now add Special stocks and reduce Primary reload time by 33%.
- Changed Thrust to redirect existing horizontal momentum toward the crosshair while preserving speed. Added `Thrust -> RedirectMaxTurnAngle`, default 75 degrees.
- Changed Fusillade to make direct Rocket Launcher and Salvo hits critical hits instead of adding 25% damage.
- Fire Spit detonation now logs and uses actual firing damage to recover the base for 1200% detonation damage.
- Fixed barrier and shield alignment. Model scaling, `MainHurtbox`, inherited collider scale, `coreTransform`, renderer overlays, and renderer bounds are now aligned.

## 0.1.26

- Replaced the package icon with the Drogoz portrait and resized it to the Thunderstore limit of 256x256.
- Added `THIRD_PARTY_NOTICES.md` as a separate ZIP document. The README now links to it instead of repeating the notice text.

## 0.1.25

- Loadout Cards are now disabled by default. The card row is hidden and all card effects are off until `General -> LoadoutCardsEnabled` is set to true.
- Afterburner now uses the custom `afterburner.png` buff icon.
- Draconic Brand now uses the custom `draconicbrand.png` status icon.

## 0.1.24

- Fixed the Afterburner buff icon. It now loads the CloakSpeed icon with Addressables and Legacy Resources fallbacks, plus an embedded copy.
- Fixed Draconic Brand status icon. It now uses the vanilla MalignantAttraction buff, which is the current internal name for the Soul Branded status effect. A bundled card-icon fallback is used only if the vanilla buff is unavailable.
- Added buff-icon source and hasIcon debug logs for Afterburner and Draconic Brand.

## 0.1.23

- Lowered the base Booster horizontal speed cap from 26m/s to 20m/s. Sprint now raises it to about 22.3m/s with 25% movement-speed scaling.

## 0.1.22

- Body movement-speed bonuses now affect the Booster cap at 25% effectiveness. Sprint raises the 26m/s base cap to about 28.9m/s. Wyrm Jets keeps its full effect.
- Fixed the internal BepInEx plugin version label. It now matches the release version.
- Added body move speed, base move speed, air control, and card control values to Booster debug logs.

## 0.1.21

- Lowered Booster maximum horizontal speed from 30m/s to 26m/s.
- Increased overspeed drag above the old default: 0.75-15m/s², with full drag at 45m/s.
- Lowered the above-cap turn assist from 120 degrees per second to 30 degrees per second. Speed-neutral strafing remains active.

## 0.1.20

- Added speed-neutral Booster strafing at and above the horizontal speed cap. Side input now adds lateral velocity without raising total speed. The turn assist remains active.
- Altitude now boosts both custom strafing and steering by 5% per rank.

## 0.1.19

- Booster acceleration now uses a total-speed budget. Mixing directional inputs can no longer add speed above the cap. Existing momentum above the cap is still preserved and reduced only by overspeed drag.

## 0.1.18

- Booster horizontal acceleration now caps speed along the current input direction instead of capping the whole velocity vector. Repeated taps cannot add unlimited speed in one direction, and other momentum is preserved.

## 0.1.17

- Rocket Jump now adds 15% self-knockback per rank. Propel now adds 10% Thrust force per rank.
- Default rocket self-knockback increased by 20%, from 600 to 720.
- Spitfire now refunds 0.2s of Salvo cooldown per rank per unique enemy hit.
- Expanded Blast now adds 0.7m per rank. Hot Swap now has a 6% chance per rank.
- Scent Trail now caps refunds at 5s per detonation and has a 6 second cooldown.
- Adrenaline now gives 10% movement speed per rank. Its description now states the 10 second cooldown in parentheses.
- Concussive Round now has a 5 second cooldown between successful stuns.
- Disabled vanilla air control for all airborne time. It no longer pulls Drogoz toward walk speed. Booster uses custom acceleration and steering instead.
- Altitude now adds 5% custom Booster steering per rank.
- Restored overspeed drag at 75% of its original strength: 0.375-9m/s², with full drag at 48m/s. The Booster speed cap remains 30m/s.

## 0.1.16

- Fixed infinite Primary ammo after the reload-interrupt change. Recharge now uses a safe cooldown block while ammo remains and starts only when the magazine is empty.
- Kept the Primary recharge bar hidden while ammo remains.
- Raised the Booster horizontal speed cap from 24m/s to 30m/s.
- Reduced Booster overspeed drag from 0.5-12m/s² to 0.15-3m/s². Full drag now starts at 55m/s.

## 0.1.15

- Easy Target now stays active during all airborne time and is removed on landing.
- Easy Target now respects target distance. A much closer teammate keeps priority, and the switch chance falls as Drogoz gets farther away.
- The Loadout Cards row uses the short label and sits directly below the talent row.
- A loadout is valid only when all five slots are filled and exactly 15 points are used.
- Close cancels without saving. Save appears only for a valid loadout. Status text shows the missing card and point counts.
- The card picker uses the stable loadout canvas, shows 16 cards in two rows of eight, and keeps the grid inside the panel.
- Equipped slot buttons are larger. Empty gray frames, overlapping labels, and wrong rank-button text are fixed.
- Easy Target now also applies on the owning client, so its HUD icon appears reliably. It still uses the MercExpose icon, with an Addressables fallback for `texBuffMercExposeIcon`.
- Fixed card loadout timing. Ranks now initialize on the first valid player-body update, not only on body awake.
- Survival and Bask now use their loadout-card art as buff icons.
- Fixed card loadout persistence. Saves now write to the BepInEx config directory instead of trying to overwrite `BepInEx.cfg`.
- Added tagged debug logs under the `Debug` config section: Abilities, Buffs, Loadouts, Networking, Animation, Talents, Booster, Audio, and Vfx.
- Added `drogoz_test_cards`. It tests every selected card in one command and restores health, fuel, ammo, and cooldowns afterward.
- Rocket Launcher, Fire Spit, and Salvo can now interrupt reload. Reload progress stops and restarts after the ability. Thrust and Booster do not interrupt reload.
- Fixed the primary recharge bar appearing on weapon use while ammo remains. Recharge now stays disabled until the magazine is empty.
- Fixed flash shader errors when a material does not have `_EmissionColor`.

## 0.1.14

- Added a custom five-slot loadout-card picker with a 15-point limit and card ranks up to 5.
- Added 16 real card icons. Talent icons are excluded.
- The loadout row shows only selected cards and their ranks.
- Added card tooltips, point displays, rank controls, mouse support, and basic controller navigation.

## 0.1.13

- Added 16 non-damage cards across Rocket Launcher, Fire Spit, Thrust, Salvo, and Booster. Fire Spit Reach is now named Expanded Blast. Overdrive is replaced by direct-hit Concussive Round. Altitude and Fuel Tank art are swapped, and Fuel Tank becomes the low-health Adrenaline speed card.
- Fire Spit cards separate direct-hit effects from detonation effects. Lasting Brand extends Draconic Brand duration on direct Fire Spit hits.
- Hot Swap can refund Primary ammo on rocket hits. During Salvo, refunded rockets join the barrage, up to 6 extra rockets. Failed attempts now build toward a guaranteed refund. Salvo tracks in-flight rockets and waits up to 4 seconds for refunds.
- Draconic Brand now uses the vanilla Soul Branded buff, so enemies show the correct status icon.
- Card loadouts save in `com.Personal.DrogozSurvivor.cards.json` and sync to the server per player.
- Added `General -> LoadoutCardsEnabled`. Set it to false to hide the card row and disable all card effects.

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
- Booster now shows the Easy Target keyword. Airborne player Drogoz gets the Easy Target debuff with the MercExpose icon.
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
