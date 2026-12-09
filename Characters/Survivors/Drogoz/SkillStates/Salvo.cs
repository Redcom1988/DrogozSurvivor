using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class Salvo : BaseSkillState
    {
        // SubSkillsDisplay reads this to link the Salvo Barrage transformation to the Salvo special.
        public static SkillDef barrageSkillDef;

        bool canArm;
        bool began;
        bool lockRequested;
        bool isReign;
        float minArmDuration;
        float chargeDuration;
        float maxChargeDuration;
        int baseAmmo;
        int minAmmo;
        int maxAmmo;
        int restoreAmmo;
        DrogozSalvoModeComponent mode;

        public override void OnEnter()
        {
            base.OnEnter();
            DrogozSounds.PlaySalvoArm(characterBody ? characterBody.corePosition : transform.position);

            DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
            isReign = misc && misc.HasReignOfTerror;
            minArmDuration = 0.08f;
            DrogozMagazineRechargeComponent reload = GetComponent<DrogozMagazineRechargeComponent>();
            if (reload)
                reload.InterruptReload(1f);
            mode = GetComponent<DrogozSalvoModeComponent>();
            if (!mode)
                mode = gameObject.AddComponent<DrogozSalvoModeComponent>();
            GenericSkill special = skillLocator ? skillLocator.special : null;
            if (special && special.skillDef && special.skillDef.skillName == "DrogozSalvo")
                mode.DeferCooldown(special);

            maxChargeDuration = Mathf.Max(0.1f, DrogozConfig.SalvoChargeMaxTime.Value);
            minAmmo = 1;
            maxAmmo = 1;
            baseAmmo = 1;

            if (isAuthority)
            {
                GenericSkill primary = skillLocator ? skillLocator.primary : null;
                if (!primary)
                {
                    mode.StartCooldown();
                    canArm = false;
                }
                else if (!isReign && primary.stock <= 0)
                {
                    if (activatorSkillSlot)
                        activatorSkillSlot.AddOneStock();
                    mode.StartCooldown();
                    canArm = false;
                }
                else
                {
                    // Default Salvo uses the loaded rockets. Enhanced Salvo refills from max
                    // primary stock, so the result is 2x max even when the magazine is low.
                    restoreAmmo = Mathf.Max(0, primary.stock);
                    baseAmmo = Mathf.Max(1, isReign ? primary.maxStock : primary.stock);

                    float minMult = isReign ? Mathf.Max(0.1f, DrogozConfig.SalvoReignMultiplier.Value) : 1f;
                    float maxMult = isReign
                        ? minMult * Mathf.Max(1f, DrogozConfig.SalvoChargeMaxMultiplier.Value)
                        : Mathf.Max(1f, DrogozConfig.SalvoChargeMaxMultiplier.Value);
                    minAmmo = Mathf.Max(1, Mathf.RoundToInt(baseAmmo * minMult));
                    maxAmmo = Mathf.Max(minAmmo, Mathf.RoundToInt(baseAmmo * maxMult));

                    if (isReign)
                    {
                        // Scale arming time with the ammo added by charging.
                        // 0.25s per extra rocket: 12 -> 24 ammo = 3s.
                        maxChargeDuration = Mathf.Max(0.1f,
                            (maxAmmo - minAmmo) * 0.25f);
                    }

                    canArm = true;
                }
            }
            else
            {
                canArm = true;
            }

            // Stretch the arming animation to the full charge time.
            PlayCrossfade("FullBody, Override", "SalvoArm", "SalvoArm.playbackRate", maxChargeDuration, 0.10f);
            StartAimMode(GetAimRay(), maxChargeDuration + 2f);
            mode.SetCharge(0f, isReign);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!isAuthority)
                return;
            if (!canArm)
            {
                outer.SetNextStateToMain();
                return;
            }

            bool held = IsKeyDownAuthority();
            if (fixedAge >= minArmDuration && held)
            {
                chargeDuration = Mathf.Min(maxChargeDuration, chargeDuration + Time.fixedDeltaTime);
            }

            float t = Mathf.Clamp01(chargeDuration / maxChargeDuration);

            if (!began)
            {
                // Enter Salvo/Barrage mode immediately; ammo ramps while charging.
                began = mode.Begin(characterBody, minAmmo, minArmDuration, minAmmo, maxAmmo);
                if (!began)
                {
                    mode.StartCooldown();
                    outer.SetNextStateToMain();
                    return;
                }
            }

            if (mode)
            {
                mode.SetCharge(t, isReign);
                mode.UpdateAmmoFromCharge(t);
            }

            // Hold to charge, release to lock. Primary fires barrage after arm time.
            bool canRelease = fixedAge >= minArmDuration;
            bool shouldLock = canRelease && (!held || t >= 1f);
            if (!shouldLock)
                return;

            if (mode)
                mode.UpdateAmmoFromCharge(t);
            if (DrogozConfig.SalvoCooldownOnArm.Value && mode)
                mode.StartCooldown();
            lockRequested = true;
            outer.SetNextStateToMain();
        }

        public override void OnExit()
        {
            base.OnExit();
            if (!isAuthority)
                return;
            if (mode)
                mode.ClearCharge();
            if (began)
            {
                // Sprint (canceledFromSprinting) or another interrupt cancels the charge.
                // Revert the Salvo mode without consuming ammo or starting a barrage.
                if (!lockRequested)
                {
                    mode.AbortCharge(restoreAmmo);
                    // Refund the Special stock consumed on activation so the player can retry.
                    if (activatorSkillSlot)
                        activatorSkillSlot.AddOneStock();
                }
                return;
            }
            if (!canArm || !mode)
                return;
            mode.StartCooldown();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
