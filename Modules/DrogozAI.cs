using RoR2;
using RoR2.CharacterAI;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    // Replaces the Commando AI drivers copied from CommandoMonsterMaster
    // with drivers that match the Drogoz kit.
    internal static class DrogozAI
    {
        internal static void Configure(GameObject masterPrefab)
        {
            if (!masterPrefab)
                return;

            AISkillDriver[] oldDrivers = masterPrefab.GetComponents<AISkillDriver>();
            for (int i = 0; i < oldDrivers.Length; i++)
            {
                if (oldDrivers[i])
                    Object.DestroyImmediate(oldDrivers[i]);
            }

            BaseAI baseAI = masterPrefab.GetComponent<BaseAI>();
            if (!baseAI)
                baseAI = masterPrefab.AddComponent<BaseAI>();
            baseAI.aimVectorDampTime = 0.08f;
            baseAI.aimVectorMaxSpeed = 360f;

            // Highest priority first. A driver that cannot run falls through to the next.
            Survivors.Drogoz.DrogozSurvivor survivor = Survivors.Drogoz.DrogozSurvivor.instance;

            AISkillDriver dragonPunch = AddDriver(masterPrefab, "DrogozDragonPunch", SkillSlot.Special,
                minDistance: 5f, maxDistance: 30f,
                movement: AISkillDriver.MovementType.ChaseMoveTarget,
                aim: AISkillDriver.AimType.AtCurrentEnemy,
                button: AISkillDriver.ButtonPressType.PressOnce,
                requireReady: true, requiresLoS: true,
                maxTargetHealthFraction: 0.5f);
            if (survivor != null && survivor.DragonPunchDef != null)
                dragonPunch.requiredSkill = survivor.DragonPunchDef;

            AISkillDriver salvo = AddDriver(masterPrefab, "DrogozSalvo", SkillSlot.Special,
                minDistance: 10f, maxDistance: 55f,
                movement: AISkillDriver.MovementType.Stop,
                aim: AISkillDriver.AimType.AtCurrentEnemy,
                button: AISkillDriver.ButtonPressType.PressOnce,
                requireReady: true, requiresLoS: true);
            if (survivor != null && survivor.SalvoDef != null)
                salvo.requiredSkill = survivor.SalvoDef;

            AddDriver(masterPrefab, "DrogozFireSpit", SkillSlot.Secondary,
                minDistance: 8f, maxDistance: 45f,
                movement: AISkillDriver.MovementType.ChaseMoveTarget,
                aim: AISkillDriver.AimType.AtCurrentEnemy,
                button: AISkillDriver.ButtonPressType.PressOnce,
                requireReady: true, requiresLoS: true);

            AddDriver(masterPrefab, "DrogozThrust", SkillSlot.Utility,
                minDistance: 4f, maxDistance: 25f,
                movement: AISkillDriver.MovementType.FleeMoveTarget,
                aim: AISkillDriver.AimType.AtMoveTarget,
                button: AISkillDriver.ButtonPressType.PressOnce,
                requireReady: true, requiresLoS: false,
                minHealthFraction: 0f, maxHealthFraction: 0.65f);

            AISkillDriver primary = AddDriver(masterPrefab, "DrogozPrimary", SkillSlot.Primary,
                minDistance: 0f, maxDistance: 70f,
                movement: AISkillDriver.MovementType.ChaseMoveTarget,
                aim: AISkillDriver.AimType.AtCurrentEnemy,
                button: AISkillDriver.ButtonPressType.Hold,
                requireReady: false, requiresLoS: true);
            primary.noRepeat = false;

            AISkillDriver chase = AddDriver(masterPrefab, "DrogozChase", SkillSlot.None,
                minDistance: 0f, maxDistance: float.PositiveInfinity,
                movement: AISkillDriver.MovementType.ChaseMoveTarget,
                aim: AISkillDriver.AimType.AtMoveTarget,
                button: AISkillDriver.ButtonPressType.Abstain,
                requireReady: false, requiresLoS: false);
            chase.moveInputScale = 1f;
            chase.noRepeat = false;
        }

        static AISkillDriver AddDriver(GameObject masterPrefab, string name, SkillSlot slot,
            float minDistance, float maxDistance, AISkillDriver.MovementType movement,
            AISkillDriver.AimType aim, AISkillDriver.ButtonPressType button,
            bool requireReady, bool requiresLoS,
            float minHealthFraction = float.NegativeInfinity,
            float maxHealthFraction = float.PositiveInfinity,
            float minTargetHealthFraction = float.NegativeInfinity,
            float maxTargetHealthFraction = float.PositiveInfinity)
        {
            AISkillDriver driver = masterPrefab.AddComponent<AISkillDriver>();
            driver.customName = name;
            driver.skillSlot = slot;
            driver.minDistance = minDistance;
            driver.maxDistance = maxDistance;
            driver.movementType = movement;
            driver.aimType = aim;
            driver.buttonPressType = button;
            driver.requireSkillReady = requireReady;
            driver.selectionRequiresTargetLoS = requiresLoS;
            driver.activationRequiresTargetLoS = requiresLoS;
            driver.minUserHealthFraction = minHealthFraction;
            driver.maxUserHealthFraction = maxHealthFraction;
            driver.minTargetHealthFraction = minTargetHealthFraction;
            driver.maxTargetHealthFraction = maxTargetHealthFraction;
            driver.moveTargetType = AISkillDriver.TargetType.CurrentEnemy;
            driver.minTimeSinceSkillSlotLastActivated = 0f;
            driver.noRepeat = true;
            return driver;
        }
    }
}
