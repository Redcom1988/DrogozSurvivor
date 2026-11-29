using R2API;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozAfterburner
    {
        internal static BuffDef buffDef;
        static bool hooked;

        internal static void Init()
        {
            if (buffDef)
                return;

            BuffDef cloakSpeed = RoR2Content.Buffs.CloakSpeed;
            buffDef = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "AFTERBURNER",
                cloakSpeed ? cloakSpeed.iconSprite : null,
                cloakSpeed ? cloakSpeed.buffColor : new Color(0.35f, 0.85f, 1f),
                false, false);
            buffDef.isCooldown = false;

            if (!hooked)
            {
                RecalculateStatsAPI.GetStatCoefficients += HandleStatCoefficients;
                hooked = true;
            }
        }

        internal static void Apply(CharacterBody body, float duration)
        {
            if (!body || !buffDef || duration <= 0f)
                return;
            body.AddTimedBuff(buffDef, duration);
        }

        static void HandleStatCoefficients(CharacterBody sender,
            RecalculateStatsAPI.StatHookEventArgs args)
        {
            if (!sender || !buffDef || sender.GetBuffCount(buffDef.buffIndex) <= 0)
                return;
            args.moveSpeedMultAdd += Mathf.Max(0f, DrogozConfig.ThrustMoveSpeedBonus.Value);
        }
    }
}
