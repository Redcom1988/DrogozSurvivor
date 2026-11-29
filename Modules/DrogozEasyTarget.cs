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

            BuffDef mercExpose = RoR2Content.Buffs.MercExpose;
            buffDef = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "EASY_TARGET",
                mercExpose ? mercExpose.iconSprite : null,
                mercExpose ? mercExpose.buffColor : new Color(1f, 0.3f, 0.1f),
                false, true);
            buffDef.isCooldown = false;
        }

        internal static void Apply(CharacterBody body, float duration)
        {
            if (!NetworkServer.active || !body || !buffDef || duration <= 0f)
                return;
            body.AddTimedBuff(buffDef, duration);
        }

        internal static void Remove(CharacterBody body)
        {
            if (!NetworkServer.active || !body || !buffDef ||
                body.GetBuffCount(buffDef.buffIndex) <= 0)
                return;
            body.RemoveBuff(buffDef);
        }
    }
}
