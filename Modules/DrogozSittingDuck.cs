using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozSittingDuck
    {
        internal static BuffDef buffDef;

        internal static void Init()
        {
            if (buffDef)
                return;

            Sprite icon = DrogozIcons.LoadEmbeddedSprite("sittingduckdebuff.png");
            buffDef = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "SITTING_DUCK",
                icon,
                Color.white,
                false, true);
            buffDef.isCooldown = false;
            buffDef.isHidden = false;
        }

        internal static void Apply(CharacterBody body)
        {
            if (!body || (!NetworkServer.active && !body.hasEffectiveAuthority) || !buffDef)
                return;
            if (body.GetBuffCount(buffDef.buffIndex) != 1)
                body.SetBuffCount(buffDef.buffIndex, 1);
        }

        internal static void Remove(CharacterBody body)
        {
            if (!body || (!NetworkServer.active && !body.hasEffectiveAuthority) || !buffDef)
                return;
            if (body.GetBuffCount(buffDef.buffIndex) > 0)
                body.SetBuffCount(buffDef.buffIndex, 0);
        }
    }
}
