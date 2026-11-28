# Drogoz Survivor

A work-in-progress fan port of Drogoz from Paladins to Risk of Rain 2.

Dragon Punch is not implemented.

## Asset ownership and takedown

Drogoz, Paladins, and all related character models, rigs, animations, textures, icons, audio, VFX, and other game assets used by this mod are owned by Hi-Rez Studios.

This is a non-commercial fan project. It is not affiliated with, endorsed by, sponsored by, or approved by Hi-Rez Studios. No ownership of these assets is claimed.

If Hi-Rez Studios or another rights holder asks for this mod to be removed, the maintainer will comply promptly and stop distribution.

## Requirements

- Risk of Rain 2
- BepInEx
- R2API Core
- R2API Prefab
- R2API Language
- R2API DamageType
- R2API Networking
- R2API Sound

All players in a network session must use the same mod version.

## Current content

- Animated Paladins Drogoz model with 78 animation clips and the baked rocket launcher.
- Real Paladins body, head, wing, and weapon textures.
- Fire Spit uses a transparent green-yellow amorphous blob with a pulsing and rotating visual.
- Fire Spit uses extracted Paladins shoot, explosion, and impact audio.
- Rocket Launcher uses extracted Paladins shoot, impact, and explosion audio.
- Thrust and Salvo use extracted Paladins audio.
- All Drogoz sound effects use a Wwise soundbank and follow the game master and SFX volume settings.
- Walking uses Paladins footstep sounds. Booster uses the Paladins third-person flying loop.
- Primary rockets use the RocketSurvivor-style rocket and trail.
- The supplied official Paladins Drogoz thumbnail is used in character select and loadouts.
- Real Paladins skill and talent icons are used.
- Reign of Terror uses the supplied Paladins Rain of Fire talent icon.
- The model has separate body, head, launcher, and glass renderers.
- The loadout display uses the first idle pose and is grounded to the floor.
- Model size is 100% bigger than the original model.
- Rocket Launcher with 6 stocks.
- Rocket damage: 480% for direct hits and splash.
- Rocket splash radius: 8m.
- Rocket splash uses gradual falloff. Splash keeps 50% damage at the edge.
- Direct rocket hits keep full damage.
- Fire interval: 0.85 seconds.
- Full reload: 2.5 seconds. The six stocks refill together with the vanilla recharge bar only after the magazine is empty.
- Rocket-jump self-knockback: 600 force.
- Rockets deal 15% self damage by default.
- Booster flight with a fuel meter.
- Booster keeps horizontal momentum while flying.
- Normal mid-air movement conserves momentum. Booster keeps 10% air control for a small momentum loss.
- Booster adds controlled horizontal acceleration up to 24m/s, then only maintains speed.
- Fuel refill starts 0.75 seconds after the last Booster use.
- Fuel refills in the air and on the ground at the same default rate.
- Fuel refill delay defaults to 0. The config remains available.
- Booster keeps 10% air control while active, so it loses only a small amount of momentum.
- After the tank reaches zero, Booster restarts only after fuel reaches 15%.
- Feather and Earthbound Vessel add 25 Booster fuel per converted extra jump instead of extra jumps.
- Rocket Launcher, Fire Spit, Thrust, and the Salvo barrage can be used while sprinting.
- Thrust launches Drogoz up and forward.
- Fire Spit direct hit: 60% damage and Draconic Brand.
- Fire Spit projectile speed: 20m/s.
- Draconic Brand gives 30% extra damage from all sources for 4 seconds.
- Fire Spit detonation: 540% damage in a 12m radius.
- Fire Spit uses a custom Paladins-style explosion effect at 2x scale with an expanding blast flash.
- Fire Spit splash uses gradual falloff. Splash keeps 50% damage at the edge.
- Your rockets and Salvo rockets detonate nearby Fire Spit.
- Each enemy hit by Fire Spit reduces Thrust cooldown by 1.5 seconds.
- Salvo arms the rockets currently in the magazine over 1 second. Press Primary to fire the armed barrage.
- Salvo deals 250% damage per rocket and double damage to shields and barriers.
- Salvo has a 20 second cooldown. Reload starts after the barrage.
- Combustible applies vanilla Burn and strong upward knockback to Fire Spit detonations only.
- Fusillade gives 25% extra direct rocket damage.
- Wyrm Jets doubles Booster vertical speed and raises vertical acceleration by 57%.
- Reign of Terror makes Salvo instant, refills 6 rockets, transforms Primary into a six-rocket barrage, and reduces Salvo cooldown by 5 seconds.
- All four options are in the Talent row.
- Draconic Brand uses the vanilla Soul Branded icon with per-source tracking.
- Test console commands for Thrust refunds and Booster fuel.

## Controls

- Hold jump in the air to use Booster.
- A ground jump waits 0.10 seconds before Booster starts if jump is still held.
- A new jump press in the air starts Booster instantly.
- Release jump after fuel runs out before Booster can start again.
- Fire Spit is consumed by a direct hit.
- A surface hit consumes Fire Spit and shows an impact burst with no damage.
- An untouched Fire Spit expires after 5 seconds without exploding.

## Test commands

Enable cheats in the game console, then use:

- `drogoz_thrust_refund [seconds]`
- `drogoz_booster_fuel [percent]`

Example:

- `drogoz_thrust_refund 1.5`
- `drogoz_booster_fuel 25`

## Config defaults

### General

| Setting | Default |
| --- | --- |
| DebugLogging | false |
| UseRoR2Facing | false |
| AllowTwoTalents | false |

### Audio

| Setting | Default |
| --- | --- |
| VolumeScale | 0.75 (25% quieter) |

### ProcCoefficients

| Setting | Default |
| --- | --- |
| RocketDirect | 1.0 |
| RocketSplash | 0.5 |
| SalvoDirect | 0.4 |
| SalvoSplash | 0.4 |
| FireSpitDirect | 1.0 |
| FireSpitDetonation | 0.5 |

### Rocket Launcher

| Setting | Default |
| --- | --- |
| Damage | 4.8 (480%) |
| Radius | 8m |
| Speed | 75m/s |
| Force | 600 |
| FireInterval | 0.85s |
| ReloadDuration | 2.5s |
| MaxStock | 6 |
| SelfKnockback | 600 |
| SelfKnockbackHorizontal | 1.15 |
| SelfDamage | true |
| SelfDamageMultiplier | 0.15 (15%) |
| UseFalloff | true |

### Body

The body scale is fixed at `2.0`.

### Booster

| Setting | Default |
| --- | --- |
| FuelPerExtraJump | 25 |
| AimPitchOffset | 0.25 |
| FuelCapacity | 100 |
| FuelDrainRate | 31.25/s |
| FuelRefillDelay | 0s |
| FuelRefillRate | 34.2/s |
| GroundRefillMultiplier | 1.0 |
| AirRefillMultiplier | 1.0 |
| OverspeedDrag | 0.5m/s² |
| OverspeedDragMax | 12m/s² |
| OverspeedDragFullSpeed | 48m/s |
| AirControlMultiplier | 0.1 |
| ReactivationPercent | 0.15 (15%) |
| LiftAcceleration | 40m/s² |
| MaxLiftSpeed | 7m/s |
| HorizontalAcceleration | 11.9m/s² |
| MaxHorizontalSpeed | 24m/s |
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

### Fire Spit and Draconic Brand

| Setting | Default |
| --- | --- |
| Cooldown | 8s |
| DirectDamage | 0.6 (60%) |
| DetonationDamage | 5.4 (540%) |
| DetonationRadius | 20m |
| RocketDetonationRadius | 20m |
| UseFalloff | true |
| Speed | 20m/s |
| GravityScale | 0 (straight flight) |
| HitboxScale | 1.5 |
| VisualScale | 1.75 |
| ExplosionScale | 2.0 |
| Lifetime | 5s |
| Force | 600 |
| CastDuration | 0.35s |
| MarkDamageBonus | 0.3 (30%) |
| MarkDuration | 4s |

### Salvo

| Setting | Default |
| --- | --- |
| Cooldown | 20s |
| Damage | 2.5 (250%) |
| Radius | 9.5m |
| ShotInterval | 0.08s |
| ReloadDelay | 0.5s |
| ShieldBonus | 1.0 (100% extra) |

### Talents

`General -> AllowTwoTalents = true` adds a second talent row after restart. The first row selects Combustible or Fusillade. The second selects Wyrm Jets or Reign of Terror. With the setting off, all four stay in one row.

| Setting | Default |
| --- | --- |
| BurnStacks | 8 |
| BurnDuration | 4s |
| BurnDamageMultiplier | 0.25 |
| KnockbackForce | 1200 |
| DirectBonus | 0.25 (25%) |

### Wyrm Jets

| Setting | Default |
| --- | --- |
| VerticalSpeedMultiplier | 2.0 |
| VerticalAccelerationMultiplier | 1.57 |

### Reign of Terror

| Setting | Default |
| --- | --- |
| Ammo | 6 |
| CooldownReduction | 5s |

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

## Credits

- Rocket projectile and self-knockback code adapted from RocketSurvivor by Moffein.
- Drogoz and Paladins assets belong to Hi-Rez.
- Fire Spit audio was extracted from the Paladins Wwise banks.
- See `THIRD_PARTY_NOTICES.md` for the RocketSurvivor MIT notice.

This is an unofficial fan project.
