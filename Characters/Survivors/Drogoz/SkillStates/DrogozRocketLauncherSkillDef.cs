using DrogozSurvivor.Components;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class DrogozRocketLauncherSkillDef : SkillDef
    {
        public override float GetRechargeInterval(GenericSkill skillSlot)
        {
            float interval = base.GetRechargeInterval(skillSlot);
            CharacterBody body = skillSlot ? skillSlot.characterBody : null;
            if (body && body.inventory &&
                body.inventory.GetItemCountEffective(DLC1Content.Items.EquipmentMagazineVoid) > 0)
                interval *= 0.67f;
            return Mathf.Max(0.5f, interval);
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            if (!base.IsReady(skillSlot))
                return false;
            CharacterBody body = skillSlot ? skillSlot.characterBody : null;
            DrogozMagazineRechargeComponent reload = body ? body.GetComponent<DrogozMagazineRechargeComponent>() : null;
            return reload == null || reload.IsPrimaryFireReady;
        }
    }
}
