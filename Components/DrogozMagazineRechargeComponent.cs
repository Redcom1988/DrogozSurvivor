using DrogozSurvivor.Modules;
using RoR2;
using System;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozMagazineRechargeComponent : MonoBehaviour
    {
        GenericSkill primary;
        CharacterBody body;
        Animator animator;
        float reloadClipLength;
        bool reloadAnimationActive;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            Refresh();
            FindAnimator();
            FindReloadClipLength();
        }

        public void Refresh()
        {
            SkillLocator locator = GetComponent<SkillLocator>();
            primary = locator ? locator.primary : null;
        }

        void FixedUpdate()
        {
            if (!primary)
            {
                Refresh();
                if (!primary)
                    return;
            }
            if (!animator)
            {
                FindAnimator();
                FindReloadClipLength();
            }

            Survivors.Drogoz.DrogozSurvivor survivor = Survivors.Drogoz.DrogozSurvivor.instance;
            if (survivor == null || !survivor.RocketLauncherDef)
                return;

            // Rocket Launcher uses a six-round magazine.
            // Hold the vanilla recharge timer until the magazine is empty.
            // At zero stock, vanilla recharge runs and refills the full magazine.
            if (primary.skillDef == survivor.RocketLauncherDef && primary.stock > 0)
                primary.rechargeStopwatch = 0f;

            bool reloading = primary.skillDef == survivor.RocketLauncherDef &&
                primary.stock <= 0 && primary.rechargeStock > 0 &&
                (primary.cooldownRemaining > 0f || primary.rechargeStopwatch > 0f);
            if (reloading && !reloadAnimationActive)
                StartReloadAnimation();
            else if (!reloading)
                reloadAnimationActive = false;
        }

        void FindAnimator()
        {
            if (body && body.modelLocator && body.modelLocator.modelTransform)
                animator = body.modelLocator.modelTransform.GetComponentInChildren<Animator>(true);
        }

        void FindReloadClipLength()
        {
            reloadClipLength = 0f;
            if (!animator || !animator.runtimeAnimatorController)
                return;
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (!clip || !(clip.name == "reload" ||
                    clip.name.EndsWith("|reload", StringComparison.OrdinalIgnoreCase)))
                    continue;
                reloadClipLength = clip.length;
                break;
            }
        }

        void StartReloadAnimation()
        {
            reloadAnimationActive = true;
            if (!animator)
                return;
            int layerIndex = animator.GetLayerIndex("FullBody, Override");
            if (layerIndex < 0)
                return;

            float attackSpeed = body ? Mathf.Max(0.01f, body.attackSpeed) : 1f;
            float duration = Mathf.Max(0.1f, DrogozConfig.RocketReloadDuration.Value) / attackSpeed;
            float playbackRate = reloadClipLength > 0f ? reloadClipLength / duration : 1f;
            animator.SetFloat("Reload.playbackRate", playbackRate);
            animator.CrossFadeInFixedTime("Reload", 0.15f, layerIndex);
            Log.Debug($"Drogoz reload animation started. duration={duration:0.00}s rate={playbackRate:0.00}.");
        }
    }
}
