using System.IO;
using UnityEditor;
using UnityEngine;

public static class BuildVoicelinesAndSkin01B
{
    const string BundleName = "drogozassetbundle";
    const string AudioFolder = "Assets/DrogozAssets/Audio/Voicelines";
    const string Skin01BFolder = "Assets/DrogozAssets/Skin01B";
    const string Skin01BMatFolder = "Assets/DrogozAssets/Skin01B/Materials";

    [MenuItem("Drogoz/Build voicelines + Skin01B bundle")]
    public static void Build()
    {
        Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), AudioFolder));

        CopyWav("ultvoiceline_default.wav");
        CopyWav("ultvoiceline_terrormorph.wav");

        AssetDatabase.Refresh();

        SetupAudio("ultvoiceline_default.wav");
        SetupAudio("ultvoiceline_terrormorph.wav");

        SetBundleIfExists(Skin01BMatFolder + "/matDrogozTerrormorphSkin01BBody.mat");
        SetBundleIfExists(Skin01BMatFolder + "/matDrogozTerrormorphSkin01BHead.mat");
        SetBundleIfExists(Skin01BFolder + "/t_pc_drogoz_id1_skin01b_diff.png");
        SetBundleIfExists(Skin01BFolder + "/t_pc_drogoz_id1_skin01b_spc.png");
        SetBundleIfExists(Skin01BFolder + "/t_pc_drogoz_id2_skin01b_diff.png");
        SetBundleIfExists(Skin01BFolder + "/t_pc_drogoz_id2_skin01b_spc.png");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "AssetBundles"));
        BuildPipeline.BuildAssetBundles("AssetBundles", BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows64);
        Debug.Log("[Drogoz] Built voicelines + Skin01B into AssetBundles/" + BundleName);
    }

    static void CopyWav(string fileName)
    {
        string src = Path.Combine(@"C:\Personal\projects\DrogozSurvivor\DrogozSurvivorWWISE\Originals\SFX", fileName);
        string dst = Path.Combine(Directory.GetCurrentDirectory(), AudioFolder, fileName);
        if (File.Exists(src))
        {
            File.Copy(src, dst, true);
            Debug.Log("[Drogoz] Copied " + src + " -> " + dst);
        }
        else
        {
            Debug.LogWarning("[Drogoz] Missing wav: " + src);
        }
    }

    static void SetupAudio(string fileName)
    {
        string assetPath = AudioFolder + "/" + fileName;
        AudioImporter importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;
        if (importer == null)
        {
            Debug.LogWarning("[Drogoz] No AudioImporter for " + assetPath);
            return;
        }
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        settings.loadType = AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = AudioCompressionFormat.Vorbis;
        settings.quality = 0.7f;
        importer.defaultSampleSettings = settings;
        importer.assetBundleName = BundleName;
        importer.SaveAndReimport();
        Debug.Log("[Drogoz] Labeled audio " + assetPath);
    }

    static void SetBundleIfExists(string assetPath)
    {
        AssetImporter importer = AssetImporter.GetAtPath(assetPath);
        if (importer == null)
        {
            Debug.LogWarning("[Drogoz] Missing asset for bundle label: " + assetPath);
            return;
        }
        if (importer.assetBundleName != BundleName)
        {
            importer.assetBundleName = BundleName;
            importer.SaveAndReimport();
        }
        Debug.Log("[Drogoz] Labeled " + assetPath);
    }
}
