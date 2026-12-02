using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using RoR2.Projectile;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class FireSpit : BaseSkillState
    {
        const float FireDelay = 0.15f;

        float duration = 0.35f;
        bool fired;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = Mathf.Max(0.1f, DrogozConfig.FireSpitCastDuration.Value) /
                Mathf.Max(0.01f, attackSpeedStat);
            Components.DrogozMagazineRechargeComponent reload = GetComponent<Components.DrogozMagazineRechargeComponent>();
            if (reload)
                reload.InterruptReload(duration);
            StartAimMode(GetAimRay(), 1f);
            PlayCrossfade("Gesture, Override", "FireSpit", 0.10f);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!isAuthority)
                return;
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
            Ray aim = GetAimRay();
            DrogozProjectileAim.GetHeadAim(gameObject, aim, out Vector3 origin, out Vector3 direction);
            DrogozSounds.PlayFireSpitShoot(origin);
            GameObject projectilePrefab = characterBody && characterBody.skinIndex == 1 ?
                Projectiles.FireSpitPrefab : Projectiles.FireSpitPrefabDefault;
            if (!projectilePrefab)
                projectilePrefab = Projectiles.FireSpitPrefab;
            ProjectileManager.instance.FireProjectile(
                projectilePrefab,
                origin,
                Util.QuaternionSafeLookRotation(direction),
                gameObject,
                damageStat * Mathf.Max(0f, DrogozConfig.FireSpitDirectDamage.Value),
                Mathf.Max(0f, DrogozConfig.FireSpitForce.Value),
                RollCrit(),
                DamageColorIndex.Default,
                null,
                -1f,
                new DamageTypeCombo(DamageType.Generic,
                    DamageTypeExtended.Generic, DamageSource.Secondary));
        }

        public static bool ReduceCooldown(CharacterBody body, float seconds)
        {
            if (!body || seconds <= 0f || !body.skillLocator)
                return false;

            GenericSkill secondary = body.skillLocator.secondary;
            if (!secondary || !secondary.skillDef || secondary.skillDef.skillName != "DrogozFireSpit")
                return false;
            if (secondary.stock >= secondary.maxStock || secondary.rechargeStock <= 0 ||
                secondary.cooldownRemaining <= 0f)
                return false;

            float oldRemaining = secondary.cooldownRemaining;
            float interval = secondary.GetFinalRechargeInterval();
            secondary.rechargeStopwatch = Mathf.Min(interval,
                secondary.rechargeStopwatch + Mathf.Max(0f, seconds));
            return secondary.cooldownRemaining < oldRemaining - 0.0001f;
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return fired ? InterruptPriority.Skill : InterruptPriority.PrioritySkill;
        }
    }
}
