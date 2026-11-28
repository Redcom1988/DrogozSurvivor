using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozAnimationLayerController : MonoBehaviour
    {
        static readonly int BufferEmptyHash = Animator.StringToHash("BufferEmpty");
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

            UpdateOverrideLayer(fullBodyLayer);
            UpdateOverrideLayer(gestureLayer);
        }

        void UpdateOverrideLayer(int layerIndex)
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
