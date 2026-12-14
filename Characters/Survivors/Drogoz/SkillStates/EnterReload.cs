using EntityStates;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class EnterReload : BaseSkillState
    {
        float duration;

        public override void OnEnter()
        {
            base.OnEnter();
            float attackRate = attackSpeedStat;
            if (float.IsNaN(attackRate) || attackRate < 0.01f)
                attackRate = 0.01f;
            duration = 0.12f / attackRate;
            PlayCrossfade("FullBody, Override", "EnterReload",
                Mathf.Min(0.15f, Mathf.Max(0.02f, duration * 0.5f)));
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge >= duration)
                outer.SetNextState(new Reload());
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Any;
        }
    }
}
