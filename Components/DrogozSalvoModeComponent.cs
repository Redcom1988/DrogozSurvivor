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
        bool enhancedDamageBoost;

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
        public bool EnhancedDamageBoost => enhancedDamageBoost;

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
            enhancedDamageBoost = false;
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
            enhancedDamageBoost = false;
        }

        public void RegisterSalvoHit()
        {
            if (!cardBarrageActive)
                return;
            salvoHitCount++;
            if (salvoHitCount >= 20)
                enhancedDamageBoost = true;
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
        }

        SkillDef BarrageSkill => primarySkillOverride ?
            primarySkillOverride : Survivors.Drogoz.DrogozSurvivor.instance?.SalvoBarrageDef;

        public bool Begin(CharacterBody body, int? ammoOverride = null)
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
            int requestedAmmo = ammoOverride ??
                Mathf.Clamp(DrogozConfig.ReignOfTerrorAmmo.Value, 1, primary.maxStock);
            int ammo = Mathf.Clamp(requestedAmmo, 1, primary.maxStock);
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
            active = true;
            return true;
        }

        public void End()
        {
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
