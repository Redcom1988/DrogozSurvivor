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

            BuffDef branded = DLC4Content.Buffs.MalignantAttraction;
            Sprite icon = DrogozIcons.LoadBuffIcon(null, null, null,
                "draconicbrand.png", out string iconSource);
            buffDef = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "DRACONIC_BRAND",
                icon, branded ? branded.buffColor : new Color(1f, 0.35f, 0.1f), false, true);
            Log.Debug("Buffs", $"Draconic Brand custom buff hasIcon={buffDef != null && buffDef.iconSprite != null} source={iconSource}");
            if (!hooked)
            {
                On.RoR2.HealthComponent.TakeDamage += HandleTakeDamage;
                hooked = true;
            }
        }

        internal static void Apply(CharacterBody victim, GameObject source, float bonusDuration = 0f)
        {
            if (!NetworkServer.active || !victim || !source)
                return;

            DrogozMarkComponent mark = victim.GetComponent<DrogozMarkComponent>();
            if (!mark)
                mark = victim.gameObject.AddComponent<DrogozMarkComponent>();
            float duration = Mathf.Max(0.1f, DrogozConfig.MarkDuration.Value + Mathf.Max(0f, bonusDuration));
            mark.AddSource(source, Time.time + duration);
            Log.Debug("Abilities", $"Draconic Brand applied target={victim.name} duration={duration:0.00}s bonus={bonusDuration:0.00}s hasIcon={buffDef != null && buffDef.iconSprite != null}");
            victim.AddTimedBuff(buffDef, duration);
        }

        static void HandleTakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig,
            HealthComponent self, DamageInfo damageInfo)
        {
            if (NetworkServer.active && damageInfo.damage > 0f && self.body &&
                self.body.GetBuffCount(buffDef.buffIndex) > 0)
            {
                damageInfo.damage *= 1f + Mathf.Max(0f, DrogozConfig.MarkDamageBonus.Value);
            }

            orig(self, damageInfo);
        }
    }
}
