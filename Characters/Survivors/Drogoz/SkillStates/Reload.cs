using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class Reload : BaseSkillState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            float duration = Mathf.Max(0.1f, DrogozConfig.RocketReloadDuration.Value) /
                Mathf.Max(0.01f, attackSpeedStat);
            PlayCrossfade("FullBody, Override", "Reload", "Reload.playbackRate",
                duration, 0.15f);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            float duration = Mathf.Max(0.1f, DrogozConfig.RocketReloadDuration.Value) /
                Mathf.Max(0.01f, attackSpeedStat);
            if (!isAuthority || fixedAge < duration)
                return;

            GenericSkill primary = skillLocator ? skillLocator.primary : null;
            if (primary)
            {
                primary.stock = primary.maxStock;
                primary.rechargeStopwatch = 0f;
            }
            outer.SetNextStateToMain();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Skill;
        }
    }
}
