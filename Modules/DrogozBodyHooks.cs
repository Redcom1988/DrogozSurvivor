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
                On.RoR2.CharacterBody.RecalculateStats += HandleRecalculateStats;
                hooked = true;
            }
        }

        static readonly System.Reflection.MethodInfo MaxJumpCountSetter =
            typeof(CharacterBody).GetProperty(nameof(CharacterBody.maxJumpCount),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
            ?.GetSetMethod(true);

        static void SetMaxJumpCount(CharacterBody body, int value)
        {
            if (body == null || MaxJumpCountSetter == null)
                return;
            MaxJumpCountSetter.Invoke(body, new object[] { value });
        }

        static void HandleRecalculateStats(On.RoR2.CharacterBody.orig_RecalculateStats orig, CharacterBody self)
        {
            int preMaxJumpCount = self ? self.maxJumpCount : 1;
            int preBaseJumpCount = self ? self.baseJumpCount : 1;
            orig(self);
            if (!self || !self.GetComponent<DrogozMiscComponent>())
                return;

            // Capture final jump bonus (vanilla + modded) before forcing jumps off.
            int extraJumps = Mathf.Max(0, self.maxJumpCount - Mathf.Max(1, self.baseJumpCount));
            int preExtra = Mathf.Max(0, preMaxJumpCount - Mathf.Max(1, preBaseJumpCount));
            if (preExtra > extraJumps) extraJumps = preExtra;

            DrogozBooster booster = self.GetComponent<DrogozBooster>();
            if (booster)
                booster.SetExtraJumpBonus(extraJumps);

            self.baseJumpCount = 1;
            SetMaxJumpCount(self, 1);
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
