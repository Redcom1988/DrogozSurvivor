// BuildDrogozThrust.cs
//
// Builds the Drogoz thruster flame FX as a prefab.
//
// Menu: Tools > Drogoz > Build Thrust FX
//
// Why a script and not a hand-written prefab: a prefab is YAML full of file IDs
// and GUIDs. One wrong number gives a pink or empty prefab. This builds the
// objects with the real Unity API instead, so it cannot be malformed.
//
// Output:
//   Assets/DrogozAssets/fxDrogozThrust.prefab
//   Assets/DrogozAssets/matDrogozThrust.mat
//   Assets/DrogozAssets/matDrogozThrustSmoke.mat
//
// Where the numbers come from:
//   The flame material in Paladins is fx_drogoz/mat_drogozwings_a.
//   It is BLEND_Translucent, opacity = t_drogoxwing_a, and it drives
//   flamecolor1 = (24, 6, 0.75), flamecolor2 = (6, 0.6, 0.025).
//   Those are HDR colours, so they are scaled down here for a built-in
//   pipeline without bloom. Tweak Hot and Cool below if it looks wrong.
//
// Emitter bones on the rig (6 total):
//   l_wingfx_01_bn  l_wingfx_02_bn  l_wingfx_03_bn
//   r_wingfx_01_bn  r_wingfx_02_bn  r_wingfx_03_bn
// Spawn one instance of this prefab per bone, and align the prefab +Z with
// the bone +Z (the flame points along the bone).

using System.IO;
using UnityEditor;
using UnityEngine;

public static class BuildDrogozThrust
{
    const string AssetsRoot  = "Assets/DrogozAssets";
    const string TextureDir  = AssetsRoot + "/Textures";
    const string PrefabPath  = AssetsRoot + "/fxDrogozThrust.prefab";
    const string BundleName  = "drogozassetbundle";
    const string FlameMatPath = AssetsRoot + "/matDrogozThrust.mat";
    const string SmokeMatPath = AssetsRoot + "/matDrogozThrustSmoke.mat";

    const string FlameTexture = TextureDir + "/drogoz_thruster_flame.png";
    const string SmokeTexture = TextureDir + "/drogoz_smoke.png";

    // Game colours are (24, 6, 0.75) and (6, 0.6, 0.025).
    // Divided by about 4 so a built-in pipeline shows orange, not white.
    static readonly Color Hot  = new Color(6.0f, 1.5f, 0.19f, 0.75f);
    static readonly Color Cool = new Color(1.5f, 0.15f, 0.02f, 0.75f);

    [MenuItem("Tools/Drogoz/Build Thrust FX")]
    public static void Build()
    {
        if (!File.Exists(FlameTexture))
        {
            Debug.LogError("[Drogoz] Missing flame texture: " + FlameTexture);
            return;
        }

        EnsureFolder(AssetsRoot);
        EnsureFolder(TextureDir);

        ConfigureTexture(FlameTexture);
        if (File.Exists(SmokeTexture)) ConfigureTexture(SmokeTexture);

        Material flameMat = BuildMaterial(FlameMatPath, FlameTexture, additive: true);
        Material smokeMat = File.Exists(SmokeTexture)
            ? BuildMaterial(SmokeMatPath, SmokeTexture, additive: false)
            : null;

        GameObject root = new GameObject("fxDrogozThrust");

        ParticleSystem flame = AddParticles(root.transform, "ThrustFlame", flameMat);
        SetupFlame(flame);

        if (smokeMat != null)
        {
            ParticleSystem smoke = AddParticles(root.transform, "ThrustSmoke", smokeMat);
            SetupSmoke(smoke);
        }

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        SetBundleName(PrefabPath);
        SetBundleName(FlameMatPath);
        SetBundleName(SmokeMatPath);
        SetBundleName(FlameTexture);
        SetBundleName(SmokeTexture);
        AssetDatabase.SaveAssets();

        Debug.Log("[Drogoz] Built " + PrefabPath);
        Debug.Log("[Drogoz] Spawn it on: l_wingfx_01_bn, l_wingfx_02_bn, l_wingfx_03_bn, " +
                  "r_wingfx_01_bn, r_wingfx_02_bn, r_wingfx_03_bn");
    }

    [MenuItem("Tools/Drogoz/Build Thrust Bundle")]
    public static void BuildBundle()
    {
        Build();
        Directory.CreateDirectory("AssetBundles");
        BuildPipeline.BuildAssetBundles("AssetBundles", BuildAssetBundleOptions.None,
            BuildTarget.StandaloneWindows64);
        Debug.Log("[Drogoz] Built AssetBundles/drogozassetbundle");
    }

    [MenuItem("Tools/Drogoz/Verify Thrust Bundle")]
    public static void VerifyBundle()
    {
        string path = Path.GetFullPath("AssetBundles/drogozassetbundle");
        AssetBundle bundle = AssetBundle.LoadFromFile(path);
        if (bundle == null)
        {
            Debug.LogError("[Drogoz] Could not open " + path);
            return;
        }

        GameObject prefab = bundle.LoadAsset<GameObject>("fxDrogozThrust");
        GameObject terrormorph = bundle.LoadAsset<GameObject>("mdlDrogozTerrormorph");
        Debug.Log("[Drogoz] Bundle thruster prefab: " + (prefab != null));
        Debug.Log("[Drogoz] Bundle Terrormorph prefab: " + (terrormorph != null));
        Debug.Log("[Drogoz] Bundle assets: " + string.Join(", ", bundle.GetAllAssetNames()));
        bundle.Unload(true);
    }

    // ---------------------------------------------------------------- flame

    static void SetupFlame(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = 1f;
        main.loop = true;
        main.prewarm = true;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.20f, 0.32f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.4f, 3.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.45f, 0.75f);
        main.startColor = new ParticleSystem.MinMaxGradient(Hot, Cool);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.maxParticles = 188;
        main.gravityModifier = 0f;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 52.5f;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 11f;
        shape.radius = 0.03f;
        shape.radiusThickness = 1f;

        // grow fast, then shrink to nothing
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.35f),
            new Keyframe(0.18f, 1.0f),
            new Keyframe(1f, 0.0f)));

        var color = ps.colorOverLifetime;
        color.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[]
            {
                new GradientColorKey(Hot, 0f),
                new GradientColorKey(Cool, 0.55f),
                new GradientColorKey(new Color(0.15f, 0.02f, 0f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0.65f, 0.08f),
                new GradientAlphaKey(0.65f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            });
        color.color = new ParticleSystem.MinMaxGradient(grad);

        // the sheet has 4 flames in a 2x2 grid
        var sheet = ps.textureSheetAnimation;
        sheet.enabled = true;
        sheet.numTilesX = 2;
        sheet.numTilesY = 2;
        sheet.animation = ParticleSystemAnimationType.WholeSheet;
        sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f,
            AnimationCurve.Linear(0f, 0f, 1f, 1f));
        sheet.cycleCount = 1;
        sheet.startFrame = new ParticleSystem.MinMaxCurve(0f, 3f);

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.15f;
        noise.frequency = 1.5f;
        noise.scrollSpeed = 0.4f;
    }

    // ---------------------------------------------------------------- smoke

    static void SetupSmoke(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = 1f;
        main.loop = true;
        main.prewarm = true;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 2.0f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.30f, 0.55f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.25f, 0.22f, 0.20f, 0.35f),
            new Color(0.10f, 0.09f, 0.08f, 0.25f));
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 90;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 16.5f;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 18f;
        shape.radius = 0.05f;

        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.5f),
            new Keyframe(1f, 2.2f)));

        var color = ps.colorOverLifetime;
        color.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0.6f, 0.15f),
                new GradientAlphaKey(0f, 1f)
            });
        color.color = new ParticleSystem.MinMaxGradient(grad);
    }

    // ---------------------------------------------------------------- parts

    static ParticleSystem AddParticles(Transform parent, string name, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = mat;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.sortingFudge = 5f;
        return ps;
    }

    static void ConfigureTexture(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Default;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.alphaIsTransparency = true;
        importer.sRGBTexture = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();
    }

    static Material BuildMaterial(string path, string texturePath, bool additive)
    {
        Shader shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Legacy Shaders/Particles/Additive");
        if (shader == null)
        {
            Debug.LogError("[Drogoz] No particle shader found. Set the material by hand.");
            shader = Shader.Find("Standard");
        }

        var mat = new Material(shader) { name = Path.GetFileNameWithoutExtension(path) };
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (tex != null) mat.SetTexture("_MainTex", tex);

        // _Mode on Particles/Standard Unlit: 2 = Fade, 4 = Additive
        mat.SetFloat("_Mode", additive ? 4f : 2f);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend",
            additive ? (int)UnityEngine.Rendering.BlendMode.One
                     : (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        mat.SetColor("_Color", Color.white);

        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static void SetBundleName(string path)
    {
        if (!File.Exists(path))
            return;
        AssetImporter importer = AssetImporter.GetAtPath(path);
        if (importer == null)
            return;
        importer.assetBundleName = BundleName;
        importer.SaveAndReimport();
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string leaf = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }
}
