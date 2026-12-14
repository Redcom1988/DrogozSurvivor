# Drogoz Survivor

A work-in-progress fan port of Drogoz from Paladins to Risk of Rain 2. It adds Rocket Launcher, Fire Spit, Thrust, Booster, Salvo, Dragon Punch, two alternate skins, four talents, loadout cards, and Paladins audio.

Dragon Punch is an alternate Special. It channels, then flies at a target. It stuns for 2 seconds, grants Ironclad (20% damage reduction and crowd control immunity), and executes low-health targets. Sitting Duck pulls enemy aggro while you channel. Reign of Terror turns it into a ram.

Third-party asset notices and license information are in `THIRD_PARTY_NOTICES.md`.

## Preview

![Drogoz preview 1](https://i.imgur.com/W1VhDxe.png)
![Drogoz preview 2](https://i.imgur.com/s4nrWxx.png)
![Drogoz preview 3](https://i.imgur.com/duSydpv.png)

## Requirements

- Risk of Rain 2
- BepInEx
- R2API Core
- R2API Prefab
- R2API Language
- R2API DamageType
- R2API RecalculateStats
- R2API Networking
- R2API Sound

All players in a network session must use the same mod version.

## Current content

- **Version 0.3.1.**
- **Skins.** `DrogozDefault`. `DrogozDreadhunter` (skin01a, renamed from Terrormorph). `DrogozTerrormorph` (skin01b recolor, reuses Dreadhunter mesh/Maw). Skin01b can load materials from the bundle or runtime textures from `<plugin>/DrogozSurvivor/Skin01B/`.
- **Base kit.** 10 armor by default. Enemy knockback on Drogoz is reduced by 50%.
- Animated Paladins Drogoz model with 78 animation clips and the baked rocket launcher.
- In-game model scale is 2.1. Character-select display scale is 1.45.
- Real Paladins body, head, wing, and weapon textures.
- Fire Spit uses a transparent green-yellow amorphous blob with a pulsing and rotating visual.
- Fire Spit uses extracted Paladins shoot, explosion, and impact audio.
- Rocket Launcher uses extracted Paladins shoot, impact, and explosion audio.
- Thrust and Salvo use extracted Paladins audio.
- All Drogoz sound effects use a Wwise soundbank and follow the game master and SFX volume settings.
- **Dragon Punch voice.** `DrogozSoundbank`. `DrogozVoice`. `Play_ultvoiceline_default` for default skin, `Play_ultvoiceline_terrormorph` for Dreadhunter/Terrormorph. `DragonPunch.OnEnter`. `<plugin>\SoundBanks\DrogozSoundbank.bnk`. No `RoR2.VoiceBase`.
- Walking uses Paladins footstep sounds. Booster uses the Paladins third-person flying loop.
- Primary rockets use the RocketSurvivor-style rocket and trail.
- The supplied official Paladins Drogoz thumbnail is used in character select and loadouts.
- Real Paladins skill and talent icons are used.
- Reign of Terror uses the supplied Paladins Rain of Fire talent icon.
- The model has separate body, head, launcher, and glass renderers.
- The Death animation plays on death.
- The loadout display uses the first idle pose and is grounded to the floor.
- Rocket Launcher with 6 stocks.
- Rocket damage: 480% for direct hits and splash.
- Rocket splash radius: 6m.
- Rocket splash uses gradual falloff. Splash keeps 50% damage at the edge.
- Direct rocket hits keep full damage.
- Fire interval: 0.85 seconds.
- Full reload: 2.5 seconds. Attack speed improves Rocket Launcher fire rate and recharge speed. The six stocks refill together after the magazine is empty. Rocket Launcher, Fire Spit, and Salvo can interrupt reload. Thrust and Booster do not interrupt it. If an interrupt happens when the recharge is at least 90% done, the reload finishes instead of resetting. `RocketLauncher -> ReloadCancelGrace` controls this.
- A partial magazine auto reloads after 1.5 seconds without shooting. Auto reload uses vanilla recharge and can be interrupted by Primary, Fire Spit, Salvo, or Salvo barrage. If interrupted while ammo remains, it stops and waits for the next auto-reload timer.
- Rocket-jump self-knockback: 720 force.
- Rockets deal 15% self damage by default.
- Booster flight with a fuel meter.
- Booster keeps horizontal momentum while flying.
- Drogoz keeps 0.036 vanilla air control while airborne without Booster. Booster uses 0.054. Lower values reduce vanilla speed dampening, and movement-speed bonuses reduce dampening further.
- Booster uses custom acceleration and steering. Altitude increases this custom steering.
- Booster has a 20m/s base cap. Body movement-speed bonuses affect it at 25% effectiveness, so sprint raises the cap to about 22.3m/s. Mixed inputs cannot add extra speed. Above the cap, input adds speed-neutral strafing and uses a 30 degree-per-second turn assist. Existing momentum above the cap is kept and reduced by drag.
- Overspeed drag above 26m/s is stronger than the original default.
- Fuel refill starts immediately after Booster use by default.
- Fuel refills in the air and on the ground at the same default rate.
- Fuel refill delay defaults to 0. The config remains available.
- After the tank reaches zero, Booster restarts only after fuel reaches 15%.
- Feather and Earthbound Vessel add 50 Booster fuel per converted extra jump instead of extra jumps.
- Rocket Launcher, Fire Spit, Thrust, and the Salvo barrage can be used while sprinting. Starting a sprint cancels Salvo charging and refunds the Special charge.
- Thrust launches Drogoz up and forward and grants Afterburner for 5 seconds.
- Thrust runs on its own state machine, so it can be used during reloading, firing, Fire Spit, Salvo, and Booster without cancelling them. It cannot start while Dragon Punch is channeling or ongoing.
- Rockets use a short sphere cast along their path to keep small targets as direct hits, so the ground does not win the impact first. `RocketLauncher -> DirectHitAssistRadius` controls the assist radius.
- Afterburner uses its custom icon, increases movement speed by 20%, and reduces Booster fuel drain by 20%.
- Sixteen loadout cards add cooldown, healing, defense, fuel, mobility, radius, and Booster control upgrades.
- Easy Target uses the MercExpose icon and is active whenever player Drogoz is mid-air, not only while Booster is firing.
- Fire Spit direct hit: 120% damage and Draconic Brand.
- Fire Spit projectile speed: 20m/s.
- Draconic Brand gives 30% extra damage from all sources for 4 seconds.
- Fire Spit detonation: 1500% damage in a 15m radius.
- Fire Spit splash uses gradual falloff. Splash keeps 50% damage at the edge.
- Your rockets and Salvo rockets detonate nearby Fire Spit.
- Each enemy hit by a Fire Spit detonation reduces Thrust cooldown by 1.5 seconds.
- Salvo tap fires the rockets currently loaded. Hold up to 2 seconds to add more rockets, then release. Primary fires the armed barrage.
- Salvo deals 350% damage per rocket and double damage to shields and barriers.
- Salvo has a 20 second cooldown. By default the cooldown starts when the barrage ends. Reload starts after the barrage. `Salvo -> CooldownOnArm` starts the cooldown when arming finishes instead.
- Combustible reduces Fire Spit detonation damage to 900%. Detonations knock enemies back and inflict successive hits for 600% total damage while Igniting them.
- Fusillade makes direct rocket hits critical hits. Every other rocket heals for 10% of damage dealt.
- Wyrm Jets increases Booster overall speed and thrust and provides Heat Shielding (33% damage reduction) while airborne.
- Dragon Punch channels for 2 seconds, then flies at a target. It deals 8000% base damage, stuns for 2 seconds, and executes enemies below 35% health. Cancel or timeout refunds 30% of the cooldown.
- Dragon Punch grants Ironclad: 20% damage reduction and immunity to crowd control. During Enhanced Dragon Punch, Ironclad grants 33% damage reduction.
- Reign of Terror makes Salvo instant at 2x the current Primary max stock and transforms Primary into a barrage. Holding Salvo doubles that ammo again; the arming time grows with the barrage size. Each Salvo hit refunds 0.25s of Salvo cooldown. With Dragon Punch, it becomes a ram that does not end on hit and does not stun. It flies for 6s, deals 2200% base damage, and grows stronger and larger with each hit. Kills extend duration by 1.25s (75% effectiveness per next kill) and refund 4s cooldown.
- All four talent options are in one Talent row.
- Draconic Brand uses its custom status icon with per-source tracking.
- Test console commands for Thrust refunds and Booster fuel.

## Controls

- Hold jump in the air to use Booster.
- A ground jump waits 0.10 seconds before Booster starts if jump is still held.
- A new jump press in the air starts Booster instantly.
- Release jump after fuel runs out before Booster can start again.
- Fire Spit is consumed by a direct hit.
- A surface hit consumes Fire Spit and shows an impact burst with no damage.
- An untouched Fire Spit expires after 5 seconds without exploding.

## Unlocks

| Unlock | Achievement | Condition |
| --- | --- | --- |
| Drogoz | Dragon Rocketman | Reach stage 3. |
| Dreadhunter skin | Apex Predator | Complete a run as Drogoz on Monsoon or higher, or on Eclipse. |

The Dreadhunter achievement needs the Drogoz unlock first.

## Test commands

Enable cheats in the game console, then use:

- `drogoz_thrust_refund [seconds]`
- `drogoz_booster_fuel [percent]`
- `drogoz_test_cards`

Example:

- `drogoz_thrust_refund 1.5`
- `drogoz_booster_fuel 25`

`drogoz_test_cards` checks every selected card in one run. It uses a nearby enemy for direct-hit cards and restores health, fuel, ammo, and cooldowns afterward.

## Config defaults

### General

| Setting | Default |
| --- | --- |
| UseRoR2Facing | false |
| AimFacingYawOffset | -20 |
| LoadoutCardsEnabled | false |

### Skins

| Setting | Default |
| --- | --- |
| MawLookForAllSkins | false |

When this is on, every skin uses the Maw material setup for the body, head, and launcher. It has low gloss and emission. When this is off, the Terrormorph body and head use the flat skin01b materials. Restart is required.

### Debug

`Debug -> Enabled` is the master switch. Each tag can be turned on separately.
| Setting | Default |
| --- | --- |
| Enabled | false |
| Abilities | false |
| Buffs | false |
| Loadouts | false |
| Networking | false |
| Animation | false |
| Talents | false |
| Booster | false |
| Audio | false |
| Vfx | false |

### Audio

| Setting | Default |
| --- | --- |
| VolumeScale | 1.0 |

### ProcCoefficients

| Setting | Default |
| --- | --- |
| RocketDirect | 1.0 |
| RocketSplash | 0.5 |
| SalvoDirect | 0.65 |
| SalvoSplash | 0.5 |
| FireSpitDirect | 1.0 |
| FireSpitDetonation | 0.5 |

### Rocket Launcher

| Setting | Default |
| --- | --- |
| Damage | 4.8 (480%) |
| Radius | 6m |
| Speed | 75m/s |
| Force | 600 |
| FireInterval | 0.85s |
| ReloadDuration | 2.5s |
| AutoReloadDelay | 1.5s |
| ReloadCancelGrace | 0.9 (90%) |
| DirectHitAssistRadius | 0.15m (capped at 0.35m) |
| DirectHitHitmarker | true |
| MaxStock | 6 |
| SelfKnockback | 720 |
| SelfKnockbackHorizontal | 1.15 |
| SelfDamage | true |
| SelfDamageMultiplier | 0.15 (15%) |
| UseFalloff | true |

### Body

The body scale is fixed at `2.1`.

### Booster

| Setting | Default |
| --- | --- |
| FuelPerExtraJump | 50 |
| AimPitchOffset | 0.107 |
| FuelCapacity | 100 |
| FuelDrainRate | 31.25/s |
| FuelRefillDelay | 0s |
| FuelRefillRate | 34.2/s |
| GroundRefillMultiplier | 1.0 |
| AirRefillMultiplier | 1.0 |
| OverspeedDrag | 0.75m/s² |
| OverspeedDragMax | 15m/s² |
| OverspeedDragFullSpeed | 45m/s |
| ReactivationPercent | 0.15 (15%) |
| LiftAcceleration | 40m/s² |
| MaxLiftSpeed | 7m/s |
| HorizontalAcceleration | 11.9m/s² |
| MaxHorizontalSpeed | 20m/s |
| MoveSpeedBonusEffectiveness | 0.25 (25%) |
| AirControlMultiplier | 0.054 |
| NormalAirControlMultiplier | 0.036 |
| ShowFuelHud | true |

### Thrust

| Setting | Default |
| --- | --- |
| Cooldown | 11s |
| RefundPerEnemy | 1.5s |
| UpwardVelocity | 22m/s |
| ForwardVelocity | 6m/s |
| ForceMultiplier | 1.3 (30% stronger) |
| BoosterRefillPercent | 0.25 (25%) |
| Duration | 0.25s |
| MoveSpeedBonus | 0.2 (20% faster movement) |
| FuelEfficiencyReduction | 0.2 (20% less fuel use) |
| FuelEfficiencyDuration | 5s for both Afterburner effects |
| RedirectMaxTurnAngle | 135 degrees per Thrust |

### Dragon Punch impact

| Setting | Default |
| --- | --- |
| DragonPunchImpactHitStop | 0.08s |
| DragonPunchImpactShakeAmplitude | 1.2 |
| DragonPunchImpactShakeDuration | 0.25s |
| DragonPunchImpactShakeRadius | 30m |

### Loadout Cards

The loadout screen has four card slots and a 12-point limit. Each card can reach rank 5. A card can occupy only one slot. The row shows only selected cards and their ranks.

Click a slot to open the card picker. The picker shows all cards, point cost, rank controls, and the current point total.

| Card | Effect per rank |
| --- | --- |
| Wide Blast | Add 0.6m to Rocket Launcher explosion radius. |
| Rocket Jump | Increase rocket self-knockback by 30%. |
| Hot Swap | 10% chance to refund one Primary rocket on a rocket hit. Failed attempts build toward a guaranteed refund. Salvo waits up to 4s for in-flight refunds. Cap: 10 extra rockets. |
| Lung Capacity | Heal 3% max health per unique Fire Spit detonation enemy hit. Cap: 20% per detonation. |
| Scent Trail | Reduce Fire Spit cooldown by 0.6s per unique detonation enemy hit. Cap: 8s per detonation. Cooldown: 4s. |
| Expanded Blast | Add 1.5m to Fire Spit detonation radius. |
| Lasting Brand | Direct Fire Spit hits add 1.0s to Draconic Brand duration. |
| Survival | Gain 10% damage reduction for 8 seconds after Thrust ends. |
| Propel | Increase Thrust impulse and velocity by 20%. |
| Emergency Flare | Heal 6% max health immediately after Thrust ends. |
| Spitfire | Salvo: refund 0.75s cooldown per unique enemy hit (cap 12s per barrage). Dragon Punch: after it ends, gain 15% movement speed per rank for 5s (cap 60%). |
| Bask | Salvo: heal 3% max health per unique enemy hit over 0.5s (cap 20% per barrage). Dragon Punch: heal 4% max health per kill (cap 20% per punch). |
| Hyper Boost | Salvo: restore 3% Booster fuel per unique enemy hit (cap 30% per barrage). Dragon Punch: gain 15% damage reduction per rank while channeling (cap 60%). |
| Altitude | Add 12% Booster strafing and steering while flying. |
| Adrenaline | Below 40% health, gain 15% movement speed per rank for 4s (6 second cooldown). |
| Concussive Round | Direct Rocket Launcher hits have a 12% chance per rank to stun the enemy for 1.0s (3 second cooldown). |

The selected slots and ranks save in `com.Personal.DrogozSurvivor.cards.json`. Each player sends this loadout to the server at spawn. The server checks the 12-point limit and applies the effects for that player. Old saves are migrated when possible; invalid old saves are cleared.

To edit cards, open the normal loadout screen and click the Loadout Cards row. Select a slot, select a card, then set its rank. A loadout is valid only when all four slots are filled and exactly 12 points are used. Close cancels without saving. Save appears only for a valid loadout and saves it. Changes apply on the next run.

Loadout Cards are off by default. Set `General -> LoadoutCardsEnabled = true` to show the card row and enable all card effects. Restart is required.

### Air Aggro

| Setting | Default |
| --- | --- |
| Enabled | true |
| Chance | 0.15 (15%) |
| Radius | 25m |
| MaxDistanceRatio | 1.5 |
| AttentionDuration | 2s |
| CheckInterval | 0.5s |

### Fire Spit and Draconic Brand

| Setting | Default |
| --- | --- |
| Cooldown | 8s |
| DirectDamage | 1.2 (120%) |
| DetonationDamage | 15 (1500%) |
| DetonationRadius | 15m |
| RocketDetonationRadius | 15m |
| UseFalloff | true |
| Speed | 20m/s |
| GravityScale | 0 (straight flight) |
| HitboxScale | 1.0 |
| VisualScale | 1.75 |
| ExplosionScale | 2.0 |
| TerrormorphParticles | true |
| Lifetime | 5s |
| Force | 600 |
| CastDuration | 0.35s |
| MarkDamageBonus | 0.3 (30%) |
| MarkDuration | 4s |

### Salvo

| Setting | Default |
| --- | --- |
| Cooldown | 20s |
| Damage | 3.5 (350%) |
| Radius | 9.5m |
| ShotInterval | 0.08s |
| ReloadDelay | 0.5s |
| ShieldBonus | 1.0 (100% extra) |
| ChargeMaxTime | 2s |
| ChargeMaxMultiplier | 2.0 |
| ReignMultiplier | 2.0 |
| ReignHitCooldownRefund | 0.25s |
| CooldownOnArm | false |

### Talents

All four talent options are in one Talent row.

### Combustible

| Setting | Default |
| --- | --- |
| BurnStacks | 3 |
| BurnDuration | 4s |
| BurnDamageMultiplier | 0.25 |
| KnockbackForce | 1800 grounded / 1200 airborne |

### Wyrm Jets

| Setting | Default |
| --- | --- |
| VerticalSpeedMultiplier | 2.0 |
| VerticalAccelerationMultiplier | 1.57 |
| HorizontalSpeedMultiplier | 2.0 |
| SteeringMultiplier | 1.3 |
| AirDamageReduction | 0.33 (33%) |

### Dragon Punch

| Setting | Default |
| --- | --- |
| Cooldown | 30s |
| Channel | 2s |
| Damage | 80 (8000%) |
| ProcCoefficient | 3.0 |
| FlightTime | 4s |
| Speed | 35m/s |
| Radius | 1.6m |
| ExecuteThreshold | 0.35 (35%) |
| CancelRefund | 0.30 (30%) |
| CancelLockout | 0.5s |

Ironclad grants 20% damage reduction and crowd control immunity. During Enhanced Dragon Punch, Ironclad grants 33% damage reduction.

### Reign of Terror

| Setting | Default |
| --- | --- |
| Ammo | 6 |
| Damage | 22 (2200%) |
| FlightTime | 6s |
| ConeAngle | 80 degrees |
| ConeRadius | 12m |
| CooldownReductionPerKill | 4s |
| KillDurationBonus | 1.25s |
| KillDurationFalloff | 0.75 |

## Work in progress

- Full multiplayer and AI tests.
- Final balance pass.
- More Paladins value verification.

## Asset folders

- `AltAssets/`: alternate Blender model, 78-clip source, textures, bindings, and Unity setup guide.
- `DrogozSurvivorWWISE/`: Wwise project, event map, and bank build script.
- `Assets/`: final models, textures, icons, audio, and previews.
- `Assets/Source/Paladins/`: original Source-engine files.
- `ExtractedPaladins/`: raw package exports and intermediate files.
- `DrogozSurvivorUnityProject/Assets/DrogozAssets/`: Unity import copies.

`OriginalAsset` was moved to `Assets/Source/Paladins/`. It is source material only. The runtime mod does not load it directly.

## License

The source code in this repository is licensed under the MIT License. See `LICENSE`.

The MIT License covers the source code only. It does not cover third-party assets. Drogoz, Paladins, and all related game assets belong to Hi-Rez Studios. See `THIRD_PARTY_NOTICES.md`.

## Credits

- Rocket projectile and self-knockback code adapted from RocketSurvivor by Moffein.
- Drogoz and Paladins assets belong to Hi-Rez.
- Fire Spit audio was extracted from the Paladins Wwise banks.
- See `THIRD_PARTY_NOTICES.md` for the RocketSurvivor MIT notice.

This is an unofficial fan project.
