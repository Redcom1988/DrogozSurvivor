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
        float reloadSuppressedUntil;
        int lastPrimaryStock = -1;
        bool reloadAnimationActive;
        bool rechargeBlocked;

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
            if (Time.time < reloadSuppressedUntil)
            {
                SuppressPrimaryRecharge();
                reloadAnimationActive = false;
                return;
            }

            Survivors.Drogoz.DrogozSurvivor survivor = Survivors.Drogoz.DrogozSurvivor.instance;
            if (survivor == null || !survivor.RocketLauncherDef)
                return;

            // Rocket Launcher uses a full-magazine reload.
            // Block vanilla recharge while ammo remains. An infinite timer can trigger a refill.
            if (primary.skillDef == survivor.RocketLauncherDef)
            {
                if (primary.stock > 0)
                {
                    SuppressPrimaryRecharge();
                }
                else if (lastPrimaryStock != 0 || rechargeBlocked)
                {
                    primary.SetBlockedCooldownSkillState(false);
                    rechargeBlocked = false;
                    primary.rechargeStopwatch = 0f;
                    lastPrimaryStock = 0;
                    Log.Debug("Animation", "Drogoz magazine is empty. Reload recharge started.");
                }
            }
            else
            {
                SuppressPrimaryRecharge();
            }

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
            animator.SetLayerWeight(layerIndex, 1f);

            float attackSpeed = body ? Mathf.Max(0.01f, body.attackSpeed) : 1f;
            float duration = Mathf.Max(0.1f, DrogozConfig.RocketReloadDuration.Value) / attackSpeed;
            float playbackRate = reloadClipLength > 0f ? reloadClipLength / duration : 1f;
            animator.SetFloat("Reload.playbackRate", playbackRate);
            animator.CrossFadeInFixedTime("Reload", 0.15f, layerIndex);
            Log.Debug("Animation", $"Drogoz reload animation started. duration={duration:0.00}s rate={playbackRate:0.00}.");
        }

        void SuppressPrimaryRecharge()
        {
            if (!primary)
                return;
            if (!rechargeBlocked)
            {
                primary.SetBlockedCooldownSkillState(true);
                rechargeBlocked = true;
            }
            primary.rechargeStopwatch = Mathf.Max(0f, primary.GetFinalRechargeInterval());
            lastPrimaryStock = primary.stock;
        }

        public void InterruptReload(float suppressSeconds)
        {
            SuppressPrimaryRecharge();
            reloadSuppressedUntil = Time.time + Mathf.Max(0.1f, suppressSeconds);
            if (reloadAnimationActive && animator)
            {
                int layerIndex = animator.GetLayerIndex("FullBody, Override");
                if (layerIndex >= 0)
                    animator.SetLayerWeight(layerIndex, 0f);
            }
            reloadAnimationActive = false;
            Log.Debug("Animation", $"Drogoz reload interrupted. Recharge restarts after {Mathf.Max(0.1f, suppressSeconds):0.00}s.");
        }

        void OnDisable()
        {
            if (!primary)
                return;
            primary.SetBlockedCooldownSkillState(false);
            primary.rechargeStopwatch = 0f;
            rechargeBlocked = false;
        }
    }
}
