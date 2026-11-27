# Drogoz Survivor Port for Risk of Rain 2

## Goal and scope

Build a Risk of Rain 2 survivor mod that ports the kit of Drogoz from Paladins. The kit is a Rocket Launcher weapon, Fire Spit, Salvo, Thrust, and the passive Booster (jetpack with a fuel meter). Two talents are required: Combustible and Fusillade. The ultimate, Dragon Punch, is out of scope and must not be implemented.

Two rules apply to every number in this plan. First, damage is always written as a damage percentage, the way vanilla skill descriptions do it. Second, debuffs use vanilla keywords and stack counts (for example Ignite) wherever a vanilla effect exists, and a custom debuff is created only when no vanilla one fits.

The agent should work through the phases in order. Finish a phase, check its "Done when" line, then move on. Anything marked as a proposal is a starting value to tune in playtests, not a sourced fact.

## Kit specification

All damage values below are proposals. They come from scaling the Paladins numbers (rocket 850, Fire Spit detonation 900, Salvo rocket 250) at 1 percent per 0.4 Paladins damage, then rounding. Re-tune after testing against Commando and Mage.

| Part | Slot | Specification |
| --- | --- | --- |
| Rocket Launcher | Primary | Fire a rocket for 340% damage. Six stocks, one rocket every 0.85s, 1.8s reload that restores all stocks. Splash and direct hits use the same 340% base damage, but direct hits are flagged for Fusillade. Splash uses gradual distance falloff and keeps 50% damage at the edge. Rockets knock Drogoz back when he is caught in the blast, like RocketSurvivor but toned down, with a config multiplier. Self damage is a config option, default on at 25%. |
| Fire Spit | Secondary | Slow projectile, 8s cooldown. A direct hit deals 60% damage and applies the Mark debuff. Shooting the spit with a rocket or Salvo explosion detonates it for 360% damage in a large radius. Paladins sources disagree on the Mark duration (3s or 4s), so use 4s. |
| Mark | Debuff | Enemies hit directly take 30% more damage from the Drogoz player for 4s. See the debuff note below. |
| Thrust | Utility | Launch Drogoz upward and slightly forward, 11s cooldown. The cooldown is reduced by 1.5s (proposal) for each enemy hit by Fire Spit. |
| Salvo | Special | 20s cooldown. Consumes all remaining primary stocks and fires them in rapid succession, 100% damage per rocket, so 600% at most with six rockets. Bonus damage against shielded enemies is a config option because Paladins sources disagree (100% or 200%). A 0.5s reload delay follows. |
| Booster | Passive | Hold jump in the air to fly, draining a fuel meter. Fuel refills after a delay from the last use. Ground refill is faster, but air refill is allowed. Capacity is a free design value. |

Draft skill text in vanilla style, to be refined during Phase 1:

Rocket Launcher: "Fire a rocket for 340% damage. Hold up to 6." Fire Spit: "Spit a flaming glob for 60% damage and Mark the target, making it take 30% more damage from you for 4s. Shoot the glob to detonate it for 360% damage." Thrust: "Launch into the air. Reduce this cooldown by 1.5s for each enemy hit by Fire Spit." Salvo: "Fire all loaded rockets at once for 100% damage each."

## Fire Spit hit event

Fire Spit has three effects that all depend on the same question, "which enemies did this spit hit". Build one server-side method, called once per enemy per spit, from only two places: the spit's direct hit and the results of the detonation blast. It must never be called from a damage hook or from a damage over time tick, because the requirement is that Combustible's damage over time must not count toward Thrust.

For each enemy the method does three things. It applies Mark if the hit was direct. It applies Combustible's effect if that talent is selected. It reports the enemy to the owner so Thrust's cooldown can be reduced by 1.5s for each reported enemy. Count each enemy once per spit, even if it is hit by both the direct hit and the blast.

Mark note: a vanilla debuff that raises damage taken and fits this use was not found. The Death Mark debuff exists but is tied to the Death Mark item and boosts all damage, so it is not suitable. The agent should check the Debuffs section of https://riskofrain2.wiki.gg/wiki/Status_Effects once more (the section was not readable when this plan was written) and otherwise create a custom BuffDef. Flag the custom buff as a debuff so it also counts toward the four unique debuffs that Death Mark looks for (see https://riskofrain2.wiki.gg/wiki/Death_Mark). The bonus applies to the Drogoz player's own non-damage-over-time hits by default.

## Talents

Combustible, Fusillade, Wyrm Jets, and Reign of Terror sit in a custom Talent skill family, so the loadout screen picks one talent. A config option enables both Combustible and Fusillade at once, default off.

Combustible, draft text: "Ignite. Fire Spit knocks enemies back and applies 1 stack of Burn." Every enemy that the Fire Spit hit event reports gets knockback force from the detonation and Burn applied through the vanilla Ignite system, with the stack count in a config entry (default 1). In the vanilla wording, Ignite deals an additional 50% total damage over time, so at the default one stack costs about 180% total on a 360% detonation. That is stronger than the roughly one third that Paladins gives, so if it tests too strong, lower the stack count's damage by reducing the detonation coefficient while Combustible is selected. The Paladins 2s duration is not preserved on purpose, because vanilla Burn has its own duration and interacts with Ignition Tank and Death Mark.

Fusillade, draft text: "Direct hits with Rocket Launcher and Salvo deal 25% more damage." Direct hits are multiplied by 1.25, so a rocket becomes 425%. Splash damage is unaffected.

Wyrm Jets doubles Booster maximum vertical speed and increases vertical acceleration by 57%. Fuel use does not change.

Reign of Terror makes Salvo activate instantly, refills 6 primary rockets, transforms Primary into an automatic six-rocket barrage, and reduces Salvo cooldown by 5 seconds. Reload starts after the barrage.

## Technical approach and references

Use BepInEx with R2API, starting from the HenryTutorial template. Skills follow the chain SkillLocator, GenericSkill, SkillDef, EntityState. Register content with R2API ContentAddition (AddEntityState, AddSkillDef, AddSkillFamily, and the buff and projectile registration it offers). Use PrefabAPI for cloned prefabs and RecalculateStatsAPI for any stat changes. Combustible uses the vanilla Burn debuff, so no custom DoT registration is needed.

References to read before coding:

- R2Wiki Skills page: https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Assets/Skills/
- R2Wiki Cookbook (SkillDef fields, SkillFamily, GenericSkill): https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Cookbook/
- HenryTutorial wiki, section 1 on state machines and skills: https://github.com/ArcPh1r3/HenryTutorial/wiki/Tutorial
- R2API wiki module list: https://github.com/risk-of-thunder/R2API/wiki
- Vanilla status effects and keyword wording (Ignite, Burn): https://riskofrain2.wiki.gg/wiki/Status_Effects and https://riskofrain2.wiki.gg/wiki/Artificer
- Survivor gotchas from other mods: https://github.com/rehan-remade/universal-modder/tree/main/knowledge/games/risk-of-rain-2
- Reference mod for a rocket primary with self knockback: https://github.com/Moffein/RocketSurvivor

About RocketSurvivor: its README describes a blast jumping survivor built on the HenryMod template, with source under the HenryMod folder of the repository, and it uses the MIT license. The README says that rocket knockback on non-boss enemies scales with enemy mass up to 250kg, and that one of its skill variants removes blast falloff. The agent should clone the repository and read how it builds the rocket projectile and explosion, how it applies knockback to the owner, and how it handles momentum while airborne, then adapt that approach rather than inventing one. The source code could not be read while this plan was written, so file names and exact methods are unknown. If any code is copied, keep the MIT license notice and credit the author. Drogoz must be more restrained than that mod, so every knockback value goes behind a config multiplier, starting below RocketSurvivor's strength. Because Booster also moves the player, test that rocket knockback and the jetpack do not stack into unintended speed.

Items the sources did not confirm, which the agent must verify against current game and R2API versions before writing code: the exact projectile registration call, how to apply a chosen number of Burn stacks (for example repeated DotController inflict calls versus the Ignite damage type), how to reduce a skill's remaining cooldown from code, how to notify the owning client from a server-side projectile (the owner's skill cooldowns are simulated on the owner's client, so a network message or networked component is likely needed), the right TakeDamage hook for Mark, whether the game's jetpack controller can be reused for Booster, and how to do stock-based ammo with a reload.

Paladins reference values behind the proposals: Rocket 850 damage, 0.85s, 6 ammo, 1.8s reload; Fire Spit direct hit 150 plus a 30% damage bonus for 3s to 4s depending on the source, detonation 900 (older sources say 1000), 8s cooldown; Salvo 250 per rocket, 20s cooldown; Thrust 11s cooldown; Combustible adds knockback and 300 over 2s; Fusillade adds 25% on direct hits. Sources: villains.fandom.com/wiki/Drogoz, paladins.guru/guide/SoNfrndrB, paladins.guru/guide/AQS85uA8b, paladins.fandom.com/wiki/Damage_Taken. The Thrust refund from Fire Spit is the user's own design, loosely based on the Paladins card Condescension.

Package verification is recorded in `tools/paladins_verified_values.md`. The supplied `TgGame.upk` proves Loogie gravity scale 0.7, rocket explosion flags, Thrust movement flags, Salvo ammo behavior, and Booster lockout timings. A raw parser checked 441 scalar values with 0 mismatches. The package does not store final damage, cooldown seconds, fuel amounts, projectile speed, or projectile range. The proposal values above remain in use until another source or a playtest verifies them.

## Phases

### Phase 0: Project setup

Clone the HenryTutorial template, rename namespaces, and get an empty plugin loading in an r2modman profile with a placeholder body (a Commando clone is fine). Done when the mod builds, loads without errors, and the survivor appears on the character select screen.

### Phase 1: Body, skill slots, localization

Register the body and survivor, create the five skill slots (primary, secondary, utility, special, Talent) and the passive display, and add language tokens using the draft skill text above. Each skill gets its own EntityState type. Entity states are rebuilt by type on remote clients and cannot take constructor arguments, so any variation must be a separate subclass or data read from a shared table. Done when every slot shows a name and icon placeholder in the loadout screen and in game, and activating each skill runs an empty state with no exceptions.

### Phase 2: Rocket Launcher

Create the rocket projectile prefab (network-registered, impact explosion, 340% damage). Use six stocks, one shot per 0.85s, and a 1.8s reload that restores all stocks. Mark direct hits separately from splash, because Fusillade needs that distinction. Distance falloff on the explosion is optional and should be a config. Before writing the projectile, read RocketSurvivor's rocket and explosion setup and adapt it, including the self knockback, which here is toned down behind a config multiplier. Done when a single player can fire six rockets, reload, see correct damage numbers for direct hits and splash, and get a modest blast jump from a rocket fired at their feet.

### Phase 3: Booster and Thrust

Add a Booster component that holds a fuel value, drains while jump is held in the air, and refills after a delay from the last use. Refill works in the air and is faster on the ground. Add Thrust as the utility with an 11s cooldown. Give Thrust a public method that reduces its remaining cooldown by a number of seconds, because Phase 4 will call it. Done when Drogoz can launch, hover on fuel, run out, fall, and recharge, with the fuel meter visible as a HUD element or debug readout, and the cooldown reduction method works when called from a console command.

### Phase 4: Fire Spit, Mark, and the hit event

Create the slow spit projectile with an 8s cooldown. Implement the Fire Spit hit event described above, called from the direct hit and from the detonation blast results. A direct hit deals 60% and applies Mark. A rocket or Salvo explosion overlapping an undetonated spit detonates it for 360% in a large radius. Keep a static list of live spits so explosions can find them cheaply. Each reported enemy reduces Thrust's cooldown by 1.5s through the owner notification. Open question to confirm on the Paladins wiki: whether a spit that directly hits is consumed, and whether an untouched spit detonates by itself after a timeout. Default to consumed on direct hit and a short timeout detonation. Done when the spit, the Mark bonus, rocket-triggered detonation, and the Thrust cooldown reduction all work in a single player test, and a Burn tick (tested with any vanilla source of Burn) does not reduce Thrust's cooldown.

### Phase 5: Salvo

The special has a 20s cooldown. On use, read the current primary stocks, consume all of them, and fire that many rockets in rapid succession at 100% each, then apply the 0.5s reload delay to the primary. Salvo rockets use the same projectile type as the primary, with the shield bonus kept as a config. Salvo explosions must also detonate spits. Done when Salvo fires exactly as many rockets as were loaded and interacts correctly with Fire Spit.

### Phase 6: Talents

Combustible: add knockback force to the detonation blast, and apply the configured number of Burn stacks through the vanilla Ignite system to every enemy the hit event reports. Fusillade: rocket and Salvo hits flagged as direct deal x1.25. Implement both as a Talent skill family with two SkillDefs, read at runtime by a controller on the body. Saved loadouts are keyed by SkillDef name, so choose the names once and never change them. Done when each talent can be picked in the loadout, its effect is observable and numerically correct, the other talent's effect is absent, and Combustible's Burn is visible on enemies without affecting Thrust's cooldown.

### Phase 7: Multiplayer, AI, and stability

Test with two clients. Check that rockets, spits, Mark, Burn, fuel, and the Thrust cooldown reduction are consistent across clients, especially when the host owns the spit and a client owns the survivor. Confirm that AI copies of the survivor (for example Vengeance umbras) do not freeze. The known cause is a held-press AI driver on a must-key-press skill, and the fix is tap-continuous drivers or a skill that refuses AI bodies. The ClientPredictedProjectiles mod on Thunderstore is worth testing alongside this one for rocket latency, but do not make it a hard dependency. Done when a two-player session runs a full stage without desync or exceptions.

### Phase 8: Balance and polish

Replace placeholder visuals, icons, and sounds, tune all values behind config entries, and write the Thunderstore manifest and README. Done when every tunable number from this plan (damage percentages, Mark bonus and duration, Thrust refund per enemy, Burn stack count, Fusillade multiplier, shield bonus, self damage) is a config entry with its default listed in the README.

## Open items for the user

Final stat line for the body (health, damage, armor), whether the Mark should also boost allies as one source claims, the Thrust refund per enemy (1.5s is a proposal), and whether Dragon Punch should stay out for good or leave a stub for later. Everything else can proceed with the defaults above.
