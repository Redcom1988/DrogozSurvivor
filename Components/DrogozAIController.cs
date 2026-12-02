using DrogozSurvivor.Modules;
using RoR2;
using RoR2.CharacterAI;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    // Simple aim lead for AI Drogoz. It does not change player aim.
    [DefaultExecutionOrder(1000)]
    public class DrogozAIController : MonoBehaviour
    {
        CharacterBody body;
        InputBankTest inputBank;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            inputBank = GetComponent<InputBankTest>();
        }

        void FixedUpdate()
        {
            if (!body || !inputBank || body.isPlayerControlled)
                return;
            if (!body.master)
                return;
            BaseAI baseAI = body.master.GetComponent<BaseAI>();
            if (!baseAI || !baseAI.currentEnemy.gameObject)
                return;

            CharacterBody targetBody = baseAI.currentEnemy.characterBody;
            if (!targetBody)
                return;

            Vector3 targetPos = baseAI.currentEnemy.bestHurtBox
                ? baseAI.currentEnemy.bestHurtBox.transform.position
                : targetBody.corePosition;
            Vector3 shooterPos = inputBank.aimOrigin;
            Vector3 targetVelocity = GetTargetVelocity(targetBody);

            float projectileSpeed = GetProjectileSpeed();
            Vector3 predicted = PredictPosition(shooterPos, targetPos, targetVelocity, projectileSpeed);
            Vector3 direction = predicted - shooterPos;
            if (direction.sqrMagnitude <= 0.0001f)
                return;
            inputBank.aimDirection = direction.normalized;
        }

        static Vector3 GetTargetVelocity(CharacterBody targetBody)
        {
            if (targetBody.characterMotor)
                return targetBody.characterMotor.velocity;
            Rigidbody rb = targetBody.rigidbody;
            if (rb)
                return rb.velocity;
            return Vector3.zero;
        }

        float GetProjectileSpeed()
        {
            // Lead for the most common projectile. Rocket is the main weapon.
            SkillLocator skillLocator = body.skillLocator;
            if (skillLocator && skillLocator.secondary && skillLocator.secondary.IsReady())
                return Mathf.Max(1f, DrogozConfig.FireSpitSpeed.Value);
            return Mathf.Max(1f, DrogozConfig.RocketSpeed.Value);
        }

        static Vector3 PredictPosition(Vector3 shooterPos, Vector3 targetPos, Vector3 targetVelocity, float projectileSpeed)
        {
            Vector3 toTarget = targetPos - shooterPos;
            float distance = toTarget.magnitude;
            if (distance <= 0.001f || projectileSpeed <= 0.001f)
                return targetPos;

            float time = Mathf.Clamp(distance / projectileSpeed, 0f, 1.5f);
            Vector3 predicted = targetPos + targetVelocity * time;

            // Second pass for better estimate.
            float time2 = Mathf.Clamp(Vector3.Distance(shooterPos, predicted) / projectileSpeed, 0f, 1.5f);
            predicted = targetPos + targetVelocity * time2;
            return predicted;
        }
    }
}
