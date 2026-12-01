using DrogozSurvivor.Modules;
using RoR2;
using RoR2.CharacterAI;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozSittingDuckComponent : MonoBehaviour
    {
        CharacterBody body;
        float nextCheck;
        public bool IsActive { get; private set; }

        void Awake()
        {
            body = GetComponent<CharacterBody>();
        }

        internal void SetActive(bool active)
        {
            IsActive = active;
            if (active)
                DrogozSittingDuck.Apply(body);
            else
                DrogozSittingDuck.Remove(body);
        }

        void FixedUpdate()
        {
            if (!body || (!NetworkServer.active && !body.hasEffectiveAuthority))
                return;
            if (!IsActive || !body.healthComponent || !body.healthComponent.alive)
            {
                DrogozSittingDuck.Remove(body);
                return;
            }

            DrogozSittingDuck.Apply(body);
            if (!NetworkServer.active)
                return;
            if (Time.time < nextCheck)
                return;
            nextCheck = Time.time + Mathf.Max(0.05f, DrogozConfig.SittingDuckCheckInterval.Value);
            FocusEnemies();
        }

        void FocusEnemies()
        {
            float radius = Mathf.Max(1f, DrogozConfig.SittingDuckRadius.Value);
            float radiusSqr = radius * radius;
            float attention = Mathf.Max(0.1f, DrogozConfig.SittingDuckAttention.Value);
            bool affectUntargeted = DrogozConfig.SittingDuckAffectsUntargeted.Value;
            TeamIndex team = body.teamComponent ? body.teamComponent.teamIndex : TeamIndex.Neutral;

            System.Collections.Generic.List<BaseAI> enemies = InstanceTracker.GetInstancesList<BaseAI>();
            for (int i = 0; i < enemies.Count; i++)
            {
                BaseAI ai = enemies[i];
                if (!ai || !ai.body || !ai.body.healthComponent || !ai.body.healthComponent.alive)
                    continue;
                GameObject currentTarget = ai.currentEnemy.gameObject;
                if (currentTarget == body.gameObject)
                    continue;
                if (!affectUntargeted && !currentTarget)
                    continue;

                TeamComponent enemyTeam = ai.body.teamComponent;
                if (!enemyTeam || enemyTeam.teamIndex == team || enemyTeam.teamIndex == TeamIndex.Neutral)
                    continue;

                float drogozDistanceSqr = (ai.body.corePosition - body.corePosition).sqrMagnitude;
                if (drogozDistanceSqr > radiusSqr)
                    continue;
                if (!HasLineOfSight(ai.body.corePosition, body.corePosition))
                    continue;

                ai.currentEnemy.gameObject = body.gameObject;
                ai.enemyAttention = Mathf.Max(ai.enemyAttention, attention);
            }
        }

        void OnDisable()
        {
            IsActive = false;
            DrogozSittingDuck.Remove(body);
        }

        static bool HasLineOfSight(Vector3 origin, Vector3 target)
        {
            Vector3 direction = target - origin;
            float distance = direction.magnitude;
            if (distance < 0.01f)
                return true;
            return !Physics.Raycast(origin, direction / distance, out _,
                distance - 0.25f, LayerIndex.world.mask);
        }
    }
}
