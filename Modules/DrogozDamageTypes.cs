using R2API;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozDamageTypes
    {
        internal static DamageAPI.ModdedDamageType RocketSplash;
        internal static DamageAPI.ModdedDamageType SalvoRocket;
        internal static DamageAPI.ModdedDamageType SalvoLastRocket;
        internal static DamageAPI.ModdedDamageType FusilladeLifesteal;
        internal static bool initialized;

        internal static void Init()
        {
            if (initialized)
                return;
            RocketSplash = DamageAPI.ReserveDamageType();
            SalvoRocket = DamageAPI.ReserveDamageType();
            SalvoLastRocket = DamageAPI.ReserveDamageType();
            FusilladeLifesteal = DamageAPI.ReserveDamageType();
            initialized = true;
        }
    }
}
