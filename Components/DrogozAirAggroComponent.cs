using DrogozSurvivor.Modules;
using RoR2;
using RoR2.CharacterAI;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozAirAggroComponent : MonoBehaviour
    {
        CharacterBody body;
        float nextCheck;
        bool lastEasyTarget;
        float nextStateLog;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
        }

        void FixedUpdate()
        {
            if (!body || (!NetworkServer.active && !body.hasEffectiveAuthority))
                return;

            DrogozSittingDuckComponent sittingDuck = body.GetComponent<DrogozSittingDuckComponent>();
            if (sittingDuck && sittingDuck.IsActive)
            {
                DrogozEasyTarget.Remove(body);
                return;
            }

            bool canApply = DrogozConfig.AirAggroEnabled.Value && body.isPlayerControlled &&
                body.healthComponent && body.healthComponent.alive && body.characterMotor &&
                !body.characterMotor.isGrounded;
            if (canApply != lastEasyTarget || Time.time >= nextStateLog)
            {
                Log.Debug("Buffs", $"Easy Target state body={body.name} airborne={canApply} server={NetworkServer.active} authority={body.hasEffectiveAuthority} player={body.isPlayerControlled} alive={(body.healthComponent && body.healthComponent.alive)} grounded={(body.characterMotor && body.characterMotor.isGrounded)} enabled={DrogozConfig.AirAggroEnabled.Value} buffCount={(DrogozEasyTarget.buffDef ? body.GetBuffCount(DrogozEasyTarget.buffDef.buffIndex) : -1)}");
                lastEasyTarget = canApply;
                nextStateLog = Time.time + 2f;
            }
            if (!canApply)
            {
                DrogozEasyTarget.Remove(body);
                return;
            }

            DrogozEasyTarget.Apply(body);
            if (!NetworkServer.active)
                return;

            if (Time.time < nextCheck)
                return;
            nextCheck = Time.time + Mathf.Max(0.1f, DrogozConfig.AirAggroCheckInterval.Value);
            FocusEnemy();
        }

        void FocusEnemy()
        {
            float radius = Mathf.Max(1f, DrogozConfig.AirAggroRadius.Value);
            float radiusSqr = radius * radius;
            float chance = Mathf.Clamp01(DrogozConfig.AirAggroChance.Value);
            float maxDistanceRatio = Mathf.Max(1f, DrogozConfig.AirAggroMaxDistanceRatio.Value);
            float attention = Mathf.Max(0.1f, DrogozConfig.AirAggroAttentionDuration.Value);
            TeamIndex team = body.teamComponent ? body.teamComponent.teamIndex : TeamIndex.Neutral;

            System.Collections.Generic.List<BaseAI> enemies =
                InstanceTracker.GetInstancesList<BaseAI>();
            for (int i = 0; i < enemies.Count; i++)
            {
                BaseAI ai = enemies[i];
                if (!ai || !ai.body || !ai.body.healthComponent || !ai.body.healthComponent.alive ||
                    !ai.currentEnemy.gameObject || ai.currentEnemy.gameObject == body.gameObject)
                    continue;
                GameObject currentTarget = ai.currentEnemy.gameObject;
                TeamComponent enemyTeam = ai.body.teamComponent;
                if (!enemyTeam || enemyTeam.teamIndex == team || enemyTeam.teamIndex == TeamIndex.Neutral)
                    continue;
                float drogozDistance = Vector3.Distance(ai.body.corePosition, body.corePosition);
                if (drogozDistance * drogozDistance > radiusSqr)
                    continue;
                if (!HasLineOfSight(ai.body.corePosition, body.corePosition))
                    continue;

                CharacterBody targetBody = currentTarget.GetComponent<CharacterBody>();
                Vector3 targetPosition = targetBody ? targetBody.corePosition : currentTarget.transform.position;
                float targetDistance = Vector3.Distance(ai.body.corePosition, targetPosition);
                float distanceRatio = targetDistance > 0.01f ? drogozDistance / targetDistance : 1f;
                if (distanceRatio > maxDistanceRatio)
                    continue;
                float weightedChance = chance * (1f - Mathf.InverseLerp(1f, maxDistanceRatio,
                    Mathf.Clamp(distanceRatio, 1f, maxDistanceRatio)));
                if (UnityEngine.Random.value > weightedChance)
                    continue;

                ai.currentEnemy.gameObject = body.gameObject;
                ai.enemyAttention = Mathf.Max(ai.enemyAttention, attention);
                Log.Debug("Buffs", $"Easy Target retarget enemy={ai.body.name} drogozDistance={drogozDistance:0.0} targetDistance={targetDistance:0.0} ratio={distanceRatio:0.00} chance={weightedChance:0.000}");
                break;
            }
        }

        void OnDisable()
        {
            DrogozEasyTarget.Remove(body);
        }

        static bool HasLineOfSight(Vector3 origin, Vector3 target)
        {
            Vector3 direction = target - origin;
            float distance = direction.magnitude;
            if (distance < 0.01f)
                return true;
            return !Physics.Raycast(origin, direction / distance, out RaycastHit hit,
                distance - 0.25f, LayerIndex.world.mask);
        }
    }
}
