using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozAnimationLayerController : MonoBehaviour
    {
        static readonly int BufferEmptyHash = Animator.StringToHash("BufferEmpty");
        static readonly int ThrustHash = Animator.StringToHash("Thrust");
        Animator animator;
        int fullBodyLayer = -1;
        int gestureLayer = -1;

        void Awake()
        {
            animator = GetComponentInChildren<Animator>(true);
            if (!animator)
                return;

            fullBodyLayer = animator.GetLayerIndex("FullBody, Override");
            gestureLayer = animator.GetLayerIndex("Gesture, Override");
        }

        void LateUpdate()
        {
            if (!animator || !animator.enabled)
                return;

            bool thrustDominant = IsThrustDominant();
            UpdateOverrideLayer(fullBodyLayer, true);
            UpdateOverrideLayer(gestureLayer, !thrustDominant);
        }

        bool IsThrustDominant()
        {
            if (fullBodyLayer < 0)
                return false;
            if (animator.IsInTransition(fullBodyLayer))
            {
                AnimatorStateInfo next = animator.GetNextAnimatorStateInfo(fullBodyLayer);
                if (next.shortNameHash == ThrustHash)
                    return true;
            }
            AnimatorStateInfo current = animator.GetCurrentAnimatorStateInfo(fullBodyLayer);
            return current.shortNameHash == ThrustHash;
        }

        void UpdateOverrideLayer(int layerIndex, bool allowActive)
        {
            if (layerIndex < 0)
                return;

            // Keep the layer active during a blend. Otherwise Unity can hold
            // the last attack pose after the state changes to BufferEmpty.
            float targetWeight = 1f;
            if (!animator.IsInTransition(layerIndex))
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(layerIndex);
                if (state.shortNameHash == BufferEmptyHash)
                    targetWeight = 0f;
            }

            if (!Mathf.Approximately(animator.GetLayerWeight(layerIndex), targetWeight))
            {
                float currentWeight = animator.GetLayerWeight(layerIndex);
                float fadeSpeed = targetWeight == 0f ? 5.5f : 20f;
                float nextWeight = Mathf.MoveTowards(currentWeight, targetWeight, Time.deltaTime * fadeSpeed);
                animator.SetLayerWeight(layerIndex, nextWeight);
            }
        }
    }
}
