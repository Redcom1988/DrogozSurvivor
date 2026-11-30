using DrogozSurvivor.Components;
using DrogozSurvivor.SkillStates;
using DrogozSurvivor.Survivors.Drogoz;
using RoR2;
using UnityEngine;
using DrogozSurvivorCharacter = DrogozSurvivor.Survivors.Drogoz.DrogozSurvivor;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozDebugCommands
    {
        [ConCommand(commandName = "drogoz_thrust_refund", flags = ConVarFlags.Cheat,
            helpText = "Removes seconds from the sender's Thrust cooldown. Usage: drogoz_thrust_refund [seconds]")]
        private static void CCRefundThrust(ConCommandArgs args)
        {
            CharacterBody body = args.TryGetSenderBody();
            if (!IsDrogoz(body))
            {
                args.Log("The sender must be Drogoz.");
                return;
            }

            float seconds = DrogozConfig.ThrustRefundPerEnemy.Value;
            float? argument = args.TryGetArgFloat(0);
            if (argument.HasValue)
                seconds = Mathf.Max(0f, argument.Value);

            float before = body.skillLocator.utility ? body.skillLocator.utility.cooldownRemaining : 0f;
            bool changed = Thrust.ReduceCooldown(body, seconds);
            float after = body.skillLocator.utility ? body.skillLocator.utility.cooldownRemaining : 0f;
            args.Log(changed
                ? "Thrust cooldown: " + before.ToString("0.00") + "s -> " + after.ToString("0.00") + "s"
                : "Thrust has no active cooldown to reduce.");
        }

        [ConCommand(commandName = "drogoz_booster_fuel", flags = ConVarFlags.Cheat,
            helpText = "Sets the sender's Booster fuel from 0 to 100. Usage: drogoz_booster_fuel [percent]")]
        private static void CCSetBoosterFuel(ConCommandArgs args)
        {
            CharacterBody body = args.TryGetSenderBody();
            if (!IsDrogoz(body))
            {
                args.Log("The sender must be Drogoz.");
                return;
            }

            DrogozBooster booster = body.GetComponent<DrogozBooster>();
            if (!booster)
            {
                args.Log("Drogoz has no Booster component.");
                return;
            }

            float percent = 100f;
            float? argument = args.TryGetArgFloat(0);
            if (argument.HasValue)
                percent = Mathf.Clamp(argument.Value, 0f, 100f);
            booster.SetFuel(booster.FuelCapacity * percent * 0.01f);
            args.Log("Booster fuel: " + Mathf.RoundToInt(booster.FuelPercent * 100f) + "%");
        }

        [ConCommand(commandName = "drogoz_test_cards", flags = ConVarFlags.Cheat,
            helpText = "Tests every selected loadout card and restores health, fuel, ammo, and cooldowns.")]
        private static void CCTestCards(ConCommandArgs args)
        {
            CharacterBody body = args.TryGetSenderBody();
            if (!IsDrogoz(body))
            {
                args.Log("The sender must be Drogoz.");
                return;
            }
            DrogozCardSelfTest.Run(body, args.Log);
        }

        static bool IsDrogoz(CharacterBody body)
        {
            return body && body.gameObject.name == DrogozSurvivorCharacter.BodyName;
        }
    }
}
