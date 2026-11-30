using RoR2;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozProjectileAim
    {
        const string MuzzleBone = "muzzleflash_bn";
        const string FallbackBone = "r_wep_root_bn";
        const string HeadBone = "head";
        const float MaxDistance = 1000f;

        sealed class AimBones
        {
            public Transform Model;
            public Transform Muzzle;
            public Transform Fallback;
            public Transform Head;
        }

        static readonly ConditionalWeakTable<CharacterBody, AimBones> boneCache =
            new ConditionalWeakTable<CharacterBody, AimBones>();

        public static Transform FindBone(CharacterBody body, string boneName)
        {
            AimBones bones = GetBones(body);
            if (bones == null)
                return null;
            if (boneName == MuzzleBone)
                return bones.Muzzle;
            if (boneName == FallbackBone)
                return bones.Fallback;
            if (boneName == HeadBone)
                return bones.Head;
            return FindTransform(bones.Model, boneName);
        }

        static AimBones GetBones(CharacterBody body)
        {
            if (!body || !body.modelLocator || !body.modelLocator.modelTransform)
                return null;
            Transform model = body.modelLocator.modelTransform;
            if (boneCache.TryGetValue(body, out AimBones bones) && bones.Model == model)
                return bones;

            bones = new AimBones
            {
                Model = model,
                Muzzle = FindTransform(model, MuzzleBone),
                Fallback = FindTransform(model, FallbackBone),
                Head = FindTransform(model, HeadBone)
            };
            if (boneCache.TryGetValue(body, out _))
                boneCache.Remove(body);
            boneCache.Add(body, bones);
            return bones;
        }

        public static bool GetMuzzleAim(GameObject owner, Ray aim, out Vector3 origin, out Vector3 direction)
        {
            CharacterBody body = owner ? owner.GetComponent<CharacterBody>() : null;
            AimBones bones = GetBones(body);
            Transform muzzle = bones != null ? bones.Muzzle : null;
            if (!muzzle && bones != null)
                muzzle = bones.Fallback;
            Vector3 start = muzzle ? muzzle.position : aim.origin;
            return ResolveAim(owner, aim, start, muzzle != null, out origin, out direction);
        }

        public static bool GetHeadAim(GameObject owner, Ray aim, out Vector3 origin, out Vector3 direction)
        {
            CharacterBody body = owner ? owner.GetComponent<CharacterBody>() : null;
            AimBones bones = GetBones(body);
            Transform head = bones != null ? bones.Head : null;
            Vector3 start = head ? head.position :
                body ? body.corePosition + Vector3.up * 0.75f : aim.origin;
            return ResolveAim(owner, aim, start, head != null, out origin, out direction);
        }

        static Transform FindTransform(Transform root, string name)
        {
            if (!root)
                return null;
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

        static bool ResolveAim(GameObject owner, Ray aim, Vector3 start, bool boneFound,
            out Vector3 origin, out Vector3 direction)
        {
            origin = start;
            direction = aim.direction;

            if (Physics.Linecast(aim.origin, origin, out RaycastHit blockedHit,
                LayerIndex.world.mask, QueryTriggerInteraction.Ignore))
                origin = blockedHit.point + blockedHit.normal * 0.1f;

            Vector3 targetPoint = aim.GetPoint(MaxDistance);
            if (Util.CharacterRaycast(owner, aim, out RaycastHit hit, MaxDistance,
                LayerIndex.world.mask | LayerIndex.entityPrecise.mask, QueryTriggerInteraction.Ignore))
                targetPoint = hit.point;

            Vector3 targetDirection = targetPoint - origin;
            if (targetDirection.sqrMagnitude > 0.0001f)
                direction = targetDirection.normalized;
            if (Vector3.Dot(direction, aim.direction) < -0.1f)
                direction = aim.direction;
            return boneFound;
        }
    }
}
