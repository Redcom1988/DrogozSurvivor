using RoR2;
using System;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    /// <summary>
    /// Attaches a separate Paladins weapon rig to Drogoz's hand socket.
    /// The weapon source has no usable clips, so weapon animation is optional.
    /// </summary>
    public class DrogozSeparateWeaponRig : MonoBehaviour
    {
        public GameObject weaponPrefab;
        public string handBoneName = "r_wep_root_bn";
        public float sourceScale = 0.3202380755f;
        public bool synchronizeWeaponAnimation;

        public string[] syncedCharacterStates = Array.Empty<string>();
        public string[] syncedWeaponClips = Array.Empty<string>();

        Animator characterAnimator;
        Animator weaponAnimator;
        GameObject weaponInstance;
        int[] stateHashes = Array.Empty<int>();

        void Start()
        {
            if (!weaponPrefab)
            {
                Debug.LogWarning("DrogozSeparateWeaponRig has no weapon prefab.");
                return;
            }

            characterAnimator = GetComponentInChildren<Animator>(true);
            foreach (SkinnedMeshRenderer renderer in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (renderer.name.StartsWith("DrogozWeapon", StringComparison.OrdinalIgnoreCase))
                    renderer.enabled = false;
            }
            Transform hand = FindBone(transform, handBoneName);
            if (!hand)
            {
                Debug.LogWarning("DrogozSeparateWeaponRig could not find hand bone " + handBoneName);
                return;
            }

            weaponInstance = Instantiate(weaponPrefab, hand, false);
            weaponInstance.name = "DrogozSeparateWeapon";
            weaponInstance.transform.localPosition = Vector3.zero;
            weaponInstance.transform.localRotation = Quaternion.identity;
            weaponInstance.transform.localScale = Vector3.one;

            weaponAnimator = weaponInstance.GetComponentInChildren<Animator>(true);
            if (weaponAnimator)
            {
                // The Blender source weld aligns the weapon armature origin with the hand socket.
                // Cancel the FBX armature root rotation and keep the source metre scale.
                weaponAnimator.transform.localPosition = Vector3.zero;
                weaponAnimator.transform.localRotation = Quaternion.identity;
                weaponAnimator.transform.localScale = Vector3.one * Mathf.Max(0.0001f, sourceScale);
            }

            stateHashes = new int[syncedCharacterStates.Length];
            for (int i = 0; i < syncedCharacterStates.Length; i++)
                stateHashes[i] = Animator.StringToHash(syncedCharacterStates[i]);
        }

        void LateUpdate()
        {
            if (!synchronizeWeaponAnimation || !characterAnimator || !weaponAnimator)
                return;

            AnimatorStateInfo state = characterAnimator.GetCurrentAnimatorStateInfo(0);
            for (int i = 0; i < stateHashes.Length; i++)
            {
                if (state.shortNameHash != stateHashes[i] || i >= syncedWeaponClips.Length)
                    continue;
                weaponAnimator.speed = characterAnimator.speed;
                weaponAnimator.Play(syncedWeaponClips[i], 0, state.normalizedTime % 1f);
                return;
            }
        }

        public void PlayWeaponClip(string clipName)
        {
            if (weaponAnimator && !string.IsNullOrEmpty(clipName))
                weaponAnimator.Play(clipName, 0, 0f);
        }

        static Transform FindBone(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindBone(root.GetChild(i), name);
                if (found)
                    return found;
            }
            return null;
        }
    }
}
