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

        public SkillDef primarySkillOverride;

        public bool IsActive => active;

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
