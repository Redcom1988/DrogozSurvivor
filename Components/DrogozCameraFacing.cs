using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    [DefaultExecutionOrder(100)]
    public class DrogozCameraFacing : MonoBehaviour
    {
        static readonly int IdleHash = Animator.StringToHash("Idle");
        static readonly int RunHash = Animator.StringToHash("Run");
        static readonly int JumpPreHash = Animator.StringToHash("JumpPre");
        static readonly int JumpHash = Animator.StringToHash("Jump");
        static readonly int FallHash = Animator.StringToHash("Fall");
        static readonly int LandHash = Animator.StringToHash("Land");
        static readonly int BoosterFlightHash = Animator.StringToHash("BoosterFlight");
        static readonly int AscendDescendHash = Animator.StringToHash("AscendDescend");
        static readonly int BonusJumpHash = Animator.StringToHash("BonusJump");

        CharacterBody body;
        ModelLocator locator;
        Animator animator;
        Transform pelvis;
        Quaternion pelvisRestRelative;
        bool hasPelvisRestPose;
        bool originalAlwaysAim;
        bool forcedAim;
        float pelvisCorrectionWeight;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            locator = GetComponent<ModelLocator>();
            originalAlwaysAim = body && body.alwaysAim;
            if (locator && locator.modelTransform)
            {
                animator = locator.modelTransform.GetComponentInChildren<Animator>(true);
                pelvis = animator ? FindTransform(animator.transform, "pelvis") : null;
                CachePelvisRestPose();
            }
        }

        void Update()
        {
            if (!body || !body.healthComponent || !body.healthComponent.alive)
            {
                if (forcedAim)
                {
                    body.alwaysAim = originalAlwaysAim;
                    forcedAim = false;
                }
                return;
            }

            bool forceCameraFacing = !DrogozConfig.UseRoR2Facing.Value &&
                Util.HasEffectiveAuthority(body.gameObject);
            if (forceCameraFacing)
            {
                // This is the same aiming state used while shooting. The vanilla
                // main state now feeds the crosshair direction to CharacterDirection.
                body.alwaysAim = true;
                forcedAim = true;
            }
            else if (forcedAim)
            {
                body.alwaysAim = originalAlwaysAim;
                forcedAim = false;
            }
        }

        void LateUpdate()
        {
            if (!body || !body.healthComponent || !body.healthComponent.alive ||
                !locator || !locator.modelTransform || DrogozConfig.UseRoR2Facing.Value ||
                !Util.HasEffectiveAuthority(body.gameObject))
                return;

            CorrectLocomotionPelvisYaw();
        }

        void OnDisable()
        {
            if (body && forcedAim)
                body.alwaysAim = originalAlwaysAim;
            forcedAim = false;
        }

        void CachePelvisRestPose()
        {
            if (!pelvis || !locator || !locator.modelTransform)
                return;

            SkinnedMeshRenderer[] renderers = locator.modelTransform.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                SkinnedMeshRenderer renderer = renderers[i];
                Mesh mesh = renderer.sharedMesh;
                if (!mesh || renderer.bones == null || mesh.bindposes == null ||
                    renderer.bones.Length != mesh.bindposes.Length)
                    continue;

                for (int boneIndex = 0; boneIndex < renderer.bones.Length; boneIndex++)
                {
                    if (renderer.bones[boneIndex] != pelvis)
                        continue;

                    Matrix4x4 bindWorld = renderer.transform.localToWorldMatrix *
                        mesh.bindposes[boneIndex].inverse;
                    pelvisRestRelative = Quaternion.Inverse(locator.modelTransform.rotation) *
                        bindWorld.rotation;
                    hasPelvisRestPose = true;
                    return;
                }
            }

            // Fallback for a model without readable bind poses.
            pelvisRestRelative = Quaternion.Inverse(locator.modelTransform.rotation) * pelvis.rotation;
            hasPelvisRestPose = true;
        }

        void CorrectLocomotionPelvisYaw()
        {
            if (!animator || !animator.enabled || !pelvis || !hasPelvisRestPose)
                return;

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            bool locomotion = state.shortNameHash == IdleHash || state.shortNameHash == RunHash ||
                state.shortNameHash == JumpPreHash || state.shortNameHash == JumpHash ||
                state.shortNameHash == FallHash || state.shortNameHash == LandHash ||
                state.shortNameHash == BoosterFlightHash || state.shortNameHash == AscendDescendHash ||
                state.shortNameHash == BonusJumpHash;

            float targetWeight = locomotion ? 1f : 0f;
            pelvisCorrectionWeight = Mathf.MoveTowards(pelvisCorrectionWeight, targetWeight,
                Time.deltaTime * 8f);
            if (pelvisCorrectionWeight <= 0f)
                return;

            Quaternion desiredWorld = locator.modelTransform.rotation * pelvisRestRelative;
            Vector3 desiredForward = desiredWorld * Vector3.forward;
            desiredForward.y = 0f;
            Vector3 currentForward = pelvis.forward;
            currentForward.y = 0f;
            if (desiredForward.sqrMagnitude < 0.0001f || currentForward.sqrMagnitude < 0.0001f)
                return;

            float desiredYaw = Mathf.Atan2(desiredForward.x, desiredForward.z) * Mathf.Rad2Deg;
            float posedYaw = Mathf.Atan2(currentForward.x, currentForward.z) * Mathf.Rad2Deg;
            float correction = Mathf.DeltaAngle(posedYaw, desiredYaw) * pelvisCorrectionWeight;
            if (Mathf.Abs(correction) < 0.001f)
                return;

            pelvis.rotation = Quaternion.AngleAxis(correction, Vector3.up) * pelvis.rotation;
        }

        static Transform FindTransform(Transform root, string name)
        {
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
    }
}
