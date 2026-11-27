using DrogozSurvivor.Components;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozMark
    {
        internal static BuffDef buffDef;
        static bool hooked;

        internal static void Init()
        {
            if (buffDef)
                return;

            buffDef = Content.CreateAndAddBuff("DrogozMark", null,
                new Color(1f, 0.35f, 0.1f), false, true);
            if (!hooked)
            {
                On.RoR2.HealthComponent.TakeDamage += HandleTakeDamage;
                hooked = true;
            }
        }

        internal static void Apply(CharacterBody victim, GameObject source)
        {
            if (!NetworkServer.active || !victim || !source)
                return;

            DrogozMarkComponent mark = victim.GetComponent<DrogozMarkComponent>();
            if (!mark)
                mark = victim.gameObject.AddComponent<DrogozMarkComponent>();
            float duration = Mathf.Max(0.1f, DrogozConfig.MarkDuration.Value);
            mark.AddSource(source, Time.time + duration);
            victim.AddTimedBuff(buffDef, duration);
        }

        static void HandleTakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig,
            HealthComponent self, DamageInfo damageInfo)
        {
            if (NetworkServer.active && damageInfo.damage > 0f && damageInfo.attacker && self.body)
            {
                DrogozMarkComponent mark = self.body.GetComponent<DrogozMarkComponent>();
                if (mark && mark.HasActiveSource(damageInfo.attacker) &&
                    self.body.GetBuffCount(buffDef.buffIndex) > 0 &&
                    (damageInfo.damageType.damageType & DamageType.DoT) == 0)
                {
                    damageInfo.damage *= 1f + Mathf.Max(0f, DrogozConfig.MarkDamageBonus.Value);
                }
            }

            orig(self, damageInfo);
        }
    }
}
