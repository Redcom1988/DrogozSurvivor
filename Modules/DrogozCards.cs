using DrogozSurvivor.Components;
using DrogozSurvivor.Networking;
using DrogozSurvivor.SkillStates;
using R2API;
using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozCards
    {
        internal const float SalvoRefundCap = 12f;
        internal const float SalvoBaseRefundCap = 0f;
        internal const float SalvoBaseRefundPerHit = 0f;
        internal const float ScentTrailRefundCap = 8f;
        internal const float ScentTrailCooldown = 4f;
        internal const float ConcussiveCooldown = 3f;
        internal const float HotSwapChancePerRank = 0.10f;
        internal const int HotSwapSalvoExtraCap = 10;
        internal const float SpitfireSpeedDuration = 5f;
        internal const float SpitfireSpeedPerRank = 0.15f;

        internal static BuffDef thrustPlatingBuff;
        internal static BuffDef baskBuff;
        internal static BuffDef adrenalineBuff;
        internal static BuffDef wyrmJetsAirBuff;
        internal static BuffDef spitfireBuff;
        static bool hooked;

        internal static void Init()
        {
            if (thrustPlatingBuff)
                return;

            BuffDef armorBoost = RoR2Content.Buffs.ArmorBoost;
            thrustPlatingBuff = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "THRUST_PLATING",
                armorBoost ? armorBoost.iconSprite : null,
                armorBoost ? armorBoost.buffColor : new Color(0.6f, 0.8f, 1f),
                false, false);
            thrustPlatingBuff.isCooldown = false;
            thrustPlatingBuff.isHidden = false;
            baskBuff = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "BASK",
                null, new Color(1f, 0.45f, 0.1f), false, false);
            baskBuff.isCooldown = false;
            baskBuff.isHidden = false;
            adrenalineBuff = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "ADRENALINE",
                null, new Color(1f, 0.65f, 0.2f), false, false);
            adrenalineBuff.isCooldown = false;
            adrenalineBuff.isHidden = false;
            wyrmJetsAirBuff = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "WYRM_JETS_AIR",
                DrogozIcons.LoadEmbeddedSprite("thermalshielding.png"),
                new Color(1f, 0.55f, 0.15f), false, false);
            wyrmJetsAirBuff.isCooldown = false;
            wyrmJetsAirBuff.isHidden = false;
            spitfireBuff = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "SPITFIRE_SPEED",
                null, new Color(1f, 0.6f, 0.2f), false, false);
            spitfireBuff.isCooldown = false;
            spitfireBuff.isHidden = false;

            if (!hooked)
            {
                On.RoR2.HealthComponent.TakeDamage += HandleTakeDamage;
                CharacterBody.onBodyAwakeGlobal += HandleBodyAwake;
                RecalculateStatsAPI.GetStatCoefficients += HandleStatCoefficients;
                hooked = true;
            }
        }

        internal static void RefreshBuffIcons()
        {
            CardDefinition survival = DrogozCardCatalog.Find("thrust_plating");
            CardDefinition bask = DrogozCardCatalog.Find("bask");
            CardDefinition adrenaline = DrogozCardCatalog.Find("booster_capacity");
            CardDefinition spitfire = DrogozCardCatalog.Find("salvo_recycling");
            if (survival != null && survival.Icon && thrustPlatingBuff)
                thrustPlatingBuff.iconSprite = survival.Icon;
            if (bask != null && bask.Icon && baskBuff)
                baskBuff.iconSprite = bask.Icon;
            if (adrenaline != null && adrenaline.Icon && adrenalineBuff)
                adrenalineBuff.iconSprite = adrenaline.Icon;
            if (spitfire != null && spitfire.Icon && spitfireBuff)
                spitfireBuff.iconSprite = spitfire.Icon;
            Log.Debug("Buffs", $"Card buff icons: Survival={(survival != null && survival.Icon != null)} Bask={(bask != null && bask.Icon != null)} Adrenaline={(adrenaline != null && adrenaline.Icon != null)}");
        }

        internal static int GetRank(CharacterBody body, string cardId)
        {
            if (!DrogozConfig.LoadoutCardsEnabled.Value || !body || string.IsNullOrEmpty(cardId))
                return 0;
            DrogozCardLoadoutComponent loadout = body.GetComponent<DrogozCardLoadoutComponent>();
            return loadout ? loadout.GetRank(cardId) : 0;
        }

        static void HandleStatCoefficients(CharacterBody body, RecalculateStatsAPI.StatHookEventArgs args)
        {
            if (!body)
                return;
            if (adrenalineBuff && body.HasBuff(adrenalineBuff))
            {
                int rank = GetRank(body, "booster_capacity");
                if (rank > 0)
                    args.moveSpeedMultAdd += 0.15f * rank;
            }
            if (spitfireBuff && body.HasBuff(spitfireBuff))
            {
                int rank = GetRank(body, "salvo_recycling");
                if (rank > 0)
                    args.moveSpeedMultAdd += SpitfireSpeedPerRank * rank;
            }
        }

        static void HandleBodyAwake(CharacterBody body)
        {
            InitializeBodyLoadout(body);
        }

        internal static bool InitializeBodyLoadout(CharacterBody body)
        {
            if (!body || !body.isPlayerControlled ||
                (NetworkClient.active && !body.hasEffectiveAuthority))
                return false;
            DrogozCardLoadoutComponent loadout = body.GetComponent<DrogozCardLoadoutComponent>();
            if (!loadout)
                loadout = body.gameObject.AddComponent<DrogozCardLoadoutComponent>();
            if (!DrogozConfig.LoadoutCardsEnabled.Value)
            {
                loadout.SetLoadout(new CardLoadout());
                return true;
            }
            CardLoadout localLoadout = DrogozCardLoadoutStorage.Current;
            Log.Debug("Networking", $"Body loadout init {body.name} server={NetworkServer.active} client={NetworkClient.active} authority={body.hasEffectiveAuthority} localComplete={localLoadout.IsComplete()} points={localLoadout.TotalPoints()}");

            if (NetworkServer.active && body.hasEffectiveAuthority)
                loadout.SetLoadout(localLoadout);

            if (NetworkClient.active && body.hasEffectiveAuthority)
            {
                NetworkIdentity identity = body.GetComponent<NetworkIdentity>();
                if (identity)
                    new SyncDrogozCards(identity.netId, localLoadout).Send(NetworkDestination.Server);
            }
            return true;
        }

        internal static void ApplyThrustPlating(CharacterBody body)
        {
            int rank = GetRank(body, "thrust_plating");
            if (!body || !thrustPlatingBuff || rank <= 0)
                return;
            body.AddTimedBuff(thrustPlatingBuff, 8f);
            Log.Debug("Buffs", $"Survival applied body={body.name} rank={rank} reduction={0.10f * rank:0.00} duration=8s buffIndex={thrustPlatingBuff.buffIndex} hasIcon={thrustPlatingBuff.iconSprite != null}");
        }

        internal static void HealEmergencyFlare(CharacterBody body)
        {
            int rank = GetRank(body, "emergency_flare");
            if (!NetworkServer.active || !body || !body.healthComponent || rank <= 0)
                return;
            float amount = body.maxHealth * 0.06f * rank;
            body.healthComponent.Heal(amount, default(ProcChainMask));
            Log.Debug("Abilities", $"Emergency Flare healed body={body.name} rank={rank} amount={amount:0.0}");
        }

        internal static void HealFireSpitSustain(CharacterBody body, float healPercent)
        {
            if (!NetworkServer.active || !body || !body.healthComponent || healPercent <= 0f)
                return;
            float amount = body.maxHealth * healPercent;
            body.healthComponent.Heal(amount, default(ProcChainMask));
            Log.Debug("Abilities", $"Lung Capacity healed body={body.name} percent={healPercent:0.00} amount={amount:0.0}");
        }

        internal static float GetFireSpitRadius(CharacterBody body)
        {
            return Mathf.Max(0.5f, DrogozConfig.FireSpitDetonationRadius.Value +
                1.5f * GetRank(body, "fire_spit_reach"));
        }

        internal static float GetRocketRadius(CharacterBody body, float baseRadius)
        {
            int rank = GetRank(body, "rocket_radius");
            float radius = Mathf.Max(0.5f, baseRadius + 0.6f * rank);
            if (rank > 0)
                Log.Debug("Abilities", $"Wide Blast body={body.name} rank={rank} base={baseRadius:0.00} radius={radius:0.00}");
            return radius;
        }

        internal static float GetRocketSelfKnockbackMultiplier(CharacterBody body)
        {
            int rank = GetRank(body, "rocket_jump");
            if (rank > 0)
                Log.Debug("Abilities", $"Rocket Jump body={body.name} rank={rank} multiplier={1f + 0.30f * rank:0.00}");
            return 1f + 0.30f * rank;
        }

        internal static float GetThrustForceMultiplier(CharacterBody body)
        {
            int rank = GetRank(body, "thrust_force");
            float multiplier = Mathf.Max(0f, DrogozConfig.ThrustForceMultiplier.Value) *
                (1f + 0.20f * rank);
            if (rank > 0)
                Log.Debug("Abilities", $"Propel body={body.name} rank={rank} forceMultiplier={multiplier:0.00}");
            return multiplier;
        }

        internal static float GetBoosterControlMultiplier(CharacterBody body)
        {
            return 1f + 0.12f * GetRank(body, "booster_control");
        }

        internal static bool TryBeginScentTrailDetonation(CharacterBody owner)
        {
            int rank = GetRank(owner, "scent_trail");
            DrogozCardLoadoutComponent loadout = owner ?
                owner.GetComponent<DrogozCardLoadoutComponent>() : null;
            if (!NetworkServer.active || rank <= 0 || !loadout ||
                Time.time < loadout.NextScentTrailTime)
                return false;

            loadout.NextScentTrailTime = Time.time + ScentTrailCooldown;
            Log.Debug("Abilities", $"Scent Trail detonation started body={owner.name} rank={rank} cooldown={ScentTrailCooldown:0.0}s cap={ScentTrailRefundCap:0.0}s");
            return true;
        }

        internal static void RefundFireSpit(CharacterBody owner, float seconds)
        {
            if (!NetworkServer.active || seconds <= 0f || float.IsNaN(seconds) ||
                float.IsInfinity(seconds))
                return;

            if (owner.hasEffectiveAuthority)
            {
                bool changed = FireSpit.ReduceCooldown(owner, seconds);
                Log.Debug("Abilities", $"Fire Spit refund body={owner.name} seconds={seconds:0.00} changed={changed}");
                return;
            }

            NetworkIdentity identity = owner.GetComponent<NetworkIdentity>();
            if (identity && identity.connectionToClient != null)
                new SyncFireSpitRefund(identity.netId, seconds).Send(identity.connectionToClient);
        }

        internal static void OnRocketHit(CharacterBody owner, HealthComponent victim,
            GameObject rocket, bool salvo, bool directHit)
        {
            if (!NetworkServer.active || !owner || !victim || !rocket)
                return;
            DrogozSalvoCardTracker tracker = rocket.GetComponent<DrogozSalvoCardTracker>();
            if (!tracker || !tracker.TryReport(victim))
                return;

            if (!salvo && directHit)
                TryConcussiveRound(owner, victim.body);
            TryHotSwap(owner, salvo);
            if (!salvo)
                return;

            DrogozMiscComponent misc = owner.GetComponent<DrogozMiscComponent>();
            if (misc && misc.HasReignOfTerror)
            {
                DrogozSalvoModeComponent salvoMode = owner.GetComponent<DrogozSalvoModeComponent>();
                if (salvoMode)
                {
                    salvoMode.RegisterSalvoHit();
                    if (owner.skillLocator && owner.skillLocator.special)
                    {
                        float interval = owner.skillLocator.special.GetFinalRechargeInterval();
                        float amount = interval / 20f;
                        if (owner.hasEffectiveAuthority)
                        {
                            ReduceSalvoCooldown(owner, amount);
                        }
                        else
                        {
                            NetworkIdentity identity = owner.GetComponent<NetworkIdentity>();
                            if (identity && identity.connectionToClient != null)
                                new SyncSalvoRefund(identity.netId, amount).Send(identity.connectionToClient);
                        }
                        Log.Debug("Abilities", $"Enhanced Salvo hit refund body={owner.name} hits={salvoMode.SalvoHitCount}/20 amount={amount:0.00} boost={salvoMode.EnhancedDamageBoost}");
                    }
                }
            }

            RefundSalvo(owner);
            HealFromSalvo(owner);
            RestoreSalvoFuel(owner);
        }

        internal static bool TryConcussiveRound(CharacterBody owner, CharacterBody victim, float? forcedRoll = null)
        {
            int rank = GetRank(owner, "overdrive");
            DrogozCardLoadoutComponent loadout = owner.GetComponent<DrogozCardLoadoutComponent>();
            if (rank <= 0 || !loadout || !victim)
                return false;
            if (!forcedRoll.HasValue && Time.time < loadout.NextConcussiveTime)
                return false;

            int failures = loadout.ConcussiveFailures + 1;
            int guaranteeAt = Mathf.Max(4, 10 - rank);
            float roll = forcedRoll ?? UnityEngine.Random.value;
            float chance = 0.12f * rank;
            bool guaranteed = failures >= guaranteeAt;
            bool success = guaranteed || roll <= chance;
            loadout.RegisterConcussiveAttempt(success);
            Log.Debug("Loadouts", $"Concussive Round roll body={owner.name} target={victim.name} rank={rank} roll={roll:0.000} chance={chance:0.000} failures={failures}/{guaranteeAt} guaranteed={guaranteed} success={success}");
            if (!success)
                return false;

            loadout.NextConcussiveTime = Time.time + ConcussiveCooldown;
            SetStateOnHurt.SetStunOnObject(victim.gameObject, 1.0f);
            Log.Debug("Abilities", $"Concussive Round stunned target={victim.name} duration=1.0s cooldown={ConcussiveCooldown:0.0}s");
            return true;
        }

        internal static bool TryHotSwap(CharacterBody owner, bool salvo, float? forcedRoll = null)
        {
            int rank = GetRank(owner, "hot_swap");
            DrogozCardLoadoutComponent loadout = owner.GetComponent<DrogozCardLoadoutComponent>();
            if (rank <= 0 || !loadout)
                return false;

            DrogozSalvoModeComponent mode = salvo ? owner.GetComponent<DrogozSalvoModeComponent>() : null;
            bool salvoRefund = mode && mode.CardBarrageActive;
            if (salvoRefund && mode.CardAmmo >= HotSwapSalvoExtraCap)
                return false;
            if (!salvoRefund)
            {
                GenericSkill primarySlot = owner.skillLocator ? owner.skillLocator.primary : null;
                if (!primarySlot || primarySlot.stock >= primarySlot.maxStock)
                    return false;
            }

            int failures = loadout.HotSwapFailures + 1;
            int guaranteeAt = Mathf.Max(6, 14 - 2 * rank);
            float roll = forcedRoll ?? UnityEngine.Random.value;
            float chance = HotSwapChancePerRank * rank;
            bool guaranteed = failures >= guaranteeAt;
            bool success = guaranteed || roll <= chance;
            loadout.RegisterHotSwapAttempt(success);
            Log.Debug("Loadouts", $"Hot Swap roll body={owner.name} salvo={salvoRefund} rank={rank} roll={roll:0.000} chance={chance:0.000} failures={failures}/{guaranteeAt} guaranteed={guaranteed} success={success}");
            if (!success)
                return false;

            if (salvoRefund)
            {
                mode.AddCardAmmo(1);
                Log.Debug("Loadouts", $"Hot Swap refunded Salvo ammo body={owner.name} bonusAmmo={mode.CardAmmo}");
                return true;
            }

            GenericSkill primary = owner.skillLocator.primary;
            primary.AddOneStock();
            Log.Debug("Loadouts", $"Hot Swap refunded Primary ammo body={owner.name} stock={primary.stock}/{primary.maxStock}");
            return true;
        }

        static void RefundBaseSalvo(CharacterBody owner)
        {
            DrogozSalvoModeComponent mode = owner.GetComponent<DrogozSalvoModeComponent>();
            if (!mode || !mode.CardBarrageActive)
                return;

            float amount = Mathf.Min(SalvoBaseRefundPerHit,
                Mathf.Max(0f, SalvoBaseRefundCap - mode.BaseRefundUsed));
            if (amount <= 0f)
                return;
            mode.AddBaseRefund(amount);
            Log.Debug("Abilities", $"Salvo base refund body={owner.name} amount={amount:0.00} used={mode.BaseRefundUsed:0.00}/{SalvoBaseRefundCap:0.00}");

            if (owner.hasEffectiveAuthority)
            {
                ReduceSalvoCooldown(owner, amount);
                return;
            }

            NetworkIdentity identity = owner.GetComponent<NetworkIdentity>();
            if (identity && identity.connectionToClient != null)
                new SyncSalvoRefund(identity.netId, amount).Send(identity.connectionToClient);
        }

        static void RefundSalvo(CharacterBody owner)
        {
            int rank = GetRank(owner, "salvo_recycling");
            if (rank <= 0)
                return;
            DrogozSalvoModeComponent mode = owner.GetComponent<DrogozSalvoModeComponent>();
            if (!mode || !mode.CardBarrageActive)
                return;

            float amount = Mathf.Min(0.75f * rank,
                Mathf.Max(0f, SalvoRefundCap - mode.CardRefundUsed));
            if (amount <= 0f)
                return;
            mode.AddCardRefund(amount);
            Log.Debug("Abilities", $"Spitfire Salvo refund body={owner.name} rank={rank} amount={amount:0.00} used={mode.CardRefundUsed:0.00}/{SalvoRefundCap:0.00}");

            if (owner.hasEffectiveAuthority)
            {
                ReduceSalvoCooldown(owner, amount);
                return;
            }

            NetworkIdentity identity = owner.GetComponent<NetworkIdentity>();
            if (identity && identity.connectionToClient != null)
                new SyncSalvoRefund(identity.netId, amount).Send(identity.connectionToClient);
        }

        internal static bool ReduceSalvoCooldown(CharacterBody body, float seconds)
        {
            if (!body || seconds <= 0f || float.IsNaN(seconds) || float.IsInfinity(seconds) ||
                !body.skillLocator)
                return false;
            GenericSkill special = body.skillLocator.special;
            if (!special || !special.skillDef || special.skillDef.skillName != "DrogozSalvo")
                return false;
            if (special.stock >= special.maxStock || special.rechargeStock <= 0 ||
                special.cooldownRemaining <= 0f)
                return false;

            float oldRemaining = special.cooldownRemaining;
            float interval = special.GetFinalRechargeInterval();
            special.rechargeStopwatch = Mathf.Min(interval,
                special.rechargeStopwatch + Mathf.Max(0f, seconds));
            return special.cooldownRemaining < oldRemaining - 0.0001f;
        }

        internal static void ApplyDragonPunchKillCards(CharacterBody owner, ref float healPercentUsed)
        {
            if (!owner || !owner.healthComponent || !owner.healthComponent.alive)
                return;

            int baskRank = GetRank(owner, "bask");
            if (baskRank > 0)
            {
                float healPercent = Mathf.Min(0.04f * baskRank,
                    Mathf.Max(0f, 0.20f - healPercentUsed));
                if (healPercent > 0f)
                {
                    healPercentUsed += healPercent;
                    if (baskBuff)
                        owner.AddTimedBuff(baskBuff, 0.5f);
                    DrogozHealOverTime heal = owner.gameObject.GetComponent<DrogozHealOverTime>();
                    if (!heal)
                        heal = owner.gameObject.AddComponent<DrogozHealOverTime>();
                    heal.AddHeal(owner.maxHealth * healPercent, 0.5f);
                    Log.Debug("Buffs", $"Bask Dragon Punch heal body={owner.name} rank={baskRank} percent={healPercent:0.00} used={healPercentUsed:0.00}/0.20");
                }
            }
        }

        internal static void ApplyDragonPunchEndCards(CharacterBody owner)
        {
            if (!owner || !spitfireBuff)
                return;
            int rank = GetRank(owner, "salvo_recycling");
            if (rank <= 0)
                return;
            if (!NetworkServer.active && !owner.hasEffectiveAuthority)
                return;
            owner.AddTimedBuff(spitfireBuff, SpitfireSpeedDuration);
            Log.Debug("Buffs", $"Spitfire Dragon Punch aftermath speed body={owner.name} rank={rank} bonus={SpitfireSpeedPerRank * rank:0.00} duration={SpitfireSpeedDuration:0.0}s");
        }

        internal static void HealFromSalvo(CharacterBody owner)
        {
            int rank = GetRank(owner, "bask");
            DrogozSalvoModeComponent mode = owner.GetComponent<DrogozSalvoModeComponent>();
            if (rank <= 0 || !mode)
                return;
            float healPercent = Mathf.Min(0.03f * rank,
                Mathf.Max(0f, 0.20f - mode.CardHealPercentUsed));
            if (healPercent <= 0f)
                return;

            mode.AddCardHealPercent(healPercent);
            if (baskBuff)
                owner.AddTimedBuff(baskBuff, 0.5f);
            Log.Debug("Buffs", $"Bask healing body={owner.name} rank={rank} percent={healPercent:0.00} used={mode.CardHealPercentUsed:0.00}/0.20 buff={(baskBuff ? baskBuff.buffIndex.ToString() : "none")}");
            DrogozHealOverTime heal = owner.gameObject.GetComponent<DrogozHealOverTime>();
            if (!heal)
                heal = owner.gameObject.AddComponent<DrogozHealOverTime>();
            heal.AddHeal(owner.maxHealth * healPercent, 0.5f);
        }

        internal static void RestoreSalvoFuel(CharacterBody owner)
        {
            int rank = GetRank(owner, "hyper_boost");
            DrogozSalvoModeComponent mode = owner.GetComponent<DrogozSalvoModeComponent>();
            if (rank <= 0 || !mode)
                return;
            float fuelPercent = Mathf.Min(0.03f * rank,
                Mathf.Max(0f, 0.30f - mode.CardFuelPercentUsed));
            if (fuelPercent <= 0f)
                return;
            DrogozBooster booster = owner.GetComponent<DrogozBooster>();
            if (!booster)
                return;

            mode.AddCardFuelPercent(fuelPercent);
            booster.SetFuel(booster.Fuel + booster.FuelCapacity * fuelPercent);
            Log.Debug("Abilities", $"Hyper Boost fuel body={owner.name} rank={rank} percent={fuelPercent:0.00} used={mode.CardFuelPercentUsed:0.00}/0.30 fuel={booster.Fuel:0.0}/{booster.FuelCapacity:0.0}");
        }

        static void HandleTakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig,
            HealthComponent self, DamageInfo damageInfo)
        {
            if (NetworkServer.active && damageInfo.damage > 0f && self.body &&
                self.body.characterMotor && !self.body.characterMotor.isGrounded)
            {
                DrogozMiscComponent talents = self.body.GetComponent<DrogozMiscComponent>();
                bool hasWyrmJetsAirBuff = wyrmJetsAirBuff && self.body.GetBuffCount(wyrmJetsAirBuff.buffIndex) > 0;
                if (hasWyrmJetsAirBuff || (talents && talents.HasWyrmJets))
                {
                    float reduction = Mathf.Clamp01(DrogozConfig.WyrmJetsAirDamageReduction.Value);
                    if (reduction > 0f)
                    {
                        float before = damageInfo.damage;
                        damageInfo.damage *= 1f - reduction;
                        Log.Debug("Talents", $"Wyrm Jets reduced airborne damage body={self.body.name} reduction={reduction:0.00} before={before:0.0} after={damageInfo.damage:0.0}");
                    }
                }
            }

            if (NetworkServer.active && damageInfo.damage > 0f && self.body)
            {
                DrogozDragonPunchComponent punch = self.body.GetComponent<DrogozDragonPunchComponent>();
                if (punch && punch.IsActive && !punch.IsFlying)
                {
                    int hyperBoostRank = GetRank(self.body, "hyper_boost");
                    if (hyperBoostRank > 0)
                    {
                        float reduction = Mathf.Min(0.6f, 0.15f * hyperBoostRank);
                        float before = damageInfo.damage;
                        damageInfo.damage *= 1f - reduction;
                        Log.Debug("Buffs", $"Hyper Boost channel damage reduction body={self.body.name} rank={hyperBoostRank} reduction={reduction:0.00} before={before:0.0} after={damageInfo.damage:0.0}");
                    }
                }

                if (DrogozIronclad.buffDef && self.body.HasBuff(DrogozIronclad.buffDef.buffIndex))
                {
                    DrogozMiscComponent talents = self.body.GetComponent<DrogozMiscComponent>();
                    bool enhanced = talents && talents.HasReignOfTerror;
                    float ironcladReduction = enhanced ? 0.33f : 0.20f;
                    float before = damageInfo.damage;
                    damageInfo.damage *= 1f - ironcladReduction;
                    Log.Debug("Abilities", $"Ironclad reduced damage body={self.body.name} reduction={ironcladReduction:0.00} enhanced={enhanced} before={before:0.0} after={damageInfo.damage:0.0}");
                }
            }

            int rank = GetRank(self.body, "thrust_plating");
            if (NetworkServer.active && damageInfo.damage > 0f && self.body && thrustPlatingBuff &&
                self.body.GetBuffCount(thrustPlatingBuff.buffIndex) > 0 && rank > 0)
            {
                float before = damageInfo.damage;
                damageInfo.damage *= 1f - Mathf.Clamp01(0.10f * rank);
                Log.Debug("Buffs", $"Survival reduced damage body={self.body.name} rank={rank} before={before:0.0} after={damageInfo.damage:0.0}");
            }
            orig(self, damageInfo);
        }
    }
}
