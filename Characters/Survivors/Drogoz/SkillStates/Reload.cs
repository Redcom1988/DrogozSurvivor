using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class Reload : BaseSkillState
    {
        float duration;
        float crossfade;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = GetReloadDuration();
            crossfade = Mathf.Min(0.15f, Mathf.Max(0.02f, duration * 0.5f));
            PlayCrossfade("FullBody, Override", "Reload", "Reload.playbackRate",
                duration, crossfade);
        }

        float GetReloadDuration()
        {
            float attackRate = attackSpeedStat;
            if (float.IsNaN(attackRate) || attackRate < 0.01f)
                attackRate = 0.01f;
            return Mathf.Max(0.1f, DrogozConfig.RocketReloadDuration.Value) / attackRate;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge < duration)
                return;

            if (isAuthority)
            {
                GenericSkill primary = skillLocator ? skillLocator.primary : null;
                if (primary)
                {
                    primary.stock = primary.maxStock;
                    primary.rechargeStopwatch = 0f;
                }
            }
            outer.SetNextStateToMain();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Any;
        }
    }
}
