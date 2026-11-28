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

        private static void DoNothing(On.RoR2.SkinDef.orig_Awake orig, SkinDef self)
        {
        }
    }
}
