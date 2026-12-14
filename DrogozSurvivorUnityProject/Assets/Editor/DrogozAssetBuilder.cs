using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class DrogozAssetBuilder
{
    const string AssetsFolder = "Assets/DrogozAssets";
    const string FbxPath = AssetsFolder + "/drogoz_paladins_master.fbx";
    const string ControllerPath = AssetsFolder + "/animDrogoz.controller";
    const string UpperBodyMaskPath = AssetsFolder + "/DrogozUpperBody.mask";
    const string GestureMaskPath = AssetsFolder + "/DrogozGesture.mask";
    const string UpperBodyActionMaskPath = AssetsFolder + "/DrogozUpperBodyAction.mask";
    const string MaterialPath = AssetsFolder + "/matDrogozPlaceholder.mat";
    const string BodyMaterialPath = AssetsFolder + "/matDrogozBody.mat";
    const string HeadMaterialPath = AssetsFolder + "/matDrogozHead.mat";
    const string WeaponMaterialPath = AssetsFolder + "/matDrogozWeapon.mat";
    const string GlassMaterialPath = AssetsFolder + "/matDrogozGlass.mat";
    const string BodyTexturePath = AssetsFolder + "/Textures/drogoz_body.png";
    const string HeadTexturePath = AssetsFolder + "/Textures/drogoz_head.png";
    const string WeaponTexturePath = AssetsFolder + "/Textures/drogoz_weapon.png";
    const string BodyNormalPath = AssetsFolder + "/Textures/drogoz_body_normal.png";
    const string HeadNormalPath = AssetsFolder + "/Textures/drogoz_head_normal.png";
    const string WeaponNormalPath = AssetsFolder + "/Textures/drogoz_weapon_normal.png";
    const string FireSpitFbxPath = AssetsFolder + "/drogoz_firespit.fbx";
    const string FireSpitTexturePath = AssetsFolder + "/Textures/drogoz_firespit.png";
    const string FireSpitBlobTexturePath = AssetsFolder + "/Textures/drogoz_firespit_blob.png";
    const string FireSpitDefaultTexturePath = AssetsFolder + "/Textures/drogoz_firespit_default.png";
    const string FireSpitDefaultMaterialPath = AssetsFolder + "/matDrogozFireSpitDefault.mat";
    const string FireSpitMaterialPath = AssetsFolder + "/matDrogozFireSpit.mat";
    const string FireSpitPrefabPath = AssetsFolder + "/mdlDrogozFireSpit.prefab";
    const string FireSpitExplosionMaterialPath = AssetsFolder + "/matDrogozFireSpitExplosion.mat";
    const string FireSpitExplosionFlashMaterialPath = AssetsFolder + "/matDrogozFireSpitExplosionFlash.mat";
    const string FireSpitExplosionPrefabPath = AssetsFolder + "/fxDrogozFireSpitExplosion.prefab";
    const string FireSpitOrangeExplosionMaterialPath = AssetsFolder + "/matDrogozFireSpitOrangeExplosion.mat";
    const string FireSpitOrangeExplosionFlashMaterialPath = AssetsFolder + "/matDrogozFireSpitOrangeExplosionFlash.mat";
    const string FireSpitOrangeExplosionPrefabPath = AssetsFolder + "/fxDrogozFireSpitOrangeExplosion.prefab";
    const string FlashGradientTexturePath = AssetsFolder + "/Textures/drogoz_flash_gradient.png";
    const string TerrormorphFlashMaterialPath = AssetsFolder + "/matDrogozTerrormorphFlashGradient.mat";
    const string DefaultFlashMaterialPath = AssetsFolder + "/matDrogozDefaultFlashGradient.mat";
    const string FireSpitImpactPrefabPath = AssetsFolder + "/fxDrogozFireSpitImpact.prefab";
    const string AudioFolder = AssetsFolder + "/Audio";
    const string RocketFbxPath = AssetsFolder + "/drogoz_rocket.fbx";
    const string RocketTexturePath = AssetsFolder + "/Textures/drogoz_rocket.png";
    const string RocketNormalPath = AssetsFolder + "/Textures/drogoz_rocket_normal.png";
    const string RocketMaterialPath = AssetsFolder + "/matDrogozRocket.mat";
    const string RocketPrefabPath = AssetsFolder + "/mdlDrogozRocket.prefab";
    const string RocketLauncherIconPath = AssetsFolder + "/Textures/skill_rocketlauncher.png";
    const string FireSpitIconPath = AssetsFolder + "/Textures/skill_firespit.png";
    const string ThrustIconPath = AssetsFolder + "/Textures/skill_thrust.png";
    const string SalvoIconPath = AssetsFolder + "/Textures/skill_salvo.png";
    const string CombustibleIconPath = AssetsFolder + "/Textures/talent_combustible.png";
    const string FusilladeIconPath = AssetsFolder + "/Textures/talent_fusillade.png";
    const string WyrmJetsIconPath = AssetsFolder + "/Textures/talent_wyrmjets.png";
    const string ReignOfTerrorIconPath = AssetsFolder + "/Textures/talent_reign_of_terror.png";
    const string MercExposeIconPath = AssetsFolder + "/Textures/texBuffMercExposeIcon.png";
    const string PortraitTexturePath = AssetsFolder + "/Textures/drogoz_portrait.png";
    const string LoadoutPortraitTexturePath = AssetsFolder + "/Textures/drogoz_loadout_portrait.png";
    const string TerrormorphFbxPath = AssetsFolder + "/drogoz_terrormorph.fbx";
    const string TerrormorphBodyTexturePath = AssetsFolder + "/Textures/drogoz_terrormorph_body.png";
    const string TerrormorphBodyNormalPath = AssetsFolder + "/Textures/drogoz_terrormorph_body_normal.png";
    const string TerrormorphHeadTexturePath = AssetsFolder + "/Textures/drogoz_terrormorph_head.png";
    const string TerrormorphHeadNormalPath = AssetsFolder + "/Textures/drogoz_terrormorph_head_normal.png";
    const string MawTexturePath = AssetsFolder + "/Textures/drogoz_maw_body.png";
    const string MawNormalPath = AssetsFolder + "/Textures/drogoz_maw_normal.png";
    const string TerrormorphBodyMaterialPath = AssetsFolder + "/matDrogozTerrormorphBody.mat";
    const string TerrormorphHeadMaterialPath = AssetsFolder + "/matDrogozTerrormorphHead.mat";
    const string MawMaterialPath = AssetsFolder + "/matDrogozTerrormorphMaw.mat";
    const string TerrormorphPrefabPath = AssetsFolder + "/mdlDrogozTerrormorph.prefab";
    const string ModelPrefabPath = AssetsFolder + "/mdlDrogoz.prefab";
    const string DisplayPrefabPath = AssetsFolder + "/DrogozDisplay.prefab";
    const string BundleOutput = "AssetBundles";
    const string BundleName = "drogozassetbundle";

    static readonly string[] LoadoutCardTexturePaths =
    {
        AssetsFolder + "/Textures/LoadoutCards/card_rocket_damage.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_last_rocket.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_salvo_recycling.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_fire_spit_sustain.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_draconic_brand.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_rocket_radius.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_rocket_boss.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_thrust_plating.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_rocket_jump.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_salvo_damage.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_fire_spit_reach.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_emergency_flare.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_overdrive.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_booster_control.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_booster_reserve.jpg",
        AssetsFolder + "/Textures/LoadoutCards/card_fire_spit_brand_duration.jpg"
    };

    [MenuItem("Drogoz/Build Asset Bundle")]
    public static void BuildAssetBundle()
    {
        Directory.CreateDirectory(AssetsFolder);
        Directory.CreateDirectory(AssetsFolder + "/Textures/LoadoutCards");
        Directory.CreateDirectory(BundleOutput);
        AssetDatabase.Refresh();

        // Build the skin01b materials first so the bundle always contains the body,
        // head, and weapon materials.
        BuildDrogozTerrormorphSkin01B.Build();

        ModelImporter importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
        if (importer == null)
            throw new InvalidOperationException("Drogoz FBX was not imported: " + FbxPath);

        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = true;
        importer.importCameras = false;
        importer.importLights = false;
        importer.optimizeGameObjects = false;
        importer.animationCompression = ModelImporterAnimationCompression.KeyframeReduction;
        importer.animationWrapMode = WrapMode.Once;
        importer.isReadable = false;
        importer.bakeAxisConversion = false;
        importer.useFileScale = true;
        importer.globalScale = 1f;
        ConfigureModelClips(importer);
        importer.SaveAndReimport();
        AssetDatabase.Refresh();

        AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(FbxPath)
            .OfType<AnimationClip>()
            .Where(clip => !clip.name.StartsWith("__preview__"))
            .ToArray();
        Debug.Log("DROGOZ_CLIPS " + clips.Length);
        if (clips.Length < 70)
            throw new InvalidOperationException("Drogoz FBX animation import is incomplete: " + clips.Length);
        foreach (AnimationClip clip in clips)
        {
            clip.wrapMode = IsLoopingClip(clip.name) ? WrapMode.Loop : WrapMode.Once;
            EditorUtility.SetDirty(clip);
        }

        ConfigureTexture(BodyTexturePath, false);
        ConfigureTexture(HeadTexturePath, false);
        ConfigureTexture(WeaponTexturePath, false);
        ConfigureTexture(BodyNormalPath, true);
        ConfigureTexture(HeadNormalPath, true);
        ConfigureTexture(WeaponNormalPath, true);
        ConfigureTexture(FireSpitTexturePath, false);
        ConfigureTexture(FireSpitBlobTexturePath, false);
        ConfigureTexture(FireSpitDefaultTexturePath, false);
        ConfigureTexture(FlashGradientTexturePath, false);
        ConfigureTexture(RocketTexturePath, false);
        ConfigureTexture(RocketNormalPath, true);
        ConfigureTexture(RocketLauncherIconPath, false);
        ConfigureTexture(FireSpitIconPath, false);
        ConfigureTexture(ThrustIconPath, false);
        ConfigureTexture(SalvoIconPath, false);
        ConfigureTexture(CombustibleIconPath, false);
        ConfigureTexture(FusilladeIconPath, false);
        ConfigureTexture(WyrmJetsIconPath, false);
        ConfigureTexture(ReignOfTerrorIconPath, false);
        ConfigureTexture(MercExposeIconPath, false);
        ConfigureTexture(PortraitTexturePath, false);
        ConfigureTexture(LoadoutPortraitTexturePath, false);
        for (int i = 0; i < LoadoutCardTexturePaths.Length; i++)
            ConfigureTexture(LoadoutCardTexturePaths[i], false);
        ConfigureTexture(TerrormorphBodyTexturePath, false);
        ConfigureTexture(TerrormorphBodyNormalPath, true);
        ConfigureTexture(TerrormorphHeadTexturePath, false);
        ConfigureTexture(TerrormorphHeadNormalPath, true);
        ConfigureTexture(MawTexturePath, false);
        ConfigureTexture(MawNormalPath, true);
        ConfigureSkinTextureSet("Assets/DrogozAssets/Skin01A");
        ConfigureSkinTextureSet("Assets/DrogozAssets/Skin01B");

        Material bodyMaterial = CreateMaterial(BodyMaterialPath, "matDrogozBody",
            BodyTexturePath, BodyNormalPath, 0.15f);
        Material headMaterial = CreateMaterial(HeadMaterialPath, "matDrogozHead",
            HeadTexturePath, HeadNormalPath, 0.2f);
        Material weaponMaterial = CreateMaterial(WeaponMaterialPath, "matDrogozWeapon",
            WeaponTexturePath, WeaponNormalPath, 0.2f);
        Material glassMaterial = CreateGlassMaterial(GlassMaterialPath, "matDrogozGlass",
            WeaponTexturePath, WeaponNormalPath);
        ConfigureCharacterMaterial(bodyMaterial, BodyTexturePath, 1.2f, 0.1f);
        ConfigureCharacterMaterial(headMaterial, HeadTexturePath, 1.18f, 0.08f);
        ConfigureCharacterMaterial(weaponMaterial, WeaponTexturePath, 1.12f, 0.06f);
        Material fireSpitMaterial = CreateBlobMaterial(FireSpitMaterialPath, "matDrogozFireSpit",
            FireSpitBlobTexturePath);
        Material fireSpitDefaultMaterial = CreateBlobMaterial(FireSpitDefaultMaterialPath,
            "matDrogozFireSpitDefault", FireSpitDefaultTexturePath);
        Material explosionMaterial = CreateParticleMaterial(FireSpitExplosionMaterialPath,
            "matDrogozFireSpitExplosion", FireSpitBlobTexturePath);
        Material orangeExplosionMaterial = CreateParticleMaterial(FireSpitOrangeExplosionMaterialPath,
            "matDrogozFireSpitOrangeExplosion", FireSpitDefaultTexturePath);
        Material terrormorphFlashMaterial = CreateParticleMaterial(TerrormorphFlashMaterialPath,
            "matDrogozTerrormorphFlashGradient", FlashGradientTexturePath);
        terrormorphFlashMaterial.SetColor("_Color", new Color(0.35f, 1f, 0.08f, 0.70f));
        Material defaultFlashMaterial = CreateParticleMaterial(DefaultFlashMaterialPath,
            "matDrogozDefaultFlashGradient", FlashGradientTexturePath);
        defaultFlashMaterial.SetColor("_Color", new Color(1f, 0.45f, 0.12f, 0.70f));
        EditorUtility.SetDirty(terrormorphFlashMaterial);
        EditorUtility.SetDirty(defaultFlashMaterial);
        Material rocketMaterial = CreateMaterial(RocketMaterialPath, "matDrogozRocket",
            RocketTexturePath, RocketNormalPath, 0.4f);
        Material terrormorphBodyMaterial = CreateMaterial(TerrormorphBodyMaterialPath,
            "matDrogozTerrormorphBody", TerrormorphBodyTexturePath,
            TerrormorphBodyNormalPath, 0.15f);
        Material terrormorphHeadMaterial = CreateMaterial(TerrormorphHeadMaterialPath,
            "matDrogozTerrormorphHead", TerrormorphHeadTexturePath,
            TerrormorphHeadNormalPath, 0.2f);
        ConfigureCharacterMaterial(terrormorphBodyMaterial, TerrormorphBodyTexturePath, 1.2f, 0.1f);
        ConfigureCharacterMaterial(terrormorphHeadMaterial, TerrormorphHeadTexturePath, 1.18f, 0.08f);
        Material mawMaterial = CreateMaterial(MawMaterialPath,
            "matDrogozTerrormorphMaw", MawTexturePath, MawNormalPath, 0.3f);
        ConfigureCharacterMaterial(mawMaterial, MawTexturePath, 1f, 0.02f);

        AnimatorController controller = CreateController(clips);
        GameObject modelPrefab = CreateModelPrefab(controller, bodyMaterial, headMaterial,
            weaponMaterial, glassMaterial);
        CreateDisplayPrefab(modelPrefab);
        GameObject fireSpitPrefab = CreateFireSpitPrefab(fireSpitMaterial);
        GameObject explosionPrefab = CreateFireSpitExplosionPrefab(explosionMaterial, terrormorphFlashMaterial,
            FireSpitExplosionPrefabPath);
        GameObject orangeExplosionPrefab = CreateFireSpitExplosionPrefab(orangeExplosionMaterial,
            defaultFlashMaterial, FireSpitOrangeExplosionPrefabPath);
        GameObject impactPrefab = CreateFireSpitImpactPrefab(explosionMaterial);
        GameObject rocketPrefab = CreateRocketPrefab(rocketMaterial);
        GameObject terrormorphPrefab = CreateTerrormorphPrefab(terrormorphBodyMaterial,
            terrormorphHeadMaterial, mawMaterial);

        SetBundleName(FbxPath, BundleName);
        SetBundleName(ModelPrefabPath, BundleName);
        SetBundleName(DisplayPrefabPath, BundleName);
        SetBundleName(ControllerPath, BundleName);
        SetBundleName(UpperBodyMaskPath, BundleName);
        SetBundleName(GestureMaskPath, BundleName);
        SetBundleName(UpperBodyActionMaskPath, BundleName);
        SetBundleName(MaterialPath, "");
        SetBundleName(BodyMaterialPath, BundleName);
        SetBundleName(HeadMaterialPath, BundleName);
        SetBundleName(WeaponMaterialPath, BundleName);
        SetBundleName(GlassMaterialPath, BundleName);
        SetBundleName(BodyTexturePath, BundleName);
        SetBundleName(HeadTexturePath, BundleName);
        SetBundleName(WeaponTexturePath, BundleName);
        SetBundleName(BodyNormalPath, BundleName);
        SetBundleName(HeadNormalPath, BundleName);
        SetBundleName(WeaponNormalPath, BundleName);
        SetBundleName(FireSpitFbxPath, BundleName);
        SetBundleName(FireSpitTexturePath, BundleName);
        SetBundleName(FireSpitBlobTexturePath, BundleName);
        SetBundleName(FireSpitDefaultTexturePath, BundleName);
        SetBundleName(FireSpitMaterialPath, BundleName);
        SetBundleName(FireSpitDefaultMaterialPath, BundleName);
        SetBundleName(FireSpitPrefabPath, BundleName);
        SetBundleName(FireSpitExplosionMaterialPath, BundleName);
        SetBundleName(FireSpitExplosionFlashMaterialPath, BundleName);
        SetBundleName(FireSpitExplosionPrefabPath, BundleName);
        SetBundleName(FireSpitOrangeExplosionMaterialPath, BundleName);
        SetBundleName(FireSpitOrangeExplosionFlashMaterialPath, BundleName);
        SetBundleName(FireSpitOrangeExplosionPrefabPath, BundleName);
        SetBundleName(FlashGradientTexturePath, BundleName);
        SetBundleName(TerrormorphFlashMaterialPath, BundleName);
        SetBundleName(DefaultFlashMaterialPath, BundleName);
        SetBundleName(FireSpitImpactPrefabPath, BundleName);
        SetBundleNameForFolder("Assets/DrogozAssets/Skin01A", "*.png", BundleName);
        SetBundleNameForFolder("Assets/DrogozAssets/Skin01B", "*.png", BundleName);
        SetBundleNameForFolder("Assets/DrogozAssets/Skin01B/Materials", "*.mat", BundleName);
        // Explicit skin texture/material paths (fallback if folder scan misses)
        string[] skinAssets = {
            "Assets/DrogozAssets/Skin01A/t_pc_drogoz_id1_skin01a_diff.png",
            "Assets/DrogozAssets/Skin01A/t_pc_drogoz_id1_skin01a_spc.png",
            "Assets/DrogozAssets/Skin01A/t_pc_drogoz_id2_skin01a_diff.png",
            "Assets/DrogozAssets/Skin01A/t_pc_drogoz_id2_skin01a_spc.png",
            "Assets/DrogozAssets/Skin01A/t_wep_drogoz_skin01a_1p_diff.png",
            "Assets/DrogozAssets/Skin01A/t_wep_drogoz_skin01a_1p_spc.png",
            "Assets/DrogozAssets/Skin01B/t_pc_drogoz_id1_skin01b_diff.png",
            "Assets/DrogozAssets/Skin01B/t_pc_drogoz_id1_skin01b_spc.png",
            "Assets/DrogozAssets/Skin01B/t_pc_drogoz_id2_skin01b_diff.png",
            "Assets/DrogozAssets/Skin01B/t_pc_drogoz_id2_skin01b_spc.png",
            "Assets/DrogozAssets/Skin01B/t_wep_drogoz_skin01b_1p_diff.png",
            "Assets/DrogozAssets/Skin01B/t_wep_drogoz_skin01b_1p_spc.png",
            "Assets/DrogozAssets/Skin01B/Materials/matDrogozTerrormorphSkin01BBody.mat",
            "Assets/DrogozAssets/Skin01B/Materials/matDrogozTerrormorphSkin01BHead.mat",
            "Assets/DrogozAssets/Skin01B/Materials/matDrogozTerrormorphSkin01BWeapon.mat"
        };
        for (int i = 0; i < skinAssets.Length; i++) SetBundleName(skinAssets[i], BundleName);

        SetBundleName(RocketFbxPath, BundleName);
        SetBundleName(RocketTexturePath, BundleName);
        SetBundleName(RocketNormalPath, BundleName);
        SetBundleName(RocketMaterialPath, BundleName);
        SetBundleName(RocketPrefabPath, BundleName);
        SetBundleName(RocketLauncherIconPath, BundleName);
        SetBundleName(FireSpitIconPath, BundleName);
        SetBundleName(ThrustIconPath, BundleName);
        SetBundleName(SalvoIconPath, BundleName);
        SetBundleName(CombustibleIconPath, BundleName);
        SetBundleName(FusilladeIconPath, BundleName);
        SetBundleName(WyrmJetsIconPath, BundleName);
        SetBundleName(ReignOfTerrorIconPath, BundleName);
        SetBundleName(MercExposeIconPath, BundleName);
        SetBundleName(PortraitTexturePath, BundleName);
        SetBundleName(LoadoutPortraitTexturePath, BundleName);
        for (int i = 0; i < LoadoutCardTexturePaths.Length; i++)
            SetBundleName(LoadoutCardTexturePaths[i], BundleName);
        SetBundleName(TerrormorphFbxPath, BundleName);
        SetBundleName(TerrormorphBodyTexturePath, BundleName);
        SetBundleName(TerrormorphBodyNormalPath, BundleName);
        SetBundleName(TerrormorphHeadTexturePath, BundleName);
        SetBundleName(TerrormorphHeadNormalPath, BundleName);
        SetBundleName(MawTexturePath, BundleName);
        SetBundleName(MawNormalPath, BundleName);
        SetBundleName(TerrormorphBodyMaterialPath, BundleName);
        SetBundleName(TerrormorphHeadMaterialPath, BundleName);
        SetBundleName(MawMaterialPath, BundleName);
        SetBundleName(TerrormorphPrefabPath, BundleName);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        AssetBundleManifest result = BuildPipeline.BuildAssetBundles(
            BundleOutput,
            BuildAssetBundleOptions.None,
            BuildTarget.StandaloneWindows64
        );
        Debug.Log("DROGOZ_BUNDLE_RESULT " + result);
        foreach (string manifestName in Directory.GetFiles(BundleOutput, "*.manifest"))
            Debug.Log("DROGOZ_MANIFEST " + manifestName);

        if (modelPrefab != null)
            Selection.activeObject = modelPrefab;
    }

    static void ConfigureModelClips(ModelImporter importer)
    {
        ModelImporterClipAnimation[] importedClips = importer.clipAnimations;
        if (importedClips == null || importedClips.Length == 0)
            importedClips = importer.defaultClipAnimations;
        if (importedClips == null || importedClips.Length == 0)
            throw new InvalidOperationException("Drogoz FBX has no imported clip definitions.");

        foreach (ModelImporterClipAnimation clip in importedClips)
        {
            int separator = clip.name.LastIndexOf('|');
            if (separator >= 0 && separator < clip.name.Length - 1)
                clip.name = clip.name.Substring(separator + 1);
            clip.loopTime = IsLoopingClip(clip.name);
        }
        importer.clipAnimations = importedClips;
    }

    static bool IsLoopingClip(string clipName)
    {
        string name = clipName.ToLowerInvariant();
        if (name == "idle_com" || name == "idle_com_var_01" ||
            name == "booster_idle" || name == "jump_com_upstate" ||
            name == "jump_com_downstate" || name == "stunned" ||
            name == "ability_01_moving")
            return true;

        string[] directions = { "f", "fr", "r", "br", "b", "bl", "l", "fl" };
        foreach (string direction in directions)
        {
            if (name == "run_com_" + direction || name == "booster_run_" + direction)
                return true;
        }
        return false;
    }

    static void ConfigureTexture(string path, bool normalMap)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            throw new InvalidOperationException("Texture was not imported: " + path);
        importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = !normalMap;
        importer.mipmapEnabled = true;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.SaveAndReimport();
    }

    static void ConfigureSkinTextureSet(string folder)
    {
        if (!Directory.Exists(folder))
            return;
        string[] pngs = Directory.GetFiles(folder, "*.png", SearchOption.TopDirectoryOnly)
            .Select(p => p.Replace('\\', '/')).ToArray();
        for (int i = 0; i < pngs.Length; i++)
        {
            string p = pngs[i];
            bool isSpec = p.EndsWith("_spc.png");
            TextureImporter importer = AssetImporter.GetAtPath(p) as TextureImporter;
            if (importer == null)
            {
                AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceSynchronousImport);
                importer = AssetImporter.GetAtPath(p) as TextureImporter;
            }
            if (importer == null)
                continue;
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = !isSpec;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.SaveAndReimport();
        }
    }

    static Material CreateMaterial(string path, string materialName, string texturePath,
        string normalPath, float glossiness)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
            throw new InvalidOperationException("Standard shader was not found.");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            material.name = materialName;
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        Texture2D normal = string.IsNullOrEmpty(normalPath) ? null :
            AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
        if (!texture || (!string.IsNullOrEmpty(normalPath) && !normal))
            throw new InvalidOperationException("Drogoz texture or normal map is missing.");
        material.SetTexture("_MainTex", texture);
        if (normal)
            material.SetTexture("_BumpMap", normal);
        else
            material.SetTexture("_BumpMap", null);
        material.SetFloat("_BumpScale", 1f);
        material.SetFloat("_Metallic", 0.1f);
        material.SetFloat("_Glossiness", glossiness);
        material.SetColor("_Color", Color.white);
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material CreateGlassMaterial(string path, string materialName, string texturePath,
        string normalPath)
    {
        Material material = CreateMaterial(path, materialName, texturePath, normalPath, 0.55f);
        material.SetFloat("_Mode", 3f);
        material.SetInt("_SrcBlend", 5);
        material.SetInt("_DstBlend", 10);
        material.SetInt("_ZWrite", 0);
        material.SetColor("_Color", new Color(1f, 1f, 1f, 0.35f));
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHATEST_ON");
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material CreateBlobMaterial(string path, string materialName, string texturePath)
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Unlit/Transparent");
        if (shader == null)
            throw new InvalidOperationException("Transparent blob shader was not found.");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            material.name = materialName;
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (!texture)
            throw new InvalidOperationException("Fire Spit blob texture is missing.");
        material.SetTexture("_MainTex", texture);
        material.SetColor("_Color", new Color(1f, 1f, 1f, 0.78f));
        material.renderQueue = 3000;
        material.SetOverrideTag("RenderType", "Transparent");
        EditorUtility.SetDirty(material);
        return material;
    }

    static void ConfigureCharacterMaterial(Material material, string texturePath,
        float brightness, float fillEmission)
    {
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (!texture)
            throw new InvalidOperationException("Character texture is missing: " + texturePath);
        material.SetColor("_Color", new Color(brightness, brightness * 0.98f,
            brightness * 0.94f, 1f));
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Glossiness", 0.12f);
        material.EnableKeyword("_EMISSION");
        material.SetTexture("_EmissionMap", texture);
        material.SetColor("_EmissionColor", new Color(fillEmission,
            fillEmission * 0.85f, fillEmission * 0.65f, 1f));
        EditorUtility.SetDirty(material);
    }

    static Material CreateParticleMaterial(string path, string materialName, string texturePath)
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Unlit/Texture");
        if (shader == null)
            throw new InvalidOperationException("Particle shader was not found.");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            material.name = materialName;
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (!texture)
            throw new InvalidOperationException("Particle texture is missing.");
        material.SetTexture("_MainTex", texture);
        material.SetColor("_Color", new Color(1f, 1f, 1f, 0.85f));
        material.renderQueue = 3000;
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material CreateExplosionFlashMaterial(string path, string materialName)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
            throw new InvalidOperationException("Standard shader was not found.");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            material.name = materialName;
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }
        material.SetFloat("_Mode", 3f);
        material.SetFloat("_SrcBlend", 5f);
        material.SetFloat("_DstBlend", 10f);
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Glossiness", 0f);
        material.SetColor("_Color", new Color(0.72f, 1f, 0.12f, 0.10f));
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(1f, 0.9f, 0.15f, 1f));
        EditorUtility.SetDirty(material);
        return material;
    }

    static GameObject CreateFireSpitExplosionPrefab(Material material, Material flashMaterial,
        string prefabPath)
    {
        GameObject root = new GameObject("fxDrogozFireSpitExplosion");
        ConfigureExplosionParticles(root, material, false);
        GameObject smoke = new GameObject("Smoke");
        smoke.transform.SetParent(root.transform, false);
        ConfigureExplosionParticles(smoke, material, true);

        GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Quad);
        flash.name = "Flash";
        flash.transform.SetParent(root.transform, false);
        flash.transform.localScale = Vector3.one * 1.2f;
        Collider collider = flash.GetComponent<Collider>();
        if (collider)
            UnityEngine.Object.DestroyImmediate(collider);
        flash.GetComponent<MeshRenderer>().sharedMaterial = flashMaterial;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    static GameObject CreateFireSpitImpactPrefab(Material material)
    {
        GameObject root = new GameObject("fxDrogozFireSpitImpact");
        ConfigureExplosionParticles(root, material, false);
        ParticleSystem particles = root.GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.35f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.45f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 7f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.7f);
        main.maxParticles = 24;
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.radius = 0.35f;
        shape.radiusThickness = 0.5f;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, FireSpitImpactPrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    static void ConfigureExplosionParticles(GameObject host, Material material, bool smoke)
    {
        ParticleSystem particles = host.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.loop = false;
        main.playOnAwake = true;
        main.duration = smoke ? 1.1f : 0.65f;
        main.startLifetime = smoke ?
            new ParticleSystem.MinMaxCurve(0.8f, 1.4f) :
            new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
        main.startSpeed = smoke ?
            new ParticleSystem.MinMaxCurve(2f, 6f) :
            new ParticleSystem.MinMaxCurve(7f, 15f);
        main.startSize = smoke ?
            new ParticleSystem.MinMaxCurve(1.8f, 3.8f) :
            new ParticleSystem.MinMaxCurve(0.7f, 1.8f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.283185f);
        main.startColor = smoke ?
            new ParticleSystem.MinMaxGradient(new Color(0.08f, 0.18f, 0.02f, 0.25f),
                new Color(0.25f, 0.45f, 0.04f, 0.18f)) :
            new ParticleSystem.MinMaxGradient(new Color(1f, 0.9f, 0.2f, 0.35f),
                new Color(0.65f, 1f, 0.15f, 0.25f));
        main.gravityModifier = smoke ? -0.05f : 0.15f;
        main.maxParticles = smoke ? 30 : 70;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        ParticleSystem.Burst burst = new ParticleSystem.Burst(0f, smoke ? 18 : 42);
        emission.SetBursts(new[] { burst });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = smoke ? 0.5f : 1f;
        shape.radiusThickness = smoke ? 0.8f : 0.25f;

        ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(smoke ? new Color(0.12f, 0.3f, 0.02f) : new Color(0.8f, 1f, 0.1f), 0.35f),
                new GradientColorKey(smoke ? new Color(0.02f, 0.05f, 0.01f) : new Color(0.25f, 0.45f, 0.02f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(smoke ? 0.22f : 0.35f, 0f),
                new GradientAlphaKey(smoke ? 0.12f : 0.22f, 0.25f),
                new GradientAlphaKey(0f, 1f)
            });
        color.color = new ParticleSystem.MinMaxGradient(gradient);

        ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, smoke ? 0.4f : 0.25f),
            new Keyframe(0.2f, smoke ? 1.2f : 1.4f),
            new Keyframe(1f, 0f)));

        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = material;
        renderer.sortMode = ParticleSystemSortMode.YoungestInFront;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    static AnimatorController CreateController(AnimationClip[] clips)
    {
        string[] requiredClips =
        {
            "idle_com", "run_com_f", "run_com_fr", "run_com_r", "run_com_br",
            "run_com_b", "run_com_bl", "run_com_l", "run_com_fl",
            "jump_com_prejump", "jump_com_upstate", "jump_com_downstate", "jump_com_land",
            "booster_idle", "booster_run_f", "booster_run_fr", "booster_run_r",
            "booster_run_br", "booster_run_b", "booster_run_bl", "booster_run_l",
            "booster_run_fl", "turn_com_l90", "turn_com_r90", "fire", "booster_fire", "reload",
            "ability_01_prehit", "ability_01_prehit_midair", "ability_01_posthit",
            "ability_02", "ability_03_jetpack",
            "ability_04_preload", "ability_04_fire", "ability_04_fire_last_round",
            "death", "intro", "stunned", "melee", "aim_com_cc", "aim_com_cu", "aim_com_cd",
            "aim_com_lc", "aim_com_rc", "aim_com_lu", "aim_com_ru", "aim_com_ld",
            "aim_com_rd", "booster_aim_cc", "booster_aim_cu", "booster_aim_cd",
            "booster_aim_lc", "booster_aim_rc", "booster_aim_lu", "booster_aim_ru",
            "booster_aim_ld", "booster_aim_rd"
        };
        foreach (string clipName in requiredClips)
        {
            if (FindClip(clips, clipName) == null)
                throw new InvalidOperationException("Required Drogoz animation clip is missing: " + clipName);
        }

        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            AssetDatabase.DeleteAsset(ControllerPath);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.name = "animDrogoz";
        AddFloat(controller, "MoveX");
        AddFloat(controller, "MoveY");
        AddFloat(controller, "VerticalSpeed");
        AddBool(controller, "Moving");
        AddBool(controller, "Grounded");
        AddBool(controller, "Boosting");
        AddBool(controller, "TurnLeft");
        AddBool(controller, "TurnRight");
        AddFloat(controller, "Turn.playbackRate", 1f);
        AddFloat(controller, "AimX");
        AddFloat(controller, "AimY");
        AddFloat(controller, "AimWeight", 1f);
        AddBool(controller, "DragonPunchMoving");
        AddBool(controller, "DragonPunchAiming");
        AddFloat(controller, "Fire.playbackRate", 1f);
        AddFloat(controller, "Reload.playbackRate", 1f);
        AddFloat(controller, "SalvoArm.playbackRate", 1f);
        AddFloat(controller, "Emote.playbackRate", 1f);

        AnimatorControllerLayer baseLayer = controller.layers[0];
        ConfigureLayer(controller, 0, "Base", 1f, null);
        AnimatorStateMachine baseMachine = baseLayer.stateMachine;
        baseMachine.name = "DrogozLocomotion";

        AnimatorState idle = baseMachine.AddState("Idle");
        idle.motion = FindClip(clips, "idle_com");
        AnimatorState run = baseMachine.AddState("Run");
        run.tag = "Run";
        run.motion = CreateMovementBlendTree(controller, clips, "DrogozRunBlend", "run_com_");
        AnimatorState turnLeft = baseMachine.AddState("TurnLeft");
        turnLeft.motion = FindClip(clips, "turn_com_l90");
        turnLeft.speedParameter = "Turn.playbackRate";
        AnimatorState turnRight = baseMachine.AddState("TurnRight");
        turnRight.motion = FindClip(clips, "turn_com_r90");
        turnRight.speedParameter = "Turn.playbackRate";
        AnimatorState jumpPre = baseMachine.AddState("JumpPre");
        jumpPre.motion = FindClip(clips, "jump_com_prejump");
        AnimatorState jump = baseMachine.AddState("Jump");
        jump.motion = FindClip(clips, "jump_com_upstate");
        AnimatorState fall = baseMachine.AddState("Fall");
        fall.motion = FindClip(clips, "jump_com_downstate");
        AnimatorState land = baseMachine.AddState("Land");
        land.motion = FindClip(clips, "jump_com_land");
        AnimatorState death = baseMachine.AddState("Death");
        death.motion = FindClip(clips, "death");
        AnimatorState fly = baseMachine.AddState("BoosterFlight");
        fly.motion = CreateMovementBlendTree(controller, clips, "DrogozBoosterBlend", "booster_run_");
        baseMachine.defaultState = idle;

        AddBoolTransition(idle, run, "Moving", true);
        AddBoolTransition(run, idle, "Moving", false);
        AddBoolTransition(idle, turnLeft, "TurnLeft", true);
        AddBoolTransition(idle, turnRight, "TurnRight", true);
        AddClipExitTransition(turnLeft, idle, 0.95f, 0.08f);
        AddClipExitTransition(turnRight, idle, 0.95f, 0.08f);
        AddBoolTransition(turnLeft, run, "Moving", true);
        AddBoolTransition(turnRight, run, "Moving", true);
        AddAirTransition(idle, jumpPre, fall);
        AddAirTransition(run, jumpPre, fall);
        AddAirTransition(turnLeft, jumpPre, fall);
        AddAirTransition(turnRight, jumpPre, fall);
        AddClipExitTransition(jumpPre, jump, 0.85f);
        AddLandTransition(jumpPre, land);
        AddVerticalTransition(jump, fall);
        AddLandTransition(jump, land);
        AddLandTransition(fall, land);
        AddLandingExitTransition(land, idle, run);

        AddBoostEntryTransition(idle, fly);
        AddBoostEntryTransition(run, fly);
        AddBoostEntryTransition(turnLeft, fly);
        AddBoostEntryTransition(turnRight, fly);
        AddBoostEntryTransition(jumpPre, fly);
        AddBoostEntryTransition(jump, fly);
        AddBoostEntryTransition(fall, fly);
        AddFlightTransition(fly, jump, true);
        AddFlightTransition(fly, fall, false);
        AddLandTransition(fly, land);

        AddDragonPunchBodyLayer(controller, clips);
        AddAimLayer(controller, clips);
        AddBodyCompatibilityLayer(controller);

        AddOverrideLayer(controller, "FullBody, Override", new[]
        {
            // Use a real pose for the buffer state. A null-motion buffer keeps the last
            // full-body pose (for example Thrust) in the layer and flashes it when a new
            // action starts, such as the reload animation.
            new ClipState("BufferEmpty", "idle_com"),
            new ClipState("Thrust", "ability_03_jetpack", 1f, 0.18f),
            new ClipState("SalvoArm", "ability_04_preload", 1f, 0.02f),
            new ClipState("SalvoFull", "ability_04_fire_last_round", 1f, 0.02f),
            new ClipState("DragonPunchChannel", "ability_01_prehit", 1f, 0.02f),
            new ClipState("DragonPunchChannelAir", "ability_01_prehit_midair", 1f, 0.02f),
            new ClipState("DragonPunchFlight", null),
            new ClipState("DragonPunchImpact", "ability_01_posthit", 1f, 0.15f),
            new ClipState("Reload", "reload", 1f, 0.02f),
            new ClipState("EnterReload", "reload"),
            new ClipState("Death", "death"),
            new ClipState("Intro", "intro"),
            new ClipState("Stunned", "stunned")
        }, clips, CreateUpperBodyActionMask());

        AddOverrideLayer(controller, "Gesture, Override", new[]
        {
            new ClipState("BufferEmpty", null),
            new ClipState("Fire", "fire", 1f, 0.02f),
            new ClipState("Shoot", "fire", 1f, 0.02f),
            new ClipState("BoosterShoot", "booster_fire", 1f, 0.02f),
            new ClipState("Reload", "reload", 1f, 0.02f),
            new ClipState("EnterReload", "reload"),
            new ClipState("FireSpit", "ability_02", 1f, 0.10f),
            new ClipState("Salvo", "ability_04_fire", 1f, 0.02f),
            new ClipState("SalvoAlt", "ability_04_fire", 1f, 0.02f),
            new ClipState("SalvoLast", "ability_04_fire_last_round", 1f, 0.02f),
            new ClipState("Melee", "melee", 1f, 0.10f)
        }, clips, CreateGestureMask());

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }

    static void ConfigureLayer(AnimatorController controller, int index, string layerName,
        float weight, AvatarMask mask)
    {
        SerializedObject serializedController = new SerializedObject(controller);
        SerializedProperty layers = serializedController.FindProperty("m_AnimatorLayers");
        if (layers == null || index < 0 || index >= layers.arraySize)
            throw new InvalidOperationException("Could not configure animator layer: " + layerName);
        SerializedProperty layer = layers.GetArrayElementAtIndex(index);
        layer.FindPropertyRelative("m_Name").stringValue = layerName;
        layer.FindPropertyRelative("m_DefaultWeight").floatValue = weight;
        layer.FindPropertyRelative("m_BlendingMode").enumValueIndex = 0;
        layer.FindPropertyRelative("m_Mask").objectReferenceValue = mask;
        serializedController.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller);
    }

    static void AddBodyCompatibilityLayer(AnimatorController controller)
    {
        // BaseCharacterMain asks this layer for Idle and jump states. Keep the
        // layer silent so only the Base layer controls the visible pose.
        controller.AddLayer("Body");
        int index = System.Array.FindIndex(controller.layers, item => item.name == "Body");
        if (index < 0)
            throw new InvalidOperationException("Could not create the Body compatibility layer.");

        ConfigureLayer(controller, index, "Body", 0f, null);
        AnimatorStateMachine machine = controller.layers[index].stateMachine;
        machine.name = "DrogozBodyCompatibility";
        AnimatorState idle = machine.AddState("Idle");
        machine.AddState("AscendDescend");
        machine.AddState("Jump");
        machine.AddState("BonusJump");
        machine.defaultState = idle;
    }

    static void AddDragonPunchBodyLayer(AnimatorController controller, AnimationClip[] clips)
    {
        controller.AddLayer("DragonPunchBody");
        int index = System.Array.FindIndex(controller.layers, item => item.name == "DragonPunchBody");
        if (index < 0)
            throw new InvalidOperationException("Could not create the Dragon Punch body layer.");

        ConfigureLayer(controller, index, "DragonPunchBody", 0f, null);
        AnimatorStateMachine machine = controller.layers[index].stateMachine;
        machine.name = "DrogozDragonPunchBody";
        AnimatorState empty = machine.AddState("Empty");
        empty.motion = null;
        empty.writeDefaultValues = false;
        AnimatorState aiming = machine.AddState("DragonPunchAimFull");
        aiming.motion = CreateAimBlendTree(controller, clips, "DrogozDragonPunchAimFull", "ability_01_aim_");
        aiming.writeDefaultValues = true;
        machine.defaultState = empty;
        AddBoolTransition(empty, aiming, "DragonPunchMoving", true);
        AddBoolTransition(aiming, empty, "DragonPunchMoving", false);
    }

    static void AddAimLayer(AnimatorController controller, AnimationClip[] clips)
    {
        AvatarMask mask = CreateUpperBodyMask();
        controller.AddLayer("Aim");
        int index = System.Array.FindIndex(controller.layers, item => item.name == "Aim");
        if (index < 0)
            throw new InvalidOperationException("Could not create the Drogoz aim layer.");

        AnimatorControllerLayer layer = controller.layers[index];
        ConfigureLayer(controller, index, "Aim", 1f, mask);

        AnimatorStateMachine machine = layer.stateMachine;
        machine.name = "DrogozAim";
        AnimatorState groundAim = machine.AddState("GroundAim");
        groundAim.motion = CreateAimBlendTree(controller, clips, "DrogozGroundAim", "aim_com_");
        AnimatorState flightAim = machine.AddState("FlightAim");
        flightAim.motion = CreateAimBlendTree(controller, clips, "DrogozFlightAim", "booster_aim_");
        AnimatorState punchAim = machine.AddState("DragonPunchAim");
        // ability_01_aim_* poses carry their aim in the lower body/root, which the
        // upper-body Aim mask cannot show. booster_aim_* aims with the upper body.
        punchAim.motion = CreateAimBlendTree(controller, clips, "DrogozDragonPunchAim", "booster_aim_");
        machine.defaultState = groundAim;
        AddBoolTransition(groundAim, flightAim, "Boosting", true);
        AddBoolTransition(flightAim, groundAim, "Boosting", false);
        AddBoolTransition(groundAim, punchAim, "DragonPunchAiming", true);
        AddBoolTransition(flightAim, punchAim, "DragonPunchAiming", true);
        AddBoolTransition(punchAim, groundAim, "DragonPunchAiming", false);
    }

    static void AddOverrideLayer(AnimatorController controller, string layerName, ClipState[] states,
        AnimationClip[] clips, AvatarMask mask = null)
    {
        controller.AddLayer(layerName);
        int index = System.Array.FindIndex(controller.layers, item => item.name == layerName);
        if (index < 0)
            throw new InvalidOperationException("Could not create animator layer: " + layerName);
        AnimatorControllerLayer layer = controller.layers[index];
        ConfigureLayer(controller, index, layerName, 1f, mask);
        AnimatorStateMachine machine = layer.stateMachine;
        machine.name = layerName;
        AnimatorState first = null;
        foreach (ClipState item in states)
        {
            AnimatorState state = machine.AddState(item.StateName);
            state.motion = string.IsNullOrEmpty(item.ClipName) ? null : FindClip(clips, item.ClipName);
            state.writeDefaultValues = !string.IsNullOrEmpty(item.ClipName);
            if (item.StateName == "Reload" || item.StateName == "EnterReload")
            {
                state.speedParameter = "Reload.playbackRate";
                state.speedParameterActive = true;
            }
            if (item.StateName == "SalvoArm")
            {
                state.speedParameter = "SalvoArm.playbackRate";
                state.speedParameterActive = true;
            }
            if (first == null)
                first = state;
            else if (!string.IsNullOrEmpty(item.ClipName) && item.StateName != "Death" &&
                item.StateName != "DragonPunchFlight" &&
                !IsLoopingClip(item.ClipName))
                AddClipExitTransition(state, first, item.ExitTime, item.ExitDuration);
        }
        machine.defaultState = first;
    }

    static BlendTree CreateMovementBlendTree(AnimatorController controller, AnimationClip[] clips,
        string treeName, string prefix)
    {
        BlendTree tree = new BlendTree();
        tree.name = treeName;
        tree.blendType = BlendTreeType.FreeformDirectional2D;
        tree.blendParameter = "MoveX";
        tree.blendParameterY = "MoveY";
        tree.useAutomaticThresholds = false;
        const float diagonal = 0.70710678f;
        AddBlendMotion(tree, clips, prefix == "run_com_" ? "idle_com" : "booster_idle", 0f, 0f);
        AddBlendMotion(tree, clips, prefix + "f", 0f, 1f);
        AddBlendMotion(tree, clips, prefix + "fr", diagonal, diagonal);
        AddBlendMotion(tree, clips, prefix + "r", 1f, 0f);
        AddBlendMotion(tree, clips, prefix + "br", diagonal, -diagonal);
        AddBlendMotion(tree, clips, prefix + "b", 0f, -1f);
        AddBlendMotion(tree, clips, prefix + "bl", -diagonal, -diagonal);
        AddBlendMotion(tree, clips, prefix + "l", -1f, 0f);
        AddBlendMotion(tree, clips, prefix + "fl", -diagonal, diagonal);
        AssetDatabase.AddObjectToAsset(tree, controller);
        return tree;
    }

    static BlendTree CreateAimBlendTree(AnimatorController controller, AnimationClip[] clips,
        string treeName, string prefix)
    {
        BlendTree tree = new BlendTree();
        tree.name = treeName;
        tree.blendType = BlendTreeType.FreeformCartesian2D;
        tree.blendParameter = "AimX";
        tree.blendParameterY = "AimY";
        tree.useAutomaticThresholds = false;
        AddBlendMotion(tree, clips, prefix + "cc", 0f, 0f);
        AddBlendMotion(tree, clips, prefix + "cu", 0f, 1f);
        AddBlendMotion(tree, clips, prefix + "cd", 0f, -1f);
        AddBlendMotion(tree, clips, prefix + "lc", -1f, 0f);
        AddBlendMotion(tree, clips, prefix + "rc", 1f, 0f);
        AddBlendMotion(tree, clips, prefix + "lu", -1f, 1f);
        AddBlendMotion(tree, clips, prefix + "ru", 1f, 1f);
        AddBlendMotion(tree, clips, prefix + "ld", -1f, -1f);
        AddBlendMotion(tree, clips, prefix + "rd", 1f, -1f);
        AssetDatabase.AddObjectToAsset(tree, controller);
        return tree;
    }

    static AvatarMask CreateUpperBodyMask()
    {
        if (AssetDatabase.LoadAssetAtPath<AvatarMask>(UpperBodyMaskPath) != null)
            AssetDatabase.DeleteAsset(UpperBodyMaskPath);
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load Drogoz FBX for the upper-body mask.");
        Transform[] bones = source.GetComponentsInChildren<Transform>(true)
            .Where(IsUpperBodyBone)
            .ToArray();
        if (bones.Length < 50)
            throw new InvalidOperationException("Drogoz upper-body mask is incomplete: " + bones.Length);

        AvatarMask mask = new AvatarMask();
        mask.name = "DrogozUpperBody";
        AssetDatabase.CreateAsset(mask, UpperBodyMaskPath);

        SerializedObject serializedMask = new SerializedObject(mask);
        SerializedProperty elements = serializedMask.FindProperty("m_Elements");
        if (elements == null)
            throw new InvalidOperationException("Could not open the Drogoz upper-body mask data.");
        elements.arraySize = bones.Length;
        for (int i = 0; i < bones.Length; i++)
        {
            SerializedProperty entry = elements.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("m_Path").stringValue = GetTransformPath(bones[i], source.transform);
            entry.FindPropertyRelative("m_Weight").floatValue = 1f;
        }
        serializedMask.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(mask);
        AssetDatabase.SaveAssets();
        Debug.Log("DROGOZ_UPPER_BODY_BONES " + bones.Length);
        return mask;
    }

    static AvatarMask CreateGestureMask()
    {
        if (AssetDatabase.LoadAssetAtPath<AvatarMask>(GestureMaskPath) != null)
            AssetDatabase.DeleteAsset(GestureMaskPath);
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load Drogoz FBX for the gesture mask.");
        Transform[] bones = source.GetComponentsInChildren<Transform>(true);

        AvatarMask mask = new AvatarMask();
        mask.name = "DrogozGesture";
        AssetDatabase.CreateAsset(mask, GestureMaskPath);

        SerializedObject serializedMask = new SerializedObject(mask);
        SerializedProperty elements = serializedMask.FindProperty("m_Elements");
        if (elements == null)
            throw new InvalidOperationException("Could not open the Drogoz gesture mask data.");
        elements.arraySize = bones.Length;
        for (int i = 0; i < bones.Length; i++)
        {
            SerializedProperty entry = elements.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("m_Path").stringValue = GetTransformPath(bones[i], source.transform);
            entry.FindPropertyRelative("m_Weight").floatValue = IsGestureBone(bones[i]) ? 1f : 0f;
        }
        serializedMask.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(mask);
        AssetDatabase.SaveAssets();
        Debug.Log("DROGOZ_GESTURE_BONES " + bones.Length);
        return mask;
    }

    static AvatarMask CreateUpperBodyActionMask()
    {
        if (AssetDatabase.LoadAssetAtPath<AvatarMask>(UpperBodyActionMaskPath) != null)
            AssetDatabase.DeleteAsset(UpperBodyActionMaskPath);
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load Drogoz FBX for the upper-body action mask.");
        Transform[] bones = source.GetComponentsInChildren<Transform>(true);

        AvatarMask mask = new AvatarMask();
        mask.name = "DrogozUpperBodyAction";
        AssetDatabase.CreateAsset(mask, UpperBodyActionMaskPath);

        SerializedObject serializedMask = new SerializedObject(mask);
        SerializedProperty elements = serializedMask.FindProperty("m_Elements");
        if (elements == null)
            throw new InvalidOperationException("Could not open the Drogoz upper-body action mask data.");
        elements.arraySize = bones.Length;
        for (int i = 0; i < bones.Length; i++)
        {
            SerializedProperty entry = elements.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("m_Path").stringValue = GetTransformPath(bones[i], source.transform);
            entry.FindPropertyRelative("m_Weight").floatValue = IsUpperBodyActionBone(bones[i]) ? 1f : 0f;
        }
        serializedMask.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(mask);
        AssetDatabase.SaveAssets();
        Debug.Log("DROGOZ_UPPER_BODY_ACTION_BONES " + bones.Length);
        return mask;
    }

    static bool IsUpperBodyActionBone(Transform bone)
    {
        string name = bone.name.ToLowerInvariant();
        if (name == "root" || name == "pelvis" || name == "pelvisweighted")
            return false;
        for (Transform current = bone; current != null; current = current.parent)
        {
            name = current.name.ToLowerInvariant();
            if (name == "spine")
                return true;
            if (name == "pelvisweighted" || name == "pelvis")
                return false;
        }
        return false;
    }

    static bool IsGestureBone(Transform bone)
    {
        if (!IsUpperBodyActionBone(bone))
            return false;
        string name = bone.name.ToLowerInvariant();
        if (name == "spine" || name == "spine1" || name == "spine2" ||
            name == "neck" || name == "neck1" || name == "head" ||
            name == "secondhandik_bn")
            return false;

        // Let the Aim layer control the launcher and all of its child bones.
        for (Transform current = bone; current != null; current = current.parent)
        {
            if (current.name.ToLowerInvariant() == "r_wep_root_bn")
                return false;
        }
        return true;
    }

    static string GetTransformPath(Transform bone, Transform root)
    {
        string path = bone.name;
        Transform current = bone.parent;
        while (current != null && current != root)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }
        return path;
    }

    static bool IsUpperBodyBone(Transform bone)
    {
        for (Transform current = bone; current != null; current = current.parent)
        {
            string name = current.name.ToLowerInvariant();
            if (name.Contains("wing"))
                return false;
            if (name == "spine" || name == "spine1" || name == "spine2" ||
                name == "neck" || name == "neck1" || name == "head" ||
                name == "r_clavicle" || name == "l_clavicle" ||
                name == "r_wep_root_bn" || name == "secondhandik_bn")
                return true;
        }
        return false;
    }

    static void AddBlendMotion(BlendTree tree, AnimationClip[] clips, string clipName, float x, float y)
    {
        AnimationClip clip = FindClip(clips, clipName);
        if (clip == null)
            throw new InvalidOperationException("Required blend-tree clip is missing: " + clipName);
        tree.AddChild(clip, new Vector2(x, y));
    }

    static AnimationClip FindClip(AnimationClip[] clips, string simpleName)
    {
        AnimationClip exact = clips.FirstOrDefault(clip => clip.name == simpleName);
        if (exact != null)
            return exact;
        AnimationClip suffix = clips.FirstOrDefault(clip =>
            clip.name.EndsWith("|" + simpleName, StringComparison.OrdinalIgnoreCase));
        if (suffix != null)
            return suffix;
        AnimationClip contains = clips.FirstOrDefault(clip =>
            clip.name.IndexOf(simpleName, StringComparison.OrdinalIgnoreCase) >= 0);
        if (contains == null)
            Debug.LogWarning("Drogoz animation clip not found: " + simpleName);
        return contains;
    }

    static void AddBoolTransition(AnimatorState from, AnimatorState to, string parameter, bool value)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0.1f;
        transition.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, parameter);
    }

    static void AddClipExitTransition(AnimatorState from, AnimatorState to, float exitTime, float duration = 0.05f)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = true;
        transition.exitTime = exitTime;
        transition.duration = duration;
    }

    static void AddAirTransition(AnimatorState ground, AnimatorState up, AnimatorState down)
    {
        AnimatorStateTransition upTransition = ground.AddTransition(up);
        upTransition.hasExitTime = false;
        upTransition.duration = 0.1f;
        upTransition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        upTransition.AddCondition(AnimatorConditionMode.Greater, 0.1f, "VerticalSpeed");

        AnimatorStateTransition downTransition = ground.AddTransition(down);
        downTransition.hasExitTime = false;
        downTransition.duration = 0.1f;
        downTransition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        downTransition.AddCondition(AnimatorConditionMode.Less, 0.11f, "VerticalSpeed");
    }

    static void AddVerticalTransition(AnimatorState from, AnimatorState to)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0.12f;
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        transition.AddCondition(AnimatorConditionMode.Less, 0f, "VerticalSpeed");
    }

    static void AddBoostEntryTransition(AnimatorState from, AnimatorState to)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0.15f;
        transition.AddCondition(AnimatorConditionMode.If, 0f, "Boosting");
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
    }

    static void AddFlightTransition(AnimatorState from, AnimatorState to, bool rising)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0.12f;
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Boosting");
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        transition.AddCondition(rising ? AnimatorConditionMode.Greater : AnimatorConditionMode.Less,
            rising ? 0.1f : 0.11f, "VerticalSpeed");
    }

    static void AddLandTransition(AnimatorState air, AnimatorState land)
    {
        AnimatorStateTransition transition = air.AddTransition(land);
        transition.hasExitTime = false;
        transition.duration = 0.1f;
        transition.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
    }

    static void AddLandingExitTransition(AnimatorState land, AnimatorState idle, AnimatorState run)
    {
        AnimatorStateTransition idleTransition = land.AddTransition(idle);
        idleTransition.hasExitTime = true;
        idleTransition.exitTime = 0.9f;
        idleTransition.duration = 0.05f;
        idleTransition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Moving");

        AnimatorStateTransition runTransition = land.AddTransition(run);
        runTransition.hasExitTime = true;
        runTransition.exitTime = 0.9f;
        runTransition.duration = 0.05f;
        runTransition.AddCondition(AnimatorConditionMode.If, 0f, "Moving");
    }

    static GameObject CreateFireSpitPrefab(Material material)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FireSpitFbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load Fire Spit model prefab.");
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = "mdlDrogozFireSpit";
        foreach (MeshRenderer renderer in instance.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.sharedMaterial = material;
        }
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, FireSpitPrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        return prefab;
    }

    static GameObject CreateTerrormorphPrefab(Material bodyMaterial, Material headMaterial,
        Material mawMaterial)
    {
        ModelImporter importer = AssetImporter.GetAtPath(TerrormorphFbxPath) as ModelImporter;
        if (importer == null)
            throw new InvalidOperationException("Terrormorph FBX was not imported.");
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
        importer.importAnimation = false;
        importer.importCameras = false;
        importer.importLights = false;
        importer.optimizeGameObjects = false;
        importer.bakeAxisConversion = false;
        importer.useFileScale = true;
        importer.globalScale = 1f;
        importer.isReadable = false;
        importer.SaveAndReimport();
        AssetDatabase.Refresh();

        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(TerrormorphFbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load the Terrormorph FBX.");
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = "mdlDrogozTerrormorph";
        instance.transform.localScale = Vector3.one * 0.01f;

        SkinnedMeshRenderer[] renderers = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            SkinnedMeshRenderer renderer = renderers[i];
            renderer.updateWhenOffscreen = true;
            switch (renderer.gameObject.name)
            {
                case "DrogozBody":
                    renderer.sharedMaterial = bodyMaterial;
                    break;
                case "DrogozHead":
                    renderer.sharedMaterial = headMaterial;
                    break;
                case "Drogoz_TerrormorphMaw":
                    renderer.sharedMaterial = mawMaterial;
                    break;
            }
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, TerrormorphPrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        return prefab;
    }

    static GameObject CreateRocketPrefab(Material material)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(RocketFbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load rocket model prefab.");
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = "mdlDrogozRocket";
        foreach (MeshRenderer renderer in instance.GetComponentsInChildren<MeshRenderer>(true))
            renderer.sharedMaterial = material;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, RocketPrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        return prefab;
    }

    static GameObject CreateModelPrefab(AnimatorController controller, Material bodyMaterial,
        Material headMaterial, Material weaponMaterial, Material glassMaterial)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load Drogoz model prefab.");

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = "mdlDrogoz";
        // The Paladins FBX imports its armature at 100x. Normalize the whole
        // prefab to meters before the fixed runtime scale is applied.
        instance.transform.localScale = Vector3.one * 0.01f;
        SkinnedMeshRenderer[] renderers = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if (renderers.Length != 4)
            throw new InvalidOperationException("Drogoz FBX must have four renderers. Found " + renderers.Length);
        foreach (SkinnedMeshRenderer renderer in renderers)
        {
            Material material;
            switch (renderer.gameObject.name)
            {
                case "DrogozBody":
                    material = bodyMaterial;
                    break;
                case "DrogozHead":
                    material = headMaterial;
                    break;
                case "40_MICWEPDrogozV2_1_0_0":
                    material = weaponMaterial;
                    break;
                case "7_MICGlass_1_0_0":
                    material = glassMaterial;
                    break;
                default:
                    throw new InvalidOperationException("Unexpected Drogoz renderer: " + renderer.gameObject.name);
            }
            renderer.sharedMaterial = material;
            renderer.updateWhenOffscreen = true;
        }

        if (!FindTransform(instance.transform, "r_wep_root_bn"))
            throw new InvalidOperationException("Drogoz baked weapon bone is missing: r_wep_root_bn");

        Animator sourceAnimator = source.GetComponentInChildren<Animator>(true);
        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator == null)
            animator = instance.AddComponent<Animator>();
        if (sourceAnimator)
            animator.avatar = sourceAnimator.avatar;
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, ModelPrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        Debug.Log("DROGOZ_MODEL_RENDERERS " + renderers.Length);
        return prefab;
    }

    static GameObject CreateDisplayPrefab(GameObject modelPrefab)
    {
        // Keep the display as a bundle asset, not an active runtime GameObject.
        GameObject root = new GameObject("DrogozDisplay");
        GameObject model = UnityEngine.Object.Instantiate(modelPrefab, root.transform, false);
        model.name = "DrogozDisplayModel";
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = modelPrefab.transform.localScale;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, DisplayPrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    static Transform FindTransform(Transform root, string name)
    {
        if (root.name == name)
            return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindTransform(root.GetChild(i), name);
            if (found)
                return found;
        }
        return null;
    }

    static void SetBundleName(string path, string bundleName)
    {
        AssetImporter importer = AssetImporter.GetAtPath(path);
        if (importer == null)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            importer = AssetImporter.GetAtPath(path);
        }
        if (importer == null)
            return;
        importer.assetBundleName = bundleName;
        importer.SaveAndReimport();
    }

    static void SetBundleNameForFolder(string folder, string pattern, string bundleName)
    {
        if (!Directory.Exists(folder))
            return;
        string[] paths = Directory.GetFiles(folder, pattern, SearchOption.TopDirectoryOnly)
            .Select(p => p.Replace('\\', '/')).ToArray();
        for (int i = 0; i < paths.Length; i++)
            SetBundleName(paths[i], bundleName);
    }

    static void AddFloat(AnimatorController controller, string name, float defaultValue = 0f)
    {
        controller.AddParameter(new AnimatorControllerParameter
        {
            name = name,
            type = AnimatorControllerParameterType.Float,
            defaultFloat = defaultValue
        });
    }

    static void AddBool(AnimatorController controller, string name, bool defaultValue = false)
    {
        controller.AddParameter(new AnimatorControllerParameter
        {
            name = name,
            type = AnimatorControllerParameterType.Bool,
            defaultBool = defaultValue
        });
    }

    [MenuItem("Drogoz/Render Explosion Preview")]
    public static void RenderExplosionPreview()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FireSpitExplosionPrefabPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.transform.position = Vector3.zero;
        ParticleSystem[] systems = instance.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem system in systems)
        {
            system.Play();
            system.Simulate(0.25f, true, true);
        }

        GameObject cameraObject = new GameObject("DrogozExplosionPreviewCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.03f, 0.03f, 0.03f);
        camera.fieldOfView = 45f;
        camera.nearClipPlane = 0.01f;
        camera.farClipPlane = 50f;
        cameraObject.transform.position = new Vector3(5f, -8f, 4f);
        cameraObject.transform.LookAt(Vector3.zero);

        GameObject lightObject = new GameObject("DrogozExplosionPreviewLight");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.intensity = 5f;
        light.color = new Color(0.7f, 1f, 0.15f);
        lightObject.transform.position = Vector3.zero;

        const int size = 512;
        RenderTexture target = new RenderTexture(size, size, 24);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        Texture2D image = new Texture2D(size, size, TextureFormat.RGBA32, false);
        image.ReadPixels(new Rect(0f, 0f, size, size), 0, 0);
        image.Apply();
        string output = @"C:\Personal\projects\DrogozSurvivor\Assets\Previews\drogoz_explosion_preview.png";
        File.WriteAllBytes(output, image.EncodeToPNG());
        Debug.Log("DROGOZ_EXPLOSION_PREVIEW " + output);

        camera.targetTexture = null;
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(instance);
        UnityEngine.Object.DestroyImmediate(cameraObject);
        UnityEngine.Object.DestroyImmediate(lightObject);
        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(image);
    }

    [MenuItem("Drogoz/Render Portrait")]
    public static void RenderPortrait()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPrefabPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.transform.position = Vector3.zero;
        Animator animator = instance.GetComponentInChildren<Animator>();
        if (animator)
        {
            animator.Rebind();
            animator.Update(0f);
            animator.enabled = false;
        }

        GameObject cameraObject = new GameObject("DrogozPortraitCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.06f, 0.05f, 0.045f, 1f);
        camera.fieldOfView = 35f;
        camera.nearClipPlane = 0.01f;
        camera.farClipPlane = 10f;
        cameraObject.transform.position = new Vector3(-0.05f, -1.8f, 1.25f);
        cameraObject.transform.LookAt(new Vector3(-0.08f, -0.55f, 1.05f));

        GameObject keyObject = new GameObject("DrogozPortraitKey");
        Light key = keyObject.AddComponent<Light>();
        key.type = LightType.Directional;
        key.intensity = 1.6f;
        key.color = new Color(1f, 0.88f, 0.8f);
        keyObject.transform.rotation = Quaternion.LookRotation(new Vector3(-0.4f, 0.6f, -1f));

        GameObject fillObject = new GameObject("DrogozPortraitFill");
        Light fill = fillObject.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.8f;
        fill.color = new Color(0.6f, 0.75f, 1f);
        fillObject.transform.rotation = Quaternion.LookRotation(new Vector3(0.7f, 0.2f, 0.5f));

        const int size = 512;
        RenderTexture target = new RenderTexture(size, size, 24);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        Texture2D image = new Texture2D(size, size, TextureFormat.RGBA32, false);
        image.ReadPixels(new Rect(0f, 0f, size, size), 0, 0);
        image.Apply();
        File.WriteAllBytes(PortraitTexturePath, image.EncodeToPNG());
        AssetDatabase.ImportAsset(PortraitTexturePath, ImportAssetOptions.ForceUpdate);
        Debug.Log("DROGOZ_PORTRAIT " + PortraitTexturePath);

        camera.targetTexture = null;
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(instance);
        UnityEngine.Object.DestroyImmediate(cameraObject);
        UnityEngine.Object.DestroyImmediate(keyObject);
        UnityEngine.Object.DestroyImmediate(fillObject);
        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(image);
    }

    [MenuItem("Drogoz/Render Fire Spit Preview")]
    public static void RenderFireSpitPreview()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FireSpitPrefabPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.transform.position = Vector3.zero;

        GameObject cameraObject = new GameObject("DrogozFireSpitPreviewCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.04f, 0.04f, 0.04f);
        camera.fieldOfView = 35f;
        camera.nearClipPlane = 0.01f;
        camera.farClipPlane = 20f;
        cameraObject.transform.position = new Vector3(0.8f, -1.2f, 0.7f);
        cameraObject.transform.LookAt(Vector3.zero);

        GameObject lightObject = new GameObject("DrogozFireSpitPreviewLight");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.5f;
        lightObject.transform.rotation = Quaternion.LookRotation(new Vector3(-0.3f, 0.5f, -1f));

        const int size = 512;
        RenderTexture target = new RenderTexture(size, size, 24);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        Texture2D image = new Texture2D(size, size, TextureFormat.RGBA32, false);
        image.ReadPixels(new Rect(0f, 0f, size, size), 0, 0);
        image.Apply();
        string output = @"C:\Personal\projects\DrogozSurvivor\Assets\Previews\drogoz_firespit_preview.png";
        File.WriteAllBytes(output, image.EncodeToPNG());
        Debug.Log("DROGOZ_FIRESPIT_PREVIEW " + output);

        camera.targetTexture = null;
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(instance);
        UnityEngine.Object.DestroyImmediate(cameraObject);
        UnityEngine.Object.DestroyImmediate(lightObject);
        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(image);
    }

    [MenuItem("Drogoz/Render Preview")]
    public static void RenderPreview()
    {
        Directory.CreateDirectory(@"C:\Personal\projects\DrogozSurvivor\Assets\Previews");
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
            UnityEditor.SceneManagement.NewSceneMode.Single);

        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPrefabPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.transform.position = Vector3.zero;
        Animator animator = instance.GetComponentInChildren<Animator>();
        if (animator)
        {
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            animator.Rebind();
            for (int i = 0; i < animator.layerCount; i++)
            {
                if (animator.GetLayerName(i) == "Aim")
                    animator.SetLayerWeight(i, 0f);
            }
            animator.Play("Idle", 0, 0.2f);
            animator.Update(0f);
        }

        Bounds modelBounds = new Bounds(instance.transform.position, Vector3.zero);
        SkinnedMeshRenderer[] modelRenderers = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (SkinnedMeshRenderer renderer in modelRenderers)
            modelBounds.Encapsulate(renderer.bounds);
        Debug.Log("DROGOZ_PREVIEW_BOUNDS center=" + modelBounds.center + " size=" + modelBounds.size);
        Debug.Log("DROGOZ_PREVIEW_SCALE local=" + instance.transform.localScale + " lossy=" + instance.transform.lossyScale);
        foreach (Transform child in instance.GetComponentsInChildren<Transform>(true))
        {
            if (child == instance.transform || child.name == "skl_pc_drogoz_skin00a_3p" || child.name == "root")
                Debug.Log("DROGOZ_PREVIEW_TRANSFORM " + child.name + " local=" + child.localScale + " lossy=" + child.lossyScale);
        }

        GameObject cameraObject = new GameObject("DrogozPreviewCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.06f, 0.06f, 0.06f);
        camera.fieldOfView = 35f;
        camera.nearClipPlane = 0.05f;
        camera.farClipPlane = 1000f;
        float frameSize = Mathf.Max(modelBounds.size.x, modelBounds.size.y);
        float cameraDistance = frameSize / (2f * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad)) * 1.25f;
        Vector3 viewDirection = new Vector3(0.75f, 0.2f, 1.4f).normalized;
        cameraObject.transform.position = modelBounds.center + viewDirection * cameraDistance;
        cameraObject.transform.LookAt(modelBounds.center);

        GameObject keyObject = new GameObject("DrogozPreviewKey");
        Light key = keyObject.AddComponent<Light>();
        key.type = LightType.Directional;
        key.intensity = 1.4f;
        key.color = new Color(1f, 0.88f, 0.8f);
        keyObject.transform.rotation = Quaternion.LookRotation(
            new Vector3(-0.4f, 0.6f, -1f));

        GameObject fillObject = new GameObject("DrogozPreviewFill");
        Light fill = fillObject.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.7f;
        fill.color = new Color(0.6f, 0.75f, 1f);
        fillObject.transform.rotation = Quaternion.LookRotation(
            new Vector3(0.7f, 0.2f, 0.5f));

        const int size = 900;
        RenderTexture target = new RenderTexture(size, size, 24);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        Texture2D image = new Texture2D(size, size, TextureFormat.RGBA32, false);
        image.ReadPixels(new Rect(0f, 0f, size, size), 0, 0);
        image.Apply();
        string output = @"C:\Personal\projects\DrogozSurvivor\Assets\Previews\drogoz_unity_preview.png";
        File.WriteAllBytes(output, image.EncodeToPNG());
        Debug.Log("DROGOZ_UNITY_PREVIEW " + output);

        camera.targetTexture = null;
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(instance);
        UnityEngine.Object.DestroyImmediate(cameraObject);
        UnityEngine.Object.DestroyImmediate(keyObject);
        UnityEngine.Object.DestroyImmediate(fillObject);
        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(image);
    }

    struct ClipState
    {
        public string StateName;
        public string ClipName;
        public float ExitTime;
        public float ExitDuration;

        public ClipState(string stateName, string clipName, float exitTime = 0.9f, float exitDuration = 0.05f)
        {
            StateName = stateName;
            ClipName = clipName;
            ExitTime = exitTime;
            ExitDuration = exitDuration;
        }
    }
}
