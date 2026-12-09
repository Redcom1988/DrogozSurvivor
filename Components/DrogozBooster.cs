using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozBooster : MonoBehaviour
    {
        public float Fuel { get; private set; }
        public float FuelCapacity { get; private set; }
        public float FuelPercent => FuelCapacity > 0f ? Mathf.Clamp01(Fuel / FuelCapacity) : 0f;
        public bool IsBoosting { get; private set; }
        public bool IsThrustActive => Time.time < thrustActiveUntil;

        const float GroundJumpBoosterDelay = 0.20f;

        CharacterBody body;
        CharacterMotor motor;
        Animator animator;
        float lastFuelUseTime = float.NegativeInfinity;
        bool jumpReleaseRequired;
        bool fuelLockout;
        float originalAirControl;
        bool momentumMode;
        bool forceFlightAnimation;
        bool forceFlightAnimationAirborne;
        bool wasGrounded;
        float boosterDelayUntil;
        float baseFuelCapacity;
        int lastExtraJumps = -1;
        float nextSpeedReport;
        float thrustActiveUntil;
        float fuelEfficiencyUntil;
        float fuelEfficiencyReduction;
        int extraJumpBonusFromStats;

        internal void SetExtraJumpBonus(int extraJumps)
        {
            extraJumpBonusFromStats = Mathf.Max(0, extraJumps);
            ApplyExtraJumpFuel();
        }

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            baseFuelCapacity = Mathf.Max(1f, DrogozConfig.BoosterFuelCapacity.Value);
            FuelCapacity = baseFuelCapacity;
            Fuel = FuelCapacity;
            wasGrounded = true;
            boosterDelayUntil = 0f;
        }

        void Start()
        {
            if (!body)
                return;
            motor = body.characterMotor;
            animator = body.modelLocator ? body.modelLocator.modelTransform ?
                body.modelLocator.modelTransform.GetComponentInChildren<Animator>() : null : null;
        }

        void FixedUpdate()
        {
            if (!body || !motor)
                return;

            float deltaTime = Time.fixedDeltaTime;
            UpdateFuelFromJumpItems();
            float reactivationPercent = Mathf.Clamp01(DrogozConfig.BoosterReactivationPercent.Value);
            if (fuelLockout && Fuel >= FuelCapacity * reactivationPercent)
            {
                fuelLockout = false;
                jumpReleaseRequired = false;
            }
            bool grounded = motor.isGrounded;
            bool alive = body.healthComponent && body.healthComponent.alive;
            bool canControl = alive && body.isPlayerControlled && body.hasEffectiveAuthority && body.inputBank;
            bool jumpDown = canControl && body.inputBank.jump.down;

            if (grounded)
            {
                wasGrounded = true;
                boosterDelayUntil = 0f;
                if (forceFlightAnimationAirborne)
                {
                    forceFlightAnimation = false;
                    forceFlightAnimationAirborne = false;
                }
            }
            else
            {
                if (wasGrounded && jumpDown)
                    boosterDelayUntil = Time.time + GroundJumpBoosterDelay;
                wasGrounded = false;
                if (forceFlightAnimation)
                    forceFlightAnimationAirborne = true;
            }

            if (!jumpDown)
            {
                jumpReleaseRequired = false;
                boosterDelayUntil = 0f;
            }

            bool canBoost = canControl && jumpDown && !jumpReleaseRequired && !fuelLockout &&
                !grounded && Fuel > 0.001f && Time.time >= boosterDelayUntil;
            SetMomentumMode(!grounded, canBoost);

            if (canBoost)
            {
                IsBoosting = true;
                float drainMultiplier = Time.time < fuelEfficiencyUntil ?
                    1f - Mathf.Clamp01(fuelEfficiencyReduction) : 1f;
                Fuel = Mathf.Max(0f, Fuel - Mathf.Max(0f, DrogozConfig.BoosterFuelDrainRate.Value) *
                    drainMultiplier * deltaTime);
                lastFuelUseTime = Time.time;

                DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
                bool wyrmJets = misc && misc.HasWyrmJets;
                float verticalSpeedMultiplier = wyrmJets ?
                    Mathf.Max(1f, DrogozConfig.WyrmJetsVerticalSpeedMultiplier.Value) : 1f;
                float verticalAccelerationMultiplier = wyrmJets ?
                    Mathf.Max(1f, DrogozConfig.WyrmJetsVerticalAccelerationMultiplier.Value) : 1f;
                float controlMultiplier =
                    (wyrmJets ? Mathf.Max(1f, DrogozConfig.WyrmJetsSteeringMultiplier.Value) : 1f) *
                    DrogozCards.GetBoosterControlMultiplier(body);

                float maxLiftSpeed = Mathf.Max(0f,
                    DrogozConfig.BoosterMaxLiftSpeed.Value * verticalSpeedMultiplier);
                float currentLiftSpeed = motor.velocity.y;
                if (currentLiftSpeed < maxLiftSpeed)
                {
                    float liftDelta = Mathf.Min(
                        Mathf.Max(0f, DrogozConfig.BoosterLiftAcceleration.Value * verticalAccelerationMultiplier) * deltaTime,
                        maxLiftSpeed - currentLiftSpeed);
                    motor.ApplyForce(Vector3.up * liftDelta * Mathf.Max(0.01f, motor.mass),
                        true, false);
                    Vector3 correctedLiftVelocity = motor.velocity;
                    if (currentLiftSpeed <= maxLiftSpeed && correctedLiftVelocity.y > maxLiftSpeed)
                    {
                        correctedLiftVelocity.y = maxLiftSpeed;
                        motor.velocity = correctedLiftVelocity;
                    }
                }

                Vector3 moveDirection = body.inputBank.moveVector;
                moveDirection.y = 0f;
                float maxHorizontalSpeed = GetMaxHorizontalSpeed();
                if (moveDirection.sqrMagnitude > 0.0001f)
                {
                    moveDirection.Normalize();
                    Vector3 horizontalVelocity = motor.velocity;
                    horizontalVelocity.y = 0f;
                    float currentHorizontalSpeed = horizontalVelocity.magnitude;
                    if (currentHorizontalSpeed < maxHorizontalSpeed)
                    {
                        // Use a total-speed budget so mixed inputs cannot add extra speed.
                        // Do not clamp the velocity vector. Keep momentum that came from Thrust or rockets.
                        float horizontalDelta = Mathf.Min(
                            Mathf.Max(0f, DrogozConfig.BoosterHorizontalAcceleration.Value) * deltaTime,
                            maxHorizontalSpeed - currentHorizontalSpeed);
                        motor.ApplyForce(moveDirection * horizontalDelta * Mathf.Max(0.01f, motor.mass),
                            true, false);
                    }
                    else if (currentHorizontalSpeed > 0.0001f)
                    {
                        // Add lateral control without raising total speed.
                        float strafeDelta = Mathf.Max(0f, DrogozConfig.BoosterHorizontalAcceleration.Value) *
                            controlMultiplier * deltaTime;
                        Vector3 strafedVelocity = horizontalVelocity + moveDirection * strafeDelta;
                        float speedBudget = Mathf.Max(maxHorizontalSpeed, currentHorizontalSpeed);
                        if (strafedVelocity.magnitude > speedBudget)
                            strafedVelocity = strafedVelocity.normalized * speedBudget;

                        float maxSteerAngle = Mathf.Max(0f, DrogozConfig.BoosterSteeringSpeed.Value) *
                            controlMultiplier * Mathf.Deg2Rad * deltaTime;
                        Vector3 steeredVelocity = Vector3.RotateTowards(strafedVelocity,
                            moveDirection * currentHorizontalSpeed, maxSteerAngle, 0f);
                        motor.velocity = new Vector3(steeredVelocity.x, motor.velocity.y, steeredVelocity.z);
                    }
                }

                Vector3 overspeedVelocity = motor.velocity;
                overspeedVelocity.y = 0f;
                float horizontalSpeed = overspeedVelocity.magnitude;
                if (horizontalSpeed > maxHorizontalSpeed)
                {
                    float fullDragSpeed = Mathf.Max(maxHorizontalSpeed + 0.01f,
                        DrogozConfig.BoosterOverspeedDragFullSpeed.Value);
                    float overspeedRatio = Mathf.Clamp01((horizontalSpeed - maxHorizontalSpeed) /
                        (fullDragSpeed - maxHorizontalSpeed));
                    float minDrag = Mathf.Max(0f, DrogozConfig.BoosterOverspeedDrag.Value);
                    float maxDrag = Mathf.Max(minDrag, DrogozConfig.BoosterOverspeedDragMax.Value);
                    float drag = Mathf.Lerp(minDrag, maxDrag, overspeedRatio * overspeedRatio) * deltaTime;
                    float reducedSpeed = Mathf.MoveTowards(horizontalSpeed, maxHorizontalSpeed, drag);
                    overspeedVelocity = overspeedVelocity.normalized * reducedSpeed;
                    motor.velocity = new Vector3(overspeedVelocity.x, motor.velocity.y, overspeedVelocity.z);
                }

                if (Fuel <= 0.001f)
                {
                    Fuel = 0f;
                    IsBoosting = false;
                    jumpReleaseRequired = true;
                    fuelLockout = true;
                }
            }
            else
            {
                IsBoosting = false;
            }

            float refillDelay = Mathf.Max(0f, DrogozConfig.BoosterFuelRefillDelay.Value);
            if (!IsBoosting && Time.time - lastFuelUseTime >= refillDelay)
            {
                float multiplier = grounded ?
                    Mathf.Max(0f, DrogozConfig.BoosterGroundRefillMultiplier.Value) :
                    Mathf.Max(0f, DrogozConfig.BoosterAirRefillMultiplier.Value);
                float refillRate = Mathf.Max(0f, DrogozConfig.BoosterFuelRefillRate.Value) * multiplier;
                Fuel = Mathf.Min(FuelCapacity, Fuel + refillRate * deltaTime);
            }

            UpdateAnimation();
            ReportSpeed();
        }

        void ReportSpeed()
        {
            if (!DrogozConfig.IsDebugTagEnabled("Booster") || !body || !motor ||
                !body.hasEffectiveAuthority || Time.unscaledTime < nextSpeedReport)
                return;
            nextSpeedReport = Time.unscaledTime + 0.5f;

            Vector3 horizontalVelocity = motor.velocity;
            horizontalVelocity.y = 0f;
            Vector3 moveDirection = body.inputBank ? body.inputBank.moveVector : Vector3.zero;
            moveDirection.y = 0f;
            float directionalSpeed = moveDirection.sqrMagnitude > 0.0001f ?
                Vector3.Dot(horizontalVelocity, moveDirection.normalized) : 0f;
            float maxSpeed = GetMaxHorizontalSpeed();
            Log.Debug("Booster", $"Drogoz booster: speed={horizontalVelocity.magnitude.ToString("0.0")}" +
                $" directional={directionalSpeed.ToString("0.0")} max={maxSpeed.ToString("0.0")}" +
                $" velocity={motor.velocity} boosting={IsBoosting} fuel={Fuel.ToString("0.0")}" +
                $" grounded={motor.isGrounded} moveSpeed={body.moveSpeed.ToString("0.0")}" +
                $" baseMoveSpeed={body.baseMoveSpeed.ToString("0.0")} airControl={motor.airControl.ToString("0.00")}" +
                $" control={DrogozCards.GetBoosterControlMultiplier(body).ToString("0.00")}");
        }

        float GetMaxHorizontalSpeed()
        {
            float maxSpeed = Mathf.Max(0f, DrogozConfig.BoosterMaxHorizontalSpeed.Value);
            if (body.baseMoveSpeed > 0.0001f)
            {
                float speedRatio = Mathf.Max(1f, body.moveSpeed / body.baseMoveSpeed);
                float effectiveness = Mathf.Clamp01(DrogozConfig.BoosterMoveSpeedBonusEffectiveness.Value);
                maxSpeed *= 1f + (speedRatio - 1f) * effectiveness;
            }

            DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
            if (misc && misc.HasWyrmJets)
                maxSpeed *= Mathf.Max(1f, DrogozConfig.WyrmJetsHorizontalSpeedMultiplier.Value);
            return maxSpeed;
        }

        void ApplyExtraJumpFuel()
        {
            int extraJumps = Mathf.Max(0, extraJumpBonusFromStats);
            if (extraJumps == lastExtraJumps)
                return;

            lastExtraJumps = extraJumps;
            float oldCapacity = FuelCapacity;
            FuelCapacity = baseFuelCapacity + extraJumps *
                Mathf.Max(0f, DrogozConfig.BoosterFuelPerExtraJump.Value);
            if (FuelCapacity > oldCapacity)
                Fuel = Mathf.Min(FuelCapacity, Fuel + FuelCapacity - oldCapacity);
            else
                Fuel = Mathf.Min(Fuel, FuelCapacity);
        }

        void UpdateFuelFromJumpItems()
        {
            if (!body)
                return;

            // Fallback for cases where stats were not recalculated yet.
            int computedExtra = Mathf.Max(0, body.maxJumpCount - Mathf.Max(1, body.baseJumpCount));
            if (computedExtra > extraJumpBonusFromStats)
            {
                extraJumpBonusFromStats = computedExtra;
                ApplyExtraJumpFuel();
            }
        }

        void SetMomentumMode(bool active, bool boosting)
        {
            if (!motor)
                return;
            if (active)
            {
                if (!momentumMode)
                {
                    originalAirControl = motor.airControl;
                    momentumMode = true;
                }
                float multiplier = boosting ?
                    DrogozConfig.BoosterAirControlMultiplier.Value :
                    DrogozConfig.NormalAirControlMultiplier.Value;
                motor.airControl = Mathf.Clamp01(multiplier * GetSpeedBonusDampeningScale());
            }
            else if (momentumMode)
            {
                motor.airControl = originalAirControl;
                momentumMode = false;
            }
        }

        float GetSpeedBonusDampeningScale()
        {
            if (!body || body.baseMoveSpeed <= 0.0001f)
                return 1f;
            float speedRatio = Mathf.Max(1f, body.moveSpeed / body.baseMoveSpeed);
            return 1f / speedRatio;
        }

        void OnDisable()
        {
            if (motor && momentumMode)
            {
                motor.airControl = originalAirControl;
                momentumMode = false;
            }
        }

        void UpdateAnimation()
        {
            if (animator)
                animator.SetBool("Boosting", IsBoosting || forceFlightAnimation);
        }

        public void ForceFlightAnimation()
        {
            forceFlightAnimation = true;
            forceFlightAnimationAirborne = false;
        }

        public void StopForDeath()
        {
            IsBoosting = false;
            forceFlightAnimation = false;
            forceFlightAnimationAirborne = false;
            if (animator)
                animator.SetBool("Boosting", false);
            if (motor && momentumMode)
            {
                motor.airControl = originalAirControl;
                momentumMode = false;
            }
        }

        public void PulseThrustVFX(float duration)
        {
            thrustActiveUntil = Time.time + Mathf.Max(0f, duration);
        }

        public void PulseFuelEfficiency(float duration, float reduction)
        {
            fuelEfficiencyUntil = Time.time + Mathf.Max(0f, duration);
            fuelEfficiencyReduction = Mathf.Clamp01(reduction);
        }

        public void SetFuel(float fuel)
        {
            Fuel = Mathf.Clamp(fuel, 0f, FuelCapacity);
            if (Fuel <= 0.001f)
                jumpReleaseRequired = true;
        }

        public void RefillFuel()
        {
            SetFuel(FuelCapacity);
            jumpReleaseRequired = false;
        }

        void OnGUI()
        {
            if (!DrogozConfig.BoosterShowFuelHud.Value || !body || !body.isPlayerControlled ||
                !body.hasEffectiveAuthority || PauseManager.isPaused)
                return;
            if (!body.healthComponent || !body.healthComponent.alive)
                return;

            const float width = 260f;
            const float height = 12f;
            float x = (Screen.width - width) * 0.5f;
            float y = Screen.height - 92f;

            Color oldColor = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.7f);
            GUI.DrawTexture(new Rect(x - 2f, y - 2f, width + 4f, height + 4f), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 1f, 1f, 1f);
            GUI.DrawTexture(new Rect(x, y, width * FuelPercent, height), Texture2D.whiteTexture);

            DrogozSalvoModeComponent salvo = GetComponent<DrogozSalvoModeComponent>();
            if (salvo && salvo.IsCharging)
            {
                float cy = y - 20f;
                Color bar = salvo.IsReignCharging ? new Color(1f, 0.45f, 0.1f, 1f) : new Color(1f, 0.8f, 0.2f, 1f);
                GUI.color = new Color(0f, 0f, 0f, 0.7f);
                GUI.DrawTexture(new Rect(x - 2f, cy - 2f, width + 4f, height + 4f), Texture2D.whiteTexture);
                GUI.color = bar;
                GUI.DrawTexture(new Rect(x, cy, width * Mathf.Clamp01(salvo.Charge01), height), Texture2D.whiteTexture);
            }

            GUI.color = oldColor;
        }
    }
}
