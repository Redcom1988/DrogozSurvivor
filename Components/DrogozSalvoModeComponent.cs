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

        public bool IsActive => active;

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
                if (primary.skillDef != Survivors.Drogoz.DrogozSurvivor.instance.SalvoBarrageDef)
                {
                    primary.SetSkillOverride(this,
                        Survivors.Drogoz.DrogozSurvivor.instance.SalvoBarrageDef,
                        GenericSkill.SkillOverridePriority.Upgrade);
                    manualOverride = true;
                }
            }
            else
            {
                primary.SetSkillOverride(this,
                    Survivors.Drogoz.DrogozSurvivor.instance.SalvoBarrageDef,
                    GenericSkill.SkillOverridePriority.Upgrade);
                manualOverride = true;
            }
            primary.stock = ammo;
            active = true;
            return true;
        }

        public void End()
        {
            if (!active)
            {
                CharacterBody body = GetComponent<CharacterBody>();
                GenericSkill slot = primary ? primary :
                    body && body.skillLocator ? body.skillLocator.primary : null;
                if (!slot || slot.skillDef != Survivors.Drogoz.DrogozSurvivor.instance.SalvoBarrageDef)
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
                        Survivors.Drogoz.DrogozSurvivor.instance.SalvoBarrageDef,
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
