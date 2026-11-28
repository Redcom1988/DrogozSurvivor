using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozCameraFacing : MonoBehaviour
    {
        CharacterBody body;
        ModelLocator locator;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            locator = GetComponent<ModelLocator>();
        }

        void LateUpdate()
        {
            if (!body || !locator || !locator.modelBaseTransform || !body.inputBank)
                return;

            Vector3 forward = body.inputBank.aimDirection;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                return;

            locator.modelBaseTransform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
        }
    }
}
