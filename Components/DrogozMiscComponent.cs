using DrogozSurvivor.Modules;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozMiscComponent : MonoBehaviour
    {
        int fusilladeShotCounter;

        public bool HasCombustible => HasSelectedSkill("Talent",
            Survivors.Drogoz.DrogozSurvivor.instance.CombustibleDef);
        public bool HasFusillade => HasSelectedSkill("Talent",
            Survivors.Drogoz.DrogozSurvivor.instance.FusilladeDef);
        public bool HasWyrmJets => HasSelectedSkill("Talent",
            Survivors.Drogoz.DrogozSurvivor.instance.WyrmJetsDef);
        public bool HasReignOfTerror => HasSelectedSkill("Talent",
            Survivors.Drogoz.DrogozSurvivor.instance.ReignOfTerrorDef);

        public bool ConsumeFusilladeLifestealShot()
        {
            if (!HasFusillade)
            {
                fusilladeShotCounter = 0;
                return false;
            }

            fusilladeShotCounter++;
            if (fusilladeShotCounter < 2)
                return false;

            fusilladeShotCounter = 0;
            return true;
        }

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
