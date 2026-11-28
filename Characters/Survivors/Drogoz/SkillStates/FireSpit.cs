using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using RoR2.Projectile;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class FireSpit : BaseSkillState
    {
        float duration = 0.35f;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = Mathf.Max(0.1f, DrogozConfig.FireSpitCastDuration.Value) /
                Mathf.Max(0.01f, attackSpeedStat);
            StartAimMode(GetAimRay(), 1f);
            PlayAnimation("Gesture, Override", "FireSpit");

            if (isAuthority)
            {
                Ray aim = GetAimRay();
                DrogozSounds.PlayFireSpitShoot(aim.origin);
                ProjectileManager.instance.FireProjectile(
                    Projectiles.FireSpitPrefab,
                    aim.origin,
                    Util.QuaternionSafeLookRotation(aim.direction),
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
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge >= duration && isAuthority)
            {
                PlayAnimation("Gesture, Override", "BufferEmpty");
                outer.SetNextStateToMain();
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            PlayAnimation("Gesture, Override", "BufferEmpty");
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
