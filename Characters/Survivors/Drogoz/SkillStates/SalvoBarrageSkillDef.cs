using DrogozSurvivor.Components;
using RoR2;
using RoR2.Skills;

namespace DrogozSurvivor.SkillStates
{
    public class SalvoBarrageSkillDef : SkillDef
    {
        public override bool CanExecute(GenericSkill skillSlot)
        {
            return base.CanExecute(skillSlot) && skillSlot.stock > 0 && IsArmed(skillSlot);
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            return base.IsReady(skillSlot) && skillSlot.stock > 0 && IsArmed(skillSlot);
        }

        static bool IsArmed(GenericSkill skillSlot)
        {
            CharacterBody body = skillSlot ? skillSlot.characterBody : null;
            DrogozSalvoModeComponent mode = body ? body.GetComponent<DrogozSalvoModeComponent>() : null;
            return mode == null || mode.IsArmed;
        }
    }
}
