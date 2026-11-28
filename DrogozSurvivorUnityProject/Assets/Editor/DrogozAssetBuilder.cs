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
    const string WeaponFbxPath = AssetsFolder + "/drogoz_weapon.fbx";
    const string ControllerPath = AssetsFolder + "/animDrogoz.controller";
    const string IdleClipPath = AssetsFolder + "/clipDrogozIdle.anim";
    const string MaterialPath = AssetsFolder + "/matDrogozPlaceholder.mat";
    const string BodyMaterialPath = AssetsFolder + "/matDrogozBody.mat";
    const string HeadMaterialPath = AssetsFolder + "/matDrogozHead.mat";
    const string WeaponMaterialPath = AssetsFolder + "/matDrogozWeapon.mat";
    const string BodyTexturePath = AssetsFolder + "/Textures/drogoz_body.png";
    const string HeadTexturePath = AssetsFolder + "/Textures/drogoz_head.png";
    const string WeaponTexturePath = AssetsFolder + "/Textures/drogoz_weapon.png";
    const string BodyNormalPath = AssetsFolder + "/Textures/drogoz_body_normal.png";
    const string HeadNormalPath = AssetsFolder + "/Textures/drogoz_head_normal.png";
    const string WeaponNormalPath = AssetsFolder + "/Textures/drogoz_weapon_normal.png";
    const string FireSpitFbxPath = AssetsFolder + "/drogoz_firespit.fbx";
    const string FireSpitTexturePath = AssetsFolder + "/Textures/drogoz_firespit.png";
    const string FireSpitBlobTexturePath = AssetsFolder + "/Textures/drogoz_firespit_blob.png";
    const string FireSpitMaterialPath = AssetsFolder + "/matDrogozFireSpit.mat";
    const string FireSpitPrefabPath = AssetsFolder + "/mdlDrogozFireSpit.prefab";
    const string FireSpitExplosionMaterialPath = AssetsFolder + "/matDrogozFireSpitExplosion.mat";
    const string FireSpitExplosionFlashMaterialPath = AssetsFolder + "/matDrogozFireSpitExplosionFlash.mat";
    const string FireSpitExplosionPrefabPath = AssetsFolder + "/fxDrogozFireSpitExplosion.prefab";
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
    const string PortraitTexturePath = AssetsFolder + "/Textures/drogoz_portrait.png";
    const string ModelPrefabPath = AssetsFolder + "/mdlDrogoz.prefab";
    const string DisplayPrefabPath = AssetsFolder + "/DrogozDisplay.prefab";
    const string WeaponPrefabPath = AssetsFolder + "/mdlDrogozWeapon.prefab";
    const string BundleOutput = "AssetBundles";
    const string BundleName = "drogozassetbundle";

    [MenuItem("Drogoz/Build Asset Bundle")]
    public static void BuildAssetBundle()
    {
        Directory.CreateDirectory(AssetsFolder);
        Directory.CreateDirectory(BundleOutput);
        AssetDatabase.Refresh();

        ModelImporter importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
        if (importer == null)
            throw new InvalidOperationException("Drogoz FBX was not imported: " + FbxPath);

        importer.animationType = ModelImporterAnimationType.Generic;
        importer.importAnimation = true;
        importer.importCameras = false;
        importer.importLights = false;
        importer.optimizeGameObjects = false;
        importer.animationCompression = ModelImporterAnimationCompression.KeyframeReduction;
        importer.animationWrapMode = WrapMode.Loop;
        importer.isReadable = false;
        importer.bakeAxisConversion = false;
        importer.SaveAndReimport();
        AssetDatabase.Refresh();

        ModelImporter weaponImporter = AssetImporter.GetAtPath(WeaponFbxPath) as ModelImporter;
        if (weaponImporter == null)
            throw new InvalidOperationException("Drogoz weapon FBX was not imported: " + WeaponFbxPath);
        weaponImporter.animationType = ModelImporterAnimationType.Generic;
        weaponImporter.importAnimation = false;
        weaponImporter.importCameras = false;
        weaponImporter.importLights = false;
        weaponImporter.optimizeGameObjects = false;
        weaponImporter.isReadable = false;
        weaponImporter.SaveAndReimport();
        AssetDatabase.Refresh();

        AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(FbxPath)
            .OfType<AnimationClip>()
            .Where(clip => !clip.name.StartsWith("__preview__"))
            .ToArray();
        Debug.Log("DROGOZ_CLIPS " + clips.Length);
        foreach (AnimationClip clip in clips)
        {
            Debug.Log("DROGOZ_CLIP " + clip.name);
            if (IsLocomotionClip(clip.name))
            {
                clip.wrapMode = WrapMode.Loop;
                EditorUtility.SetDirty(clip);
            }
        }

        ConfigureTexture(BodyTexturePath, false);
        ConfigureTexture(HeadTexturePath, false);
        ConfigureTexture(WeaponTexturePath, false);
        ConfigureTexture(BodyNormalPath, true);
        ConfigureTexture(HeadNormalPath, true);
        ConfigureTexture(WeaponNormalPath, true);
        ConfigureTexture(FireSpitTexturePath, false);
        ConfigureTexture(FireSpitBlobTexturePath, false);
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
        ConfigureTexture(PortraitTexturePath, false);
        string[] audioPaths = Directory.GetFiles(AudioFolder, "drogoz_*.ogg")
            .Select(path => path.Replace('\\', '/'))
            .ToArray();
        for (int i = 0; i < audioPaths.Length; i++)
            ConfigureAudioClip(audioPaths[i]);

        Material bodyMaterial = CreateMaterial(BodyMaterialPath, "matDrogozBody",
            BodyTexturePath, BodyNormalPath, 0.15f);
        Material headMaterial = CreateMaterial(HeadMaterialPath, "matDrogozHead",
            HeadTexturePath, HeadNormalPath, 0.2f);
        Material weaponMaterial = CreateMaterial(WeaponMaterialPath, "matDrogozWeapon",
            WeaponTexturePath, WeaponNormalPath, 0.2f);
        ConfigureCharacterMaterial(bodyMaterial, BodyTexturePath, 1.2f, 0.1f);
        ConfigureCharacterMaterial(headMaterial, HeadTexturePath, 1.18f, 0.08f);
        ConfigureCharacterMaterial(weaponMaterial, WeaponTexturePath, 1.12f, 0.06f);
        Material fireSpitMaterial = CreateBlobMaterial(FireSpitMaterialPath, "matDrogozFireSpit",
            FireSpitBlobTexturePath);
        Material explosionMaterial = CreateParticleMaterial(FireSpitExplosionMaterialPath,
            "matDrogozFireSpitExplosion", FireSpitBlobTexturePath);
        Material explosionFlashMaterial = CreateExplosionFlashMaterial(FireSpitExplosionFlashMaterialPath,
            "matDrogozFireSpitExplosionFlash");
        Material rocketMaterial = CreateMaterial(RocketMaterialPath, "matDrogozRocket",
            RocketTexturePath, RocketNormalPath, 0.4f);

        AnimationClip idleClip = CreateIdleClip();
        AnimatorController controller = CreateController(clips, idleClip);
        GameObject weaponPrefab = CreateWeaponPrefab(weaponMaterial);
        GameObject modelPrefab = CreateModelPrefab(controller, bodyMaterial, headMaterial, weaponMaterial, weaponPrefab);
        CreateDisplayPrefab(modelPrefab);
        GameObject fireSpitPrefab = CreateFireSpitPrefab(fireSpitMaterial);
        GameObject explosionPrefab = CreateFireSpitExplosionPrefab(explosionMaterial, explosionFlashMaterial);
        GameObject impactPrefab = CreateFireSpitImpactPrefab();
        GameObject rocketPrefab = CreateRocketPrefab(rocketMaterial);

        SetBundleName(FbxPath, BundleName);
        SetBundleName(WeaponFbxPath, BundleName);
        SetBundleName(ModelPrefabPath, BundleName);
        SetBundleName(DisplayPrefabPath, BundleName);
        SetBundleName(WeaponPrefabPath, BundleName);
        SetBundleName(ControllerPath, BundleName);
        SetBundleName(MaterialPath, "");
        SetBundleName(BodyMaterialPath, BundleName);
        SetBundleName(HeadMaterialPath, BundleName);
        SetBundleName(WeaponMaterialPath, BundleName);
        SetBundleName(BodyTexturePath, BundleName);
        SetBundleName(HeadTexturePath, BundleName);
        SetBundleName(WeaponTexturePath, BundleName);
        SetBundleName(BodyNormalPath, BundleName);
        SetBundleName(HeadNormalPath, BundleName);
        SetBundleName(WeaponNormalPath, BundleName);
        SetBundleName(FireSpitFbxPath, BundleName);
        SetBundleName(FireSpitTexturePath, BundleName);
        SetBundleName(FireSpitBlobTexturePath, BundleName);
        SetBundleName(FireSpitMaterialPath, BundleName);
        SetBundleName(FireSpitPrefabPath, BundleName);
        SetBundleName(FireSpitExplosionMaterialPath, BundleName);
        SetBundleName(FireSpitExplosionFlashMaterialPath, BundleName);
        SetBundleName(FireSpitExplosionPrefabPath, BundleName);
        SetBundleName(FireSpitImpactPrefabPath, BundleName);

        for (int i = 0; i < audioPaths.Length; i++)
            SetBundleName(audioPaths[i], BundleName);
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
        SetBundleName(PortraitTexturePath, BundleName);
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

    static bool IsLocomotionClip(string clipName)
    {
        string name = clipName.ToLowerInvariant();
        return name.Contains("idle_com") ||
            name.Contains("run_com_") ||
            name.Contains("jump_com_") ||
            name.Contains("booster_idle") ||
            name.Contains("booster_run_") ||
            name.Contains("ability_03_loop");
    }

    static void ConfigureTexture(string path, bool normalMap)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            throw new InvalidOperationException("Texture was not imported: " + path);
        importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = !normalMap;
        importer.mipmapEnabled = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    static void ConfigureAudioClip(string path)
    {
        AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
        if (importer == null)
            throw new InvalidOperationException("Audio clip was not imported: " + path);
        importer.forceToMono = false;
        importer.preloadAudioData = true;
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        settings.loadType = AudioClipLoadType.CompressedInMemory;
        settings.compressionFormat = AudioCompressionFormat.Vorbis;
        settings.quality = 0.7f;
        importer.defaultSampleSettings = settings;
        importer.SaveAndReimport();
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
        material.SetColor("_Color", Color.white);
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
        material.SetColor("_Color", new Color(0.72f, 1f, 0.12f, 0.9f));
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(1f, 0.9f, 0.15f, 1f));
        EditorUtility.SetDirty(material);
        return material;
    }

    static GameObject CreateFireSpitExplosionPrefab(Material material, Material flashMaterial)
    {
        GameObject root = new GameObject("fxDrogozFireSpitExplosion");
        ConfigureExplosionParticles(root, material, false);
        GameObject smoke = new GameObject("Smoke");
        smoke.transform.SetParent(root.transform, false);
        ConfigureExplosionParticles(smoke, material, true);

        GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flash.name = "Flash";
        flash.transform.SetParent(root.transform, false);
        flash.transform.localScale = Vector3.one * 0.4f;
        Collider collider = flash.GetComponent<Collider>();
        if (collider)
            UnityEngine.Object.DestroyImmediate(collider);
        flash.GetComponent<MeshRenderer>().sharedMaterial = flashMaterial;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, FireSpitExplosionPrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    static GameObject CreateFireSpitImpactPrefab()
    {
        GameObject root = new GameObject("fxDrogozFireSpitImpact");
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
            new ParticleSystem.MinMaxGradient(new Color(0.08f, 0.18f, 0.02f, 0.8f),
                new Color(0.25f, 0.45f, 0.04f, 0.6f)) :
            new ParticleSystem.MinMaxGradient(new Color(1f, 0.9f, 0.2f, 1f),
                new Color(0.65f, 1f, 0.15f, 1f));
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
                new GradientAlphaKey(smoke ? 0.7f : 1f, 0f),
                new GradientAlphaKey(smoke ? 0.45f : 0.85f, 0.25f),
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

    static AnimationClip CreateIdleClip()
    {
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(IdleClipPath) != null)
            AssetDatabase.DeleteAsset(IdleClipPath);

        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (!source)
            throw new InvalidOperationException("Could not load the Drogoz FBX for the idle clip.");
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator)
        {
            animator.enabled = false;
            animator.runtimeAnimatorController = null;
        }

        SkinnedMeshRenderer renderer = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true)
            .FirstOrDefault(candidate => candidate.bones != null && candidate.bones.Length > 0 &&
                candidate.sharedMesh != null && candidate.sharedMesh.bindposes != null &&
                candidate.sharedMesh.bindposes.Length == candidate.bones.Length);
        if (!renderer)
            throw new InvalidOperationException("Could not find bind poses for the Drogoz idle clip.");

        Transform[] bones = renderer.bones;
        Matrix4x4[] bindWorld = new Matrix4x4[bones.Length];
        var index = new Dictionary<Transform, int>();
        for (int i = 0; i < bones.Length; i++)
        {
            if (bones[i])
                index[bones[i]] = i;
            bindWorld[i] = renderer.transform.localToWorldMatrix * renderer.sharedMesh.bindposes[i].inverse;
        }

        AnimationClip clip = new AnimationClip { name = "DrogozIdle", frameRate = 30f, wrapMode = WrapMode.Loop };
        for (int i = 0; i < bones.Length; i++)
        {
            Transform bone = bones[i];
            if (!bone)
                continue;
            Matrix4x4 local = bindWorld[i];
            if (bone.parent && index.TryGetValue(bone.parent, out int parentIndex))
                local = bindWorld[parentIndex].inverse * bindWorld[i];
            Vector3 position = local.GetColumn(3);
            Quaternion rotation = local.rotation;
            rotation.Normalize();
            if (rotation.w < 0f)
                rotation = new Quaternion(-rotation.x, -rotation.y, -rotation.z, -rotation.w);
            string path = AnimationUtility.CalculateTransformPath(bone, instance.transform);
            if (string.IsNullOrEmpty(path))
                continue;
            clip.SetCurve(path, typeof(Transform), "localPosition.x", AnimationCurve.Constant(0f, 1f, position.x));
            clip.SetCurve(path, typeof(Transform), "localPosition.y", AnimationCurve.Constant(0f, 1f, position.y));
            clip.SetCurve(path, typeof(Transform), "localPosition.z", AnimationCurve.Constant(0f, 1f, position.z));
            clip.SetCurve(path, typeof(Transform), "localRotation.x", AnimationCurve.Constant(0f, 1f, rotation.x));
            clip.SetCurve(path, typeof(Transform), "localRotation.y", AnimationCurve.Constant(0f, 1f, rotation.y));
            clip.SetCurve(path, typeof(Transform), "localRotation.z", AnimationCurve.Constant(0f, 1f, rotation.z));
            clip.SetCurve(path, typeof(Transform), "localRotation.w", AnimationCurve.Constant(0f, 1f, rotation.w));
        }
        AssetDatabase.CreateAsset(clip, IdleClipPath);
        UnityEngine.Object.DestroyImmediate(instance);
        Debug.Log("DROGOZ_IDLE_CLIP " + IdleClipPath + " bones=" + bones.Length);
        return clip;
    }

    static AnimatorController CreateController(AnimationClip[] clips, AnimationClip idleClip)
    {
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
        AddFloat(controller, "Fire.playbackRate", 1f);
        AddFloat(controller, "Reload.playbackRate", 1f);
        AddFloat(controller, "Emote.playbackRate", 1f);
        AddFloat(controller, "RocketJump", 0f);

        AnimatorControllerLayer baseLayer = controller.layers[0];
        baseLayer.name = "Base";
        baseLayer.defaultWeight = 1f;
        controller.layers[0] = baseLayer;
        AnimatorStateMachine baseMachine = baseLayer.stateMachine;
        baseMachine.name = "DrogozLocomotion";

        AnimatorState idle = baseMachine.AddState("Idle");
        idle.motion = idleClip;
        AnimatorState run = baseMachine.AddState("Run");
        run.tag = "Run";
        run.motion = CreateRunBlendTree(controller, clips, idleClip);
        AnimatorState jump = baseMachine.AddState("Jump");
        jump.motion = FindClip(clips, "jump_com_upstate");
        AnimatorState fall = baseMachine.AddState("Fall");
        fall.motion = FindClip(clips, "jump_com_downstate");
        AnimatorState fly = baseMachine.AddState("BoosterFlight");
        fly.motion = CreateDirectionalBlendTree(controller, clips, "DrogozBoosterBlend",
            FindClip(clips, "booster_idle"), "booster_run_", 1.6f, 0.9f);
        baseMachine.defaultState = idle;

        AddBoolTransition(idle, run, "Moving", true);
        AddBoolTransition(run, idle, "Moving", false);
        AddAirTransition(idle, jump, fall);
        AddAirTransition(run, jump, fall);
        AddLandTransition(jump, idle, run);
        AddLandTransition(fall, idle, run);

        AddBoolTransition(jump, fly, "Boosting", true);
        AddBoolTransition(fall, fly, "Boosting", true);
        AddFlightTransition(fly, jump, true);
        AddFlightTransition(fly, fall, false);
        AddLandTransition(fly, idle, run);

        AddOverrideLayer(controller, "Gesture, Override", new[]
        {
            new ClipState("BufferEmpty", null),
            new ClipState("Fire", "fire"),
            new ClipState("Shoot", "fire"),
            new ClipState("Reload", "reload"),
            new ClipState("EnterReload", "reload"),
            new ClipState("FireSpit", "ability_02"),
            new ClipState("Salvo", "ability_04_fire")
        }, clips);

        AddOverrideLayer(controller, "FullBody, Override", new[]
        {
            new ClipState("BufferEmpty", null),
            new ClipState("Thrust", "ability_03_jetpack"),
            new ClipState("Jetpack", "ability_03_loop"),
            new ClipState("SalvoArm", "ability_04_preload"),
            new ClipState("SalvoFull", "ability_04_fire_last_round"),
            new ClipState("Death", "death"),
            new ClipState("Intro", "intro"),
            new ClipState("Stunned", "stunned")
        }, clips);

        AddOverrideLayer(controller, "AimPitch", new[]
        {
            new ClipState("Empty", null)
        }, clips);
        AddOverrideLayer(controller, "AimYaw", new[]
        {
            new ClipState("Empty", null)
        }, clips);

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }

    static void AddOverrideLayer(AnimatorController controller, string layerName, ClipState[] states, AnimationClip[] clips)
    {
        controller.AddLayer(layerName);
        int index = System.Array.FindIndex(controller.layers, item => item.name == layerName);
        if (index < 0)
            throw new InvalidOperationException("Could not create animator layer: " + layerName);
        AnimatorControllerLayer layer = controller.layers[index];
        layer.defaultWeight = 1f;
        controller.layers[index] = layer;
        AnimatorStateMachine machine = layer.stateMachine;
        machine.name = layerName;
        AnimatorState first = null;
        foreach (ClipState item in states)
        {
            AnimatorState state = machine.AddState(item.StateName);
            state.motion = string.IsNullOrEmpty(item.ClipName) ? null : FindClip(clips, item.ClipName);
            if (first == null)
                first = state;
        }
        machine.defaultState = first;
    }

    static BlendTree CreateRunBlendTree(AnimatorController controller, AnimationClip[] clips, AnimationClip idleClip)
    {
        return CreateDirectionalBlendTree(controller, clips, "DrogozRunBlend",
            idleClip, "run_com_", 1.6f, 0.9f);
    }

    static BlendTree CreateDirectionalBlendTree(AnimatorController controller, AnimationClip[] clips,
        string name, AnimationClip idleClip, string prefix, float forwardScale, float sideScale)
    {
        BlendTree tree = new BlendTree();
        tree.name = name;
        tree.blendType = BlendTreeType.SimpleDirectional2D;
        tree.blendParameter = "MoveX";
        tree.blendParameterY = "MoveY";
        tree.useAutomaticThresholds = false;
        tree.minThreshold = 0.1f;
        tree.maxThreshold = 1f;
        AddBlendMotion(tree, idleClip, 0f, 0f, 1f);
        AddBlendMotion(tree, clips, prefix + "f", 0f, 1f, forwardScale);
        AddBlendMotion(tree, clips, prefix + "b", 0f, -1f, sideScale);
        AddBlendMotion(tree, clips, prefix + "r", 1f, 0f, sideScale);
        AddBlendMotion(tree, clips, prefix + "l", -1f, 0f, sideScale);
        AddBlendMotion(tree, clips, prefix + "fr", 1f, 1f, forwardScale * 0.85f);
        AddBlendMotion(tree, clips, prefix + "fl", -1f, 1f, forwardScale * 0.85f);
        AddBlendMotion(tree, clips, prefix + "br", 1f, -1f, sideScale);
        AddBlendMotion(tree, clips, prefix + "bl", -1f, -1f, sideScale);
        AssetDatabase.AddObjectToAsset(tree, controller);
        return tree;
    }

    static void AddBlendMotion(BlendTree tree, AnimationClip[] clips, string clipName,
        float x, float y, float timeScale)
    {
        AddBlendMotion(tree, FindClip(clips, clipName), x, y, timeScale);
    }

    static void AddBlendMotion(BlendTree tree, AnimationClip clip, float x, float y, float timeScale)
    {
        if (clip == null)
            return;
        tree.AddChild(clip, new Vector2(x, y));
        ChildMotion[] motions = tree.children;
        motions[motions.Length - 1].timeScale = timeScale;
        tree.children = motions;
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

    static void AddAirTransition(AnimatorState ground, AnimatorState up, AnimatorState down)
    {
        AnimatorStateTransition upTransition = ground.AddTransition(up);
        upTransition.hasExitTime = false;
        upTransition.duration = 0.05f;
        upTransition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        upTransition.AddCondition(AnimatorConditionMode.Greater, 0.1f, "VerticalSpeed");

        AnimatorStateTransition downTransition = ground.AddTransition(down);
        downTransition.hasExitTime = false;
        downTransition.duration = 0.05f;
        downTransition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        downTransition.AddCondition(AnimatorConditionMode.Less, 0.11f, "VerticalSpeed");
    }

    static void AddFlightTransition(AnimatorState from, AnimatorState to, bool rising)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0.08f;
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Boosting");
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        transition.AddCondition(rising ? AnimatorConditionMode.Greater : AnimatorConditionMode.Less,
            rising ? 0.1f : 0.11f, "VerticalSpeed");
    }

    static void AddLandTransition(AnimatorState air, AnimatorState idle, AnimatorState run)
    {
        AnimatorStateTransition idleTransition = air.AddTransition(idle);
        idleTransition.hasExitTime = false;
        idleTransition.duration = 0.05f;
        idleTransition.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        idleTransition.AddCondition(AnimatorConditionMode.IfNot, 0f, "Moving");

        AnimatorStateTransition runTransition = air.AddTransition(run);
        runTransition.hasExitTime = false;
        runTransition.duration = 0.05f;
        runTransition.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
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

    static GameObject CreateWeaponPrefab(Material material)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(WeaponFbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load Drogoz weapon model prefab.");
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = "DrogozGun";
        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].sharedMaterial = material;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, WeaponPrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        return prefab;
    }

    static GameObject CreateModelPrefab(AnimatorController controller, Material bodyMaterial,
        Material headMaterial, Material weaponMaterial, GameObject weaponPrefab)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (source == null)
            throw new InvalidOperationException("Could not load Drogoz model prefab.");

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = "mdlDrogoz";
        foreach (SkinnedMeshRenderer renderer in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            Material material = bodyMaterial;
            if (renderer.gameObject.name == "DrogozHead")
                material = headMaterial;
            else if (renderer.gameObject.name.StartsWith("DrogozWeapon"))
                material = weaponMaterial;
            renderer.sharedMaterial = material;
            renderer.updateWhenOffscreen = true;
        }
        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator == null)
            animator = instance.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, ModelPrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        return prefab;
    }

    static GameObject CreateDisplayPrefab(GameObject modelPrefab)
    {
        // Keep the display as a bundle asset, not an active runtime GameObject.
        // This matches vanilla/RocketSurvivor and prevents CharacterModel startup updates.
        GameObject root = new GameObject("DrogozDisplay");
        GameObject model = UnityEngine.Object.Instantiate(modelPrefab, root.transform, false);
        model.name = "DrogozDisplayModel";
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;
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
            return;
        importer.assetBundleName = bundleName;
        importer.SaveAndReimport();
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
            animator.Play("Idle", 0, 0.2f);
            animator.Update(0f);
        }

        GameObject cameraObject = new GameObject("DrogozPreviewCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.06f, 0.06f, 0.06f);
        camera.fieldOfView = 35f;
        camera.nearClipPlane = 0.05f;
        camera.farClipPlane = 100f;
        cameraObject.transform.position = new Vector3(3.2f, -5.5f, 2.4f);
        cameraObject.transform.LookAt(new Vector3(0f, 0f, 0.95f));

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

        public ClipState(string stateName, string clipName)
        {
            StateName = stateName;
            ClipName = clipName;
        }
    }
}
