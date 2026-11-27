using RoR2;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozHooks
    {
        internal static void Init()
        {
            // CharacterModel.UpdatePoisonAffix assumes a live body/inventory.
            // Display and prefab models may have no body, which causes a frame NRE spam.
            On.RoR2.CharacterModel.UpdatePoisonAffix += (orig, self) =>
            {
                if (!self.body || !self.body.inventory)
                    return;

                orig(self);
            };
        }
    }
}
