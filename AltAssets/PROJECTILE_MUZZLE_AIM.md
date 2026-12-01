# Projectile muzzle aim

How to fire a projectile **from the launcher muzzle** while the shot still lands at the **crosshair**.

Also explains the trap: the muzzle moves with the animation, so *when* you read it matters more than *where* it is.

---

## 1. The two points

A muzzle shot needs two different points:

| Point | Comes from | Used for |
| --- | --- | --- |
| **Origin** | the muzzle bone on the model | where the projectile appears |
| **Target** | a raycast from the camera | where the projectile goes |

You never use the camera position as the origin, and you never use the muzzle direction as the aim.

```
camera ──────────── ray ────────────▶ target point
                                        ▲
                                        │ direction = target - muzzle
                                        │
muzzle ●────────────────────────────────┘
```

So the direction is always `(target - muzzle).normalized`. The muzzle only changes the *start* of that line, never the end.

---

## 2. The muzzle bone

The rig has exactly one muzzle bone:

```
muzzleflash_bn
```

Parent chain:

```
muzzleflash_bn
└── recoilsec_bn
    └── recoilmain_bn
        └── r_wep_base_bn
            └── r_wep_com_bn
                └── r_wep_root_bn
                    └── prop1
                        └── r_hand
                            └── r_forearm
                                └── r_upperarm
                                    └── r_clavicle
                                        └── neck
                                            └── spine2 ...
```

Fallback if the bone is missing: `r_wep_root_bn`, the bone the launcher is skinned to.

---

## 3. Yes, the muzzle moves. A lot.

Measured on the actual rig. Positions in centimetres, model is 258 tall.

| Clip | Frames | Total travel | Bounding box |
| --- | --- | --- | --- |
| `fire` | 28 | **82.7** | 50.0 |
| `reload` | 52 | **220.1** | 66.3 |
| `ability_02` Fire Spit | 16 | **244.9** | 113.4 |
| `run_com_f` | 27 | 60.5 | 20.8 |
| `idle_com` | 95 | 24.5 | 8.8 |

During a single shot the muzzle moves almost a metre of path, and the whole box it moves through is **50 cm wide**. Idle still sways 8.8 cm.

That is correct behaviour. The muzzle sits under `recoilmain_bn` and `recoilsec_bn`, so the recoil animation is *supposed* to move it.

---

## 4. The real bug is timing, not position

If you read `muzzle.position` in `OnEnter()` right after `PlayCrossfade(...)`, you get the **previous pose**, not the firing pose.

Why: `PlayCrossfade` only schedules the blend. Unity evaluates the Animator later, at the next `Update`. At the instant of `OnEnter`, the bone is still where the old clip left it.

Result: the rocket spawns where the muzzle was during idle, reload, or the previous shot. That is the "muzzle moves around" you are seeing.

### Three things that do not fix it

| Attempt | Why it fails |
| --- | --- |
| `animator.Update(0f)` | advances 0 seconds, blend weight is still ~0, pose unchanged |
| reading in `Update` the same frame | order is not guaranteed, and the blend has only just started |
| reading in `LateUpdate` the same frame | same, blend barely progressed |

### What does fix it

Fire **after a short delay**, so the gesture animation has actually applied.

```csharp
const float FireDelay = 0.12f;
```

Measured blend used in this project is 0.10 s, so 0.12 s lands just after the pose settles.

Trade-off: the shot is 0.12 s after the button. That is normal for a projectile character and matches how the game feels.

---

## 5. The helper

`Modules/DrogozProjectileAim.cs` already does the geometry. Keep it in one place.

```csharp
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozProjectileAim
    {
        const string MuzzleBone = "muzzleflash_bn";
        const string FallbackBone = "r_wep_root_bn";
        const float MaxDistance = 1000f;

        public static Transform FindMuzzle(CharacterBody body)
        {
            if (!body || !body.modelLocator) return null;
            Transform model = body.modelLocator.modelTransform;
            if (!model) return null;

            Transform fallback = null;
            Transform[] all = model.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == MuzzleBone) return all[i];
                if (!fallback && all[i].name == FallbackBone) fallback = all[i];
            }
            return fallback;
        }

        public static Vector3 ResolveTarget(GameObject owner, Ray aim)
        {
            if (Util.CharacterRaycast(owner, aim, out RaycastHit hit, MaxDistance,
                    LayerIndex.world.mask | LayerIndex.entityPrecise.mask,
                    QueryTriggerInteraction.Ignore))
                return hit.point;
            return aim.GetPoint(MaxDistance);
        }

        public static bool GetMuzzleAim(GameObject owner, Ray aim,
                                        out Vector3 origin, out Vector3 direction)
        {
            origin = aim.origin;
            direction = aim.direction;

            CharacterBody body = owner ? owner.GetComponent<CharacterBody>() : null;
            Transform muzzle = FindMuzzle(body);
            if (muzzle) origin = muzzle.position;

            Vector3 target = ResolveTarget(owner, aim);
            Vector3 toTarget = target - origin;
            if (toTarget.sqrMagnitude > 0.0001f)
                direction = toTarget.normalized;

            return muzzle != null;
        }
    }
}
```

The important line is `target = ResolveTarget(...)`. The target comes from the **camera ray**, so the crosshair is always respected.

---

## 6. Correct use in a state

Call the helper **inside the delayed fire**, not in `OnEnter`.

```csharp
public class RocketLauncher : BaseSkillState
{
    const float FireDelay = 0.12f;

    float duration;
    bool fired;

    public override void OnEnter()
    {
        base.OnEnter();
        duration = Mathf.Max(0.05f, DrogozConfig.RocketFireInterval.Value)
                 / Mathf.Max(0.01f, attackSpeedStat);
        StartAimMode(GetAimRay(), 1f);

        string state = characterMotor && !characterMotor.isGrounded
            ? "BoosterShoot" : "Shoot";
        PlayCrossfade("Gesture, Override", state, 0.10f);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!isAuthority) return;

        if (!fired && fixedAge >= FireDelay)
        {
            fired = true;
            Fire();
        }

        if (fixedAge >= duration)
            outer.SetNextStateToMain();
    }

    void Fire()
    {
        Ray aim = GetAimRay();   // read again, the camera moved during the delay

        DrogozProjectileAim.GetMuzzleAim(gameObject, aim, out Vector3 origin, out Vector3 direction);
        DrogozSounds.PlayRocketShoot(origin);

        ProjectileManager.instance.FireProjectile(
            Projectiles.RocketPrefab,
            origin,
            Util.QuaternionSafeLookRotation(direction),
            gameObject,
            damageStat * Mathf.Max(0f, DrogozConfig.RocketDamage.Value),
            Mathf.Max(0f, DrogozConfig.RocketForce.Value),
            RollCrit(),
            DamageColorIndex.Default,
            null,
            -1f,
            new DamageTypeCombo(DamageType.Generic,
                DamageTypeExtended.Generic, DamageSource.Primary));
    }
}
```

Two rules in that code:

1. `GetAimRay()` is called **twice**: once in `OnEnter` for `StartAimMode`, once at fire time. The camera can move during the delay.
2. `GetMuzzleAim` runs at fire time, so the muzzle is read from the settled pose.

---

## 7. Fire Spit is wrong today

`FireSpit.cs` uses the camera origin directly:

```csharp
Ray aim = GetAimRay();
ProjectileManager.instance.FireProjectile(
    Projectiles.FireSpitPrefab,
    aim.origin,                            // <-- camera, not muzzle
    Util.QuaternionSafeLookRotation(aim.direction),
    ...
```

`aim.origin` is the **camera position**. So the loogie spawns out of the player's face, not the launcher, and it can spawn inside geometry.

It should use the same helper:

```csharp
DrogozProjectileAim.GetMuzzleAim(gameObject, aim, out Vector3 origin, out Vector3 direction);
ProjectileManager.instance.FireProjectile(
    Projectiles.FireSpitPrefab, origin,
    Util.QuaternionSafeLookRotation(direction), ...);
```

Fire Spit's own animation moves the muzzle **244.9 cm**, the most of any clip. So it needs the delay more than the rocket does.

---

## 8. Edge cases

| Case | Symptom | Fix |
| --- | --- | --- |
| Camera ray hits nothing | rocket flies at a random angle | fall back to `aim.GetPoint(1000f)`, already in the helper |
| Target is behind the player | direction flips, shot goes backwards | clamp: if `dot(direction, aim.direction) < 0`, use `aim.direction` |
| Muzzle inside a wall | rocket explodes on spawn | see section 9 |
| Muzzle almost at the target | direction is noise | the `sqrMagnitude > 0.0001f` guard covers it |
| Bone missing after a re-import | spawns at camera | fallback to `r_wep_root_bn`, then to `aim.origin` |
| Two muzzles (dual weapons) | wrong side fires | pick by index or by side of the aim direction |

### Behind-the-player guard

Add this at the end of `GetMuzzleAim`:

```csharp
if (Vector3.Dot(direction, aim.direction) < -0.1f)
    direction = aim.direction;
```

Without it, a target very close to the muzzle can put the projectile behind Drogoz.

---

## 9. Muzzle inside geometry

If the muzzle is inside a wall, the projectile spawns inside the wall and dies.

Standard fix, cheap version:

```csharp
if (Physics.Linecast(aim.origin, origin, out RaycastHit blocked,
        LayerIndex.world.mask, QueryTriggerInteraction.Ignore))
    origin = blocked.point + blocked.normal * 0.1f;
```

If the camera to muzzle line is blocked, spawn just outside the wall.

Better version, if you care: spawn at the camera when blocked, and accept the visual mismatch.

---

## 10. Honest limit

Because the muzzle is 82 cm of travel away from the camera, a shot from the muzzle can be blocked while the crosshair is clear. Two players see slightly different things.

Every third-person shooter has this. Options, in order of effort:

1. **Ignore it.** Accept a few wall shots. Fine for a mod.
2. **Line of sight check** from muzzle to target, from section 9.
3. **Camera origin for blocked shots.** Spawn at the camera if the muzzle line is blocked. Ugly but fair.

For Drogoz, option 1 or 2 is right. The rocket is a slow projectile, so players do not expect perfect edge behaviour.

---

## 11. Test checklist

1. Stand still, fire, confirm the rocket starts at the barrel, not the face.
2. Turn the camera 90 degrees instantly and fire. The rocket must still go to the crosshair.
3. Fire while running. The muzzle moves 60 cm, the shot must still hit the crosshair.
4. Fire while airborne. `booster_aim`/`booster_fire` change the pose a lot, repeat test 2.
5. Reload, then fire immediately. The muzzle must not spawn from the reload position.
6. Fire at a wall 1 metre away. The rocket must not spawn inside the wall.

Test 5 is the one that exposes the timing bug. If the rocket appears near the chest, the fire is happening in `OnEnter` again.

---

## 12. See also

| Topic | File |
| --- | --- |
| Clip names and meanings | `ANIMATION_BINDINGS.md` |
| Transition timings | `TRANSITIONS_AND_STATE_FLOW.md` |
| Rocket and Fire Spit models | `VFX_AND_PROJECTILES.md` |
