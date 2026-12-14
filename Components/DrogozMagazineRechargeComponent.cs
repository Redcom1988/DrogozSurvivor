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
        float nextPrimaryFireReadyTime;
        int lastPrimaryStock = -1;
        bool reloadAnimationActive;
        bool rechargeBlocked;
        bool autoReloadActive;
        float nextAutoReloadTime;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            Refresh();
            FindAnimator();
            FindReloadClipLength();
            nextAutoReloadTime = Time.time + GetAutoReloadDelay();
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

            bool rocketLauncher = primary.skillDef == survivor.RocketLauncherDef;
            if (rocketLauncher)
            {
                if (autoReloadActive)
                {
                    // Leave vanilla recharge active. It restores stock at the recharge interval.
                }
                else if (primary.stock > 0)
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

            bool mandatoryReloading = rocketLauncher &&
                primary.stock <= 0 && primary.rechargeStock > 0 &&
                (primary.cooldownRemaining > 0f || primary.rechargeStopwatch > 0f);

            if (autoReloadActive && primary.stock >= primary.maxStock)
                FinishAutoReload();
            else if (!autoReloadActive && rocketLauncher && primary.stock > 0 &&
                primary.stock < primary.maxStock && !mandatoryReloading && Time.time >= nextAutoReloadTime)
                StartAutoReload();

            bool reloading = mandatoryReloading || autoReloadActive;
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
            if (!animator)
                return;
            int layerIndex = animator.GetLayerIndex("FullBody, Override");
            if (layerIndex < 0)
                return;
            if (IsImportantFullBodyAnimationActive(layerIndex))
            {
                Log.Debug("Animation", "Drogoz reload animation deferred because a higher-priority full-body animation is active.");
                return;
            }
            reloadAnimationActive = true;
            animator.SetLayerWeight(layerIndex, 1f);

            float duration = GetReloadDuration();
            float playbackRate = reloadClipLength > 0f ? reloadClipLength / duration : 1f;
            playbackRate = Mathf.Clamp(playbackRate, 0.1f, 12f);
            float crossfade = Mathf.Min(0.15f, Mathf.Max(0.02f, duration * 0.5f));
            animator.SetFloat("Reload.playbackRate", playbackRate);
            animator.CrossFadeInFixedTime("Reload", crossfade, layerIndex);
            Log.Debug("Animation", $"Drogoz reload animation started. duration={duration:0.00}s rate={playbackRate:0.00}.");
        }

        bool IsImportantFullBodyAnimationActive(int layerIndex)
        {
            if (!animator || layerIndex < 0)
                return false;
            AnimatorStateInfo state = animator.IsInTransition(layerIndex)
                ? animator.GetNextAnimatorStateInfo(layerIndex)
                : animator.GetCurrentAnimatorStateInfo(layerIndex);
            return state.IsName("Thrust") ||
                state.IsName("SalvoArm") ||
                state.IsName("SalvoFull") ||
                state.IsName("DragonPunchChannel") ||
                state.IsName("DragonPunchChannelAir") ||
                state.IsName("DragonPunchFlight") ||
                state.IsName("DragonPunchImpact") ||
                state.IsName("Death");
        }

        void StartAutoReload()
        {
            autoReloadActive = true;
            primary.SetBlockedCooldownSkillState(false);
            rechargeBlocked = false;
            primary.rechargeStopwatch = 0f;
            reloadAnimationActive = false;
            Log.Debug("Animation", $"Drogoz auto reload started. stock={primary.stock}/{primary.maxStock} duration={GetReloadDuration():0.00}s.");
        }

        void FinishAutoReload()
        {
            autoReloadActive = false;
            nextAutoReloadTime = Time.time + GetAutoReloadDelay();
            reloadAnimationActive = false;
            Log.Debug("Animation", $"Drogoz auto reload complete. stock={primary.stock}/{primary.maxStock}.");
        }

        void CancelAutoReload()
        {
            if (!autoReloadActive)
                return;
            autoReloadActive = false;
            nextAutoReloadTime = Time.time + GetAutoReloadDelay();
            reloadAnimationActive = false;
            Log.Debug("Animation", "Drogoz auto reload interrupted. Waiting for next auto reload timer.");
        }

        public void NotifyPrimaryShot()
        {
            nextAutoReloadTime = Time.time + GetAutoReloadDelay();
        }

        public void SetPrimaryFireGate(float seconds)
        {
            nextPrimaryFireReadyTime = Mathf.Max(nextPrimaryFireReadyTime,
                Time.time + Mathf.Max(0f, seconds));
        }

        public bool IsPrimaryFireReady => Time.time >= nextPrimaryFireReadyTime;

        float GetAutoReloadDelay()
        {
            return Mathf.Max(0.1f, DrogozConfig.RocketAutoReloadDelay.Value);
        }

        float GetReloadDuration()
        {
            if (!primary || !primary.skillDef)
                return Mathf.Max(0.1f, DrogozConfig.RocketReloadDuration.Value);
            float interval = Mathf.Max(0.1f, primary.GetFinalRechargeInterval());
            float rechargeRate = Mathf.Max(0.01f, primary.skillDef.GetRechargeRate(primary));
            return Mathf.Max(0.1f, interval / rechargeRate);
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
            TryFinishReloadOnInterrupt();
            CancelAutoReload();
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

        bool TryFinishReloadOnInterrupt()
        {
            if (!primary || primary.stock >= primary.maxStock)
                return false;

            bool reloading = autoReloadActive ||
                (primary.stock <= 0 && !rechargeBlocked && primary.rechargeStock > 0);
            if (!reloading)
                return false;

            float interval = Mathf.Max(0.01f, primary.GetFinalRechargeInterval());
            float progress = Mathf.Clamp01(primary.rechargeStopwatch / interval);
            float grace = Mathf.Clamp01(DrogozConfig.RocketReloadCancelGrace.Value);
            if (grace <= 0f || progress < grace)
                return false;

            primary.stock = Mathf.Min(primary.maxStock, primary.stock + 1);
            primary.rechargeStopwatch = 0f;
            Log.Debug("Animation", $"Drogoz reload finished on interrupt. progress={progress:0.00} stock={primary.stock}/{primary.maxStock}.");
            return true;
        }

        void OnDisable()
        {
            autoReloadActive = false;
            if (!primary)
                return;
            primary.SetBlockedCooldownSkillState(false);
            primary.rechargeStopwatch = 0f;
            rechargeBlocked = false;
        }
    }
}
