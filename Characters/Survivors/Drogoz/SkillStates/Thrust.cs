using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class Thrust : BaseSkillState
    {
        float duration;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = Mathf.Max(0.05f, DrogozConfig.ThrustDuration.Value);
            PlayCrossfade("FullBody, Override", "Thrust", 0.10f);
            DrogozSounds.PlayThrust(characterBody ? characterBody.corePosition : transform.position);

            if (isAuthority)
            {
                DrogozAfterburner.Apply(characterBody, DrogozConfig.ThrustFuelEfficiencyDuration.Value);
                DrogozCards.ApplyThrustPlating(characterBody);
                DrogozCards.HealEmergencyFlare(characterBody);
                DrogozBooster booster = GetComponent<DrogozBooster>();
                if (booster)
                {
                    booster.ForceFlightAnimation();
                    booster.PulseThrustVFX(Mathf.Max(duration, 1f));
                    booster.PulseFuelEfficiency(DrogozConfig.ThrustFuelEfficiencyDuration.Value,
                        DrogozConfig.ThrustFuelEfficiencyReduction.Value);
                    float refillPercent = Mathf.Clamp01(DrogozConfig.ThrustBoosterRefillPercent.Value);
                    booster.SetFuel(booster.Fuel + booster.FuelCapacity * refillPercent);
                }

                if (characterMotor)
                {
                    float forceMultiplier = DrogozCards.GetThrustForceMultiplier(characterBody);
                    float momentumOverride = Mathf.Clamp01(DrogozConfig.ThrustMomentumOverride.Value);
                    Vector3 retainedVelocity = characterMotor.velocity * (1f - momentumOverride);
                    characterMotor.velocity = retainedVelocity;
                    characterMotor.ApplyForce(Vector3.up * 6f * forceMultiplier, true, false);

                    Vector3 direction = inputBank ? inputBank.aimDirection : transform.forward;
                    direction.y = 0f;
                    if (direction.sqrMagnitude > 0.0001f)
                        direction.Normalize();

                    Vector3 velocity = characterMotor.velocity;
                    velocity += direction * Mathf.Max(0f, DrogozConfig.ThrustForwardVelocity.Value) * forceMultiplier;
                    velocity.y = Mathf.Max(velocity.y,
                        Mathf.Max(0f, DrogozConfig.ThrustUpwardVelocity.Value) * forceMultiplier);
                    characterMotor.velocity = velocity;
                }
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge >= duration && isAuthority)
                outer.SetNextStateToMain();
        }

        public static bool ReduceCooldown(CharacterBody body, float seconds)
        {
            if (!body || seconds <= 0f || !body.skillLocator)
                return false;

            GenericSkill utility = body.skillLocator.utility;
            if (!utility || !utility.skillDef || utility.skillDef.skillName != "DrogozThrust")
                return false;
            if (utility.stock >= utility.maxStock || utility.rechargeStock <= 0 || utility.cooldownRemaining <= 0f)
                return false;

            float oldRemaining = utility.cooldownRemaining;
            float rechargeInterval = utility.GetFinalRechargeInterval();
            utility.rechargeStopwatch = Mathf.Min(rechargeInterval,
                utility.rechargeStopwatch + Mathf.Max(0f, seconds));
            return utility.cooldownRemaining < oldRemaining - 0.0001f;
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
