using R2API;
using RoR2;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozIcons
    {
        internal static Sprite LoadBuffIcon(BuffDef vanillaIcon, string addressablePath,
            string bundleTextureName, string embeddedFileName, out string source)
        {
            source = "none";
            if (vanillaIcon && vanillaIcon.iconSprite)
            {
                source = "BuffDef.iconSprite";
                return vanillaIcon.iconSprite;
            }

#pragma warning disable CS0618
            if (vanillaIcon && !string.IsNullOrEmpty(vanillaIcon.iconPath))
            {
                Sprite legacy = LegacyResourcesAPI.Load<Sprite>(vanillaIcon.iconPath);
                if (legacy)
                {
                    source = vanillaIcon.iconPath;
                    return legacy;
                }
            }
#pragma warning restore CS0618

            if (!string.IsNullOrEmpty(addressablePath))
            {
                string[] variants = GetPathVariants(addressablePath);
                for (int i = 0; i < variants.Length; i++)
                {
                    Sprite sprite = null;
                    try
                    {
                        sprite = Addressables.LoadAssetAsync<Sprite>(variants[i]).WaitForCompletion();
                    }
                    catch
                    {
                        sprite = null;
                    }
                    if (!sprite)
                        sprite = LegacyResourcesAPI.Load<Sprite>(variants[i]);
                    if (sprite)
                    {
                        source = variants[i];
                        return sprite;
                    }
                }
            }

            if (!string.IsNullOrEmpty(bundleTextureName))
            {
                AssetBundle bundle = Asset.LoadAssetBundle("drogozassetbundle");
                Texture2D texture = bundle ? bundle.LoadAsset<Texture2D>(bundleTextureName) : null;
                if (texture)
                {
                    Sprite sprite = CreateSprite(texture, bundleTextureName);
                    source = "drogozassetbundle:" + bundleTextureName;
                    return sprite;
                }
            }

            if (!string.IsNullOrEmpty(embeddedFileName))
            {
                Sprite embedded = LoadEmbeddedSprite(embeddedFileName);
                if (embedded)
                {
                    source = "embedded:" + embeddedFileName;
                    return embedded;
                }
            }

            return null;
        }

        static string[] GetPathVariants(string path)
        {
            int dot = path.LastIndexOf('.');
            string noExtension = dot > 0 && dot < path.Length - 1 ? path.Substring(0, dot) : path;
            return new[]
            {
                path,
                noExtension,
                "Assets/" + path,
                "Assets/" + noExtension
            };
        }

        static Sprite CreateSprite(Texture2D texture, string name)
        {
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f);
            sprite.name = name;
            return sprite;
        }

        internal static Sprite LoadEmbeddedSprite(string fileName)
        {
            Assembly assembly = typeof(DrogozIcons).Assembly;
            string[] resources = assembly.GetManifestResourceNames();
            for (int i = 0; i < resources.Length; i++)
            {
                if (!resources[i].EndsWith(fileName, StringComparison.OrdinalIgnoreCase))
                    continue;
                using (Stream stream = assembly.GetManifestResourceStream(resources[i]))
                {
                    if (stream == null)
                        continue;
                    byte[] bytes = new byte[stream.Length];
                    int offset = 0;
                    while (offset < bytes.Length)
                    {
                        int read = stream.Read(bytes, offset, bytes.Length - offset);
                        if (read <= 0)
                            break;
                        offset += read;
                    }
                    Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (texture.LoadImage(bytes))
                        return CreateSprite(texture, fileName);
                }
            }
            return null;
        }
    }
}
