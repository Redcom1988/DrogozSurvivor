using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using RoR2.Projectile;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class RocketLauncher : BaseSkillState
    {
        const float FireDelay = 0.12f;

        float duration;
        bool fired;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = Mathf.Max(0.05f, DrogozConfig.RocketFireInterval.Value) /
                Mathf.Max(0.01f, attackSpeedStat);
            Components.DrogozMagazineRechargeComponent reload = GetComponent<Components.DrogozMagazineRechargeComponent>();
            if (reload)
            {
                reload.InterruptReload(duration);
                reload.NotifyPrimaryShot();
                reload.SetPrimaryFireGate(duration);
            }
            Ray aim = GetAimRay();
            StartAimMode(aim, 1f);
            string animationState = characterMotor && !characterMotor.isGrounded ? "BoosterShoot" : "Shoot";
            if (!IsHighPriorityGestureActive())
            {
                Log.Debug("Animation", "Drogoz animation request: Gesture, Override -> " + animationState);
                PlayCrossfade("Gesture, Override", animationState, 0.10f);
            }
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
            DrogozProjectileAim.GetMuzzleAim(gameObject, aim, out Vector3 origin, out Vector3 direction);
            DrogozSounds.PlayRocketShoot(origin);
            DamageTypeCombo damageType = new DamageTypeCombo(DamageType.Generic,
                DamageTypeExtended.Generic, DamageSource.Primary);
            DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
            if (misc && misc.HasFusillade && skillLocator && skillLocator.primary)
            {
                int maxStock = Mathf.Max(1, skillLocator.primary.maxStock);
                if (skillLocator.primary.stock <= Mathf.CeilToInt(maxStock * 0.5f))
                    R2API.DamageAPI.AddModdedDamageType(ref damageType, DrogozDamageTypes.FusilladeLifesteal);
            }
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
                damageType);
        }

        bool IsHighPriorityGestureActive()
        {
            Animator animator = GetModelAnimator();
            if (!animator)
                return false;
            int layer = animator.GetLayerIndex("Gesture, Override");
            if (layer < 0)
                return false;
            AnimatorStateInfo state = animator.IsInTransition(layer)
                ? animator.GetNextAnimatorStateInfo(layer)
                : animator.GetCurrentAnimatorStateInfo(layer);
            return state.IsName("FireSpit");
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return fired ? InterruptPriority.Skill : InterruptPriority.PrioritySkill;
        }
    }
}
