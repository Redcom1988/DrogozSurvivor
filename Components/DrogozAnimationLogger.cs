using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozAnimationLogger : MonoBehaviour
    {
        Animator animator;
        CharacterBody body;
        InputBankTest input;
        string[] lastStates;
        float nextStuckReport;

        void Awake()
        {
            animator = GetComponentInChildren<Animator>(true);
            body = GetComponentInParent<CharacterBody>(true);
            input = body ? body.inputBank : null;
            if (animator)
                lastStates = new string[animator.layerCount];
        }

        void LateUpdate()
        {
            if (!animator || !animator.enabled || lastStates == null)
                return;

            bool changed = false;
            string message = "Drogoz animation:";
            for (int i = 0; i < animator.layerCount; i++)
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(i);
                string stateName = animator.GetLayerName(i) + "=" + state.fullPathHash;
                message += " [" + animator.GetLayerName(i) + ":" + state.fullPathHash +
                    " t=" + state.normalizedTime.ToString("0.00") + " w=" +
                    animator.GetLayerWeight(i).ToString("0.00") + "]";
                if (lastStates[i] != stateName)
                {
                    lastStates[i] = stateName;
                    changed = true;
                }
            }

            if (input)
            {
                Vector3 localMove = body.gameObject.transform.InverseTransformDirection(input.moveVector);
                Vector3 localLook = body.gameObject.transform.InverseTransformDirection(input.aimDirection);
                message += " move=" + input.moveVector + " localMove=" + localMove +
                    " look=" + input.aimDirection + " localLook=" + localLook;
            }
            if (body && body.characterMotor)
                message += " velocity=" + body.characterMotor.velocity +
                    " grounded=" + body.characterMotor.isGrounded;
            message += " MoveX=" + animator.GetFloat("MoveX") +
                " MoveY=" + animator.GetFloat("MoveY") +
                " AimX=" + animator.GetFloat("AimX") +
                " AimY=" + animator.GetFloat("AimY") +
                " Boosting=" + animator.GetBool("Boosting");

            if (changed)
                Log.Debug(message);
            else if (Time.unscaledTime >= nextStuckReport && IsAttackState())
            {
                Log.Debug(message);
                nextStuckReport = Time.unscaledTime + 1f;
            }
        }

        bool IsAttackState()
        {
            for (int i = 0; i < animator.layerCount; i++)
            {
                if (animator.GetLayerName(i) != "Gesture, Override")
                    continue;
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(i);
                if (state.normalizedTime < 1f || state.normalizedTime > 1.05f)
                    return true;
            }
            return false;
        }
    }
}
