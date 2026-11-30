using DrogozSurvivor.Components;
using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.SkillStates
{
    public class DrogozDeathState : GenericCharacterDeath
    {
        float deathDuration = 2f;
        bool animatorStopped;

        public override bool shouldAutoDestroy => false;

        public override void OnEnter()
        {
            base.OnEnter();
            Log.Debug("Animation", "DrogozDeathState entered");
            if (characterMotor)
                characterMotor.enabled = false;

            DrogozBooster booster = GetComponent<DrogozBooster>();
            if (booster)
                booster.StopForDeath();
            DrogozBoosterAudio boosterAudio = GetComponent<DrogozBoosterAudio>();
            if (boosterAudio)
                boosterAudio.StopForDeath();

            Animator animator = GetModelAnimator();
            if (animator && animator.runtimeAnimatorController)
            {
                AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
                for (int i = 0; i < clips.Length; i++)
                {
                    if (clips[i] && clips[i].name == "Death")
                    {
                        deathDuration = Mathf.Max(0.1f, clips[i].length);
                        break;
                    }
                }
            }
        }

        public override void PlayDeathAnimation(float crossfadeDuration = 0.1f)
        {
            Animator animator = GetModelAnimator();
            if (!animator)
                return;
            int layerIndex = animator.GetLayerIndex("FullBody, Override");
            if (layerIndex >= 0)
            {
                animator.SetLayerWeight(layerIndex, 1f);
                animator.CrossFadeInFixedTime("Death", crossfadeDuration, layerIndex);
            }
            else
            {
                animator.CrossFadeInFixedTime("Death", crossfadeDuration);
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!NetworkServer.active)
                return;

            if (!animatorStopped && fixedAge >= deathDuration)
            {
                animatorStopped = true;
                Animator animator = GetModelAnimator();
                if (animator)
                    animator.enabled = false;
                StartModelFade();
                Log.Debug("Animation", $"Drogoz death animation finished; fade started age={fixedAge:0.00}");
            }
        }

        void StartModelFade()
        {
            Transform modelTransform = modelLocator ? modelLocator.modelTransform : null;
            if (!modelTransform)
                return;

            TemporaryOverlayInstance overlay = TemporaryOverlayManager.AddOverlay(modelTransform.gameObject);
            overlay.duration = 0.5f;
            overlay.destroyObjectOnEnd = true;
            overlay.originalMaterial = LegacyResourcesAPI.Load<Material>("Materials/matShatteredGlass");
            overlay.inspectorCharacterModel = modelTransform.GetComponent<CharacterModel>();
            overlay.alphaCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
            overlay.animateShaderAlpha = true;
            overlay.transmit = false;
        }
    }
}
