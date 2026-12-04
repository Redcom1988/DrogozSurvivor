using DrogozSurvivor.Components;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozBodyHooks
    {
        internal static BuffDef wyrmJetsAirBuff;
        static bool hooked;

        internal static void Init()
        {
            if (wyrmJetsAirBuff)
                return;

            wyrmJetsAirBuff = Content.CreateAndAddBuff(
                Survivors.Drogoz.DrogozSurvivor.TokenPrefix + "WYRM_JETS_AIR",
                DrogozIcons.LoadEmbeddedSprite("thermalshielding.png"),
                new Color(1f, 0.55f, 0.15f), false, false);
            wyrmJetsAirBuff.isCooldown = false;
            wyrmJetsAirBuff.isHidden = false;

            if (!hooked)
            {
                On.RoR2.HealthComponent.TakeDamage += HandleTakeDamage;
                hooked = true;
            }
        }

        static void HandleTakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig,
            HealthComponent self, DamageInfo damageInfo)
        {
            CharacterBody body = self ? self.body : null;
            if (body && body.GetComponent<DrogozMiscComponent>())
                damageInfo.force *= 0.5f;

            if (NetworkServer.active && damageInfo.damage > 0f && body)
            {
                if (body.characterMotor && !body.characterMotor.isGrounded)
                {
                    DrogozMiscComponent talents = body.GetComponent<DrogozMiscComponent>();
                    bool hasWyrmJetsAirBuff = wyrmJetsAirBuff &&
                        body.GetBuffCount(wyrmJetsAirBuff.buffIndex) > 0;
                    if (hasWyrmJetsAirBuff || (talents && talents.HasWyrmJets))
                    {
                        float reduction = Mathf.Clamp01(DrogozConfig.WyrmJetsAirDamageReduction.Value);
                        if (reduction > 0f)
                        {
                            float before = damageInfo.damage;
                            damageInfo.damage *= 1f - reduction;
                            Log.Debug("Talents", $"Wyrm Jets reduced airborne damage body={body.name} reduction={reduction:0.00} before={before:0.0} after={damageInfo.damage:0.0}");
                        }
                    }
                }

                // Card-specific take-damage effects are handled in DrogozCards.


                if (DrogozIronclad.buffDef && body.HasBuff(DrogozIronclad.buffDef.buffIndex))
                {
                    DrogozMiscComponent talents = body.GetComponent<DrogozMiscComponent>();
                    bool enhanced = talents && talents.HasReignOfTerror;
                    float ironcladReduction = enhanced ? 0.33f : 0.20f;
                    float before = damageInfo.damage;
                    damageInfo.damage *= 1f - ironcladReduction;
                    Log.Debug("Abilities", $"Ironclad reduced damage body={body.name} reduction={ironcladReduction:0.00} enhanced={enhanced} before={before:0.0} after={damageInfo.damage:0.0}");
                }

                DrogozCards.ApplyTakeDamageCardEffects(self, body, damageInfo);
            }

            orig(self, damageInfo);
        }
    }
}
