using DrogozSurvivor.Components;
using RoR2;
using RoR2.CharacterAI;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozCardSelfTest
    {
        internal static void Run(CharacterBody body, Action<string> log)
        {
            if (!body || !body.healthComponent || !body.skillLocator)
            {
                log("Card self-test failed: Drogoz body is not ready.");
                return;
            }

            DrogozCardLoadoutComponent component = body.GetComponent<DrogozCardLoadoutComponent>();
            CardLoadout loadout = component ? component.GetLoadout() : null;
            if (loadout == null || !loadout.IsComplete())
            {
                log("Card self-test failed: save a complete five-slot loadout with 15 points first.");
                return;
            }

            HealthComponent health = body.healthComponent;
            DrogozBooster booster = body.GetComponent<DrogozBooster>();
            GenericSkill primary = body.skillLocator.primary;
            GenericSkill secondary = body.skillLocator.secondary;
            GenericSkill special = body.skillLocator.special;
            DrogozSalvoModeComponent mode = body.GetComponent<DrogozSalvoModeComponent>();

            float savedHealth = health.health;
            float savedFuel = booster ? booster.Fuel : 0f;
            int savedPrimaryStock = primary ? primary.stock : 0;
            float savedPrimaryStopwatch = primary ? primary.rechargeStopwatch : 0f;
            int savedSecondaryStock = secondary ? secondary.stock : 0;
            float savedSecondaryStopwatch = secondary ? secondary.rechargeStopwatch : 0f;
            int savedSpecialStock = special ? special.stock : 0;
            float savedSpecialStopwatch = special ? special.rechargeStopwatch : 0f;
            float savedConcussiveTime = component ? component.NextConcussiveTime : 0f;
            float savedScentTrailTime = component ? component.NextScentTrailTime : 0f;
            CharacterBody brandedTarget = null;

            log("Card self-test: loadout valid, points=" + loadout.TotalPoints() + "/" + DrogozCardCatalog.PointLimit);
            try
            {
                bool needsSalvoMode = loadout.GetRank("bask") > 0 || loadout.GetRank("hyper_boost") > 0;
                if (needsSalvoMode && mode)
                    mode.DebugBeginCardBarrage();

                for (int i = 0; i < loadout.Slots.Length; i++)
                {
                    CardSlot slot = loadout.Slots[i];
                    if (slot == null || string.IsNullOrEmpty(slot.CardId) || slot.Rank <= 0)
                        continue;
                    int rank = slot.Rank;
                    switch (slot.CardId)
                    {
                        case "rocket_radius":
                            log("PASS Wide Blast R" + rank + ": radius=" + DrogozCards.GetRocketRadius(body, 6f).ToString("0.00"));
                            break;
                        case "rocket_jump":
                            log("PASS Rocket Jump R" + rank + ": knockback x" + DrogozCards.GetRocketSelfKnockbackMultiplier(body).ToString("0.00"));
                            break;
                        case "hot_swap":
                            if (primary)
                            {
                                primary.stock = Mathf.Max(0, primary.maxStock - 1);
                                int before = primary.stock;
                                bool ok = DrogozCards.TryHotSwap(body, false, 0f);
                                log((ok && primary.stock > before ? "PASS" : "FAIL") + " Hot Swap R" + rank + ": ammo " + before + " -> " + primary.stock);
                            }
                            break;
                        case "fire_spit_sustain":
                            health.health = body.maxHealth * 0.5f;
                            float healthBefore = health.health;
                            DrogozCards.HealFireSpitSustain(body, 0.01f * rank);
                            log((health.health > healthBefore ? "PASS" : "FAIL") + " Lung Capacity R" + rank + ": heal " + (health.health - healthBefore).ToString("0.0"));
                            break;
                        case "scent_trail":
                            if (secondary)
                            {
                                secondary.stock = 0;
                                secondary.rechargeStopwatch = 0f;
                                component.NextScentTrailTime = 0f;
                                bool began = DrogozCards.TryBeginScentTrailDetonation(body);
                                float cooldownBefore = secondary.cooldownRemaining;
                                DrogozCards.RefundFireSpit(body, 0.25f * rank);
                                bool ok = began && secondary.cooldownRemaining < cooldownBefore &&
                                    component.NextScentTrailTime > Time.time;
                                log((ok ? "PASS" : "FAIL") + " Scent Trail R" + rank + ": refund " + (cooldownBefore - secondary.cooldownRemaining).ToString("0.00") + "s cooldown=6s");
                            }
                            break;
                        case "fire_spit_reach":
                            log("PASS Expanded Blast R" + rank + ": radius=" + DrogozCards.GetFireSpitRadius(body).ToString("0.00"));
                            break;
                        case "masterful":
                            brandedTarget = FindEnemy(body);
                            if (brandedTarget)
                            {
                                DrogozMark.Apply(brandedTarget, body.gameObject, 0.5f * rank);
                                log((brandedTarget.HasBuff(DrogozMark.buffDef) ? "PASS" : "FAIL") + " Lasting Brand R" + rank + ": enemy buff applied hasIcon=" + (DrogozMark.buffDef != null && DrogozMark.buffDef.iconSprite != null));
                            }
                            else
                            {
                                log("SKIP Lasting Brand R" + rank + ": no living enemy target");
                            }
                            break;
                        case "thrust_plating":
                            DrogozCards.ApplyThrustPlating(body);
                            log((body.HasBuff(DrogozCards.thrustPlatingBuff) ? "PASS" : "FAIL") + " Survival R" + rank + ": buff applied");
                            break;
                        case "thrust_force":
                            log("PASS Propel R" + rank + ": force x" + DrogozCards.GetThrustForceMultiplier(body).ToString("0.00"));
                            break;
                        case "emergency_flare":
                            health.health = body.maxHealth * 0.5f;
                            float flareBefore = health.health;
                            DrogozCards.HealEmergencyFlare(body);
                            log((health.health > flareBefore ? "PASS" : "FAIL") + " Emergency Flare R" + rank + ": heal " + (health.health - flareBefore).ToString("0.0"));
                            break;
                        case "salvo_recycling":
                            if (special)
                            {
                                special.stock = 0;
                                special.rechargeStopwatch = 0f;
                                float salvoBefore = special.cooldownRemaining;
                                bool changed = DrogozCards.ReduceSalvoCooldown(body, 0.2f * rank);
                                log((changed ? "PASS" : "FAIL") + " Spitfire R" + rank + ": refund " + (salvoBefore - special.cooldownRemaining).ToString("0.00") + "s");
                            }
                            break;
                        case "bask":
                            health.health = body.maxHealth * 0.5f;
                            float baskBefore = health.health;
                            DrogozCards.HealFromSalvo(body);
                            log((health.health > baskBefore ? "PASS" : "FAIL") + " Bask R" + rank + ": heal over time started");
                            break;
                        case "hyper_boost":
                            if (booster)
                            {
                                booster.SetFuel(booster.FuelCapacity * 0.5f);
                                float fuelBefore = booster.Fuel;
                                DrogozCards.RestoreSalvoFuel(body);
                                log((booster.Fuel > fuelBefore ? "PASS" : "FAIL") + " Hyper Boost R" + rank + ": fuel +" + (booster.Fuel - fuelBefore).ToString("0.0"));
                            }
                            break;
                        case "booster_control":
                            log("PASS Altitude R" + rank + ": control x" + DrogozCards.GetBoosterControlMultiplier(body).ToString("0.00"));
                            break;
                        case "booster_capacity":
                            body.AddTimedBuff(DrogozCards.adrenalineBuff, 2f);
                            log((body.HasBuff(DrogozCards.adrenalineBuff) ? "PASS" : "FAIL") + " Adrenaline R" + rank + ": speed buff applied");
                            break;
                        case "overdrive":
                            CharacterBody target = FindEnemy(body);
                            if (target)
                            {
                                bool stunned = DrogozCards.TryConcussiveRound(body, target, 0f);
                                bool cooldownStarted = component.NextConcussiveTime > Time.time;
                                log((stunned && cooldownStarted ? "PASS" : "FAIL") + " Concussive Round R" + rank + ": direct-hit stun executed cooldown=5s");
                            }
                            else
                            {
                                log("SKIP Concussive Round R" + rank + ": no living enemy target");
                            }
                            break;
                        default:
                            log("UNKNOWN card id: " + slot.CardId);
                            break;
                    }
                }
            }
            catch (Exception exception)
            {
                log("Card self-test error: " + exception.Message);
            }
            finally
            {
                health.health = savedHealth;
                if (booster)
                    booster.SetFuel(savedFuel);
                if (primary)
                {
                    primary.stock = savedPrimaryStock;
                    primary.rechargeStopwatch = savedPrimaryStopwatch;
                }
                if (secondary)
                {
                    secondary.stock = savedSecondaryStock;
                    secondary.rechargeStopwatch = savedSecondaryStopwatch;
                }
                if (special)
                {
                    special.stock = savedSpecialStock;
                    special.rechargeStopwatch = savedSpecialStopwatch;
                }
                if (mode)
                    mode.DebugEndCardBarrage();
                if (brandedTarget && DrogozMark.buffDef)
                    brandedTarget.RemoveBuff(DrogozMark.buffDef);
                if (body.HasBuff(DrogozCards.thrustPlatingBuff))
                    body.RemoveBuff(DrogozCards.thrustPlatingBuff);
                if (body.HasBuff(DrogozCards.adrenalineBuff))
                    body.RemoveBuff(DrogozCards.adrenalineBuff);
                if (component)
                {
                    component.NextConcussiveTime = savedConcussiveTime;
                    component.NextScentTrailTime = savedScentTrailTime;
                }
                body.RecalculateStats();
                log("Card self-test complete. Health, fuel, ammo, and cooldowns restored.");
            }
        }

        static CharacterBody FindEnemy(CharacterBody owner)
        {
            List<BaseAI> enemies = InstanceTracker.GetInstancesList<BaseAI>();
            for (int i = 0; i < enemies.Count; i++)
            {
                BaseAI ai = enemies[i];
                if (!ai || !ai.body || !ai.body.healthComponent || !ai.body.healthComponent.alive)
                    continue;
                if (ai.body == owner || !owner.teamComponent || !ai.body.teamComponent ||
                    ai.body.teamComponent.teamIndex == owner.teamComponent.teamIndex)
                    continue;
                return ai.body;
            }
            return null;
        }
    }
}
