using EntityStates;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class EnterReload : BaseSkillState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            PlayCrossfade("FullBody, Override", "EnterReload", 0.15f);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            float duration = 0.12f / Mathf.Max(0.01f, attackSpeedStat);
            if (isAuthority && fixedAge >= duration)
                outer.SetNextState(new Reload());
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Skill;
        }
    }
}
