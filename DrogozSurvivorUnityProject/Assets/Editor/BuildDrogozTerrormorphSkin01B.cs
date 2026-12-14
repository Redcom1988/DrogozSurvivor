using System.IO;
using UnityEditor;
using UnityEngine;

// skin01b Terrormorph recolor. No own mesh. Same skl_pc_drogoz_skin01a as skin01a.
// Creates skin01b Unity materials. Material-only. Run inside Unity.
public static class BuildDrogozTerrormorphSkin01B
{
    const string AssetsFolder = "Assets/DrogozAssets";
    const string Skin01BFolder = AssetsFolder + "/Skin01B";
    const string OutFolder = AssetsFolder + "/Skin01B/Materials";

    // Extracted with UE Viewer from DROGOZ_LOBBY_ASSETS_SF.upk.
    const string Extracted =
        @"C:\Personal\projects\DrogozSurvivor\ExtractedPaladins\dreadhunter_terrormorph\DROGOZ_LOBBY_ASSETS_SF\Texture2D";

    [MenuItem("Drogoz/Build skin01b Terrormorph materials")]
    public static void Build()
    {
        Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), Skin01BFolder));
        Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), OutFolder));

        // reuse base normals. skin01b has no own _nrm.
        string id1Normal = AssetsFolder + "/Textures/drogoz_body_normal.png";
        string id2Normal = AssetsFolder + "/Textures/drogoz_head_normal.png";

        string id1Diff = CopyTex("t_pc_drogoz_id1_skin01b_diff");
        string id1Spc = CopyTex("t_pc_drogoz_id1_skin01b_spc");
        string id2Diff = CopyTex("t_pc_drogoz_id2_skin01b_diff");
        string id2Spc = CopyTex("t_pc_drogoz_id2_skin01b_spc");

        AssetDatabase.Refresh();

        Material body = CreateMat("matDrogozTerrormorphSkin01BBody", id1Diff, id1Normal, id1Spc, null);
        Material head = CreateMat("matDrogozTerrormorphSkin01BHead", id2Diff, id2Normal, id2Spc, null);
        // The skin replaces the launcher with the Maw mesh. Build a matching weapon
        // material so the weapon uses the same material setup as the body and head.
        string wepDiff = Skin01BFolder + "/t_wep_drogoz_skin01b_1p_diff.png";
        string wepSpc = Skin01BFolder + "/t_wep_drogoz_skin01b_1p_spc.png";
        string mawNormal = AssetsFolder + "/Textures/drogoz_maw_normal.png";
        Material weapon = CreateMat("matDrogozTerrormorphSkin01BWeapon", wepDiff, mawNormal, wepSpc, null);

        // Keep base glass/wings materials. Only swap id1 + id2 recolor.
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("skin01b Terrormorph materials created:\n" +
                  body + "\n" + head + "\n" + weapon);
    }

    static string CopyTex(string stem)
    {
        string src = Path.Combine(Extracted, stem + ".png");
        string rel = Skin01BFolder + "/" + stem + ".png";
        string dst = Path.Combine(Directory.GetCurrentDirectory(), rel);
        if (File.Exists(src) && !File.Exists(dst))
            File.Copy(src, dst);
        SetBundle(rel, "drogozassetbundle");
        return rel;
    }

    static Material CreateMat(string name, string diffuse, string normal, string spec, string emission)
    {
        string path = OutFolder + "/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        Material mat = existing ? existing : new Material(Shader.Find("Standard"));
        mat.name = name;
        mat.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(diffuse));
        mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normal));
        mat.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(spec));
        mat.EnableKeyword("_NORMALMAP");
        if (!existing)
            AssetDatabase.CreateAsset(mat, path);
        else
            EditorUtility.SetDirty(mat);
        SetBundle(path, "drogozassetbundle");
        return mat;
    }

    static void SetBundle(string assetPath, string bundleName)
    {
        AssetImporter importer = AssetImporter.GetAtPath(assetPath);
        if (importer == null)
            return;
        if (importer.assetBundleName == bundleName)
            return;
        importer.assetBundleName = bundleName;
        importer.SaveAndReimport();
    }
}
