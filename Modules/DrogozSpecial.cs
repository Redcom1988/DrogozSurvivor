using RoR2;
using RoR2.Skills;

namespace DrogozSurvivor.Modules
{
    internal enum DrogozSpecialKind
    {
        None,
        Salvo,
        DragonPunch,
        Other
    }

    internal static class DrogozSpecial
    {
        internal static DrogozSpecialKind GetSpecial(CharacterBody body)
        {
            if (!body || !body.skillLocator || !body.skillLocator.special)
                return DrogozSpecialKind.None;
            SkillDef def = body.skillLocator.special.skillDef;
            if (!def)
                return DrogozSpecialKind.None;
            if (def.skillName == "DrogozSalvo")
                return DrogozSpecialKind.Salvo;
            if (def.skillName == "DrogozDragonPunch")
                return DrogozSpecialKind.DragonPunch;
            return DrogozSpecialKind.Other;
        }
    }
}
