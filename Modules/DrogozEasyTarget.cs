using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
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
            Sprite icon = mercExpose ? mercExpose.iconSprite : null;
            string iconSource = icon ? "BuffDef.iconSprite" : "none";
#pragma warning disable CS0618
            if (!icon && mercExpose && !string.IsNullOrEmpty(mercExpose.iconPath))
            {
                icon = LegacyResourcesAPI.Load<Sprite>(mercExpose.iconPath);
                if (icon)
                    iconSource = mercExpose.iconPath;
            }
#pragma warning restore CS0618
            if (!icon)
            {
                string[] variants =
                {
                    "RoR2/Base/Characters/Merc/texBuffMercExposeIcon.tif",
                    "RoR2/Base/Characters/Merc/texBuffMercExposeIcon.png",
                    "Assets/RoR2/Base/Characters/Merc/texBuffMercExposeIcon.tif"
                };
                for (int i = 0; i < variants.Length && !icon; i++)
                {
                    try
                    {
                        icon = Addressables.LoadAssetAsync<Sprite>(variants[i]).WaitForCompletion();
                        if (icon)
                            iconSource = variants[i];
                    }
                    catch
                    {
                        icon = null;
                    }
                }
            }
            if (!icon)
            {
                icon = LegacyResourcesAPI.Load<Sprite>("Textures/BuffIcons/texBuffMercExposeIcon");
                if (icon)
                    iconSource = "Textures/BuffIcons/texBuffMercExposeIcon";
            }
            if (!icon)
            {
                AssetBundle bundle = Asset.LoadAssetBundle("drogozassetbundle");
                Texture2D texture = bundle ? bundle.LoadAsset<Texture2D>("texBuffMercExposeIcon") : null;
                if (texture)
                {
                    icon = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                        new Vector2(0.5f, 0.5f), 100f);
                    icon.name = "texBuffMercExposeIcon";
                    iconSource = "drogozassetbundle:texBuffMercExposeIcon";
                }
            }
            buffDef = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "EASY_TARGET",
                icon,
                mercExpose ? mercExpose.buffColor : new Color(1f, 0.3f, 0.1f),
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
