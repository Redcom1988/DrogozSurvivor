using R2API;
using RoR2;
using System;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class Skins
    {
        internal static SkinDef CreateSkinDef(string skinName, Sprite skinIcon,
            CharacterModel.RendererInfo[] defaultRendererInfos, GameObject root,
            UnlockableDef unlockableDef = null)
        {
            On.RoR2.SkinDef.Awake += DoNothing;

            SkinDef skinDef = ScriptableObject.CreateInstance<SkinDef>();
            skinDef.baseSkins = Array.Empty<SkinDef>();
            skinDef.icon = skinIcon;
            skinDef.unlockableDef = unlockableDef;
            skinDef.rootObject = root;
            skinDef.nameToken = skinName;
            skinDef.name = skinName;

            SkinDefParams parameters = ScriptableObject.CreateInstance<SkinDefParams>();
            parameters.rendererInfos = (CharacterModel.RendererInfo[])defaultRendererInfos.Clone();
            parameters.gameObjectActivations = Array.Empty<SkinDefParams.GameObjectActivation>();
            parameters.meshReplacements = Array.Empty<SkinDefParams.MeshReplacement>();
            parameters.projectileGhostReplacements = Array.Empty<SkinDefParams.ProjectileGhostReplacement>();
            parameters.minionSkinReplacements = Array.Empty<SkinDefParams.MinionSkinReplacement>();
            skinDef.skinDefParams = parameters;

            On.RoR2.SkinDef.Awake -= DoNothing;
            return skinDef;
        }

        internal static Sprite CreatePaletteIcon(Color primary, Color secondary,
            Color tertiary, Color accent)
        {
            const int size = 256;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "DrogozDefaultPalette";
            for (int y = 0; y < size; y++)
            {
                float normalizedY = (y + 0.5f) / size;
                for (int x = 0; x < size; x++)
                {
                    float normalizedX = (x + 0.5f) / size;
                    float centerX = Mathf.Abs(normalizedX - 0.5f);
                    float centerY = Mathf.Abs(normalizedY - 0.5f);
                    Color color;
                    if (normalizedY >= 0.5f && centerX <= normalizedY - 0.5f)
                        color = primary;
                    else if (normalizedY <= 0.5f && centerX <= 0.5f - normalizedY)
                        color = tertiary;
                    else if (normalizedX <= 0.5f && centerY <= 0.5f - normalizedX)
                        color = secondary;
                    else
                        color = accent;
                    texture.SetPixel(x, y, color);
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f), 100f);
        }

        private static void DoNothing(On.RoR2.SkinDef.orig_Awake orig, SkinDef self)
        {
        }
    }
}
