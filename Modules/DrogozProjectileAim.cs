using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozProjectileAim
    {
        public static bool GetMuzzleAim(GameObject owner, Ray aim, out Vector3 origin, out Vector3 direction)
        {
            origin = aim.origin;
            direction = aim.direction;
            CharacterBody body = owner ? owner.GetComponent<CharacterBody>() : null;
            Transform model = body && body.modelLocator ? body.modelLocator.modelTransform : null;
            Transform muzzle = null;
            if (model)
            {
                Transform[] children = model.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < children.Length; i++)
                {
                    if (children[i].name != "muzzleflash_bn")
                        continue;
                    muzzle = children[i];
                    break;
                }
                if (!muzzle)
                {
                    for (int i = 0; i < children.Length; i++)
                    {
                        if (children[i].name != "r_wep_root_bn")
                            continue;
                        muzzle = children[i];
                        break;
                    }
                }
            }

            if (muzzle)
                origin = muzzle.position;

            Vector3 targetPoint = aim.GetPoint(1000f);
            if (Util.CharacterRaycast(owner, aim, out RaycastHit hit, 1000f,
                LayerIndex.world.mask | LayerIndex.entityPrecise.mask, QueryTriggerInteraction.Ignore))
                targetPoint = hit.point;

            Vector3 targetDirection = targetPoint - origin;
            if (targetDirection.sqrMagnitude > 0.0001f)
                direction = targetDirection.normalized;
            return muzzle != null;
        }
    }
}
