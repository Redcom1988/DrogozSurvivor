using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    [DefaultExecutionOrder(-100)]
    public class DrogozCameraFacing : MonoBehaviour
    {
        CharacterBody body;
        ModelLocator locator;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            locator = GetComponent<ModelLocator>();
        }

        void Update()
        {
            FaceCamera();
        }

        void LateUpdate()
        {
            FaceCamera();
        }

        void FaceCamera()
        {
            if (DrogozConfig.UseRoR2Facing.Value)
                return;
            if (!body || !locator || !locator.modelBaseTransform || !body.inputBank)
                return;

            CharacterDirection characterDirection = body.GetComponent<CharacterDirection>();
            if (characterDirection)
                characterDirection.moveVector = body.inputBank.aimDirection;

            Vector3 forward = body.inputBank.aimDirection;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                return;

            locator.modelBaseTransform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
        }
    }
}
