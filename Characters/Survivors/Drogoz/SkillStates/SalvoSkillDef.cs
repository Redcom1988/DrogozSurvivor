using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class SalvoSkillDef : SkillDef
    {
        public override bool CanExecute(GenericSkill skillSlot)
        {
            return !HasActiveSalvoMode(skillSlot) &&
                base.CanExecute(skillSlot) && HasPrimaryAmmoOrReign(skillSlot);
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            return !HasActiveSalvoMode(skillSlot) &&
                base.IsReady(skillSlot) && HasPrimaryAmmoOrReign(skillSlot);
        }

        public override float GetRechargeInterval(GenericSkill skillSlot)
        {
            float interval = base.GetRechargeInterval(skillSlot);
            CharacterBody body = skillSlot.characterBody;
            DrogozMiscComponent misc = body ? body.GetComponent<DrogozMiscComponent>() : null;
            if (misc && misc.HasReignOfTerror)
                interval -= Mathf.Max(0f, DrogozConfig.ReignOfTerrorCooldownReduction.Value);
            return Mathf.Max(0.5f, interval);
        }

        static bool HasActiveSalvoMode(GenericSkill skillSlot)
        {
            CharacterBody body = skillSlot.characterBody;
            DrogozSalvoModeComponent mode = body ? body.GetComponent<DrogozSalvoModeComponent>() : null;
            return mode && mode.IsActive;
        }

        static bool HasPrimaryAmmoOrReign(GenericSkill skillSlot)
        {
            CharacterBody body = skillSlot.characterBody;
            if (!body)
                return false;
            DrogozMiscComponent misc = body.GetComponent<DrogozMiscComponent>();
            if (misc && misc.HasReignOfTerror)
                return true;
            return body.skillLocator && body.skillLocator.primary &&
                body.skillLocator.primary.stock > 0;
        }
    }
}
