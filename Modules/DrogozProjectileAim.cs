using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozProjectileAim
    {
        const string MuzzleBone = "muzzleflash_bn";
        const string FallbackBone = "r_wep_root_bn";
        const string HeadBone = "head";
        const float MaxDistance = 1000f;

        public static Transform FindBone(CharacterBody body, string boneName)
        {
            if (!body || !body.modelLocator || !body.modelLocator.modelTransform)
                return null;
            Transform[] children = body.modelLocator.modelTransform.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].name == boneName)
                    return children[i];
            }
            return null;
        }

        public static bool GetMuzzleAim(GameObject owner, Ray aim, out Vector3 origin, out Vector3 direction)
        {
            CharacterBody body = owner ? owner.GetComponent<CharacterBody>() : null;
            Transform muzzle = FindBone(body, MuzzleBone);
            if (!muzzle)
                muzzle = FindBone(body, FallbackBone);
            Vector3 start = muzzle ? muzzle.position : aim.origin;
            return ResolveAim(owner, aim, start, muzzle != null, out origin, out direction);
        }

        public static bool GetHeadAim(GameObject owner, Ray aim, out Vector3 origin, out Vector3 direction)
        {
            CharacterBody body = owner ? owner.GetComponent<CharacterBody>() : null;
            Transform head = FindBone(body, HeadBone);
            Vector3 start = head ? head.position :
                body ? body.corePosition + Vector3.up * 0.75f : aim.origin;
            return ResolveAim(owner, aim, start, head != null, out origin, out direction);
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
