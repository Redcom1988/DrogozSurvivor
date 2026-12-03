using DrogozSurvivor.Modules;
using DrogozSurvivor.Networking;
using DrogozSurvivor.SkillStates;
using R2API.Networking.Interfaces;
using RoR2;
using RoR2.Projectile;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozFireSpitComponent : MonoBehaviour, IProjectileImpactBehavior
    {
        static readonly List<DrogozFireSpitComponent> liveSpits = new List<DrogozFireSpitComponent>();
        static GameObject directHitBoxObject;
        static HitBoxGroup directHitBoxGroup;

        readonly HashSet<HealthComponent> reportedEnemies = new HashSet<HealthComponent>();
        float sustainHealPercent;
        float cooldownRefundUsed;
        bool scentTrailActive;

        public GameObject explosionEffect;
        public GameObject terrormorphExplosionEffect;
        public GameObject terrormorphRedExplosionEffect;
        public GameObject defaultExplosionEffect;
        public GameObject impactEffect;
        public GameObject vanillaExplosionEffect;
        ProjectileController controller;
        CharacterBody ownerBody;
        ProjectileDamage damage;
        Rigidbody rigidbody;
        Collider[] colliders;
        float age;
        float shotBaseDamage;
        bool detonated;

        void Awake()
        {
            controller = GetComponent<ProjectileController>();
            damage = GetComponent<ProjectileDamage>();
            rigidbody = GetComponent<Rigidbody>();
            colliders = GetComponentsInChildren<Collider>(true);
        }

        void Start()
        {
            ownerBody = controller && controller.owner ?
                controller.owner.GetComponent<CharacterBody>() : null;
            if (ownerBody)
                shotBaseDamage = ownerBody.damage;
        }

        void OnEnable()
        {
            if (NetworkServer.active && !liveSpits.Contains(this))
                liveSpits.Add(this);
        }

        void OnDestroy()
        {
            liveSpits.Remove(this);
        }

        void FixedUpdate()
        {
            if (!NetworkServer.active || detonated)
                return;

            age += Time.fixedDeltaTime;
            if (age >= Mathf.Max(0.1f, DrogozConfig.FireSpitLifetime.Value))
            {
                Expire();
                return;
            }
            if (!rigidbody)
                return;

            float gravityScale = Mathf.Max(0f, DrogozConfig.FireSpitGravityScale.Value);
            rigidbody.AddForce(Physics.gravity * gravityScale, ForceMode.Acceleration);
        }

        public void OnProjectileImpact(ProjectileImpactInfo impactInfo)
        {
            if (!NetworkServer.active || detonated || !impactInfo.collider || !controller)
                return;

            HurtBox hurtBox = impactInfo.collider.GetComponent<HurtBox>();
            if (hurtBox && hurtBox.healthComponent)
            {
                HealthComponent health = hurtBox.healthComponent;
                if (health.gameObject == controller.owner)
                    return;
                if (controller.teamFilter && hurtBox.teamIndex == controller.teamFilter.teamIndex)
                    return;

                if (damage)
                {
                    EnsureDirectHitBox();
                    directHitBoxObject.transform.position = impactInfo.estimatedPointOfImpact;
                    Vector3 hitPosition = impactInfo.estimatedPointOfImpact;
                    bool hit = new OverlapAttack
                    {
                        attacker = controller.owner,
                        damage = damage.damage,
                        damageColorIndex = damage.damageColorIndex,
                        damageType = damage.damageType,
                        forceVector = Vector3.zero,
                        hitBoxGroup = directHitBoxGroup,
                        inflictor = gameObject,
                        isCrit = damage.crit,
                        procChainMask = controller.procChainMask,
                        procCoefficient = Mathf.Clamp01(controller.procCoefficient *
                            DrogozConfig.FireSpitDirectProc.Value),
                        teamIndex = controller.teamFilter.teamIndex,
                        attackOriginPreference = AttackOriginPreference.Attacker,
                        attackerFiltering = AttackerFiltering.CustomFilter,
                        filterCallback = attackStruct => attackStruct.healthComponent == health,
                        modifyOutgoingOverlapInfoCallback = hitList =>
                        {
                            for (int i = 0; i < hitList.Count; i++)
                            {
                                OverlapAttack.OverlapInfo overlapInfo = hitList[i];
                                overlapInfo.hitPosition = hitPosition;
                                hitList[i] = overlapInfo;
                            }
                        }
                    }.Fire();
                    if (hit)
                        ReportEnemy(health, true);
                }
                else
                {
                    ReportEnemy(health, true);
                }
                Consume(impactInfo.estimatedPointOfImpact);
                return;
            }

            Consume(impactInfo.estimatedPointOfImpact);
        }

        void Expire()
        {
            if (detonated)
                return;
            detonated = true;
            liveSpits.Remove(this);
            NetworkServer.Destroy(gameObject);
        }

        static void EnsureDirectHitBox()
        {
            if (directHitBoxObject && directHitBoxGroup)
                return;
            if (directHitBoxObject)
                UnityEngine.Object.DestroyImmediate(directHitBoxObject);
            directHitBoxObject = new GameObject("DrogozFireSpitDirectHitBox",
                typeof(HitBox), typeof(HitBoxGroup));
            directHitBoxGroup = directHitBoxObject.GetComponent<HitBoxGroup>();
            directHitBoxGroup.hitBoxes = new[] { directHitBoxObject.GetComponent<HitBox>() };
        }

        void ReportEnemy(HealthComponent health, bool directHit)
        {
            if (!health || !reportedEnemies.Add(health))
                return;

            CharacterBody victim = health.body;
            CharacterBody owner = controller && controller.owner ?
                controller.owner.GetComponent<CharacterBody>() : null;
            if (directHit && victim && owner)
            {
                float bonusDuration = 1.0f * DrogozCards.GetRank(owner, "masterful");
                DrogozMark.Apply(victim, owner.gameObject, bonusDuration);
            }

            if (!directHit && victim && owner)
            {
                DrogozMiscComponent talents = owner.GetComponent<DrogozMiscComponent>();
                if (talents && talents.HasCombustible)
                    ApplyCombustible(victim, owner);

                float healPercent = Mathf.Min(0.03f * DrogozCards.GetRank(owner, "fire_spit_sustain"),
                    Mathf.Max(0f, 0.20f - sustainHealPercent));
                if (healPercent > 0f)
                {
                    sustainHealPercent += healPercent;
                    DrogozCards.HealFireSpitSustain(owner, healPercent);
                }

                if (!scentTrailActive)
                    scentTrailActive = DrogozCards.TryBeginScentTrailDetonation(owner);
                if (scentTrailActive)
                {
                    float refund = Mathf.Min(0.6f * DrogozCards.GetRank(owner, "scent_trail"),
                        Mathf.Max(0f, DrogozCards.ScentTrailRefundCap - cooldownRefundUsed));
                    if (refund > 0f)
                    {
                        cooldownRefundUsed += refund;
                        DrogozCards.RefundFireSpit(owner, refund);
                    }
                }
            }

            if (!directHit && owner && owner.skillLocator)
                RefundThrust(owner, Mathf.Max(0f, DrogozConfig.ThrustRefundPerEnemy.Value));
        }

        void ApplyCombustible(CharacterBody victim, CharacterBody owner)
        {
            Vector3 direction = victim.corePosition - transform.position;
            if (direction.sqrMagnitude < 0.001f)
                direction = Vector3.up;
            direction.y = Mathf.Max(direction.y, 0.6f);
            direction.Normalize();
            if (victim.characterMotor)
            {
                bool airborne = !victim.characterMotor.isGrounded;
                float force = airborne ?
                    DrogozConfig.CombustibleAirKnockbackForce.Value :
                    DrogozConfig.CombustibleKnockbackForce.Value;
                victim.characterMotor.ApplyForce(
                    direction * Mathf.Max(0f, force), true, false);
            }

            if (!NetworkServer.active || !victim || !victim.healthComponent || !owner)
                return;

            DrogozCombustibleSequence seq = victim.gameObject.AddComponent<DrogozCombustibleSequence>();
            seq.attackerBody = owner;
            seq.attackerObject = owner.gameObject;
            seq.inflictor = gameObject;
            seq.victimBody = victim;
            seq.victimHealth = victim.healthComponent;
            seq.damage = owner.damage * Mathf.Max(0f, DrogozConfig.FireSpitDirectDamage.Value) * 0.45f;
            seq.crit = damage && damage.crit;
            seq.procCoefficient = Mathf.Clamp01((controller ? controller.procCoefficient : 1f) *
                DrogozConfig.FireSpitDetonationProc.Value);
            seq.procChainMask = controller ? controller.procChainMask : default;
            seq.damageColorIndex = damage ? damage.damageColorIndex : DamageColorIndex.Default;
            seq.damageType = damage ? damage.damageType : new DamageTypeCombo(DamageType.Generic, DamageTypeExtended.Generic, DamageSource.NoneSpecified);
        }

        internal static void RefundThrust(CharacterBody owner, float seconds)
        {
            if (seconds <= 0f || float.IsNaN(seconds) || float.IsInfinity(seconds))
                return;

            if (owner.hasEffectiveAuthority)
            {
                Thrust.ReduceCooldown(owner, seconds);
                return;
            }

            NetworkIdentity identity = owner.GetComponent<NetworkIdentity>();
            if (identity && identity.connectionToClient != null)
                new SyncThrustRefund(identity.netId, seconds).Send(identity.connectionToClient);
        }

        void Consume(Vector3 position)
        {
            if (detonated)
                return;
            detonated = true;
            liveSpits.Remove(this);
            DrogozSounds.PlayFireSpitImpact(position);
            if (impactEffect)
            {
                EffectManager.SpawnEffect(impactEffect, new EffectData
                {
                    origin = position,
                    scale = 1f
                }, true);
            }
            if (NetworkServer.active)
                NetworkServer.Destroy(gameObject);
        }

        public void Detonate()
        {
            if (!NetworkServer.active || detonated)
                return;
            detonated = true;
            liveSpits.Remove(this);

            Vector3 position = transform.position;
            DrogozSounds.PlayFireSpitExplosion(position);
            CharacterBody ownerBody = controller && controller.owner ?
                controller.owner.GetComponent<CharacterBody>() : null;
            float radius = DrogozCards.GetFireSpitRadius(ownerBody);
            float effectScale = Mathf.Max(3f, radius * 0.5f *
                Mathf.Max(0.1f, DrogozConfig.FireSpitExplosionScale.Value));
            GameObject skinExplosionEffect = defaultExplosionEffect;
            if (ownerBody && ownerBody.skinIndex == 1)
                skinExplosionEffect = terrormorphExplosionEffect ? terrormorphExplosionEffect : defaultExplosionEffect;
            else if (ownerBody && ownerBody.skinIndex == 2)
                skinExplosionEffect = terrormorphRedExplosionEffect ? terrormorphRedExplosionEffect : defaultExplosionEffect;
            if (skinExplosionEffect)
            {
                EffectManager.SpawnEffect(skinExplosionEffect, new EffectData
                {
                    origin = position,
                    scale = effectScale * 0.95f
                }, true);
            }
            GameObject selectedEffect = explosionEffect ? explosionEffect : vanillaExplosionEffect;
            if (selectedEffect)
            {
                EffectManager.SpawnEffect(selectedEffect, new EffectData
                {
                    origin = position,
                    scale = effectScale
                }, true);
                Log.Debug("Vfx", $"Drogoz Fire Spit detonation VFX spawned at {position}, effect={selectedEffect.name}, scale={effectScale:0.00}.");
            }

            if (damage && controller)
            {
                float directCoefficient = Mathf.Max(0.01f, DrogozConfig.FireSpitDirectDamage.Value);
                float baseDamage = damage.damage > 0f ? damage.damage / directCoefficient :
                    (shotBaseDamage > 0f ? shotBaseDamage : 1f);
                float detonationCoefficient = Mathf.Max(0f, DrogozConfig.FireSpitDetonationDamage.Value);
                DrogozMiscComponent misc = ownerBody ? ownerBody.GetComponent<DrogozMiscComponent>() : null;
                if (misc && misc.HasCombustible)
                    detonationCoefficient = 9f;
                float finalBaseDamage = baseDamage * detonationCoefficient;
                Log.Debug("Abilities", $"Fire Spit detonation baseDamage={baseDamage:0.###} projectileDamage={damage.damage:0.###} shotBaseDamage={shotBaseDamage:0.###} directCoefficient={directCoefficient:0.###} detonationCoefficient={detonationCoefficient:0.###} finalBaseDamage={finalBaseDamage:0.###} falloff={(DrogozConfig.FireSpitUseFalloff.Value ? "HalfLinear" : "None")} crit={damage.crit}");
                BlastAttack attack = new BlastAttack
                {
                    position = position,
                    radius = radius,
                    baseDamage = finalBaseDamage,
                    baseForce = damage.force,
                    attacker = controller.owner,
                    inflictor = gameObject,
                    teamIndex = controller.teamFilter.teamIndex,
                    crit = damage.crit,
                    procCoefficient = Mathf.Clamp01(controller.procCoefficient *
                        DrogozConfig.FireSpitDetonationProc.Value),
                    procChainMask = controller.procChainMask,
                    damageColorIndex = damage.damageColorIndex,
                    damageType = damage.damageType,
                    falloffModel = DrogozConfig.FireSpitUseFalloff.Value ?
                        BlastAttack.FalloffModel.HalfLinear : BlastAttack.FalloffModel.None,
                    attackerFiltering = AttackerFiltering.NeverHitSelf
                };
                BlastAttack.Result result = attack.Fire();
                for (int i = 0; i < result.hitPoints.Length; i++)
                    ReportEnemy(result.hitPoints[i].hurtBox ? result.hitPoints[i].hurtBox.healthComponent : null, false);
            }

            NetworkServer.Destroy(gameObject);
        }

        public static void DetonateSpitsInRadius(Vector3 position, float radius,
            GameObject owner, TeamIndex team)
        {
            if (!NetworkServer.active)
                return;
            float detonationRadius = Mathf.Max(radius,
                Mathf.Max(0f, DrogozConfig.FireSpitRocketDetonationRadius.Value));
            float radiusSqr = detonationRadius * detonationRadius;
            for (int i = liveSpits.Count - 1; i >= 0; i--)
            {
                DrogozFireSpitComponent spit = liveSpits[i];
                if (!spit || spit.detonated || !spit.controller || spit.controller.owner != owner ||
                    !spit.controller.teamFilter || spit.controller.teamFilter.teamIndex != team)
                    continue;
                if (spit.IsWithinRadius(position, radiusSqr))
                    spit.Detonate();
            }
        }

        public static bool DetonateOnRocketContact(Vector3 position, float radius,
            GameObject owner, TeamIndex team, GameObject rocket)
        {
            if (!NetworkServer.active)
                return false;
            float radiusSqr = Mathf.Max(0f, radius) * Mathf.Max(0f, radius);
            for (int i = liveSpits.Count - 1; i >= 0; i--)
            {
                DrogozFireSpitComponent spit = liveSpits[i];
                if (!spit || spit.detonated || !spit.controller || spit.controller.owner != owner ||
                    !spit.controller.teamFilter || spit.controller.teamFilter.teamIndex != team)
                    continue;
                if (!spit.IsWithinRadius(position, radiusSqr))
                    continue;

                spit.Detonate();
                DrogozRocketComponent rocketComponent = rocket ?
                    rocket.GetComponent<DrogozRocketComponent>() : null;
                if (rocketComponent)
                    rocketComponent.ExplodeOnFireSpit();
                return true;
            }
            return false;
        }

        bool IsWithinRadius(Vector3 position, float radiusSqr)
        {
            float nearestSqr = float.PositiveInfinity;
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider collider = colliders[i];
                if (!collider || !collider.enabled)
                    continue;
                Vector3 closest = collider.ClosestPoint(position);
                nearestSqr = Mathf.Min(nearestSqr, (closest - position).sqrMagnitude);
            }
            if (float.IsPositiveInfinity(nearestSqr))
                nearestSqr = (transform.position - position).sqrMagnitude;
            nearestSqr = Mathf.Min(nearestSqr, (transform.position - position).sqrMagnitude);
            return nearestSqr <= radiusSqr;
        }
    }
}
