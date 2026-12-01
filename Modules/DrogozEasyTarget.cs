using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozEasyTarget
    {
        internal static BuffDef buffDef;

        internal static void Init()
        {
            if (buffDef)
                return;

            Sprite icon = DrogozIcons.LoadEmbeddedSprite("easytargetdebuff.png");
            string iconSource = icon ? "embedded:easytargetdebuff.png" : "none";
            buffDef = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "EASY_TARGET",
                icon,
                Color.white,
                false, true);
            Log.Debug("Buffs", $"Easy Target icon loaded={icon != null} source={iconSource}");
            buffDef.isCooldown = false;
            buffDef.isHidden = false;
        }

        internal static void Apply(CharacterBody body)
        {
            if (!body || (!NetworkServer.active && !body.hasEffectiveAuthority) || !buffDef)
                return;
            int oldCount = body.GetBuffCount(buffDef.buffIndex);
            if (oldCount != 1)
            {
                body.SetBuffCount(buffDef.buffIndex, 1);
                Log.Debug("Buffs", $"Easy Target applied body={body.name} server={NetworkServer.active} authority={body.hasEffectiveAuthority} old={oldCount} new={body.GetBuffCount(buffDef.buffIndex)} hasIcon={buffDef.iconSprite != null}");
            }
        }

        internal static void Remove(CharacterBody body)
        {
            if (!body || (!NetworkServer.active && !body.hasEffectiveAuthority) || !buffDef ||
                body.GetBuffCount(buffDef.buffIndex) <= 0)
                return;
            int oldCount = body.GetBuffCount(buffDef.buffIndex);
            body.SetBuffCount(buffDef.buffIndex, 0);
            Log.Debug("Buffs", $"Easy Target removed body={body.name} server={NetworkServer.active} authority={body.hasEffectiveAuthority} old={oldCount} new={body.GetBuffCount(buffDef.buffIndex)}");
        }
    }
}
