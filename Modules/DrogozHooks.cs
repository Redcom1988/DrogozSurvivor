using DrogozSurvivor.Components;
using RoR2;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozHooks
    {
        internal static event Action<DamageReport> OnCharacterDeathServer;
        internal static event Action<DamageReport> OnServerDamageDealt;

        static bool hooked;

        internal static void Init()
        {
            if (hooked)
                return;

            On.RoR2.SetStateOnHurt.SetStun += OnSetStun;
            On.RoR2.SetStateOnHurt.SetFrozen += OnSetFrozen;
            On.RoR2.SetStateOnHurt.SetShock += OnSetShock;
            On.RoR2.HealthComponent.TakeDamage += OnTakeDamage;

            GlobalEventManager.onServerDamageDealt += HandleServerDamageDealt;
#pragma warning disable CS0618
            GlobalEventManager.onCharacterDeathGlobal += HandleCharacterDeath;
#pragma warning restore CS0618

            hooked = true;
        }

        static bool ShouldIgnoreCrowdControl(SetStateOnHurt self)
        {
            if (!self)
                return false;
            CharacterBody body = self.targetStateMachine ? self.targetStateMachine.GetComponent<CharacterBody>() : self.GetComponent<CharacterBody>();
            if (!body)
                return false;
            if (DrogozSittingDuck.buffDef && body.HasBuff(DrogozSittingDuck.buffDef))
                return true;
            DrogozDragonPunchComponent punch = body.GetComponent<DrogozDragonPunchComponent>();
            return punch && punch.IsFlying;
        }

        static bool IsPunching(CharacterBody body)
        {
            if (!body)
                return false;
            if (DrogozSittingDuck.buffDef && body.HasBuff(DrogozSittingDuck.buffDef))
                return true;
            DrogozDragonPunchComponent punch = body.GetComponent<DrogozDragonPunchComponent>();
            return punch && punch.IsFlying;
        }

        static void OnSetStun(On.RoR2.SetStateOnHurt.orig_SetStun orig, SetStateOnHurt self, float duration)
        {
            if (ShouldIgnoreCrowdControl(self))
                return;
            orig(self, duration);
        }

        static void OnSetFrozen(On.RoR2.SetStateOnHurt.orig_SetFrozen orig, SetStateOnHurt self, float duration)
        {
            if (ShouldIgnoreCrowdControl(self))
                return;
            orig(self, duration);
        }

        static void OnSetShock(On.RoR2.SetStateOnHurt.orig_SetShock orig, SetStateOnHurt self, float duration)
        {
            if (ShouldIgnoreCrowdControl(self))
                return;
            orig(self, duration);
        }

        static void OnTakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig, HealthComponent self, DamageInfo damageInfo)
        {
            if (self && self.body && damageInfo != null && IsPunching(self.body))
                damageInfo.damageType.damageType &= ~DamageType.Freeze2s;
            orig(self, damageInfo);
        }

        static void HandleServerDamageDealt(DamageReport report)
        {
            if (!NetworkServer.active || report == null)
                return;
            OnServerDamageDealt?.Invoke(report);
        }

        static void HandleCharacterDeath(DamageReport report)
        {
            if (!NetworkServer.active || report == null)
                return;
            OnCharacterDeathServer?.Invoke(report);
        }
    }
}
