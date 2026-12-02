using DrogozSurvivor.Components;
using RoR2;
using RoR2.Skills;

namespace DrogozSurvivor.SkillStates
{
    // Thrust runs on its own state machine, so it does not interrupt other skills.
    // The only time it cannot start is while Dragon Punch is channeling or ongoing.
    public class ThrustSkillDef : SkillDef
    {
        public override bool CanExecute(GenericSkill skillSlot)
        {
            return !IsDragonPunchOngoing(skillSlot) && base.CanExecute(skillSlot);
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            return !IsDragonPunchOngoing(skillSlot) && base.IsReady(skillSlot);
        }

        static bool IsDragonPunchOngoing(GenericSkill skillSlot)
        {
            CharacterBody body = skillSlot ? skillSlot.characterBody : null;
            if (!body)
                return false;

            DrogozDragonPunchComponent punch = body.GetComponent<DrogozDragonPunchComponent>();
            if (punch && punch.IsActive)
                return true;

            SkillLocator locator = body.skillLocator;
            GenericSkill special = locator ? locator.special : null;
            EntityStateMachine machine = special ? special.stateMachine : null;
            return machine && machine.state is DragonPunch;
        }
    }
}
