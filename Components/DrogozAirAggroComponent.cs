using DrogozSurvivor.Modules;
using RoR2;
using RoR2.CharacterAI;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozAirAggroComponent : MonoBehaviour
    {
        const float EasyTargetDuration = 0.35f;
        const float EasyTargetRefreshInterval = 0.25f;

        CharacterBody body;
        float nextCheck;
        float nextEasyTargetRefresh;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
        }

        void FixedUpdate()
        {
            if (!NetworkServer.active || !body)
                return;

            bool canApply = DrogozConfig.AirAggroEnabled.Value && body.isPlayerControlled &&
                body.healthComponent && body.healthComponent.alive && body.characterMotor &&
                !body.characterMotor.isGrounded;
            if (!canApply)
            {
                DrogozEasyTarget.Remove(body);
                return;
            }

            if (Time.time >= nextEasyTargetRefresh)
            {
                DrogozEasyTarget.Apply(body, EasyTargetDuration);
                nextEasyTargetRefresh = Time.time + EasyTargetRefreshInterval;
            }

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
                TeamComponent enemyTeam = ai.body.teamComponent;
                if (!enemyTeam || enemyTeam.teamIndex == team || enemyTeam.teamIndex == TeamIndex.Neutral)
                    continue;
                if ((ai.body.corePosition - body.corePosition).sqrMagnitude > radiusSqr)
                    continue;
                if (!HasLineOfSight(ai.body.corePosition, body.corePosition))
                    continue;
                if (UnityEngine.Random.value > chance)
                    continue;

                ai.currentEnemy.gameObject = body.gameObject;
                ai.enemyAttention = Mathf.Max(ai.enemyAttention, attention);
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
