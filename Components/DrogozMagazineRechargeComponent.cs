using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozMagazineRechargeComponent : MonoBehaviour
    {
        GenericSkill primary;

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

            Survivors.Drogoz.DrogozSurvivor survivor = Survivors.Drogoz.DrogozSurvivor.instance;
            if (survivor == null || !survivor.RocketLauncherDef)
                return;

            // Rocket Launcher uses a six-round magazine.
            // Hold the vanilla recharge timer until the magazine is empty.
            // At zero stock, vanilla recharge runs and refills the full magazine.
            if (primary.skillDef == survivor.RocketLauncherDef && primary.stock > 0)
                primary.rechargeStopwatch = 0f;
        }
    }
}
