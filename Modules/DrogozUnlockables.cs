using RoR2;
using System;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozUnlockables
    {
        internal const string SurvivorAchievementIdentifier = "DrogozSurvivorUnlock";
        internal const string SurvivorUnlockableIdentifier = "Characters.DrogozSurvivor.Drogoz";
        internal const string DreadhunterAchievementIdentifier = "DrogozSurvivorDreadhunter";
        internal const string DreadhunterUnlockableIdentifier = "Skins.DrogozSurvivor.Dreadhunter";

        internal static UnlockableDef SurvivorUnlockable;
        internal static UnlockableDef DreadhunterUnlockable;

        internal static void Init()
        {
            if (SurvivorUnlockable)
                return;

            SurvivorUnlockable = Create(SurvivorUnlockableIdentifier,
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "UNLOCK_SURVIVOR_NAME",
                DrogozIcons.LoadEmbeddedSprite("dragonpunch.png"));
            DreadhunterUnlockable = Create(DreadhunterUnlockableIdentifier,
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "UNLOCK_DREADHUNTER_NAME",
                Skins.CreatePaletteIcon(
                    new Color(0.80f, 0.05f, 0.05f),
                    new Color(0.35f, 0.02f, 0.03f),
                    new Color(0.45f, 0.45f, 0.45f),
                    new Color(0.12f, 0.12f, 0.12f)));
        }

        static UnlockableDef Create(string identifier, string nameToken, Sprite icon)
        {
            UnlockableDef unlockableDef = ScriptableObject.CreateInstance<UnlockableDef>();
            unlockableDef.cachedName = identifier;
            unlockableDef.nameToken = nameToken;
#pragma warning disable CS0618
            unlockableDef.achievementIcon = icon;
#pragma warning restore CS0618
            Content.AddUnlockableDef(unlockableDef);
            return unlockableDef;
        }
    }
}
