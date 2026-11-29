using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using R2API;
using RoR2;
using RoR2.Projectile;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class SalvoBarrage : BaseSkillState
    {
        const float FirstShotDelay = 0.12f;

        DrogozSalvoModeComponent mode;
        float nextShotTime;
        int shotIndex;

        public override void OnEnter()
        {
            base.OnEnter();
            StartAimMode(GetAimRay(), 1f);
            PlayCrossfade("Gesture, Override", "Salvo", 0.10f);
            mode = GetComponent<DrogozSalvoModeComponent>();
            if (!mode)
                mode = gameObject.AddComponent<DrogozSalvoModeComponent>();
            mode.StartCooldown();
            nextShotTime = FirstShotDelay;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!isAuthority)
                return;
            if (!skillLocator || !skillLocator.primary || skillLocator.primary.stock <= 0)
            {
                outer.SetNextStateToMain();
                return;
            }
            if (fixedAge < nextShotTime)
                return;

            FireRocket();
            skillLocator.primary.stock--;
            nextShotTime = fixedAge + Mathf.Max(0.02f, DrogozConfig.SalvoShotInterval.Value);
        }

        void FireRocket()
        {
            Ray aim = GetAimRay();
            int remaining = skillLocator.primary.stock;
            string animationState = remaining <= 1 ? "SalvoLast" :
                (shotIndex % 2 == 0 ? "Salvo" : "SalvoAlt");
            PlayCrossfade("Gesture, Override", animationState, 0.05f);
            shotIndex++;
            DrogozProjectileAim.GetMuzzleAim(gameObject, aim, out Vector3 origin, out Vector3 direction);
            DrogozSounds.PlayRocketShoot(origin);
            DamageTypeCombo damageType = new DamageTypeCombo(DamageType.Generic,
                DamageTypeExtended.Generic, DamageSource.Primary);
            DamageAPI.AddModdedDamageType(ref damageType, DrogozDamageTypes.SalvoRocket);
            ProjectileManager.instance.FireProjectile(
                Projectiles.SalvoRocketPrefab,
                origin,
                Util.QuaternionSafeLookRotation(direction),
                gameObject,
                damageStat * Mathf.Max(0f, DrogozConfig.SalvoDamage.Value),
                Mathf.Max(0f, DrogozConfig.RocketForce.Value),
                RollCrit(),
                DamageColorIndex.Default,
                null,
                -1f,
                damageType);
        }

        public override void OnExit()
        {
            base.OnExit();
            if (mode)
                mode.End();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
