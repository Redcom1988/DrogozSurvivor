using DrogozSurvivor.Modules;
using DrogozSurvivor.Networking;
using R2API;
using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;
using RoR2.Projectile;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozRocketComponent : MonoBehaviour, IProjectileImpactBehavior
    {
        public float selfKnockbackForce;
        public float selfKnockbackHorizontal = 1f;
        public float selfKnockbackRadius;
        public bool allowSelfDamage;
        public float selfDamageMultiplier = 0.25f;
        public bool salvo;
        public GameObject explosionEffect;
        public GameObject terrormorphExplosionEffect;
        public GameObject terrormorphRedExplosionEffect;
        public GameObject defaultExplosionEffect;

        ProjectileImpactExplosion explosion;
        ProjectileController controller;
        ProjectileDamage damage;
        HealthComponent directTarget;
        bool handled;
        bool impactSoundPlayed;
        bool directHitConfirmed;
        bool directHitFromImpact;
        bool salvoRocketUnregistered;
        float nextContactCheck;
        Vector3 previousPosition;
        bool hasPreviousPosition;

        void Awake()
        {
            explosion = GetComponent<ProjectileImpactExplosion>();
            controller = GetComponent<ProjectileController>();
            damage = GetComponent<ProjectileDamage>();
            salvoRocketUnregistered = false;
            if (explosion)
            {
                explosion.OnModifyBlastAttack += ConfigureBlastDamage;
                explosion.OnProjectileExplosion += HandleExplosion;
            }
        }

        public void OnProjectileImpact(ProjectileImpactInfo impactInfo)
        {
            if (handled)
                return;
            if (impactInfo.collider && !impactSoundPlayed)
            {
                impactSoundPlayed = true;
                DrogozSounds.PlayRocketImpact(impactInfo.estimatedPointOfImpact);
            }
            if (!NetworkServer.active || !impactInfo.collider || !controller)
                return;
            HurtBox hurtBox = impactInfo.collider.GetComponent<HurtBox>();
            DrogozFireSpitComponent spit = impactInfo.collider.GetComponentInParent<DrogozFireSpitComponent>();
            if (spit)
            {
                spit.Detonate();
                ExplodeOnFireSpit();
                return;
            }
            if (hurtBox && hurtBox.healthComponent && hurtBox.healthComponent.gameObject != controller.owner)
            {
                directTarget = hurtBox.healthComponent;
                directHitFromImpact = true;
            }
        }

        void FixedUpdate()
        {
            if (!NetworkServer.active || handled || !controller || !controller.owner || !controller.teamFilter)
                return;

            TrackDirectHitAlongPath();

            if (Time.time < nextContactCheck)
                return;
            nextContactCheck = Time.time + 0.05f;
            DrogozFireSpitComponent.DetonateOnRocketContact(transform.position, 0.75f,
                controller.owner, controller.teamFilter.teamIndex, gameObject);
        }

        // Small targets can be missed when the rocket collider reaches the ground first.
        // Look along the rocket path and remember the closest enemy as the direct target.
        void TrackDirectHitAlongPath()
        {
            Vector3 current = transform.position;
            if (!hasPreviousPosition)
            {
                hasPreviousPosition = true;
                previousPosition = current;
                return;
            }

            Vector3 from = previousPosition;
            previousPosition = current;
            if (directTarget)
                return;

            float radius = Mathf.Clamp(DrogozConfig.RocketDirectHitRadius.Value, 0f, 0.35f);
            if (radius <= 0f)
                return;

            Vector3 delta = current - from;
            float distance = delta.magnitude;
            if (distance < 0.001f)
                return;

            RaycastHit[] hits = Physics.SphereCastAll(from, radius, delta / distance, distance,
                LayerIndex.entityPrecise.mask, QueryTriggerInteraction.Collide);
            if (hits == null || hits.Length == 0)
                return;
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            for (int i = 0; i < hits.Length; i++)
            {
                HurtBox hurtBox = hits[i].collider ? hits[i].collider.GetComponent<HurtBox>() : null;
                if (!hurtBox || !hurtBox.healthComponent || !hurtBox.healthComponent.alive)
                    continue;
                CharacterBody body = hurtBox.healthComponent.body;
                if (!body)
                    continue;
                if (controller.owner && body.gameObject == controller.owner)
                    continue;
                if (body.teamComponent && body.teamComponent.teamIndex == controller.teamFilter.teamIndex)
                    continue;

                directTarget = hurtBox.healthComponent;
                Log.Debug("Abilities", $"Drogoz rocket direct-hit assist target={body.name} radius={radius:0.00}");
                return;
            }
        }

        public void ExplodeOnFireSpit()
        {
            if (handled || !NetworkServer.active)
                return;
            if (explosion)
                explosion.Detonate();
            else
                NetworkServer.Destroy(gameObject);
            handled = true;
        }

        void ConfigureBlastDamage(BlastAttack attack)
        {
            CharacterBody owner = controller && controller.owner ?
                controller.owner.GetComponent<CharacterBody>() : null;
            if (owner && !salvo)
                attack.radius = DrogozCards.GetRocketRadius(owner, attack.radius);

            BlastAttack.ModifyBlastInfoCallback previous = attack.modifyOutgoingBlastInfoCallback;
            attack.modifyOutgoingBlastInfoCallback = (ref BlastAttack.BlastAttackDamageInfo blastInfo,
                BlastAttack.HitPoint hitPoint) =>
            {
                previous?.Invoke(ref blastInfo, hitPoint);
                MarkBlastHit(ref blastInfo, hitPoint);
            };
        }

        void MarkBlastHit(ref BlastAttack.BlastAttackDamageInfo blastInfo, BlastAttack.HitPoint hitPoint)
        {
            bool directHit = directTarget && blastInfo.hitHealthComponent == directTarget;
            if (directHit && !directHitFromImpact)
            {
                // Path assist only: require the blast hit to be close to the rocket explosion.
                float assistRadius = Mathf.Max(0f, DrogozConfig.RocketDirectHitRadius.Value);
                directHit = Vector3.Distance(hitPoint.hitPosition, transform.position) <= Mathf.Max(1f, assistRadius + 0.75f);
            }
            blastInfo.procCoefficient = Mathf.Clamp01(directHit
                ? (salvo ? DrogozConfig.SalvoDirectProc.Value : DrogozConfig.RocketDirectProc.Value)
                : (salvo ? DrogozConfig.SalvoSplashProc.Value : DrogozConfig.RocketSplashProc.Value));
            if (directHit)
            {
                directHitConfirmed = true;
                DamageAPI.RemoveModdedDamageType(ref blastInfo.damageType,
                    Modules.DrogozDamageTypes.RocketSplash);
                if (damage)
                    blastInfo.damage = damage.damage;
                blastInfo.damageType.damageType = (DamageType)((int)blastInfo.damageType.damageType &
                    ~(int)DamageType.AOE);
            }
            else
            {
                DamageAPI.AddModdedDamageType(ref blastInfo.damageType,
                    Modules.DrogozDamageTypes.RocketSplash);
            }
        }

        void HandleExplosion(BlastAttack attack, BlastAttack.Result result)
        {
            if (handled)
                return;
            handled = true;
            UnregisterSalvoRocket();
            CharacterBody ownerBody = controller && controller.owner ?
                controller.owner.GetComponent<CharacterBody>() : null;
            float explosionScale = Mathf.Max(0.1f, attack.radius);
            GameObject skinExplosionEffect = defaultExplosionEffect;
            if (ownerBody && ownerBody.skinIndex == 1)
                skinExplosionEffect = terrormorphExplosionEffect ? terrormorphExplosionEffect : defaultExplosionEffect;
            else if (ownerBody && ownerBody.skinIndex == 2)
                skinExplosionEffect = terrormorphRedExplosionEffect ? terrormorphRedExplosionEffect : defaultExplosionEffect;
            if (skinExplosionEffect)
            {
                EffectManager.SpawnEffect(skinExplosionEffect, new EffectData
                {
                    origin = transform.position,
                    scale = explosionScale * 0.95f
                }, true);
            }
            if (explosionEffect)
            {
                EffectManager.SpawnEffect(explosionEffect, new EffectData
                {
                    origin = transform.position,
                    scale = explosionScale
                }, true);
            }
            DrogozSounds.PlayRocketExplosion(transform.position);
            if (!NetworkServer.active || !controller || !controller.owner)
                return;

            if (directHitConfirmed)
            {
                NetworkIdentity ownerIdentity = controller.owner.GetComponent<NetworkIdentity>();
                if (ownerIdentity)
                {
                    if (ownerIdentity.connectionToClient != null)
                        new SyncRocketDirectHit(ownerIdentity.netId).Send(ownerIdentity.connectionToClient);
                    else if (NetworkServer.active && !NetworkClient.active)
                    {
                        // Dedicated server has no local owner UI to notify.
                    }
                }
            }

            DrogozFireSpitComponent.DetonateSpitsInRadius(transform.position,
                attack.radius, controller.owner,
                controller.teamFilter.teamIndex);

            CharacterBody body = ownerBody;
            if (!body || !body.healthComponent || !body.characterMotor)
                return;

            Vector3 bodyPosition = body.corePosition + Vector3.up * 0.5f;
            float knockbackRadius = Mathf.Max(selfKnockbackRadius, attack.radius);
            if (knockbackRadius <= 0f ||
                Vector3.Distance(bodyPosition, transform.position) > knockbackRadius)
                return;

            CharacterMotor motor = body.characterMotor;
            Vector3 direction = bodyPosition - transform.position;
            if (direction.sqrMagnitude < 0.001f)
                direction = Vector3.up;
            direction.Normalize();

            if (motor.velocity.y < 0f)
            {
                motor.velocity.y = 0f;
                if (direction.y < 0f)
                    direction.y = 0f;
            }
            direction.x *= selfKnockbackHorizontal;
            direction.z *= selfKnockbackHorizontal;
            float knockbackForce = Mathf.Max(0f, selfKnockbackForce) *
                (salvo ? 1f : DrogozCards.GetRocketSelfKnockbackMultiplier(body));
            motor.ApplyForce(direction * knockbackForce, true, false);

            if (allowSelfDamage && damage)
            {
                DamageInfo selfDamage = new DamageInfo
                {
                    attacker = controller.owner,
                    inflictor = gameObject,
                    position = transform.position,
                    damage = damage.damage * Mathf.Max(0f, selfDamageMultiplier),
                    crit = false,
                    procCoefficient = 0f,
                    force = Vector3.zero,
                    damageType = DamageType.Generic
                };
                selfDamage.damageType.damageSource = DamageSource.Primary;
                body.healthComponent.TakeDamage(selfDamage);
            }
        }

        void UnregisterSalvoRocket()
        {
            if (!salvo || salvoRocketUnregistered)
                return;
            salvoRocketUnregistered = true;
            if (!NetworkServer.active || !controller || !controller.owner)
                return;
            DrogozSalvoModeComponent mode = controller.owner.GetComponent<DrogozSalvoModeComponent>();
            if (mode)
                mode.UnregisterRocket();
        }

        void OnDestroy()
        {
            UnregisterSalvoRocket();
        }
    }
}
