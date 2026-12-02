using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozAnimationLayerController : MonoBehaviour
    {
        static readonly int BufferEmptyHash = Animator.StringToHash("BufferEmpty");
        static readonly int ThrustHash = Animator.StringToHash("Thrust");
        static readonly int DragonPunchChannelHash = Animator.StringToHash("DragonPunchChannel");
        static readonly int DragonPunchChannelAirHash = Animator.StringToHash("DragonPunchChannelAir");
        static readonly int DragonPunchFlightHash = Animator.StringToHash("DragonPunchFlight");
        static readonly int DragonPunchImpactHash = Animator.StringToHash("DragonPunchImpact");
        Animator animator;
        int fullBodyLayer = -1;
        int gestureLayer = -1;
        int aimLayer = -1;

        void Awake()
        {
            animator = GetComponentInChildren<Animator>(true);
            if (!animator)
                return;

            fullBodyLayer = animator.GetLayerIndex("FullBody, Override");
            gestureLayer = animator.GetLayerIndex("Gesture, Override");
            aimLayer = animator.GetLayerIndex("Aim");
        }

        void LateUpdate()
        {
            if (!animator || !animator.enabled)
                return;

            bool fullBodyDominant = IsDominantFullBodyStateActive();
            bool thrustDominant = IsStateActive(fullBodyLayer, ThrustHash);
            UpdateOverrideLayer(fullBodyLayer, true);
            UpdateOverrideLayer(gestureLayer, !fullBodyDominant);
            if (fullBodyDominant && aimLayer >= 0)
                animator.SetLayerWeight(aimLayer, 0f);
        }

        bool IsDominantFullBodyStateActive()
        {
            return IsStateActive(fullBodyLayer, ThrustHash) ||
                IsStateActive(fullBodyLayer, DragonPunchChannelHash) ||
                IsStateActive(fullBodyLayer, DragonPunchChannelAirHash) ||
                IsStateActive(fullBodyLayer, DragonPunchFlightHash) ||
                IsStateActive(fullBodyLayer, DragonPunchImpactHash);
        }

        bool IsStateActive(int layerIndex, int hash)
        {
            if (layerIndex < 0)
                return false;
            if (animator.IsInTransition(layerIndex))
            {
                AnimatorStateInfo next = animator.GetNextAnimatorStateInfo(layerIndex);
                if (next.shortNameHash == hash)
                    return true;
            }
            AnimatorStateInfo current = animator.GetCurrentAnimatorStateInfo(layerIndex);
            return current.shortNameHash == hash;
        }

        void UpdateOverrideLayer(int layerIndex, bool allowActive)
        {
            if (layerIndex < 0)
                return;

            // Keep the layer active during a blend. Otherwise Unity can hold
            // the last attack pose after the state changes to BufferEmpty.
            float targetWeight = allowActive ? 1f : 0f;
            if (allowActive && !animator.IsInTransition(layerIndex))
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(layerIndex);
                if (state.shortNameHash == BufferEmptyHash)
                    targetWeight = 0f;
            }

            if (!Mathf.Approximately(animator.GetLayerWeight(layerIndex), targetWeight))
            {
                float currentWeight = animator.GetLayerWeight(layerIndex);
                float fadeSpeed = targetWeight == 0f ? 20f : 20f;
                float nextWeight = Mathf.MoveTowards(currentWeight, targetWeight, Time.deltaTime * fadeSpeed);
                animator.SetLayerWeight(layerIndex, nextWeight);
            }
        }
    }
}
