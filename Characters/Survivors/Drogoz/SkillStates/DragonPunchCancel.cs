using DrogozSurvivor.Components;
using EntityStates;

namespace DrogozSurvivor.SkillStates
{
    public class DragonPunchCancel : BaseSkillState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            if (isAuthority)
            {
                DrogozDragonPunchComponent punch = GetComponent<DrogozDragonPunchComponent>();
                if (punch)
                    punch.RequestCancel();
                outer.SetNextStateToMain();
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Death;
        }
    }
}
