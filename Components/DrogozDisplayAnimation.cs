using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozDisplayAnimation : MonoBehaviour
    {
        Animator animator;

        void Awake()
        {
            animator = GetComponentInChildren<Animator>(true);
        }

        void OnEnable()
        {
            if (!animator)
                return;

            animator.enabled = true;
            for (int i = 0; i < animator.layerCount; i++)
            {
                if (animator.GetLayerName(i) == "Aim")
                    animator.SetLayerWeight(i, 0f);
            }

            animator.Play("Idle", 0, 0f);
            int fullBodyLayer = animator.GetLayerIndex("FullBody, Override");
            if (fullBodyLayer >= 0)
                animator.Play("Intro", fullBodyLayer, 0f);
            animator.Update(0f);
        }
    }
}
