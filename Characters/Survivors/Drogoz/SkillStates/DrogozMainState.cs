using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class DrogozMainState : GenericCharacterMain
    {
        Animator animator;
        float lastRunRestartTime = float.NegativeInfinity;
        int lastFootstepStep = -1;
        Vector2 smoothedMove;

        public override void OnEnter()
        {
            base.OnEnter();
            animator = GetModelAnimator();
            if (animator)
            {
                animator.enabled = true;
                animator.speed = 1f;
            }
        }

        public override void Update()
        {
            base.Update();
            if (!animator || !characterBody || !inputBank)
                return;

            Vector3 localMove = characterBody.transform.InverseTransformDirection(inputBank.moveVector);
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

            bool moving = moveAmount > 0.05f && characterBody.moveSpeed > 0.05f;
            bool grounded = characterMotor && characterMotor.isGrounded;
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (moving && grounded && stateInfo.IsTag("Run") &&
                stateInfo.normalizedTime >= 0.985f &&
                Time.time - lastRunRestartTime > 0.1f)
            {
                // Some imported clips hold their last pose even when Loop is set.
                // Replay Run once at the end so walking cannot freeze after two steps.
                animator.Play("Run", 0, 0f);
                lastRunRestartTime = Time.time;
            }
            UpdateFootsteps(stateInfo, moving, grounded);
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
