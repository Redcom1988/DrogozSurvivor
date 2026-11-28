using RoR2;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozHooks
    {
        internal static void Init()
        {
            // CharacterModel affix updates assume a live body/inventory.
            // Display and prefab models may have no body, which causes frame NRE spam.
            // Guard the full vanilla affix group so the next update cannot fail after poison is fixed.
            On.RoR2.CharacterModel.UpdatePoisonAffix += GuardPoisonAffix;
            On.RoR2.CharacterModel.UpdateHauntedAffix += GuardHauntedAffix;
            On.RoR2.CharacterModel.UpdateGoldAffix += GuardGoldAffix;
            On.RoR2.CharacterModel.UpdateVoidAffix += GuardVoidAffix;
        }

        static bool HasUsableBody(CharacterModel self)
        {
            return self.body && self.body.inventory;
        }

        static void GuardPoisonAffix(On.RoR2.CharacterModel.orig_UpdatePoisonAffix orig, CharacterModel self)
        {
            if (!HasUsableBody(self))
                return;

            orig(self);
        }

        static void GuardHauntedAffix(On.RoR2.CharacterModel.orig_UpdateHauntedAffix orig, CharacterModel self)
        {
            if (!HasUsableBody(self))
                return;

            orig(self);
        }

        static void GuardGoldAffix(On.RoR2.CharacterModel.orig_UpdateGoldAffix orig, CharacterModel self)
        {
            if (!HasUsableBody(self))
                return;

            orig(self);
        }

        static void GuardVoidAffix(On.RoR2.CharacterModel.orig_UpdateVoidAffix orig, CharacterModel self)
        {
            if (!HasUsableBody(self))
                return;

            orig(self);
        }
    }
}
