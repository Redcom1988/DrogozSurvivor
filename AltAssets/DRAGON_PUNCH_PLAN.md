# Dragon Punch — implementation plan

Alternate special skill for Drogoz, built from the `ability_01_*` animation set.

Status: **plan only, nothing implemented yet.**

---

## 1. What the skill does

| Property | Value |
| --- | --- |
| Slot | Special, alternate variant next to Salvo |
| Name | Dragon Punch |
| Description | "Unleash your fury to jet through the air and hunt down an enemy dealing 8000% damage on a single enemy. Executing if enemy is under 35% health." |
| Cooldown | 30 s |
| Channel | 2.0 s, position frozen, no gravity, no crowd control |
| Flight | up to 6 s, full 3D along the aim direction, no gravity |
| Damage | 8000% of **base** damage. Flat. Nothing can raise it |
| Execute | target under 35% health dies in one hit |
| On hit | all momentum removed |
| On timeout or cancel | momentum preserved, 30% cooldown refunded |
| Terrain | does not trigger or end the punch |
| Enemies | cannot be passed through once damaged |
| Proc coefficient | 3.0 |
| Aggro | enemies fixate on the player while punching (**Sitting Duck**, an amplified Easy Target) |

---

## 2. Open questions

| # | Question | Recommended default |
| --- | --- | --- |
| 1 | "If no kill, make it all on kill effect once" — should the bonus payload fire only on a kill? | Damage always applies. A bonus impact burst fires **once**, only if the target dies. |
| 2 | Does the 30% refund apply on a kill too? | No. Refund on timeout and on cancel only. A kill pays the full 30 s cooldown. |

Everything else is decided.

---

## 3. Damage model

**8000% is a flat multiplier and cannot be increased.**

That means use `characterBody.baseDamage`, **not** `damageStat`.

| Field | Includes | Use |
| --- | --- | --- |
| `damageStat` | level, items, buffs, attack speed modifiers | do not use |
| `baseDamage` | level only | **use this** |

```csharp
float damage = characterBody.baseDamage * 80f;   // 8000%
```

`baseDamage` still rises with level, which is unavoidable in RoR2. What it excludes is every item and buff multiplier, which is what "flat" means here.

~80 is the multiplier for 8000%.

---

## 4. Skill definition

New file: `Characters/Survivors/Drogoz/SkillStates/DragonPunchSkillDef.cs`

```csharp
public class DragonPunchSkillDef : SkillDef
{
    public override bool CanExecute(GenericSkill skillSlot)
    {
        if (IsFlying(skillSlot))
            return false;          // the cancel skill handles the second press
        return base.CanExecute(skillSlot);
    }

    public override bool IsReady(GenericSkill skillSlot)
    {
        return !IsFlying(skillSlot) && base.IsReady(skillSlot);
    }

    static bool IsFlying(GenericSkill skillSlot)
    {
        CharacterBody body = skillSlot.characterBody;
        DrogozDragonPunchComponent punch =
            body ? body.GetComponent<DrogozDragonPunchComponent>() : null;
        return punch && punch.IsFlying;
    }
}
```

### Registration

In `DrogozSurvivor.InitializeSkills`, after `SalvoDef`:

```csharp
DragonPunchDef = CreateSkill("DrogozDragonPunch",
    TokenPrefix + "SPECIAL_DRAGON_PUNCH_NAME",
    TokenPrefix + "SPECIAL_DRAGON_PUNCH_DESCRIPTION",
    typeof(DragonPunch), 1, DrogozConfig.DragonPunchCooldown.Value, 1, 1, true, true);
DragonPunchDef.dontAllowPastMaxStocks = false;
DragonPunchDef.keywordTokens = new[]
{
    "KEYWORD_AGILE",
    TokenPrefix + "KEYWORD_SITTING_DUCK"
};

DragonPunchCancelDef = CreateSkill("DrogozDragonPunchCancel",
    TokenPrefix + "SPECIAL_DRAGON_PUNCH_NAME",
    TokenPrefix + "SPECIAL_DRAGON_PUNCH_CANCEL_DESCRIPTION",
    typeof(DragonPunchCancel), 1, 0f, 0, 0, true, false, true);
DragonPunchCancelDef.rechargeStock = 0;

DragonPunchDef.icon = LoadBundleSprite("skill_dragonpunch");
DragonPunchCancelDef.icon = DragonPunchDef.icon;

Modules.Skills.AddSpecialSkills(bodyPrefab, SalvoDef, DragonPunchDef);
```

### Tokens

```
DROGOZ_SURVIVOR_SPECIAL_DRAGON_PUNCH_NAME=Dragon Punch
DROGOZ_SURVIVOR_SPECIAL_DRAGON_PUNCH_DESCRIPTION=Unleash your fury to jet through the air and hunt down an enemy dealing 8000% damage on a single enemy. Executing if enemy is under 35% health.
DROGOZ_SURVIVOR_SPECIAL_DRAGON_PUNCH_CANCEL_DESCRIPTION=Cancel Dragon Punch and refund 30% of the cooldown.
DROGOZ_SURVIVOR_KEYWORD_SITTING_DUCK=Sitting Duck
DROGOZ_SURVIVOR_KEYWORD_SITTING_DUCK_DESCRIPTION=Enemies strongly prefer to attack you while you channel Dragon Punch.
```

### Icon

Extract from the game:

```
umodel_64.exe -path="C:\Games\Tempest\8.1 (2)" -game=smite -png -export ^
  -out=<temp> DROGOZ_UI_ASSETS_SF ability_drogoz_dragonpunch
```

Copy the PNG into the bundle as `skill_dragonpunch`.

---

## 5. State machine

```
DragonPunch
    channel 2.0 s  ->  flight up to 6 s  ->  impact / recovery
    |
    +-- enemy hit   ->  damage + execute  ->  momentum zeroed  ->  posthit  ->  main
    +-- 6 s out     ->  refund 30%, momentum kept    ->  recovery  ->  main
    +-- cancel      ->  refund 30%, momentum kept    ->  recovery  ->  main
    +-- terrain     ->  ignored, keep flying

DragonPunchCancel
    runs one frame, tells the punch to stop, returns to main
```

### Timings

| Phase | Duration | Clip | Notes |
| --- | --- | --- | --- |
| Channel | **2.0 s** | `ability_01_prehit` | exactly 60 frames at 30 fps, so play the whole clip |
| Channel, already airborne | 2.0 s | `ability_01_prehit_midair` | same length |
| Flight | **6.0 s** max | `ability_03_loop` held, or `booster_idle` | the loop is 19 frames, so it repeats |
| Impact | 0.35 s | `ability_01_posthit` | damage lands on frame 0 |
| Recovery | 0.25 s | `ability_01_posthit` continues | blend out at 0.15 s |

2.0 s matches `ability_01_prehit` frame-for-frame, so no trimming and no time-scaling is needed. That is the cleanest option and it is why the channel should be 2 s.

---

## 6. Movement

### Channel: frozen

```csharp
characterMotor.velocity = Vector3.zero;
characterMotor.Motor.Gravity = Vector3.zero;
characterMotor.Motor.ForceUnground();
```

Restore both on exit, including when the player dies mid-punch. Save the original `Gravity` in `OnEnter`.

### Flight

```csharp
Vector3 dir = inputBank.aimDirection;      // pitch included, so up and down work
characterMotor.velocity = dir * speed;
```

- Re-read `aimDirection` every `FixedUpdate`, so the player can steer.
- No gravity for the whole flight.
- Speed from config, default `70`.
- Hard stop at 6 s.

### Terrain

Terrain does **not** end the punch. If the character motor blocks against a wall, the punch keeps running until the 6 s expire. Do not call a wall-check, and do not refund on contact.

### Momentum rules

| End reason | Velocity after |
| --- | --- |
| Enemy hit | **zero** |
| 6 s timeout | **kept** at flight speed, along the last direction |
| Cancel | **kept** at flight speed, along the last direction |

```csharp
void EndPunch(bool hitEnemy)
{
    characterMotor.Motor.Gravity = originalGravity;
    if (hitEnemy)
        characterMotor.velocity = Vector3.zero;
    // otherwise leave characterMotor.velocity untouched
}
```

Keeping momentum means the player keeps flying after a cancel, which matches the request.

---

## 7. Hit detection

Only enemies end the punch. Terrain is ignored.

```csharp
int mask = LayerIndex.entityPrecise.mask;
float step = Mathf.Max(0.5f, speed * Time.fixedDeltaTime);

if (Physics.SphereCast(transform.position, 1.6f, dir, out RaycastHit hit,
        step, mask, QueryTriggerInteraction.Ignore))
{
    HurtBox hurtBox = hit.collider.GetComponent<HurtBox>();
    if (hurtBox && hurtBox.healthComponent &&
        !damaged.Contains(hurtBox.healthComponent))
    {
        Impact(hurtBox.healthComponent);
    }
}
```

`damaged` is a `HashSet<HealthComponent>`. An enemy that has already been damaged can never be hit twice, which enforces "cannot pass through an enemy it has already damaged": the first hit ends the punch.

Use `SphereCast`, not `OverlapSphere`, so a fast punch cannot tunnel through a thin enemy.

---

## 8. Damage and execute

```csharp
void Impact(HealthComponent victim)
{
    damaged.Add(victim);

    bool execute = !victim.body.immuneToExecutes &&
                   victim.combinedHealth / victim.fullCombinedHealth <= 0.35f;

    float damage = execute
        ? victim.combinedHealth + 1f
        : characterBody.baseDamage * 80f;      // 8000%, flat

    DamageInfo info = new DamageInfo
    {
        attacker = gameObject,
        inflictor = gameObject,
        damage = damage,
        position = victim.transform.position,
        force = Vector3.zero,
        crit = RollCrit(),
        damageColorIndex = DamageColorIndex.Default,
        procCoefficient = 3.0,
        damageType = new DamageTypeCombo(DamageType.Generic,
            DamageTypeExtended.Generic, DamageSource.Special)
    };

    victim.TakeDamage(info);
    EndPunch(hitEnemy: true);
}
```

Notes:

- `immuneToExecutes` protects bosses. Respect it.
- Shields absorb unless `DamageType.BypassBlock` is added. Default: shields absorb.
- One victim per cast.
- The execute branch uses `combinedHealth`, so shields do not save the target.

---

## 9. On-kill payload (open question 1)

Only if the hit kills:

```csharp
if (victim.health <= 0f && !payloadFired)
{
    payloadFired = true;
    new BlastAttack
    {
        attacker = gameObject,
        inflictor = gameObject,
        baseDamage = characterBody.baseDamage * 4f,
        baseForce = 0f,
        radius = 6f,
        position = victim.transform.position,
        procChainMask = default,
        procCoefficient = 1f,
        teamIndex = GetTeam(),
        damageType = new DamageTypeCombo(DamageType.Generic,
            DamageTypeExtended.Generic, DamageSource.Special)
    }.Fire();
}
```

Guarded by `payloadFired`, so it can only happen once per cast.

---

## 10. Cancel

Uses the transformation controller, like Salvo, but on the **special**, never the primary.

### Component

`Components/DrogozDragonPunchComponent.cs`

```csharp
public class DrogozDragonPunchComponent : MonoBehaviour
{
    public SkillDef cancelSkillOverride;
    public bool IsFlying { get; private set; }
    bool cancelRequested;

    internal void SetFlying(bool value) => IsFlying = value;
    internal void RequestCancel() => cancelRequested = true;
    internal bool ConsumeCancel()
    {
        bool value = cancelRequested;
        cancelRequested = false;
        return value;
    }
}
```

### Wiring

```csharp
SkillTransformationController controller = bodyPrefab.GetComponent<SkillTransformationController>();
if (!controller) controller = bodyPrefab.AddComponent<SkillTransformationController>();
if (controller.transformationSkillDefs == null)
    controller.transformationSkillDefs = new List<SkillTransformationController.SkillDefRelationship>();

controller.transformationSkillDefs.Add(new SkillTransformationController.SkillDefRelationship
{
    skillDef = DragonPunchDef,
    overrideSkillDef = DragonPunchCancelDef,
    priority = GenericSkill.SkillOverridePriority.Override
});
```

### The catch

Verify in the assembly when `SkillTransformationController` applies the override. If it applies whenever the base skill is out of stock, the cancel would be live for the whole 30 s cooldown.

Do both of these:

1. Add the relationship in `DragonPunch.OnEnter`, remove it in `OnExit`.
2. Gate `DragonPunchCancelSkillDef.CanExecute` on `IsFlying`.

### Early-press guard

Do not allow a cancel in the first 0.15 s of the channel, or the skill can be cancelled instantly by a double tap and becomes a free refund.

---

## 11. Crowd control immunity

While punching, the player must ignore stun, freeze, shock and similar. Damage still applies.

RoR2 applies these through `SetStateOnHurt`:

```csharp
On.RoR2.SetStateOnHurt.SetStun += (orig, self, duration) =>
{
    if (HasPunchBuff(self)) return;
    orig(self, duration);
};
On.RoR2.SetStateOnHurt.SetFrozen += (orig, self, duration) =>
{
    if (HasPunchBuff(self)) return;
    orig(self, duration);
};
On.RoR2.SetStateOnHurt.SetShock += (orig, self, value) =>
{
    if (HasPunchBuff(self)) return;
    orig(self, value);
};
```

`HasPunchBuff` checks the buff from section 12. Hook registration belongs in the mod's hook installer, and must be installed once.

Verify the exact `SetStateOnHurt` signatures in the current RoR2 build before wiring. If a signature changed, hook the caller instead.

Freeze also exists as a damage type. If `DamageType.Freeze2s` is passed in `TakeDamage`, clear that flag for the punching body in a `TakeDamage` hook.

---

## 12. Sitting Duck

Sitting Duck is an **amplified version of Easy Target**, with its own keyword and its own buff.

### How Easy Target works today

`Components/DrogozAirAggroComponent.cs` runs every `AirAggroCheckInterval` seconds while the player is airborne. For each enemy AI it:

1. skips the AI if it has no current target
2. skips if the AI is further than `AirAggroRadius` from Drogoz
3. skips if there is no line of sight
4. skips if the AI's current target is closer than `AirAggroMaxDistanceRatio` times its distance to Drogoz
5. otherwise retargets with a probability that falls off with distance

The buff itself is cosmetic. The retargeting is the real effect.

### What Sitting Duck adds

| Behaviour | Easy Target | Sitting Duck |
| --- | --- | --- |
| Radius | config, default 40 | config, default 80 |
| Chance | config, default about 0.5 | **1.0**, always |
| Distance ratio limit | config, default 2 | **infinite**, distance never disqualifies |
| Check interval | config, default 0.5 s | **0.15 s** |
| Attention duration | config, default 4 s | **10 s** |
| Enemies with no target | skipped | **included** |
| Applies while grounded | no | **yes**, covers the 2 s channel |
| Applies while flying | yes | yes |

So during Dragon Punch, every enemy with line of sight inside 80 units switches to the player almost immediately, even if it was busy with another target or had none.

### New buff

New file: `Modules/DrogozSittingDuck.cs`, modelled on `DrogozEasyTarget.cs`.

```csharp
internal static class DrogozSittingDuck
{
    internal static BuffDef buffDef;

    internal static void Init()
    {
        if (buffDef) return;
        buffDef = Content.CreateAndAddBuff(
            Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "SITTING_DUCK",
            DrogozEasyTarget.buffDef ? DrogozEasyTarget.buffDef.iconSprite : null,
            new Color(0.65f, 0.05f, 0.05f),
            false, true);
        buffDef.isCooldown = false;
        buffDef.isHidden = false;
    }

    internal static void Apply(CharacterBody body) { /* same shape as DrogozEasyTarget */ }
    internal static void Remove(CharacterBody body) { /* same shape as DrogozEasyTarget */ }
}
```

Give it a distinct icon later if you want. The colour is what the player sees first.

### New component

New file: `Components/DrogozSittingDuckComponent.cs`.

It is a copy of `DrogozAirAggroComponent` with four changes:

1. The gate is `IsPunching`, not `!isGrounded`.
2. `FocusEnemy` does not skip AIs with no target.
3. The chance and ratio checks are removed, so the retarget is unconditional when in radius with line of sight.
4. Timings come from the `SittingDuck*` config keys.

The good news: the retargeting code is already correct and tested. Copy it, do not rewrite it.

### Suppress Easy Target during the punch

Both buffs on one character means two icons and competing retarget checks.

```csharp
// in DrogozAirAggroComponent.FixedUpdate, before applying Easy Target
DrogozSittingDuckComponent duck = body.GetComponent<DrogozSittingDuckComponent>();
if (duck && duck.IsActive)
{
    DrogozEasyTarget.Remove(body);
    return;
}
```

So the punch owns the aggro while it runs, and Easy Target takes over when it ends.

### Keyword

Add to the skill's `keywordTokens`:

```csharp
DragonPunchDef.keywordTokens = new[]
{
    "KEYWORD_AGILE",
    TokenPrefix + "KEYWORD_SITTING_DUCK"
};
```

The language lines are in section 4.

### Lifecycle

| Moment | Action |
| --- | --- |
| `DragonPunch.OnEnter` | `DrogozSittingDuck.Apply(characterBody)` |
| `DragonPunch.OnExit` | `DrogozSittingDuck.Remove(characterBody)` |
| Death mid-punch | `OnExit` still runs, so the buff clears |

If the buff ever sticks, check that `OnExit` is reached on death. RoR2 does call `OnExit` when the entity dies.

---

## 13. Animation

| Phase | Clip | Layer |
| --- | --- | --- |
| Channel, grounded | `ability_01_prehit` (60 f, play whole) | FullBody, Override |
| Channel, airborne | `ability_01_prehit_midair` (60 f) | FullBody, Override |
| Flight | `ability_03_loop` held, or `booster_idle` | FullBody, Override |
| Impact and recovery | `ability_01_posthit` (15 f) | FullBody, Override |

From `TRANSITIONS_AND_STATE_FLOW.md`:

- `ability_01_posthit` ends **30.3 from the aim pose** on the visible body, the widest gap of any ability. Blend out over **0.15 s**. Do not cut.
- `ability_01_prehit` ends 1465 away from everything. It is a wind-up. Never blend out of it directly, always go through `posthit`.
- All of these are full-body, so use `FullBody, Override`.

Optional steering feedback: hold `ability_01_aim_*` on `Gesture, Override` during flight, updating the pose from the aim direction.

---

## 14. VFX and audio

| Moment | Asset |
| --- | --- |
| Channel | `fxDrogozThrust.prefab` at rising rate, scaled up over 2 s |
| Flight | the same prefab on the 6 `wingfx` bones at full rate |
| Impact | a new burst, or reuse `fxDrogozFireSpitExplosion.prefab` |
| Cancel | thruster off, no burst |

`fx_dragonslam_impact` exists in `DROGOZ_ASSETS_SF` as a particle system. It cannot be exported, so it would have to be rebuilt with particles.

---

## 15. Networking

- All movement and damage behind `isAuthority`.
- `IsFlying` and the cancel request are owner state.
- The cancel arrives through the skill system, so it is already server-validated.
- No RPCs for the flight. The state runs on both sides from the same activation.

---

## 16. Config keys

Section `DragonPunch` in `Modules/DrogozConfig.cs`:

| Key | Default | Purpose |
| --- | --- | --- |
| `DragonPunchCooldown` | 30 | seconds |
| `DragonPunchDamage` | 80 | multiplier on `baseDamage`, 8000% |
| `DragonPunchProc` | 3.0 | proc coefficient |
| `DragonPunchChannel` | 2.0 | seconds frozen |
| `DragonPunchFlightTime` | 6.0 | max seconds flying |
| `DragonPunchSpeed` | 70 | units per second |
| `DragonPunchRadius` | 1.6 | hit sphere radius |
| `DragonPunchExecuteThreshold` | 0.35 | health fraction |
| `DragonPunchRefund` | 0.30 | cooldown refund fraction |
| `DragonPunchCancelLockout` | 0.15 | seconds before cancel is allowed |
| `DragonPunchKillRadius` | 6 | on-kill payload radius |
| `DragonPunchKillDamage` | 4.0 | on-kill payload multiplier |
| `SittingDuckRadius` | 80 | retarget radius |
| `SittingDuckCheckInterval` | 0.15 | seconds between sweeps |
| `SittingDuckAttention` | 10 | seconds an AI keeps the new target |
| `SittingDuckAffectsUntargeted` | true | also grab AIs with no current target |
| `DragonPunchReignDamage` | 30 | cone damage multiplier, 3000% |
| `DragonPunchReignConeAngle` | 70 | full cone angle in degrees |
| `DragonPunchReignConeRadius` | 9 | cone reach |
| `DragonPunchReignProc` | 1.0 | cone proc coefficient |
| `DragonPunchReignResetOnKill` | true | full cooldown reset when the cone kills |

---

## 17. Files

### New

| File | Purpose |
| --- | --- |
| `SkillStates/DragonPunch.cs` | channel, flight, impact |
| `SkillStates/DragonPunchCancel.cs` | cancel state |
| `SkillStates/DragonPunchSkillDef.cs` | skill def with the flying guard |
| `SkillStates/DragonPunchCancelSkillDef.cs` | cancel def, gated on `IsFlying` |
| `Components/DrogozDragonPunchComponent.cs` | flying flag, cancel request |
| `Components/DrogozSittingDuckComponent.cs` | amplified retarget sweeps during the punch |
| `Modules/DrogozSittingDuck.cs` | Sitting Duck buff and apply/remove |

### Changed

| File | Change |
| --- | --- |
| `DrogozSurvivor.cs` | create both defs, add to the special family, wire the transformation |
| `Components/DrogozAirAggroComponent.cs` | skip Easy Target while Sitting Duck is active |
| `Modules/DrogozConfig.cs` | 16 new keys |
| `Modules/Tokens.cs` | 5 new tokens plus the rewritten Reign of Terror text |
| `Modules/DrogozSpecial.cs` (new) | `GetSpecial(body)` helper used by talents and skills |
| `Modules/Content.cs` or startup | call `DrogozSittingDuck.Init()` beside the other buffs |
| Hooks installer | CC immunity hooks |
| Unity bundle | `skill_dragonpunch.png` |

---

## 18. Test plan

1. **Cooldown.** 30 s after use.
2. **Channel.** During the 2 s the character must not slide, fall or be pushed.
3. **Vertical aim.** Aim up, activate. Must rise vertically.
4. **No gravity.** Release input mid-flight. No falling.
5. **Damage.** Should be 8000% of base damage, and **must not change** with damage items.
6. **Execute.** Target below 35% dies in one hit.
7. **Boss execute.** Boss below 35% takes damage but is not executed.
8. **Timeout.** 6 s with no hit, cooldown drops by 9 s, and momentum carries.
9. **Cancel.** Second press stops the punch, refunds 9 s, momentum carries.
10. **Double tap.** Instant cancel must not work during the 0.15 s lockout.
11. **Terrain.** Fly into a wall. The punch must not end and must not refund.
12. **No re-hit.** Circle back into the same enemy. It must not be hit again.
13. **CC immunity.** Get frozen by a Snowflake while punching. Nothing happens.
14. **Aggro.** Enemies must switch to the player during the punch, **including enemies that had no target**, and must stay on the player longer than Easy Target does. Compare side by side with a normal jump.
15. **Death mid-punch.** Gravity and control restored on respawn.
16. **Multiplayer.** Only the activator flies, both clients see the hit.
17. **Salvo untouched.** Salvo still works, its primary override unaffected.
18. **Talent: cone.** Equip Dragon Punch with Reign of Terror. The punch must hit several enemies in a 70 degree cone for 3000%, and must **not** execute a target below 35%.
19. **Talent: reset.** Kill at least one enemy with the cone. The special must be off cooldown immediately.
20. **Talent: no reset.** Hit enemies with the cone but kill nothing. The cooldown must stay.
21. **Talent: wording.** With Dragon Punch equipped, the Reign of Terror tooltip must describe the cone. With Salvo equipped, it must describe the old behaviour.
22. **Talent with Salvo.** Equip Salvo with Reign of Terror. The old behaviour must be unchanged.
23. **No silent trap.** Equip Dragon Punch with a non-special talent. Nothing must break, and the talent must still do its own job.

Tests 5, 11 and 13 are the ones most likely to fail.

---

## 19. Talent interaction

### The problem

There are four talents, in one loadout family:

| Talent | Focus | Depends on |
| --- | --- | --- |
| Combustible | primary, ignite | rocket launcher |
| Fusillade | primary, direct-hit crits | rocket launcher |
| Wyrm Jets | utility, heat shielding | thrust |
| **Reign of Terror** | **Salvo** | **the special** |

Three of the four do not care which special is equipped. Reign of Terror does:

- `SalvoSkillDef` checks `HasReignOfTerror` for cooldown and ammo rules.
- `Salvo` shortens the arm duration from 1 s to 0.15 s when it is active.

So if the player equips Dragon Punch, Reign of Terror does **nothing**. It is a dead talent slot. Yes, as written now, it would be useless.

### Options

| Option | What happens | Verdict |
| --- | --- | --- |
| A. Leave it | Selecting Reign of Terror with Dragon Punch wastes a slot | Bad, silent trap |
| B. Hide it | Reign of Terror disappears from the family when Dragon Punch is equipped | Works, but dynamic skill families are awkward in RoR2 |
| C. Warn in the text | Description says "requires Salvo" | Cheap, still a dead slot |
| D. **Adapt it** | Reign of Terror empowers whichever special is equipped | **Recommended** |

Option B is technically possible by re-resolving the loadout when the special changes, but RoR2 caches skill families per body and it tends to break on host migration. Not worth it for one talent.

### Recommended: one talent, two behaviours

Reign of Terror stays one skill in the family. The behaviour branches on the equipped special.

| Equipped special | Reign of Terror does |
| --- | --- |
| Salvo | unchanged: no ammo needed, 0.15 s arm time, cooldown reduction |
| Dragon Punch | converts the punch into a forward cone blast |
| anything else | cooldown reduction only |

#### Dragon Punch with Reign of Terror

| Property | Normal punch | With Reign of Terror |
| --- | --- | --- |
| Execute | yes, under 35% | **no** |
| Damage | 8000%, single target | **3000%, cone** |
| Shape | one enemy | **forward cone AOE** |
| On kill | nothing | **cooldown fully reset** |
| Proc | 3.0 | 1.0, because it hits many |
| Cooldown | 30 s | 30 s minus the talent's reduction |

So the talent trades a guaranteed execute on one target for area damage and a reset if it kills. It is a different playstyle, not a weaker one.

### Detecting the equipped special

```csharp
internal static SpecialKind GetSpecial(CharacterBody body)
{
    if (!body || !body.skillLocator || !body.skillLocator.special)
        return SpecialKind.None;

    SkillDef def = body.skillLocator.special.skillDef;
    if (!def) return SpecialKind.None;

    if (def.skillName == "DrogozSalvo")       return SpecialKind.Salvo;
    if (def.skillName == "DrogozDragonPunch") return SpecialKind.DragonPunch;
    return SpecialKind.Other;
}
```

Match on `skillName`, not on the object, so it survives a reload of the skill defs.

#### Cone spec

| Field | Value |
| --- | --- |
| Origin | the impact point, or the player position on timeout or cancel |
| Direction | `inputBank.aimDirection` at the moment of impact |
| Full angle | 70 degrees, so 35 to each side |
| Radius | 9 |
| Damage | `baseDamage * 30` (3000%), flat |
| Falloff | none |
| Targets | enemies only, including the punched victim |

#### Cone code

`BlastAttack` is spherical, so a cone needs `BullseyeSearch`.

```csharp
void FireCone(Vector3 origin, Vector3 direction, CharacterBody owner)
{
    BullseyeSearch search = new BullseyeSearch
    {
        searchOrigin = origin,
        searchDirection = direction,
        maxAngleFilter = 35f,
        maxDistanceFilter = DrogozConfig.DragonPunchReignConeRadius.Value,
        teamMaskFilter = TeamMask.GetEnemyTeams(owner.teamComponent.teamIndex),
        filterByLoS = true,
        sortMode = BullseyeSearch.SortMode.None
    };
    search.RefreshCandidates();

    bool killed = false;
    foreach (HurtBox hurtBox in search.GetResults())
    {
        if (!hurtBox || !hurtBox.healthComponent || !hurtBox.healthComponent.alive)
            continue;

        DamageInfo info = new DamageInfo
        {
            attacker = owner.gameObject,
            inflictor = owner.gameObject,
            damage = owner.baseDamage * 30f,
            position = hurtBox.transform.position,
            force = Vector3.zero,
            crit = RollCrit(),
            damageColorIndex = DamageColorIndex.Default,
            procCoefficient = 1f,
            damageType = new DamageTypeCombo(DamageType.Generic,
                DamageTypeExtended.Generic, DamageSource.Special)
        };
        hurtBox.healthComponent.TakeDamage(info);
        if (hurtBox.healthComponent.health <= 0f)
            killed = true;
    }

    if (killed)
        ResetSpecialCooldown(owner);
}
```

`maxAngleFilter` is measured from `searchDirection`, so 35 gives a 70 degree cone. If the search behaves unexpectedly, fall back to a manual `InstanceTracker` loop with a `Vector3.Angle` test.

#### Reset on kill

```csharp
void ResetSpecialCooldown(CharacterBody body)
{
    GenericSkill special = body.skillLocator ? body.skillLocator.special : null;
    if (!special) return;
    special.rechargeStopwatch = special.GetFinalRechargeInterval();
}
```

That is a full reset, not a partial refund. It only fires when the cone actually kills.

#### Execute is disabled on this branch

Guard the existing execute check with the talent:

```csharp
bool reign = misc && misc.HasReignOfTerror;
bool execute = !reign && !victim.body.immuneToExecutes &&
               victim.combinedHealth / victim.fullCombinedHealth <= 0.35f;
```

When Reign is on, every punch hit takes the cone path instead of the single-target path.

### Dynamic description

You asked for the text to match the equipped special. RoR2 reads `skillDescriptionToken` as a fixed string, so this needs one of three approaches.

| Approach | Result | Notes |
| --- | --- | --- |
| Static text covering both | "Empowers your special. Salvo: ... Dragon Punch: ..." | Safe, no hooks, slightly long |
| **Runtime swap for the local player** | Matches the selection exactly | Needs a hook, but correct |
| Two separate talents | One per special | Reintroduces dead slots |

Recommended: the middle one.

Hook `Language.GetString` for the token and pick the branch from the local player's special:

```csharp
On.RoR2.Language.GetString_string += (orig, token) =>
{
    if (token != TokenPrefix + "MISC_REIGN_OF_TERROR_DESCRIPTION")
        return orig(token);

    CharacterBody local = LocalUserManager.GetFirstLocalUser()?.cachedBody;
    if (local && DrogozSpecial.GetSpecial(local) == SpecialKind.DragonPunch)
        return Language.GetString(TokenPrefix + "REIGN_OF_TERROR_DESCRIPTION_PUNCH");
    return orig(token);
};
```

Two static tokens then exist, and the hook only decides which one the local player sees:

```
DROGOZ_SURVIVOR_MISC_REIGN_OF_TERROR_DESCRIPTION=Your Salvo needs no ammo, winds up almost instantly, and recharges faster.
DROGOZ_SURVIVOR_REIGN_OF_TERROR_DESCRIPTION_PUNCH=Dragon Punch becomes a cone blast dealing 3000% damage. It no longer executes, and killing anything resets its cooldown.
```

**Multiplayer note:** language text is global. Only the local player's own tooltip is redirected, which is the correct behaviour, because each client only reads its own loadout. Other players' tooltips are not rendered on your screen.

If that hook turns out to be fragile on the current build, fall back to the static combined text and drop this part.

### If you would rather not adapt it

Then hide the talent. The minimum acceptable version is one line in the description, so nobody wastes a slot without knowing.

Silence is the only bad answer.

---

## 20. See also

| Topic | File |
| --- | --- |
| Clip names | `ANIMATION_BINDINGS.md` |
| Transition timings | `TRANSITIONS_AND_STATE_FLOW.md` |
| Muzzle and projectile aim | `PROJECTILE_MUZZLE_AIM.md` |
| Thruster FX | `VFX_AND_PROJECTILES.md` |
