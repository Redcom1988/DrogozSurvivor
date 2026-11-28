using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class DumpUnityAnimationDeltas
{
    const string FbxPath = "Assets/DrogozAssets/drogoz_paladins_master.fbx";
    const string ModelPath = "Assets/DrogozAssets/mdlDrogoz.prefab";
    const string OutputPath = "C:/Personal/projects/DrogozSurvivor/docs/measurements/unity_idle_com_deltas.json";
    const string ClipSuffix = "|idle_com";
    static readonly string[] Bones = { "pelvis", "neck", "neck1", "head", "l_calf", "r_calf", "l_foot", "r_foot", "r_wep_root_bn" };
    static readonly int[] Frames = { 0, 47, 95 };
    static readonly float[] NormalizedTimes = { 0f, 47f / 95f, 1f };

    [MenuItem("Drogoz/Dump Unity idle_com Deltas")]
    public static void Dump()
    {
        AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(FbxPath)
            .OfType<AnimationClip>()
            .FirstOrDefault(candidate => candidate.name.EndsWith(ClipSuffix, StringComparison.Ordinal));
        if (!clip)
            throw new InvalidOperationException("Could not find the imported idle_com clip.");

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (!prefab)
            throw new InvalidOperationException("Could not load mdlDrogoz.prefab.");
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator)
        {
            animator.enabled = false;
            animator.runtimeAnimatorController = null;
            animator.Update(0f);
        }

        Transform[] transforms = Bones.Select(name => Find(instance.transform, name)).ToArray();
        if (transforms.Any(transform => !transform))
            throw new InvalidOperationException("One or more measurement bones are missing.");

        Quaternion[] bindRotations;
        Vector3[] bindPositions;
        ReconstructBindPose(instance, transforms, out bindRotations, out bindPositions);
        var samples = new List<Sample>();
        for (int i = 0; i < NormalizedTimes.Length; i++)
        {
            clip.SampleAnimation(instance, clip.length * NormalizedTimes[i]);
            var rotations = transforms.Select(transform => transform.localRotation).ToArray();
            var positions = transforms.Select(transform => transform.localPosition).ToArray();
            samples.Add(new Sample
            {
                Frame = Frames[i],
                NormalizedTime = NormalizedTimes[i],
                Rotations = rotations,
                Positions = positions
            });
        }

        StringBuilder json = new StringBuilder();
        json.AppendLine("{");
        json.AppendLine("  \"fbx\": \"" + FbxPath + "\",");
        json.AppendLine("  \"clip\": \"" + clip.name + "\",");
        json.AppendLine("  \"clip_length\": " + F(clip.length) + ",");
        json.AppendLine("  \"clip_frame_rate\": " + F(clip.frameRate) + ",");
        json.AppendLine("  \"frames\": [0, 47, 95],");
        json.AppendLine("  \"bones\": {");
        for (int boneIndex = 0; boneIndex < Bones.Length; boneIndex++)
        {
            json.AppendLine("    \"" + Bones[boneIndex] + "\": {");
            Quaternion bind = Normalized(bindRotations[boneIndex]);
            for (int sampleIndex = 0; sampleIndex < samples.Count; sampleIndex++)
            {
                Sample sample = samples[sampleIndex];
                Quaternion posed = Normalized(sample.Rotations[boneIndex]);
                Quaternion delta = Normalized(Quaternion.Inverse(bind) * posed);
                float angle = Mathf.Clamp(delta.w, -1f, 1f);
                json.AppendLine("      \"" + sample.Frame + "\": {");
                json.AppendLine("        \"rest_wxyz\": [" + F(bind.w) + ", " + F(bind.x) + ", " + F(bind.y) + ", " + F(bind.z) + "],");
                json.AppendLine("        \"posed_wxyz\": [" + F(posed.w) + ", " + F(posed.x) + ", " + F(posed.y) + ", " + F(posed.z) + "],");
                json.AppendLine("        \"delta_wxyz\": [" + F(delta.w) + ", " + F(delta.x) + ", " + F(delta.y) + ", " + F(delta.z) + "],");
                json.AppendLine("        \"delta_angle_deg\": " + F(2f * Mathf.Acos(angle) * Mathf.Rad2Deg) + ",");
                json.AppendLine("        \"rest_position\": [" + F(bindPositions[boneIndex].x) + ", " + F(bindPositions[boneIndex].y) + ", " + F(bindPositions[boneIndex].z) + "],");
                json.AppendLine("        \"posed_position\": [" + F(sample.Positions[boneIndex].x) + ", " + F(sample.Positions[boneIndex].y) + ", " + F(sample.Positions[boneIndex].z) + "]");
                json.AppendLine("      }" + (sampleIndex + 1 < samples.Count ? "," : ""));
            }
            json.AppendLine("    }" + (boneIndex + 1 < Bones.Length ? "," : ""));
        }
        json.AppendLine("  }");
        json.AppendLine("}");
        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
        File.WriteAllText(OutputPath, json.ToString());
        UnityEngine.Object.DestroyImmediate(instance);
        Debug.Log("UNITY_DELTAS " + OutputPath);
        foreach (string bone in Bones)
            Debug.Log(bone + " bind=" + bindRotations[Array.IndexOf(Bones, bone)]);
    }

    static void ReconstructBindPose(GameObject instance, Transform[] requested, out Quaternion[] rotations, out Vector3[] positions)
    {
        SkinnedMeshRenderer renderer = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true)
            .FirstOrDefault(candidate => candidate.bones != null && candidate.bones.Length > 0 &&
                candidate.sharedMesh != null && candidate.sharedMesh.bindposes != null &&
                candidate.sharedMesh.bindposes.Length == candidate.bones.Length);
        if (!renderer)
            throw new InvalidOperationException("Could not find a skinned renderer with bind poses.");
        Transform[] bones = renderer.bones;
        Matrix4x4[] bindWorld = new Matrix4x4[bones.Length];
        var index = new Dictionary<Transform, int>();
        for (int i = 0; i < bones.Length; i++)
        {
            if (bones[i])
                index[bones[i]] = i;
            bindWorld[i] = renderer.transform.localToWorldMatrix * renderer.sharedMesh.bindposes[i].inverse;
        }
        rotations = new Quaternion[requested.Length];
        positions = new Vector3[requested.Length];
        for (int i = 0; i < requested.Length; i++)
        {
            if (!index.TryGetValue(requested[i], out int boneIndex))
                throw new InvalidOperationException("Measurement bone is not in the renderer bone list: " + requested[i].name);
            Matrix4x4 local = bindWorld[boneIndex];
            Transform parent = requested[i].parent;
            if (parent && index.TryGetValue(parent, out int parentIndex))
                local = bindWorld[parentIndex].inverse * bindWorld[boneIndex];
            positions[i] = local.GetColumn(3);
            rotations[i] = local.rotation;
        }
    }

    static Transform Find(Transform root, string name)
    {
        if (root.name == name)
            return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = Find(root.GetChild(i), name);
            if (found)
                return found;
        }
        return null;
    }

    static Quaternion Normalized(Quaternion value)
    {
        value.Normalize();
        if (value.w < 0f)
            value = new Quaternion(-value.x, -value.y, -value.z, -value.w);
        return value;
    }

    static string F(float value)
    {
        return value.ToString("R", CultureInfo.InvariantCulture);
    }

    class Sample
    {
        public int Frame;
        public float NormalizedTime;
        public Quaternion[] Rotations;
        public Vector3[] Positions;
    }
}
