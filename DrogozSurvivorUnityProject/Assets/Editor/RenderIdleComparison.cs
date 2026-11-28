using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class RenderIdleComparison
{
    const string FbxPath = "Assets/DrogozAssets/drogoz_paladins_master.fbx";
    const string OutputPath = "C:/Personal/projects/DrogozSurvivor/docs/measurements/unity_aim_com_cu_frame0.png";

    [MenuItem("Drogoz/Render Idle Comparison")]
    public static void Render()
    {
        AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(FbxPath)
            .OfType<AnimationClip>()
            .FirstOrDefault(candidate => !candidate.name.StartsWith("__preview__") &&
                candidate.name.EndsWith("|aim_com_cu", StringComparison.Ordinal));
        if (!clip)
            throw new InvalidOperationException("Could not find idle_com.");
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator)
        {
            animator.enabled = false;
            animator.runtimeAnimatorController = null;
        }
        clip.SampleAnimation(instance, 0f);

        GameObject cameraObject = new GameObject("DrogozIdleComparisonCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.06f, 0.06f, 0.06f);
        camera.fieldOfView = 35f;
        camera.nearClipPlane = 0.05f;
        camera.farClipPlane = 100f;
        cameraObject.transform.position = new Vector3(3.5f, 2.6f, 6f);
        cameraObject.transform.LookAt(new Vector3(0f, 0.95f, 0f));

        GameObject keyObject = new GameObject("DrogozIdleComparisonKey");
        Light key = keyObject.AddComponent<Light>();
        key.type = LightType.Directional;
        key.intensity = 1.4f;
        key.color = new Color(1f, 0.88f, 0.8f);
        keyObject.transform.rotation = Quaternion.LookRotation(new Vector3(-0.4f, 0.6f, -1f));
        GameObject fillObject = new GameObject("DrogozIdleComparisonFill");
        Light fill = fillObject.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.7f;
        fill.color = new Color(0.6f, 0.75f, 1f);
        fillObject.transform.rotation = Quaternion.LookRotation(new Vector3(0.7f, 0.2f, 0.5f));

        const int size = 900;
        RenderTexture target = new RenderTexture(size, size, 24);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        Texture2D image = new Texture2D(size, size, TextureFormat.RGBA32, false);
        image.ReadPixels(new Rect(0f, 0f, size, size), 0, 0);
        image.Apply();
        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
        File.WriteAllBytes(OutputPath, image.EncodeToPNG());

        camera.targetTexture = null;
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(instance);
        UnityEngine.Object.DestroyImmediate(cameraObject);
        UnityEngine.Object.DestroyImmediate(keyObject);
        UnityEngine.Object.DestroyImmediate(fillObject);
        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(image);
        Debug.Log("UNITY_IDLE_RENDER " + OutputPath);
    }
}
