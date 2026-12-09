using DrogozSurvivor.Modules;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozSalvoModeComponent : MonoBehaviour
    {
        GenericSkill primary;
        SkillTransformationController transformation;
        bool manualOverride;
        bool active;
        GenericSkill cooldownSkill;
        bool cooldownDeferred;
        bool cardBarrageActive;
        float baseRefundUsed;
        float cardRefundUsed;
        float cardHealPercentUsed;
        float cardFuelPercentUsed;
        int cardAmmo;
        int pendingRockets;
        int salvoHitCount;
        float charge01;
        bool charging;
        bool reignCharge;
        bool armed;
        float armTimeRemaining;
        int minAmmo;
        int maxAmmo;

        public SkillDef primarySkillOverride;

        public bool IsActive => active;
        public bool CardBarrageActive => cardBarrageActive;
        public float BaseRefundUsed => baseRefundUsed;
        public float CardRefundUsed => cardRefundUsed;
        public float CardHealPercentUsed => cardHealPercentUsed;
        public float CardFuelPercentUsed => cardFuelPercentUsed;
        public int CardAmmo => cardAmmo;
        public bool HasPendingRockets => pendingRockets > 0;
        public int PendingRocketCount => pendingRockets;
        public int SalvoHitCount => salvoHitCount;
        public float Charge01 => charge01;
        public bool IsCharging => charging;
        public bool IsReignCharging => reignCharge;
        public bool IsArmed => armed;

        public void BeginCardBarrage()
        {
            cardBarrageActive = true;
            baseRefundUsed = 0f;
            cardRefundUsed = 0f;
            cardHealPercentUsed = 0f;
            cardFuelPercentUsed = 0f;
            cardAmmo = 0;
            pendingRockets = 0;
            salvoHitCount = 0;
        }

        public void EndCardBarrage()
        {
            cardBarrageActive = false;
            baseRefundUsed = 0f;
            cardRefundUsed = 0f;
            cardHealPercentUsed = 0f;
            cardFuelPercentUsed = 0f;
            cardAmmo = 0;
            pendingRockets = 0;
            salvoHitCount = 0;
        }

        public void RegisterSalvoHit()
        {
            if (!cardBarrageActive)
                return;
            salvoHitCount++;
        }

        public void AddBaseRefund(float amount)
        {
            baseRefundUsed += Mathf.Max(0f, amount);
        }

        public void AddCardRefund(float amount)
        {
            cardRefundUsed += Mathf.Max(0f, amount);
        }

        public void AddCardHealPercent(float amount)
        {
            cardHealPercentUsed += Mathf.Max(0f, amount);
        }

        public void AddCardFuelPercent(float amount)
        {
            cardFuelPercentUsed += Mathf.Max(0f, amount);
        }

        public bool AddCardAmmo(int amount)
        {
            if (!cardBarrageActive || amount <= 0 || cardAmmo >= DrogozCards.HotSwapSalvoExtraCap)
                return false;
            cardAmmo = Mathf.Min(cardAmmo + amount, DrogozCards.HotSwapSalvoExtraCap);
            return true;
        }

        public bool ConsumeCardAmmo()
        {
            if (cardAmmo <= 0)
                return false;
            cardAmmo--;
            return true;
        }

        internal void DebugBeginCardBarrage()
        {
            BeginCardBarrage();
        }

        internal void DebugEndCardBarrage()
        {
            EndCardBarrage();
        }

        public void RegisterRocket()
        {
            if (cardBarrageActive)
                pendingRockets++;
        }

        public void UnregisterRocket()
        {
            if (pendingRockets > 0)
                pendingRockets--;
        }

        public int TotalAmmo(GenericSkill slot)
        {
            return Mathf.Max(0, slot ? slot.stock : 0) + cardAmmo;
        }

        public void DeferCooldown(GenericSkill skill)
        {
            if (!skill || !skill.skillDef || skill.skillDef.skillName != "DrogozSalvo")
                return;
            cooldownSkill = skill;
            cooldownDeferred = true;
            cooldownSkill.rechargeStopwatch = 0f;
        }

        public void StartCooldown()
        {
            if (!cooldownDeferred)
                return;
            cooldownDeferred = false;
            if (cooldownSkill)
                cooldownSkill.rechargeStopwatch = 0f;
            cooldownSkill = null;
        }

        void FixedUpdate()
        {
            if (cooldownDeferred && cooldownSkill)
                cooldownSkill.rechargeStopwatch = 0f;

            if (active && !armed)
            {
                armTimeRemaining -= Time.fixedDeltaTime;
                if (armTimeRemaining <= 0f)
                {
                    armTimeRemaining = 0f;
                    armed = true;
                }
            }
        }

        SkillDef BarrageSkill => primarySkillOverride ?
            primarySkillOverride : Survivors.Drogoz.DrogozSurvivor.instance?.SalvoBarrageDef;

        public bool Begin(CharacterBody body, int? ammoOverride = null)
        {
            return Begin(body, ammoOverride, 0f, 0, 0);
        }

        public bool Begin(CharacterBody body, int? ammoOverride, float armDuration, int minAmmoOverride, int maxAmmoOverride)
        {
            if (active || !body || !body.skillLocator || !body.skillLocator.primary)
                return false;
            if (Survivors.Drogoz.DrogozSurvivor.instance == null)
                return false;

            primary = body.skillLocator.primary;
            if (primary.skillDef != Survivors.Drogoz.DrogozSurvivor.instance.RocketLauncherDef)
                return false;

            transformation = GetComponent<SkillTransformationController>();
            manualOverride = false;
            int requestedAmmo = ammoOverride ?? Mathf.Max(1, primary.maxStock);
            maxAmmo = Mathf.Max(1, primary.maxStock * 8);
            minAmmo = Mathf.Clamp(minAmmoOverride > 0 ? minAmmoOverride : requestedAmmo, 1, maxAmmo);
            maxAmmo = Mathf.Clamp(maxAmmoOverride > 0 ? maxAmmoOverride : Mathf.Max(minAmmo, requestedAmmo), minAmmo, maxAmmo);
            int ammo = Mathf.Clamp(requestedAmmo, 0, maxAmmo);
            if (transformation)
            {
                transformation.SetAllOverrides();
                if (primary.skillDef != BarrageSkill)
                {
                    primary.SetSkillOverride(this,
                        BarrageSkill,
                        GenericSkill.SkillOverridePriority.Upgrade);
                    manualOverride = true;
                }
            }
            else
            {
                primary.SetSkillOverride(this,
                    BarrageSkill,
                    GenericSkill.SkillOverridePriority.Upgrade);
                manualOverride = true;
            }
            primary.stock = ammo;
            armed = armDuration <= 0f;
            armTimeRemaining = Mathf.Max(0f, armDuration);
            active = true;
            return true;
        }

        public void UpdateAmmoFromCharge(float t)
        {
            if (!active || !primary)
                return;
            int cap = maxAmmo > 0 ? maxAmmo : Mathf.Max(1, primary.maxStock * 8);
            int target = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(minAmmo, cap, Mathf.Clamp01(t))), 0, cap);
            if (primary.stock != target)
                primary.stock = target;
        }

        public void SetCharge(float value01, bool reign)
        {
            charging = true;
            charge01 = Mathf.Clamp01(value01);
            reignCharge = reign;
        }

        public void ClearCharge()
        {
            charging = false;
            charge01 = 0f;
            reignCharge = false;
        }

        /// <summary>
        /// Cancel a charge that never fired (sprint or other interrupt).
        /// Reverts the primary override and restores the pre-charge ammo.
        /// </summary>
        public void AbortCharge(int restoreAmmo)
        {
            ClearCharge();
            if (!active)
                return;
            active = false;
            armed = false;
            armTimeRemaining = 0f;
            minAmmo = 0;
            maxAmmo = 0;
            if (primary)
            {
                if (manualOverride)
                    primary.UnsetSkillOverride(this, BarrageSkill, GenericSkill.SkillOverridePriority.Upgrade);
                primary.stock = Mathf.Max(0, restoreAmmo);
                primary.rechargeStopwatch = 0f;
            }
            if (!transformation)
                transformation = GetComponent<SkillTransformationController>();
            if (transformation)
                transformation.UnSetAllOverrides();
            transformation = null;
            manualOverride = false;
            if (cooldownDeferred)
                StartCooldown();
        }

        public void End()
        {
            ClearCharge();
            EndCardBarrage();
            if (cooldownDeferred)
                StartCooldown();
            if (!active)
            {
                CharacterBody body = GetComponent<CharacterBody>();
                GenericSkill slot = primary ? primary :
                    body && body.skillLocator ? body.skillLocator.primary : null;
                if (!slot || slot.skillDef != BarrageSkill)
                    return;
                primary = slot;
            }
            active = false;
            armed = false;
            armTimeRemaining = 0f;
            minAmmo = 0;
            maxAmmo = 0;
            if (!transformation)
                transformation = GetComponent<SkillTransformationController>();
            if (primary)
            {
                if (manualOverride)
                    primary.UnsetSkillOverride(this,
                        BarrageSkill,
                        GenericSkill.SkillOverridePriority.Upgrade);
                if (transformation)
                    transformation.UnSetAllOverrides();
                primary.stock = 0;
                primary.rechargeStopwatch = 0f;
            }
            transformation = null;
            manualOverride = false;
        }

        void OnDisable()
        {
            End();
        }
    }
}
