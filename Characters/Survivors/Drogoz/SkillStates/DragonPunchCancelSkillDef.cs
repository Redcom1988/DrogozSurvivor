using DrogozSurvivor.Components;
using RoR2;
using RoR2.Skills;

namespace DrogozSurvivor.SkillStates
{
    public class DragonPunchCancelSkillDef : SkillDef
    {
        public override bool CanExecute(GenericSkill skillSlot)
        {
            return IsActive(skillSlot) && base.CanExecute(skillSlot);
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            return IsActive(skillSlot) && base.IsReady(skillSlot);
        }

        static bool IsActive(GenericSkill skillSlot)
        {
            CharacterBody body = skillSlot ? skillSlot.characterBody : null;
            DrogozDragonPunchComponent punch = body ? body.GetComponent<DrogozDragonPunchComponent>() : null;
            return punch && punch.IsActive;
        }
    }
}
