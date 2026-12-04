using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using DrogozSurvivor.Networking;
using R2API.Networking;
using R2API.Networking.Interfaces;
using EntityStates;
using RoR2;
using RoR2.Skills;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace DrogozSurvivor.SkillStates
{
    public class DragonPunch : BaseSkillState
    {
        enum Phase
        {
            Channel,
            Flight,
            Recovery
        }

        Phase phase;
        float channelDuration;
        float flightMaxTime;
        float flightSpeed;
        float flightTime;
        float hitStopTimer;
        float cardHealPercentUsed;
        float recoveryStart;
        float recoveryDuration = 0.35f;
        Vector3 flightDirection;
        CharacterGravityParameters originalGravityParameters;
        bool hitEnemy;
        bool payloadFired;
        bool gravityOverridden;
        Vector3 lastHitPosition;
        readonly HashSet<HealthComponent> damaged = new HashSet<HealthComponent>();
        readonly Dictionary<HealthComponent, float> reignHitTimes = new Dictionary<HealthComponent, float>();
        int reignHits;
        int reignKills;
        float reignDamageMultiplier = 1f;
        DrogozDragonPunchComponent punchComponent;
        DrogozSittingDuckComponent sittingDuck;
        DrogozMiscComponent misc;
        GameObject punchLoopObject;
        Animator cachedAnimator;
        int aimLayerIndex = -1;
        float aimDebugTimer;

        public override void OnEnter()
        {
            base.OnEnter();
            channelDuration = Mathf.Max(0.1f, DrogozConfig.DragonPunchChannel.Value);
            flightSpeed = Mathf.Max(1f, DrogozConfig.DragonPunchSpeed.Value);
            misc = GetComponent<DrogozMiscComponent>();
            bool reign = misc && misc.HasReignOfTerror;
            flightMaxTime = Mathf.Max(0.1f, reign
                ? DrogozConfig.DragonPunchReignFlightTime.Value
                : DrogozConfig.DragonPunchFlightTime.Value);
            damaged.Clear();
            reignHitTimes.Clear();
            reignHits = 0;
            reignKills = 0;
            reignDamageMultiplier = 1f;
            hitStopTimer = 0f;
            cardHealPercentUsed = 0f;
            punchComponent = GetComponent<DrogozDragonPunchComponent>();
            if (!punchComponent)
                punchComponent = gameObject.AddComponent<DrogozDragonPunchComponent>();
            sittingDuck = GetComponent<DrogozSittingDuckComponent>();
            if (!sittingDuck)
                sittingDuck = gameObject.AddComponent<DrogozSittingDuckComponent>();

            punchComponent.SetActive(true);
            punchComponent.SetFlying(false);
            sittingDuck.SetActive(true);
            DrogozIronclad.Apply(characterBody);
            StartAimMode(GetAimRay(), 2f);
            CacheAimAnimator();
            PlayChannelAnimation();
            FreezeCharacter();
            DrogozSounds.PlayDragonPunchLaunch(characterBody ? characterBody.corePosition : transform.position);
            DrogozSounds.PlayDragonPunchVoice(characterBody);
            DoChannelShockwave();

            Log.Debug("Abilities", $"DragonPunch channel started body={(characterBody ? characterBody.name : "null")}");
        }

        void PlayChannelAnimation()
        {
            bool airborne = characterMotor && !characterMotor.isGrounded;
            PlayCrossfade("FullBody, Override", airborne ? "DragonPunchChannelAir" : "DragonPunchChannel", 0.1f);
        }

        void FreezeCharacter()
        {
            if (!characterMotor)
                return;
            originalGravityParameters = characterMotor.gravityParameters;
            gravityOverridden = true;
            characterMotor.gravityParameters = new CharacterGravityParameters
            {
                environmentalAntiGravityGranterCount = 1
            };
            characterMotor.velocity = Vector3.zero;
            characterMotor.Motor?.ForceUnground();
        }

        static GameObject channelShockwavePrefab;

        void DoChannelShockwave()
        {
            Vector3 position = characterBody ? characterBody.corePosition : transform.position;
            if (!channelShockwavePrefab)
                channelShockwavePrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/FallBoots/BootShockwave.prefab").WaitForCompletion();

            if (channelShockwavePrefab)
            {
                EffectManager.SpawnEffect(channelShockwavePrefab, new EffectData
                {
                    origin = position,
                    scale = 1f
                }, true);
            }

            if (!NetworkServer.active)
                return;

            float radius = 7f;
            Collider[] overlaps = Physics.OverlapSphere(position, radius, LayerIndex.entityPrecise.mask, QueryTriggerInteraction.UseGlobal);
            HashSet<HealthComponent> pushed = new HashSet<HealthComponent>();
            for (int i = 0; i < overlaps.Length; i++)
            {
                HurtBox hurtBox = overlaps[i] ? overlaps[i].GetComponent<HurtBox>() : null;
                HealthComponent hc = hurtBox ? hurtBox.healthComponent : null;
                if (!hc || !hc.body || hc == healthComponent || pushed.Contains(hc))
                    continue;
                if (!FriendlyFireManager.ShouldSplashHitProceed(hc, teamComponent ? teamComponent.teamIndex : TeamIndex.None))
                    continue;

                pushed.Add(hc);
                CharacterMotor motor = hc.body.characterMotor;
                if (!motor)
                    continue;

                bool airborne = !motor.isGrounded;
                float force = airborne ?
                    DrogozConfig.CombustibleAirKnockbackForce.Value :
                    DrogozConfig.CombustibleKnockbackForce.Value;
                Vector3 direction = hc.body.corePosition - position;
                if (direction.sqrMagnitude < 0.001f)
                    direction = Vector3.up;
                direction.y = Mathf.Max(direction.y, 0.6f);
                direction.Normalize();
                motor.ApplyForce(direction * Mathf.Max(0f, force), true, false);
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!isAuthority)
                return;

            if (phase == Phase.Channel)
            {
                TickChannel();
                return;
            }
            if (phase == Phase.Flight)
            {
                TickFlight();
                return;
            }
            TickRecovery();
        }

        void TickChannel()
        {
            if (characterMotor)
            {
                if (gravityOverridden)
                    characterMotor.gravityParameters = new CharacterGravityParameters
                    {
                        environmentalAntiGravityGranterCount = 1
                    };
                characterMotor.velocity = Vector3.zero;
                characterMotor.Motor?.ForceUnground();
            }

            UpdatePunchAim();
            if (characterDirection && inputBank)
            {
                Vector3 flatAim = inputBank.aimDirection;
                flatAim.y = 0f;
                if (flatAim.sqrMagnitude > 0.0001f)
                    characterDirection.moveVector = flatAim.normalized;
            }
            // No cancel during channel.
            if (punchComponent)
                punchComponent.ConsumeCancel();

            if (fixedAge >= channelDuration)
                BeginFlight();
        }

        void BeginFlight()
        {
            phase = Phase.Flight;
            flightTime = 0f;
            // Sitting Duck is channel-only. Drop the extra aggro before the flight starts.
            sittingDuck?.SetActive(false);
            SetDragonPunchBodyActive(true);
            punchComponent.SetFlying(true);
            flightDirection = inputBank ? inputBank.aimDirection : transform.forward;
            if (flightDirection.sqrMagnitude <= 0.0001f)
                flightDirection = transform.forward;
            flightDirection.Normalize();
            PlayCrossfade("FullBody, Override", "DragonPunchFlight", 0.1f);
            punchLoopObject = DrogozSounds.StartDragonPunchLoop(gameObject);
            if (characterMotor)
            {
                characterMotor.velocity = flightDirection * CurrentFlightSpeed();
                characterMotor.Motor?.ForceUnground();
            }
        }

        float CurrentFlightSpeed()
        {
            if (!(misc && misc.HasReignOfTerror))
                return flightSpeed;
            float start = Mathf.Clamp(DrogozConfig.DragonPunchReignStartSpeedFactor.Value, 0.1f, 2f);
            float max = Mathf.Max(start, DrogozConfig.DragonPunchReignMaxSpeedFactor.Value);
            return Mathf.Min(flightSpeed * max,
                flightSpeed * start * Mathf.Max(1f, reignDamageMultiplier));
        }

        float CurrentRamRadiusFactor()
        {
            if (!(misc && misc.HasReignOfTerror))
                return 1f;
            float max = Mathf.Max(1f, DrogozConfig.DragonPunchReignMaxRadiusFactor.Value);
            return Mathf.Min(max, Mathf.Max(1f, reignDamageMultiplier));
        }

        float CurrentRamRadius()
        {
            float baseRadius = Mathf.Max(0.1f, DrogozConfig.DragonPunchRadius.Value);
            return baseRadius * CurrentRamRadiusFactor();
        }

        void TickFlight()
        {
            bool cancelReady = flightTime >= Mathf.Max(0f, DrogozConfig.DragonPunchCancelLockout.Value);
            bool cancelPressed = inputBank && inputBank.skill4.justPressed;
            bool cancelRequested = punchComponent && punchComponent.ConsumeCancel();
            if (cancelReady && (cancelPressed || cancelRequested))
            {
                EndPunch(false, true);
                return;
            }

            if (inputBank && inputBank.aimDirection.sqrMagnitude > 0.0001f)
                flightDirection = inputBank.aimDirection.normalized;

            UpdatePunchAim();
            if (characterDirection)
            {
                Vector3 flatFlight = flightDirection;
                flatFlight.y = 0f;
                if (flatFlight.sqrMagnitude > 0.0001f)
                    characterDirection.moveVector = flatFlight.normalized;
            }

            if (hitStopTimer > 0f)
            {
                hitStopTimer -= Time.fixedDeltaTime;
                if (characterMotor)
                {
                    characterMotor.velocity = Vector3.zero;
                    characterMotor.Motor?.ForceUnground();
                }
                return;
            }

            flightTime += Time.fixedDeltaTime;

            if (characterMotor)
            {
                if (gravityOverridden)
                    characterMotor.gravityParameters = new CharacterGravityParameters
                    {
                        environmentalAntiGravityGranterCount = 1
                    };
                characterMotor.velocity = flightDirection * CurrentFlightSpeed();
                characterMotor.Motor?.ForceUnground();
            }

            TryHitEnemy();

            if (phase == Phase.Flight && flightTime >= flightMaxTime)
                EndPunch(false, false);
        }

        void TryHitEnemy()
        {
            if (!characterBody || !characterBody.coreTransform)
                return;
            Vector3 origin = characterBody.corePosition;
            float radius = CurrentRamRadius();
            float distance = Mathf.Max(0.5f, CurrentFlightSpeed() * Time.fixedDeltaTime);
            int mask = LayerIndex.entityPrecise.mask;
            RaycastHit[] hits = Physics.SphereCastAll(origin, radius, flightDirection, distance, mask, QueryTriggerInteraction.Ignore);
            if (hits == null || hits.Length == 0)
                return;
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            bool reign = misc && misc.HasReignOfTerror;
            for (int i = 0; i < hits.Length; i++)
            {
                HurtBox hurtBox = hits[i].collider ? hits[i].collider.GetComponent<HurtBox>() : null;
                if (!hurtBox || !hurtBox.healthComponent || !hurtBox.healthComponent.alive)
                    continue;
                if (!hurtBox.healthComponent.body)
                    continue;
                CharacterBody victimBody = hurtBox.healthComponent.body;
                if (victimBody == characterBody)
                    continue;
                if (victimBody && victimBody.teamComponent && victimBody.teamComponent.teamIndex == GetTeam())
                    continue;
                if (reign)
                {
                    if (!CanRamHit(hurtBox.healthComponent))
                        continue;
                    RamHit(hurtBox.healthComponent);
                }
                else
                {
                    if (damaged.Contains(hurtBox.healthComponent))
                        continue;
                    Impact(hurtBox.healthComponent);
                    return;
                }
            }
        }

        void Impact(HealthComponent victim)
        {
            if (!victim || damaged.Contains(victim))
                return;
            damaged.Add(victim);
            lastHitPosition = victim.body ? victim.body.corePosition : victim.transform.position;
            FireSingleTarget(victim);
            hitStopTimer = Mathf.Max(hitStopTimer,
                Mathf.Max(0f, DrogozConfig.DragonPunchImpactHitStop.Value));
            EndPunch(true, false);
        }

        bool CanRamHit(HealthComponent victim)
        {
            if (!victim || !victim.alive)
                return false;
            if (reignHitTimes.TryGetValue(victim, out float last) &&
                Time.time - last < Mathf.Max(0.05f, DrogozConfig.DragonPunchReignHitCooldown.Value))
                return false;
            return true;
        }

        void RamHit(HealthComponent victim)
        {
            reignHitTimes[victim] = Time.time;
            Vector3 position = victim.body ? victim.body.corePosition : victim.transform.position;
            lastHitPosition = position;
            bool killed = ApplyRamDamage(victim, reignDamageMultiplier);
            SpawnImpactVfx(position, 1.8f * CurrentRamRadiusFactor());
            SpawnImpactShake(position, 0.6f);
            reignHits++;
            hitStopTimer = Mathf.Max(hitStopTimer,
                Mathf.Max(0f, DrogozConfig.DragonPunchReignHitStop.Value));
            if (killed)
            {
                float falloff = Mathf.Clamp01(DrogozConfig.DragonPunchReignKillDurationFalloff.Value);
                float bonus = Mathf.Max(0f, DrogozConfig.DragonPunchReignKillDurationBonus.Value) *
                    Mathf.Pow(falloff, reignKills);
                flightMaxTime += bonus;
                Log.Debug("Abilities", $"DragonPunch ram kill duration bonus=+{bonus:0.00}s newMax={flightMaxTime:0.00}");
                reignKills++;
                ReduceCooldownForKills(1);
                DrogozCards.ApplyDragonPunchKillCards(characterBody, ref cardHealPercentUsed);
            }
            float growth = Mathf.Max(1f, DrogozConfig.DragonPunchReignDamageGrowthPerHit.Value);
            float max = Mathf.Max(1f, DrogozConfig.DragonPunchReignMaxDamageMultiplier.Value);
            reignDamageMultiplier = Mathf.Min(max, reignDamageMultiplier * growth);
            Log.Debug("Abilities", $"DragonPunch ram hit victim={(victim.body ? victim.body.name : victim.name)} killed={killed} hits={reignHits} kills={reignKills} nextMultiplier={reignDamageMultiplier:0.00} nextSpeed={CurrentFlightSpeed():0.0} nextRadius={CurrentRamRadius():0.00}");
        }

        bool ApplyPunchDamage(HealthComponent victim, float coefficient, float proc, float executeThreshold)
        {
            if (!victim || !victim.alive || !characterBody)
                return false;
            float baseDamage = Mathf.Max(1f, characterBody.baseDamage);
            float damage = baseDamage * Mathf.Max(0f, coefficient);
            float threshold = Mathf.Clamp01(executeThreshold);
            bool crit = RollCrit();
            Vector3 position = victim.body ? victim.body.corePosition : victim.transform.position;
            Log.Debug("Abilities", $"DragonPunch damage victim={(victim.body ? victim.body.name : victim.name)} damage={damage:0.0} baseDamage={baseDamage:0.00} coefficient={coefficient:0.00} proc={proc:0.00} crit={crit} executeAfter={threshold:0.00} server={NetworkServer.active}");

            if (NetworkServer.active)
                return SyncDragonPunchDamage.ApplyDamage(gameObject, victim, damage, proc, position, crit, threshold);

            NetworkIdentity victimIdentity = victim.gameObject.GetComponent<NetworkIdentity>();
            NetworkIdentity attackerIdentity = GetComponent<NetworkIdentity>();
            if (victimIdentity && attackerIdentity)
            {
                new SyncDragonPunchDamage(attackerIdentity.netId, victimIdentity.netId,
                    damage, Mathf.Max(0f, proc), position, crit, threshold)
                    .Send(NetworkDestination.Server);
            }
            return false;
        }

        bool ApplyRamDamage(HealthComponent victim, float multiplier)
        {
            return ApplyPunchDamage(victim,
                Mathf.Max(0f, DrogozConfig.DragonPunchReignDamage.Value) * Mathf.Max(1f, multiplier),
                DrogozConfig.DragonPunchReignProc.Value,
                0f);
        }

        void FireSingleTarget(HealthComponent victim)
        {
            if (!victim || !victim.body)
                return;
            bool killed = ApplyPunchDamage(victim,
                DrogozConfig.DragonPunchDamage.Value,
                DrogozConfig.DragonPunchProc.Value,
                DrogozConfig.DragonPunchExecuteThreshold.Value);
            if (killed)
            {
                ReduceCooldownForKills(1);
                DrogozCards.ApplyDragonPunchKillCards(characterBody, ref cardHealPercentUsed);
            }
        }

        void FireReignCone(HealthComponent primaryVictim)
        {
            if (!characterBody)
                return;
            Vector3 origin = primaryVictim && primaryVictim.body ? primaryVictim.body.corePosition : characterBody.corePosition;
            Vector3 direction = flightDirection.sqrMagnitude > 0.0001f ? flightDirection.normalized : GetAimRay().direction;
            float radius = Mathf.Max(1f, DrogozConfig.DragonPunchReignConeRadius.Value);
            float halfAngle = Mathf.Clamp(DrogozConfig.DragonPunchReignConeAngle.Value, 1f, 360f) * 0.5f;

            BullseyeSearch search = new BullseyeSearch
            {
                searchOrigin = origin,
                searchDirection = direction,
                maxAngleFilter = halfAngle,
                maxDistanceFilter = radius,
                teamMaskFilter = TeamMask.GetEnemyTeams(GetTeam()),
                filterByLoS = true,
                sortMode = BullseyeSearch.SortMode.None
            };
            search.RefreshCandidates();
            IEnumerable<HurtBox> results = search.GetResults();

            int kills = 0;
            HashSet<HealthComponent> hitSet = new HashSet<HealthComponent>();
            if (primaryVictim)
                hitSet.Add(primaryVictim);
            foreach (HurtBox hurtBox in results)
            {
                if (!hurtBox || !hurtBox.healthComponent || !hurtBox.healthComponent.alive)
                    continue;
                if (!hitSet.Add(hurtBox.healthComponent))
                    continue;
                if (ApplyConeDamage(hurtBox.healthComponent))
                    kills++;
            }
            if (primaryVictim && primaryVictim.alive && ApplyConeDamage(primaryVictim))
                kills++;

            SpawnConeVfx(origin, direction);
            ReduceCooldownForKills(kills);
        }

        bool ApplyConeDamage(HealthComponent victim)
        {
            if (!victim || !victim.alive || !characterBody)
                return false;
            DamageInfo info = new DamageInfo
            {
                attacker = gameObject,
                inflictor = gameObject,
                damage = Mathf.Max(1f, characterBody.baseDamage) * Mathf.Max(0f, DrogozConfig.DragonPunchReignDamage.Value),
                position = victim.body ? victim.body.corePosition : victim.transform.position,
                force = Vector3.zero,
                crit = RollCrit(),
                damageColorIndex = DamageColorIndex.Default,
                procCoefficient = Mathf.Max(0f, DrogozConfig.DragonPunchReignProc.Value),
                damageType = new DamageTypeCombo(DamageType.Generic, DamageTypeExtended.Generic, DamageSource.Special)
            };
            victim.TakeDamage(info);
            GlobalEventManager.instance.OnHitEnemy(info, victim.gameObject);
            GlobalEventManager.instance.OnHitAll(info, victim.gameObject);
            return !victim.alive || victim.health <= 0f;
        }

        void ReduceCooldownForKills(int kills)
        {
            if (kills <= 0)
                return;
            GenericSkill special = skillLocator ? skillLocator.special : null;
            if (!special || special.cooldownRemaining <= 0f)
                return;
            float perKill = Mathf.Max(0f, DrogozConfig.DragonPunchReignCooldownReductionPerKill.Value);
            float interval = special.GetFinalRechargeInterval();
            float reduction = perKill * kills;
            special.rechargeStopwatch = Mathf.Min(interval, special.rechargeStopwatch + reduction);
            Log.Debug("Abilities", $"DragonPunch kill cooldown reduction kills={kills} perKill={perKill:0.00} reduction={reduction:0.00} cooldownRemaining={special.cooldownRemaining:0.00}");
        }

        void FireOnHitPayload(HealthComponent victim)
        {
            if (payloadFired || !characterBody || !victim)
                return;
            payloadFired = true;
            Vector3 position = victim.body ? victim.body.corePosition : victim.transform.position;
            new BlastAttack
            {
                attacker = gameObject,
                inflictor = gameObject,
                baseDamage = characterBody.baseDamage * Mathf.Max(0f, DrogozConfig.DragonPunchKillDamage.Value),
                baseForce = 0f,
                radius = Mathf.Max(0f, DrogozConfig.DragonPunchKillRadius.Value),
                position = position,
                procChainMask = default,
                procCoefficient = 1f,
                teamIndex = GetTeam(),
                falloffModel = BlastAttack.FalloffModel.None,
                damageType = new DamageTypeCombo(DamageType.Generic, DamageTypeExtended.Generic, DamageSource.Special),
                crit = RollCrit()
            }.Fire();
        }

        void EndPunch(bool didHit, bool cancelled)
        {
            if (phase == Phase.Recovery)
                return;
            hitEnemy = didHit;
            phase = Phase.Recovery;
            recoveryStart = fixedAge;
            punchComponent?.SetActive(false);
            punchComponent?.SetFlying(false);
            sittingDuck?.SetActive(false);
            SetDragonPunchBodyActive(false);
            DrogozSounds.StopDragonPunchLoop(punchLoopObject);
            punchLoopObject = null;

            Vector3 soundPosition = characterBody ? characterBody.corePosition : transform.position;
            if (didHit)
            {
                Vector3 impactPosition = lastHitPosition != Vector3.zero ? lastHitPosition : soundPosition;
                DrogozSounds.PlayDragonPunchImpact(impactPosition);
                if (!(misc && misc.HasReignOfTerror))
                {
                    SpawnImpactVfx(impactPosition);
                    SpawnImpactShake(impactPosition, 1f);
                }
            }
            else
            {
                DrogozSounds.PlayDragonPunchShutdown(soundPosition);
            }

            if (characterMotor)
            {
                if (gravityOverridden)
                    characterMotor.gravityParameters = originalGravityParameters;
                if (didHit)
                    characterMotor.velocity = Vector3.zero;
                else
                    characterMotor.velocity = flightDirection.sqrMagnitude > 0.0001f ? flightDirection.normalized * CurrentFlightSpeed() : characterMotor.velocity;
            }

            if (!didHit)
                ApplyRefund();

            PlayCrossfade("FullBody, Override", "DragonPunchImpact", 0.1f);
            Log.Debug("Abilities", $"DragonPunch ended hit={didHit} cancelled={cancelled} flightTime={flightTime:0.00} reignHits={reignHits} reignKills={reignKills} reignMultiplier={reignDamageMultiplier:0.00}");
        }

        void SpawnImpactVfx(Vector3 position, float scale = 1.8f)
        {
            GameObject effect = GetPunchExplosionEffect();
            if (!effect)
            {
                Log.Debug("Vfx", "DragonPunch impact VFX missing: no explosion effect found.");
                return;
            }

            EffectManager.SpawnEffect(effect, new EffectData
            {
                origin = position,
                scale = scale
            }, true);
            Log.Debug("Vfx", $"DragonPunch impact VFX spawned effect={effect.name} scale={scale:0.00} pos={position}");
        }

        void SpawnConeVfx(Vector3 origin, Vector3 direction)
        {
            GameObject effect = GetPunchExplosionEffect();
            if (!effect)
            {
                Log.Debug("Vfx", "DragonPunch Reign cone VFX missing: no explosion effect found.");
                return;
            }

            Vector3 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : transform.forward;
            float radius = Mathf.Max(1f, DrogozConfig.DragonPunchReignConeRadius.Value);
            float halfAngle = Mathf.Clamp(DrogozConfig.DragonPunchReignConeAngle.Value, 1f, 360f) * 0.5f;
            float halfAngleRad = halfAngle * Mathf.Deg2Rad;

            float maxWidth = 2f * radius * Mathf.Tan(halfAngleRad);
            Vector3 center = origin + dir * (radius * 0.5f);
            float scale = Mathf.Max(4f, radius * 0.5f);

            // One big Omni explosion sized to the cone, centred in the cone.
            EffectManager.SpawnEffect(effect, new EffectData
            {
                origin = center,
                scale = scale
            }, true);

            Log.Debug("Vfx", $"DragonPunch Reign cone VFX spawned effect={effect.name} origin={origin} center={center} dir={dir} radius={radius:0.0} angle={halfAngle * 2f:0.0} maxWidth={maxWidth:0.0} scale={scale:0.0}");
        }

        GameObject GetPunchExplosionEffect()
        {
            DrogozFireSpitComponent spit = Projectiles.FireSpitPrefab
                ? Projectiles.FireSpitPrefab.GetComponent<DrogozFireSpitComponent>()
                : null;
            if (!spit)
                return null;

            // The custom skin explosion is mostly a flash with disabled particles.
            // Use the Omni explosion for a visible Reign cone blast.
            GameObject effect = spit.explosionEffect ? spit.explosionEffect : spit.vanillaExplosionEffect;
            if (!effect)
            {
                if (characterBody && characterBody.skinIndex == 1)
                    effect = spit.terrormorphExplosionEffect;
                else if (characterBody && characterBody.skinIndex == 2)
                    effect = spit.terrormorphRedExplosionEffect ? spit.terrormorphRedExplosionEffect : spit.defaultExplosionEffect;
                else
                    effect = spit.defaultExplosionEffect;
            }
            return effect;
        }

        int fullBodyLayerIndex = -1;
        int dragonPunchBodyLayerIndex = -1;

        void CacheAimAnimator()
        {
            cachedAnimator = GetModelAnimator();
            aimLayerIndex = -1;
            fullBodyLayerIndex = -1;
            dragonPunchBodyLayerIndex = -1;
            if (!cachedAnimator)
                return;
            for (int i = 0; i < cachedAnimator.layerCount; i++)
            {
                string layerName = cachedAnimator.GetLayerName(i);
                if (layerName == "Aim")
                    aimLayerIndex = i;
                if (layerName == "FullBody, Override")
                    fullBodyLayerIndex = i;
                if (layerName == "DragonPunchBody")
                    dragonPunchBodyLayerIndex = i;
            }

            cachedAnimator.SetBool("DragonPunchAiming", true);
        }

        void SetDragonPunchBodyActive(bool active)
        {
            if (!cachedAnimator)
                return;
            if (dragonPunchBodyLayerIndex >= 0)
                cachedAnimator.SetLayerWeight(dragonPunchBodyLayerIndex, active ? 1f : 0f);
            cachedAnimator.SetBool("DragonPunchMoving", active);
        }

        void UpdatePunchAim()
        {
            if (!cachedAnimator)
                CacheAimAnimator();
            if (!cachedAnimator || !inputBank)
                return;

            Vector3 aimDirection = inputBank.aimDirection;
            float aimLength = aimDirection.magnitude;
            Vector2 targetAim = Vector2.zero;
            if (aimLength > 0.001f)
            {
                float pitch = Mathf.Asin(Mathf.Clamp(aimDirection.y / aimLength, -1f, 1f)) * Mathf.Rad2Deg;
                const float deadZone = 6f;
                const float range = 70f;
                float blendPitch = Mathf.Abs(pitch) <= deadZone ? 0f :
                    (pitch - Mathf.Sign(pitch) * deadZone) / (range - deadZone);
                targetAim = new Vector2(0f, Mathf.Clamp(blendPitch, -1f, 1f));
            }

            cachedAnimator.SetFloat("AimX", targetAim.x);
            cachedAnimator.SetFloat("AimY", targetAim.y);
            cachedAnimator.SetFloat("AimWeight", aimLength > 0.001f ? 1f : 0f);
            if (aimLayerIndex >= 0)
                cachedAnimator.SetLayerWeight(aimLayerIndex, 0f);

            aimDebugTimer -= Time.fixedDeltaTime;
            if (aimDebugTimer <= 0f)
            {
                aimDebugTimer = 0.5f;
                float readAimX = cachedAnimator.GetFloat("AimX");
                float readAimY = cachedAnimator.GetFloat("AimY");
                float readAimWeight = cachedAnimator.GetFloat("AimWeight");
                string fbState = "none";
                if (fullBodyLayerIndex >= 0)
                {
                    AnimatorStateInfo st = cachedAnimator.IsInTransition(fullBodyLayerIndex)
                        ? cachedAnimator.GetNextAnimatorStateInfo(fullBodyLayerIndex)
                        : cachedAnimator.GetCurrentAnimatorStateInfo(fullBodyLayerIndex);
                    fbState = st.IsName("DragonPunchFlight") ? "DragonPunchFlight"
                        : st.IsName("DragonPunchChannel") ? "DragonPunchChannel"
                        : st.IsName("DragonPunchChannelAir") ? "DragonPunchChannelAir"
                        : st.IsName("DragonPunchImpact") ? "DragonPunchImpact"
                        : st.shortNameHash.ToString();
                }
                string aimState = "none";
                float aimLayerWeight = 0f;
                if (aimLayerIndex >= 0)
                {
                    AnimatorStateInfo ast = cachedAnimator.IsInTransition(aimLayerIndex)
                        ? cachedAnimator.GetNextAnimatorStateInfo(aimLayerIndex)
                        : cachedAnimator.GetCurrentAnimatorStateInfo(aimLayerIndex);
                    aimState = ast.IsName("DragonPunchAim") ? "DragonPunchAim"
                        : ast.IsName("GroundAim") ? "GroundAim"
                        : ast.IsName("FlightAim") ? "FlightAim"
                        : ast.shortNameHash.ToString();
                    aimLayerWeight = cachedAnimator.GetLayerWeight(aimLayerIndex);
                }
                Log.Debug("Abilities", $"DragonPunch aim phase={phase} setY={targetAim.y:0.00} readY={readAimY:0.00} readX={readAimX:0.00} readW={readAimWeight:0.00} fb={fbState} aimLayer={aimState} aimLayerW={aimLayerWeight:0.00} pitchDeg={(aimLength > 0.001f ? Mathf.Asin(Mathf.Clamp(aimDirection.y / aimLength, -1f, 1f)) * Mathf.Rad2Deg : 0f):0.0} aimDir={aimDirection}");
            }
        }

        void ApplyRefund()
        {
            GenericSkill special = skillLocator ? skillLocator.special : null;
            if (!special || special.cooldownRemaining <= 0f)
                return;
            float interval = special.GetFinalRechargeInterval();
            float refund = Mathf.Clamp01(DrogozConfig.DragonPunchRefund.Value) * interval;
            special.rechargeStopwatch = Mathf.Min(interval, special.rechargeStopwatch + refund);
        }

        void TickRecovery()
        {
            if (hitStopTimer > 0f)
            {
                hitStopTimer -= Time.fixedDeltaTime;
                recoveryStart += Time.fixedDeltaTime;
                if (characterMotor)
                {
                    characterMotor.velocity = Vector3.zero;
                    characterMotor.Motor?.ForceUnground();
                }
                return;
            }

            if (fixedAge - recoveryStart >= recoveryDuration)
                outer.SetNextStateToMain();
        }

        void SpawnImpactShake(Vector3 position, float scale)
        {
            float amplitude = Mathf.Max(0f, DrogozConfig.DragonPunchImpactShakeAmplitude.Value) *
                Mathf.Max(0f, scale);
            if (amplitude <= 0f)
                return;

            ShakeEmitter.CreateSimpleShakeEmitter(position,
                new Wave
                {
                    amplitude = amplitude,
                    frequency = 18f,
                    cycleOffset = 0f
                },
                Mathf.Max(0.05f, DrogozConfig.DragonPunchImpactShakeDuration.Value),
                Mathf.Max(1f, DrogozConfig.DragonPunchImpactShakeRadius.Value),
                true);
        }



        public override void OnExit()
        {
            DrogozSounds.StopDragonPunchLoop(punchLoopObject);
            punchLoopObject = null;
            if (characterMotor && gravityOverridden)
                characterMotor.gravityParameters = originalGravityParameters;
            punchComponent?.SetActive(false);
            punchComponent?.SetFlying(false);
            sittingDuck?.SetActive(false);
            if (characterBody)
                DrogozIronclad.Remove(characterBody);
            SetDragonPunchBodyActive(false);
            if (cachedAnimator)
                cachedAnimator.SetBool("DragonPunchAiming", false);
            reignHitTimes.Clear();
            DrogozCards.ApplyDragonPunchEndCards(characterBody);
            base.OnExit();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Death;
        }
    }
}
