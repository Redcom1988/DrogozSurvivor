using RoR2;
using RoR2.Skills;

namespace DrogozSurvivor.SkillStates
{
    public class SalvoBarrageSkillDef : SkillDef
    {
        public override bool CanExecute(GenericSkill skillSlot)
        {
            return base.CanExecute(skillSlot) && skillSlot.stock > 0;
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            return base.IsReady(skillSlot) && skillSlot.stock > 0;
        }
    }
}
