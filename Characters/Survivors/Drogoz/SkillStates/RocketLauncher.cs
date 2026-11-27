using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using RoR2.Projectile;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class RocketLauncher : BaseSkillState
    {
        float duration;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = Mathf.Max(0.05f, DrogozConfig.RocketFireInterval.Value) /
                Mathf.Max(0.01f, attackSpeedStat);
            Ray aim = GetAimRay();
            StartAimMode(aim, 1f);
            PlayAnimation("Gesture, Override", "Shoot");

            if (isAuthority)
            {
                DrogozSounds.Play(DrogozSounds.RocketShoot, aim.origin);
                ProjectileManager.instance.FireProjectile(
                    Projectiles.RocketPrefab,
                    aim.origin,
                    Util.QuaternionSafeLookRotation(aim.direction),
                    gameObject,
                    damageStat * Mathf.Max(0f, DrogozConfig.RocketDamage.Value),
                    Mathf.Max(0f, DrogozConfig.RocketForce.Value),
                    RollCrit(),
                    DamageColorIndex.Default,
                    null,
                    -1f,
                    DamageTypeCombo.GenericPrimary);
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!isAuthority || fixedAge < duration)
                return;

            GenericSkill primary = skillLocator ? skillLocator.primary : null;
            if (primary && primary.stock <= 0)
                outer.SetNextState(new EnterReload());
            else
                outer.SetNextStateToMain();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
