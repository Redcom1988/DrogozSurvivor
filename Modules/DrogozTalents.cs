using DrogozSurvivor.Components;
using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozTalents
    {
        static bool hooked;

        internal static void Init()
        {
            if (hooked)
                return;
            On.RoR2.HealthComponent.TakeDamage += HandleTakeDamage;
            hooked = true;
        }

        static void HandleTakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig,
            HealthComponent self, DamageInfo damageInfo)
        {
            if (NetworkServer.active && damageInfo.damage > 0f && damageInfo.attacker &&
                damageInfo.inflictor && self.body &&
                (damageInfo.damageType.damageType & DamageType.DoT) == 0)
            {
                CharacterBody attacker = damageInfo.attacker.GetComponent<CharacterBody>();
                DrogozRocketComponent rocket = damageInfo.inflictor.GetComponent<DrogozRocketComponent>();
                if (attacker && attacker != self.body && rocket)
                {
                    DrogozMiscComponent talents = attacker.GetComponent<DrogozMiscComponent>();
                    bool directHit = !damageInfo.HasModdedDamageType(DrogozDamageTypes.RocketSplash);
                    if (directHit && talents && talents.HasFusillade)
                        damageInfo.crit = true;

                    if (damageInfo.HasModdedDamageType(DrogozDamageTypes.SalvoRocket) &&
                        (self.shield > 0f || self.barrier > 0f))
                    {
                        damageInfo.damage *= 1f + Mathf.Max(0f, DrogozConfig.SalvoShieldBonus.Value);
                    }

                    if (damageInfo.HasModdedDamageType(DrogozDamageTypes.FusilladeLifesteal) &&
                        attacker.healthComponent)
                    {
                        attacker.healthComponent.Heal(damageInfo.damage * 0.10f, damageInfo.procChainMask);
                    }

                    DrogozCards.OnRocketHit(attacker, self, damageInfo.inflictor,
                        damageInfo.HasModdedDamageType(DrogozDamageTypes.SalvoRocket), directHit);
                }
            }

            orig(self, damageInfo);
        }
    }
}
