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
            Sprite icon = DrogozIcons.LoadBuffIcon(null, null, null,
                "afterburner.png", out string iconSource);
            buffDef = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "AFTERBURNER",
                icon,
                cloakSpeed ? cloakSpeed.buffColor : new Color(0.35f, 0.85f, 1f),
                false, false);
            buffDef.isCooldown = false;
            Log.Debug("Buffs", $"Afterburner icon loaded={icon != null} source={iconSource}");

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
            Log.Debug("Buffs", $"Afterburner applied body={body.name} duration={duration:0.0}s hasIcon={buffDef.iconSprite != null}");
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
