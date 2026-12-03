using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class DrogozMainState : GenericCharacterMain
    {
        Animator animator;
        int aimLayerIndex = -1;
        int lastFootstepStep = -1;
        Vector2 smoothedMove;
        Vector2 smoothedAim;
        float aimWeight;
        float lastFacingYaw;
        float smoothedYawSpeed;
        bool turnYawInitialized;

        public override void OnEnter()
        {
            base.OnEnter();
            animator = GetModelAnimator();
            aimLayerIndex = -1;
            turnYawInitialized = false;
            if (animator)
            {
                animator.enabled = true;
                animator.speed = 1f;
                for (int i = 0; i < animator.layerCount; i++)
                {
                    if (animator.GetLayerName(i) == "Aim")
                    {
                        aimLayerIndex = i;
                        break;
                    }
                }
            }
        }

        public override void HandleMovements()
        {
            base.HandleMovements();
            if (DrogozConfig.UseRoR2Facing == null || DrogozConfig.UseRoR2Facing.Value || !characterDirection || !inputBank)
                return;

            Vector3 modelFacing = inputBank.aimDirection;
            modelFacing.y = 0f;
            if (modelFacing.sqrMagnitude < 0.0001f)
                return;

            modelFacing.Normalize();
            float yawOffset = DrogozConfig.AimFacingYawOffset != null ? DrogozConfig.AimFacingYawOffset.Value : 0f;
            modelFacing = Quaternion.Euler(0f, yawOffset, 0f) * modelFacing;
            characterDirection.moveVector = modelFacing;
        }

        public override void Update()
        {
            base.Update();
            if (!animator || !characterBody || !inputBank)
                return;

            Transform facingTransform = GetFacingTransform();
            Quaternion inputFacing = facingTransform.rotation;
            if (DrogozConfig.UseRoR2Facing != null && !DrogozConfig.UseRoR2Facing.Value)
            {
                Vector3 flatAim = inputBank.aimDirection;
                flatAim.y = 0f;
                if (flatAim.sqrMagnitude > 0.0001f)
                {
                    inputFacing = Quaternion.LookRotation(flatAim.normalized, Vector3.up);
                    float yawOffset = DrogozConfig.AimFacingYawOffset != null ? DrogozConfig.AimFacingYawOffset.Value : 0f;
                    inputFacing = Quaternion.Euler(0f, yawOffset, 0f) * inputFacing;
                }
            }
            Vector3 localMove = Quaternion.Inverse(inputFacing) * inputBank.moveVector;
            localMove.y = 0f;
            float moveAmount = Mathf.Clamp01(localMove.magnitude);
            if (localMove.sqrMagnitude > 0.0001f)
                localMove.Normalize();

            Vector2 targetMove = new Vector2(localMove.x, localMove.z) * moveAmount;
            smoothedMove.x = Mathf.MoveTowards(smoothedMove.x, targetMove.x, Time.deltaTime * 8f);
            smoothedMove.y = Mathf.MoveTowards(smoothedMove.y, targetMove.y, Time.deltaTime * 8f);
            animator.SetFloat("MoveX", smoothedMove.x);
            animator.SetFloat("MoveY", smoothedMove.y);
            animator.SetBool("Moving", moveAmount > 0.05f && characterBody.moveSpeed > 0.05f);
            animator.SetBool("Grounded", characterMotor && characterMotor.isGrounded);
            animator.SetFloat("VerticalSpeed", characterMotor ? characterMotor.velocity.y : 0f);

            UpdateAim();

            bool moving = moveAmount > 0.05f && characterBody.moveSpeed > 0.05f;
            bool grounded = characterMotor && characterMotor.isGrounded;
            UpdateTurnAnimation(facingTransform, moveAmount, grounded);
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            UpdateFootsteps(stateInfo, moving, grounded);
        }

        const float TurnSpeedThreshold = 120f;
        const float AimPitchDeadZone = 6f;
        const float AimPitchRange = 70f;

        void UpdateTurnAnimation(Transform facingTransform, float moveAmount, bool grounded)
        {
            float yaw = facingTransform.eulerAngles.y;
            if (!turnYawInitialized)
            {
                lastFacingYaw = yaw;
                turnYawInitialized = true;
            }

            float yawStep = Mathf.DeltaAngle(lastFacingYaw, yaw);
            lastFacingYaw = yaw;
            float instantYawSpeed = Time.deltaTime > 0.0001f ? yawStep / Time.deltaTime : 0f;
            float blend = 1f - Mathf.Exp(-Time.deltaTime * 12f);
            smoothedYawSpeed = Mathf.Lerp(smoothedYawSpeed, instantYawSpeed, blend);

            bool turningStill = grounded && moveAmount <= 0.05f &&
                Mathf.Abs(smoothedYawSpeed) >= TurnSpeedThreshold;
            animator.SetBool("TurnLeft", turningStill && smoothedYawSpeed < 0f);
            animator.SetBool("TurnRight", turningStill && smoothedYawSpeed > 0f);
            animator.SetFloat("Turn.playbackRate",
                Mathf.Clamp(Mathf.Abs(smoothedYawSpeed) / 90f, 0.75f, 2.5f));
        }

        void UpdateAim()
        {
            Vector3 aimDirection = inputBank.aimDirection;
            float aimLength = aimDirection.magnitude;
            Vector2 targetAim = Vector2.zero;
            if (aimLength > 0.001f)
            {
                float pitch = Mathf.Asin(Mathf.Clamp(aimDirection.y / aimLength, -1f, 1f)) * Mathf.Rad2Deg;
                float blendPitch = Mathf.Abs(pitch) <= AimPitchDeadZone ? 0f :
                    (pitch - Mathf.Sign(pitch) * AimPitchDeadZone) / (AimPitchRange - AimPitchDeadZone);
                float blendYaw = 0f;
                if (DrogozConfig.UseRoR2Facing != null && DrogozConfig.UseRoR2Facing.Value)
                {
                    Vector3 localAim = GetFacingTransform().InverseTransformDirection(aimDirection);
                    float yaw = Mathf.Atan2(localAim.x, localAim.z) * Mathf.Rad2Deg;
                    blendYaw = Mathf.Clamp(yaw / 55f, -1f, 1f);
                }
                if (animator.GetBool("Boosting"))
                {
                    float pitchOffset = DrogozConfig.BoosterAimPitchOffset != null ? DrogozConfig.BoosterAimPitchOffset.Value : 0f;
                    blendPitch += Mathf.Max(0f, pitchOffset);
                }
                targetAim = new Vector2(blendYaw, Mathf.Clamp(blendPitch, -1f, 1f));
            }

            smoothedAim = Vector2.MoveTowards(smoothedAim, targetAim, Time.deltaTime * 4f);
            float targetWeight = aimLength > 0.001f ? 1f : 0f;
            aimWeight = Mathf.MoveTowards(aimWeight, targetWeight, Time.deltaTime * 8f);
            animator.SetFloat("AimX", smoothedAim.x);
            animator.SetFloat("AimY", smoothedAim.y);
            animator.SetFloat("AimWeight", aimWeight);

            bool dragonPunchActive = characterBody && characterBody.GetComponent<DrogozSurvivor.Components.DrogozDragonPunchComponent>()?.IsActive == true;
            if (aimLayerIndex >= 0)
                animator.SetLayerWeight(aimLayerIndex, dragonPunchActive ? 0f : aimWeight);
        }

        Transform GetFacingTransform()
        {
            if (characterBody && characterBody.modelLocator && characterBody.modelLocator.modelBaseTransform)
                return characterBody.modelLocator.modelBaseTransform;
            return characterBody ? characterBody.gameObject.transform : transform;
        }

        void UpdateFootsteps(AnimatorStateInfo stateInfo, bool moving, bool grounded)
        {
            if (!moving || !grounded || !stateInfo.IsTag("Run"))
            {
                lastFootstepStep = -1;
                return;
            }
            if (!characterMotor)
                return;
            Vector3 velocity = characterMotor.velocity;
            if (new Vector2(velocity.x, velocity.z).sqrMagnitude < 0.25f)
                return;

            float normalizedTime = stateInfo.normalizedTime;
            int cycle = Mathf.FloorToInt(normalizedTime);
            float phase = normalizedTime - cycle;
            bool firstStep = phase < 0.18f;
            bool secondStep = phase >= 0.5f && phase < 0.68f;
            if (!firstStep && !secondStep)
                return;
            int step = cycle * 2 + (secondStep ? 1 : 0);
            if (step == lastFootstepStep)
                return;
            lastFootstepStep = step;
            DrogozSounds.PlayWalk(transform.position);
        }
    }
}
