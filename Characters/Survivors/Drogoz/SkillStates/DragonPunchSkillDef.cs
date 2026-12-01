using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class DragonPunchSkillDef : SkillDef
    {
        public override bool CanExecute(GenericSkill skillSlot)
        {
            if (IsFlying(skillSlot))
                return false;
            return base.CanExecute(skillSlot);
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            return !IsFlying(skillSlot) && base.IsReady(skillSlot);
        }

        public override float GetRechargeInterval(GenericSkill skillSlot)
        {
            float interval = base.GetRechargeInterval(skillSlot);
            CharacterBody body = skillSlot ? skillSlot.characterBody : null;
            DrogozMiscComponent misc = body ? body.GetComponent<DrogozMiscComponent>() : null;
            if (misc && misc.HasReignOfTerror)
                interval -= Mathf.Max(0f, DrogozConfig.ReignOfTerrorCooldownReduction.Value);
            return Mathf.Max(0.5f, interval);
        }

        static bool IsFlying(GenericSkill skillSlot)
        {
            CharacterBody body = skillSlot ? skillSlot.characterBody : null;
            DrogozDragonPunchComponent punch = body ? body.GetComponent<DrogozDragonPunchComponent>() : null;
            return punch && punch.IsFlying;
        }
    }
}
