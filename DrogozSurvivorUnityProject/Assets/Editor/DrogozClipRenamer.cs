using UnityEditor;
using UnityEngine;

public sealed class DrogozClipRenamer : AssetPostprocessor
{
    void OnPreprocessAnimation()
    {
        if (!assetPath.EndsWith("drogoz_paladins_master.fbx", System.StringComparison.OrdinalIgnoreCase))
            return;

        ModelImporter importer = assetImporter as ModelImporter;
        if (!importer)
            return;

        ModelImporterClipAnimation[] clips = importer.clipAnimations;
        if (clips == null || clips.Length == 0)
            clips = importer.defaultClipAnimations;
        if (clips == null)
            return;

        foreach (ModelImporterClipAnimation clip in clips)
        {
            int separator = clip.name.LastIndexOf('|');
            if (separator >= 0 && separator < clip.name.Length - 1)
                clip.name = clip.name.Substring(separator + 1);
        }
        importer.clipAnimations = clips;
    }
}
