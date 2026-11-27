# Verified Paladins values from `TgGame.upk`

## Result

This report uses only the supplied package. It does not use fan-wiki values.

The package proves the values listed below. It does **not** contain the final Drogoz damage per hit, fuel amount, fuel use rate, ability cooldown seconds, projectile speed, or projectile range. Those items are blocked. See [Blocked items](#blocked-items).

## Source package

| Field | Value |
|---|---|
| File | `tools/ueexplorer_output/unpacked/TgGame.upk` |
| Size | 42,745,139 bytes |
| SHA-256 | `3d5b4b50d9e5bc1c730aaf79b28d8ba72dbf8a034aa9b156dfcc3366b0a3a25e` |
| UE package version | 893 |
| Licensee version | 0 |
| Engine version | 10897 |
| Cooker version | 393358 |
| Package GUID | `57C98356EB5EB24BEEF231B8260168C3` |
| Names | 35,918 |
| Exports | 65,863 |

## Verification method

1. `tools/extract_paladins_defaults.ps1` loaded the package with `Eliot.UELib.dll`.
2. It read the exported class default objects. A class default object is the stored default value set for one Unreal class.
3. `tools/decompile_paladins_classes.ps1` wrote the related exported class scripts to `tools/paladins_classes/`.
4. `tools/verify_paladins_raw.py` parsed the package bytes without UELib. It checked 441 scalar values in 34 objects. It found 0 mismatches.
5. The raw evidence is in `tools/paladins_raw_verified.txt`. The UELib evidence is in `tools/paladins_default_objects.txt`.

Raw proof uses object-relative offsets. For example, `+28:3333333f` means four bytes at offset 28 from the object start. Multi-byte values are little-endian. A bool byte is shown at `type_data_offset`, because a UE3 bool tag has size 0.

## Requested default objects

| Object | Export index | Serial offset | Serial size | Properties |
|---|---:|---:|---:|---:|
| `Default__TgDevice_Thrust` | 30771 | 8,536,251 | 195 | 6 |
| `Default__TgDevice_Salvo` | 29576 | 8,432,196 | 44 | 1 |
| `Default__TgDevice_Booster` | 23450 | 7,930,960 | 12 | 0 |
| `Default__TgProj_Loogie` | 51345 | 10,293,809 | 228 | 7 |
| `Default__TgProj_DrogozRocket` | 51022 | 10,259,989 | 182 | 6 |

A 12-byte object with 0 properties contains only its net index and the `None` property terminator. It has no stored override values.

## Thrust and charge values

### Direct values in `Default__TgDevice_Thrust`

| Property | Stored value | Raw proof |
|---|---|---|
| `m_bUsePhysFlying` | `true` | bool byte `01` at `+28` |
| `m_bIgnoreMovementCorrection` | `true` | bool byte `01` at `+53` |
| `m_bForce3PViewWhileFiring` | `false` | bool byte `00` at `+78` |
| `m_AimAssistMagnetScale` | `(X=0,Y=0)` | `+111:0000000000000000` |
| `m_AimAssistTrackingScale` | `(X=0,Y=0)` | `+151:0000000000000000` |
| `m_nAimAssistPriorityWhileFiring` | `1000` | `+183:e8030000` |

### Inherited from `Default__TgDevice_Charge`

`Default__TgDevice_Thrust` has archetype `TgDevice_Charge'.Default__TgDevice_Charge'`. Its class chain is `TgDevice_Thrust -> TgDevice_Charge -> TgDevice -> Weapon`.

| Property | Stored value | Raw proof |
|---|---|---|
| `m_bUseDamageRadiusForHitProxy` | `true` | bool byte `01` |
| `m_bIgnoreHumanoids` | `true` | bool byte `01` |
| `m_bHitOnce` | `true` | bool byte `01` |
| `m_bApplyHitOnTouch` | `true` | bool byte `01` |
| `m_bCanLeftClickCancel` | `true` | bool byte `01` |
| `s_fServerValidationSizeMultiplier` | `2.0` | float `2.0` |
| `m_fPostChargeVelocityMult` | `1.0` | `+221:0000803f` |
| `m_fPostChargeVelocityCap` | `-1.0` | `+249:000080bf` |
| `m_fChargeQueueTime` | `0.2` seconds | `+277:cdcc4c3e` |
| `m_bConsumePowerPoolOnStartFire` | `true` | bool byte `01` |
| `m_bAlwaysStartCooldown` | `true` | bool byte `01` at `+330` |
| `m_bForce3PViewWhileFiring` | `true` | bool byte `01` at `+355` |

The Thrust default overrides the last value to `false`.

The package does not store a final Thrust speed or distance. `TgDevice_Charge.GetChargeSpeed()` uses range divided by charge time when charge time is positive. It returns `500.0` only when charge time is not positive. `TgDevice_Thrust.GetChargeRange()` uses two custom fire-mode values. Those values are not stored in the supplied default objects.

## Cooldown and timing values

These are stored timing values. They are not the final cooldown of each ability.

| Source object | Property | Stored value | Raw proof |
|---|---|---|---|
| `Default__TgDevice` | `m_IndividualOffhandCooldownTime` | `0.15` seconds | `+625:9a99193e` |
| `Default__TgDevice` | `m_fOutroLockoutTime` | `0.5` seconds | `+2137:0000003f` |
| `Default__TgDevice` | `m_fMinTimeBetweenAmmoCharges` | `0.5` seconds | `+2165:0000003f` |
| `Default__TgDevice` | `s_fForceReleaseFirHoldFUBARTime` | `0.5` seconds | float `0.5` |
| `Default__TgDeviceForm` | `c_fTotalTransitionTime` | `0.5` seconds | float `0.5` |
| `Default__TgDeviceForm` | `m_fWhileFiringCameraAnimBlendInTime` | `0.2` seconds | float `0.2` |
| `Default__TgDeviceForm` | `m_fWhileFiringCameraAnimBlendOutTime` | `0.2` seconds | float `0.2` |
| `Default__TgDeviceForm_Salvo` | `m_fMinLightChangeTime` | `0.3` seconds | `+28:9a99993e` |
| `Default__TgDevice_Charge` | `m_bAlwaysStartCooldown` | `true` | bool byte `01` |

## Projectile values

### Direct values in `Default__TgProj_Loogie`

| Property | Stored value | Raw proof |
|---|---|---|
| `m_fGravityScale` | `0.7` | `+28:3333333f` |
| `m_nShadowFXID` | `6883` | `+56:e31a0000` |
| `Physics` | `EPhysics.PHYS_Falling` | enum tag `PHYS_Falling` |

### Direct values in `Default__TgProj_DrogozRocket`

| Property | Stored value | Raw proof |
|---|---|---|
| `m_bExplodeAtMaxRange` | `true` | bool byte `01` at `+28` |
| `m_bUseAOEDirectHit` | `true` | bool byte `01` at `+53` |

### Inherited projectile values

Both projectile defaults use archetype `TgProj_Simulated'.Default__TgProj_Simulated'`.

| Source object | Property | Stored value | Raw proof |
|---|---|---|---|
| `Default__TgProj_Simulated` | `m_fGravityScale` | `1.0` | `+81:0000803f` |
| `Default__TgProj_Simulated` | `m_bDynamicShadow` | `true` | bool byte `01` |
| `Default__TgProj_Simulated` | `m_fMaxDecalHeight` | `4000.0` | `+109:00007a45` |
| `Default__TgProj_Simulated` | `m_fDeployableOverlayEnemyViewDist` | `1600.0` | `+137:0000c844` |
| `Default__TgProj_Simulated` | `m_fDeployableActiveLifeTime` | `1.5` seconds | `+165:0000c03f` |
| `Default__TgProjectile` | `m_fLandZThreshold` | `0.7` | `+28:3333333f` |
| `Default__TgProjectile` | `c_bRotationFollowsVelocity` | `true` | bool byte `01` |
| `Default__TgProjectile` | `m_fBaseDamageMultiplier` | `-1.0` | `+106:000080bf` |
| `Default__TgProjectile` | `m_fMaxDistForOcclusionPathfinding` | `1000.0` | `+924:00007a44` |

`m_fDeployableActiveLifeTime` is a deployable overlay value. It is not the Loogie or rocket lifetime.

`Default__TgProjectile.m_CollisionSettings` stores:

- `bPassThroughFriends=true`
- `bPassThroughEnemies=false`
- `bPassThroughShieldsEnemies=false`
- `bPassThroughShieldsFriends=false`
- `bExplodeOnShields=false`
- `bExplodeOnBlockers=false`
- `bHitAndPassThrough=false`
- `bOnlyHitOnceOnPassThrough=true`

`Default__TgProjectile.m_TrackingSettings` stores `bUsesTracking=false`, turn strength `20.0`, vertical turn strength `20.0`, and tracking proximity distance `32.0`.

### Projectile spawn values in `Default__TgDevice_DrogozInhand`

| Property | Stored value | Raw proof |
|---|---|---|
| `m_vProjectileSpawnOffset` | `(X=0,Y=15,Z=-7.5)` | `+177:00000000000070410000f0c0` |
| `m_vSalvoProjectileSpawnOffset` | `(X=0,Y=4.5,Z=-6)` | `+36:00000000000090400000c0c0` |
| `m_bAimThroughReticule` | `true` | bool byte `01` at `+72` |
| `m_fWeaponBob` | `0.0` | `+141:00000000` |
| `m_nLinkedDeviceTypes[0]` | `11041` | array bytes `01000000212b0000` |

`Default__TgDevice_Salvo.m_nLinkedDeviceTypes[0]` is `10828`. Raw array bytes are `010000004c2a0000`.

## Force and damage-related values

### Stored force values

| Source object | Property | Stored value |
|---|---|---|
| `Default__TgEffect` | `m_MaxKnockbackZ` | `600.0` |
| `Default__TgEffect` | `m_MinKnockbackZ` | `200.0` |
| `Default__TgEffect` | `m_KnockbackZMultiplier` | `1.3` |
| `Default__TgDamageType` | `KDamageImpulse` | `1600.0` |
| `Default__TgDamageType` | `m_bMinImpulse` | `300.0` |
| `Default__TgDamageType` | `m_bMaxImpulse` | `400.0` |
| `Default__TgDamageType` | `m_bMinUpKick` | `200.0` |
| `Default__TgDamageType` | `m_bMaxUpKick` | `300.0` |
| `Default__TgDamageType` | `m_fMinAngularVelocity` | `-2.5` |
| `Default__TgDamageType` | `m_fMaxAngularVelocity` | `2.5` |
| `Default__TgPawn` | `m_fKnockbackMultiplier` | `1.0` |

Raw examples:

- `Default__TgEffect.m_MaxKnockbackZ`: `+53:00001644`.
- `Default__TgEffect.m_MinKnockbackZ`: `+81:00004843`.
- `Default__TgEffect.m_KnockbackZMultiplier`: `+109:6666a63f`.
- `Default__TgDamageType.KDamageImpulse`: `+711:0000c844`.
- `Default__TgPawn.m_fKnockbackMultiplier`: `+2136:0000803f`.

Related damage-type defaults store these force values:

| Source object | Min impulse | Max impulse | Min up kick | Max up kick | Angular velocity |
|---|---:|---:|---:|---:|---:|
| `Default__TgDamageType_PaladinsExplosive` | 1600 | 1600 | 400 | 400 | -30 to 30 |
| `Default__TgDamageType_PaladinsFire` | 900 | 900 | 350 | 350 | -20 to 20 |
| `Default__TgDamageType_RangedBasicAttackImpulse` | 400 | 600 | 300 | 500 | inherited |
| `Default__TgDamageType_GeneralImpulseOut` | 700 | 900 | inherited | 500 | -15 to 15 |
| `Default__TgDamageType_GeneralMidImpulse` | 600 | 800 | inherited | 400 | -1.5 to 1.5 |

The supplied Drogoz defaults do not show which of these damage-type classes the native fire code selects. Do not treat one variant as the Drogoz force value without that link.

### Damage amount values

| Source object | Property | Stored value | Meaning |
|---|---|---|---|
| `Default__TgEffectDamage` | `m_fDamageInitial` | `-1.0` | No positive damage amount is stored here. |
| `Default__TgProjectile` | `m_fBaseDamageMultiplier` | `-1.0` | No positive damage multiplier is stored here. |
| `Default__TgEffectDamage` | `m_DefaultDamageTypeClass` | `Class'TgGame.TgDamageType'` | Damage-type class reference. |
| `Default__TgEffectDamage` | `m_bAllowLifeSteal` | `true` | Stored flag. |
| `Default__TgEffectDamage` | `m_bCanBeBuffed` | `true` | Stored flag. |

`Default__TgDeviceFire` stores `m_nShotsPerFire=1` and `m_nAmmoCostPerShot=1`. The three Drogoz fire defaults store no override properties.

The package does not prove the Loogie damage, rocket damage, direct-hit damage, or area damage.

## Fuel and Booster values

The exported `TgProperty` class defines these IDs:

- `TGPID_BOOST_CHARGE_RATE = 337`
- `TGPID_DROGOZ_ENERGY = 1886`
- `TGPID_DROGOZ_ENERGY_MAX = 1887`

These are IDs, not fuel values.

`Default__TgProperty` has 0 properties. `Default__TgDevice_Booster` has 0 properties. `Default__TgDeviceForm_Booster` has 0 properties. The supplied package does not store a fuel maximum, fuel use rate, fuel recharge rate, or Booster thrust speed.

### Stored Drogoz Booster timing values

All values below come from `Default__TgPawn_Drogoz`, export index 47116, serial offset 9,850,281, serial size 820.

| Property | Stored value | Raw proof |
|---|---|---|
| `m_fBoosterEndTime` | `0.5` seconds | `+28:0000003f` |
| `m_fBoosterLockoutTime` | `0.5` seconds | `+56:0000003f` |
| `m_fBoosterKnockbackLockoutTime` | `1.0` seconds | `+84:0000803f` |
| `m_fBoosterSpeedReductionRate` | `0.5` | `+112:0000003f` |
| `m_fBoosterInactiveSpeedReductionRate` | `5.0` | `+140:0000a040` |
| `m_fBoosterInactiveSpeedReductionDelay` | `0.1` seconds | `+168:cdcccc3d` |

These values control lockout and speed reduction. They do not give the Booster fuel or flight speed.

## Other stored Drogoz values

| Source object | Property | Stored value |
|---|---|---|
| `Default__TgPawn_Drogoz` | `m_bAirAccuracyPenalty` | `false` |
| `Default__TgPawn_Drogoz` | `m_sGameplayPackage` | `"Drogoz"` |
| `Default__TgPawn_Drogoz` | `m_fMountZoomOverride` | `1.1` |
| `Default__TgPawn_Drogoz` | `m_fMountScaleOverride` | `0.9` |
| `Default__TgPawn_Drogoz` | `c_vForced3pAdditionalOffset` | `(X=0,Y=0,Z=10)` |
| `Default__TgPawn_Drogoz` | `c_vMountCameraOffset[1]` | `(X=-325,Y=0,Z=50)` |
| `Default__TgPawn_Drogoz` | `m_fHitBoneValidation` | `22.0` |
| `Default__TgPawn_Biped` | `GroundSpeed` | `289.0` |
| `Default__TgPawn` | `AirSpeed` | `1000.0` |

The two speed values are inherited movement defaults. They are not Booster speed values.

## Verified class-script constants

These values come from exported class scripts. They are not class default object properties.

| Exported class | Script evidence | Value |
|---|---|---|
| `TgDevice_Salvo` | `OnStartFireRequestSent()` calls `m_CachedInhand.SetAmmo(6, -1, true)` when Drogoz Leg 2 is present. | Salvo ammo set to 6 under that condition. |
| `TgDevice_DrogozInhand` | `EndSalvo()` calls `__NFUN_280__(1.0000000, false, 'SalvoPostFireTimer')`. | 1.0 second passed to the Salvo post-fire timer call. |
| `TgDevice_Charge` | `GetChargeSpeed()` fallback return. | 500.0 when charge time is not positive. |
| `TgDevice_Thrust` | Class constant. | `DEVICE_ID_DROGOZ_THRUST = 13328` |
| `TgPawn_Drogoz` | Class constant. | `DEVICE_ID_SALVO = 14140` |
| `TgDevice` | Class constants. | `TG_MIN_REFIRE_SPEED = 0.5`; `COOLDOWN_SERVER_GRACE = 0.5` |
| `TgDeviceForm` | Class constant. | `DEFAULT_FX_RADIUS = 240.0` |
| `TgProjectile` | Class constant. | `PROJECTILE_LINE_TRACE_DISTANCE = 32` |
| `TgProj_Simulated` | Class constant. | `LERP_FROM_CLIENT_POSITION_DURATION = 0.2` |

`TgDevice_DrogozInhand.PrimeSalvo()` sets `m_nSalvoRockets` from the current ammo amount. The script does not store one unconditional rocket count.

## Blocked items

The following values cannot be verified from this package alone:

| Blocked value | Evidence |
|---|---|
| Thrust cooldown seconds | `TgDevice_Thrust` stores no cooldown duration. |
| Salvo cooldown seconds | `TgDevice_Salvo` stores only `m_nLinkedDeviceTypes[0]=10828`. |
| Booster cooldown seconds | `TgDevice_Booster` stores 0 properties. |
| Fire rate and fire-mode delays | The three Drogoz fire defaults store 0 properties. |
| Loogie damage | `Default__TgProj_Loogie` stores no damage property. |
| Rocket damage | `Default__TgProj_DrogozRocket` stores no damage property. |
| Area damage and damage radius | `TgProjectile.m_fDamageRadius` exists as a field, but the default object does not store a value. |
| Projectile speed | `TgDeviceFire.GetProjectileSpeed()` is native. No speed value is stored. |
| Projectile range | `TgDeviceFire.GetRange()` is native. No range value is stored. |
| Projectile lifetime | The projectile defaults store no `r_fDuration` value. |
| Fuel maximum | Only the property ID `TGPID_DROGOZ_ENERGY_MAX` is present. |
| Fuel use and recharge rates | Only the property ID `TGPID_BOOST_CHARGE_RATE` is present. |
| Booster flight speed | `m_fCurrentBoosterSpeed` is declared, but the Drogoz default does not store a value. |
| Final Thrust speed and range | The script needs custom fire-mode values that are not stored. |

`TgDeviceFire` declares `m_Properties` and `m_BaseValues`. It also has native functions for cooldown, range, projectile speed, and damage radius. The supplied package has the script interface, but not the native implementation or the runtime property values.

## Tool limits and parser warnings

- UE Explorer 1.6.2 hangs when started in this console. The extraction used its `Eliot.UELib.dll` directly.
- UE Viewer printed a package/class list with the earlier wrong dump syntax. It was not used as value evidence.
- UELib treats the custom `Tg*` classes as `UnknownObject`. The raw parser independently checked the stored scalar values.
- UELib could not load `TgSilhouetteManager.TgSilhouetteInfo` and `TgPawn.SilhouetteInfo` because a custom field was unknown.
- UELib could not detect the inner type of some `Components` arrays. The raw parser read their array counts and element bytes.
- UELib reported trailing data for `ShadowDecal`. This does not affect the values in this report.
- The exact warnings are in `tools/paladins_extract_errors.txt`.

## Reproduction commands

```bash
powershell -NoProfile -ExecutionPolicy Bypass -File tools/extract_paladins_defaults.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tools/decompile_paladins_classes.ps1
python tools/verify_paladins_raw.py
```

The last command must report `scalar comparisons: 441` and `mismatches: 0`.
