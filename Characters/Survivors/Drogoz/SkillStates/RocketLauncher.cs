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
            string animationState = characterMotor && !characterMotor.isGrounded ? "BoosterShoot" : "Shoot";
            Log.Debug("Drogoz animation request: Gesture, Override -> " + animationState);
            PlayAnimation("Gesture, Override", animationState);

            if (isAuthority)
            {
                DrogozSounds.PlayRocketShoot(aim.origin);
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
                    new DamageTypeCombo(DamageType.Generic,
                        DamageTypeExtended.Generic, DamageSource.Primary));
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!isAuthority || fixedAge < duration)
                return;

            PlayAnimation("Gesture, Override", "BufferEmpty");
            outer.SetNextStateToMain();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
