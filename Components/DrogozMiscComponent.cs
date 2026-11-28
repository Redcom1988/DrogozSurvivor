using DrogozSurvivor.Modules;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozMiscComponent : MonoBehaviour
    {
        public bool HasCombustible => HasSelectedSkill("Talent",
            Survivors.Drogoz.DrogozSurvivor.instance.CombustibleDef);
        public bool HasFusillade => HasSelectedSkill("Talent",
            Survivors.Drogoz.DrogozSurvivor.instance.FusilladeDef);
        public bool HasWyrmJets => HasSelectedSkill(SecondaryTalentSlot,
            Survivors.Drogoz.DrogozSurvivor.instance.WyrmJetsDef);
        public bool HasReignOfTerror => HasSelectedSkill(SecondaryTalentSlot,
            Survivors.Drogoz.DrogozSurvivor.instance.ReignOfTerrorDef);

        static string SecondaryTalentSlot => DrogozConfig.AllowTwoTalents.Value ? "Talent2" : "Talent";

        bool HasSelectedSkill(string slotName, SkillDef skill)
        {
            if (!skill)
                return false;
            GenericSkill[] skills = GetComponents<GenericSkill>();
            for (int i = 0; i < skills.Length; i++)
            {
                if (skills[i].skillName == slotName && skills[i].skillDef == skill)
                    return true;
            }
            return false;
        }
    }
}
