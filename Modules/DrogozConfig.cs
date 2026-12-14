using BepInEx.Configuration;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozConfig
    {
        internal const string ConfigSchemaVersion = "0.3.0";
        internal static ConfigEntry<string> ConfigVersion;

        internal static ConfigEntry<bool> UseRoR2Facing;
        internal static ConfigEntry<float> AimFacingYawOffset;
        internal static ConfigEntry<bool> DebugEnabled;
        internal static ConfigEntry<bool> DebugGeneral;
        internal static ConfigEntry<bool> DebugAbilities;
        internal static ConfigEntry<bool> DebugBuffs;
        internal static ConfigEntry<bool> DebugLoadouts;
        internal static ConfigEntry<bool> DebugNetworking;
        internal static ConfigEntry<bool> DebugAnimation;
        internal static ConfigEntry<bool> DebugTalents;
        internal static ConfigEntry<bool> DebugBooster;
        internal static ConfigEntry<bool> DebugAudio;
        internal static ConfigEntry<bool> DebugVfx;
        internal static ConfigEntry<bool> LoadoutCardsEnabled;
        internal static bool LoadoutCardsEnabledAtStartup;
        internal static ConfigEntry<float> AudioVolumeScale;

        internal static ConfigEntry<float> RocketDirectProc;
        internal static ConfigEntry<float> RocketSplashProc;
        internal static ConfigEntry<float> SalvoDirectProc;
        internal static ConfigEntry<float> SalvoSplashProc;
        internal static ConfigEntry<float> FireSpitDirectProc;
        internal static ConfigEntry<float> FireSpitDetonationProc;

        internal static ConfigEntry<float> RocketDamage;
        internal static ConfigEntry<float> RocketRadius;
        internal static ConfigEntry<float> RocketSpeed;
        internal static ConfigEntry<float> RocketForce;
        internal static ConfigEntry<float> RocketFireInterval;
        internal static ConfigEntry<float> RocketReloadDuration;
        internal static ConfigEntry<float> RocketAutoReloadDelay;
        internal static ConfigEntry<float> RocketReloadCancelGrace;
        internal static ConfigEntry<float> RocketDirectHitRadius;
        internal static ConfigEntry<bool> RocketDirectHitHitmarker;
        internal static ConfigEntry<int> RocketMaxStock;
        internal static ConfigEntry<float> RocketSelfKnockback;
        internal static ConfigEntry<float> RocketSelfKnockbackHorizontal;
        internal static ConfigEntry<bool> RocketSelfDamage;
        internal static ConfigEntry<float> RocketSelfDamageMultiplier;
        internal static ConfigEntry<bool> RocketUseFalloff;

        internal static ConfigEntry<float> ThrustCooldown;
        internal static ConfigEntry<float> ThrustRefundPerEnemy;
        internal static ConfigEntry<float> ThrustUpwardVelocity;
        internal static ConfigEntry<float> ThrustForwardVelocity;
        internal static ConfigEntry<float> ThrustForceMultiplier;
        internal static ConfigEntry<float> ThrustMomentumOverride;
        internal static ConfigEntry<float> ThrustRedirectMaxTurnAngle;
        internal static ConfigEntry<float> ThrustBoosterRefillPercent;
        internal static ConfigEntry<float> ThrustDuration;
        internal static ConfigEntry<float> ThrustMoveSpeedBonus;
        internal static ConfigEntry<float> ThrustFuelEfficiencyReduction;
        internal static ConfigEntry<float> ThrustFuelEfficiencyDuration;

        internal static ConfigEntry<float> FireSpitCooldown;
        internal static ConfigEntry<float> FireSpitDirectDamage;
        internal static ConfigEntry<float> FireSpitDetonationDamage;
        internal static ConfigEntry<float> FireSpitDetonationRadius;
        internal static ConfigEntry<float> FireSpitRocketDetonationRadius;
        internal static ConfigEntry<bool> FireSpitUseFalloff;
        internal static ConfigEntry<float> FireSpitSpeed;
        internal static ConfigEntry<float> FireSpitGravityScale;
        internal static ConfigEntry<float> FireSpitHitboxScale;
        internal static ConfigEntry<float> FireSpitVisualScale;
        internal static ConfigEntry<float> FireSpitExplosionScale;
        internal static ConfigEntry<bool> FireSpitTerrormorphParticles;
        internal static ConfigEntry<float> FireSpitLifetime;
        internal static ConfigEntry<float> FireSpitForce;
        internal static ConfigEntry<float> FireSpitCastDuration;
        internal static ConfigEntry<float> MarkDamageBonus;
        internal static ConfigEntry<float> MarkDuration;

        internal static ConfigEntry<float> SalvoCooldown;
        internal static ConfigEntry<float> SalvoDamage;
        internal static ConfigEntry<float> SalvoRadius;
        internal static ConfigEntry<float> SalvoShotInterval;
        internal static ConfigEntry<float> SalvoReloadDelay;
        internal static ConfigEntry<float> SalvoShieldBonus;
        internal static ConfigEntry<float> SalvoChargeMaxTime;
        internal static ConfigEntry<float> SalvoChargeMaxMultiplier;
        internal static ConfigEntry<float> SalvoReignMultiplier;
        internal static ConfigEntry<float> SalvoReignHitCooldownRefund;
        internal static ConfigEntry<bool> SalvoCooldownOnArm;
        internal static ConfigEntry<int> CombustibleBurnStacks;
        internal static ConfigEntry<float> CombustibleBurnDuration;
        internal static ConfigEntry<float> CombustibleBurnDamageMultiplier;
        internal static ConfigEntry<float> CombustibleKnockbackForce;
        internal static ConfigEntry<float> CombustibleAirKnockbackForce;

        internal static ConfigEntry<float> WyrmJetsVerticalSpeedMultiplier;
        internal static ConfigEntry<float> WyrmJetsVerticalAccelerationMultiplier;
        internal static ConfigEntry<float> WyrmJetsHorizontalSpeedMultiplier;
        internal static ConfigEntry<float> WyrmJetsSteeringMultiplier;
        internal static ConfigEntry<float> WyrmJetsAirDamageReduction;
        internal static ConfigEntry<int> ReignOfTerrorAmmo;

        internal static ConfigEntry<float> DragonPunchCooldown;
        internal static ConfigEntry<float> DragonPunchDamage;
        internal static ConfigEntry<float> DragonPunchProc;
        internal static ConfigEntry<float> DragonPunchChannel;
        internal static ConfigEntry<float> DragonPunchFlightTime;
        internal static ConfigEntry<float> DragonPunchSpeed;
        internal static ConfigEntry<float> DragonPunchRadius;
        internal static ConfigEntry<float> DragonPunchExecuteThreshold;
        internal static ConfigEntry<float> DragonPunchRefund;
        internal static ConfigEntry<float> DragonPunchCancelLockout;
        internal static ConfigEntry<float> DragonPunchKillRadius;
        internal static ConfigEntry<float> DragonPunchKillDamage;
        internal static ConfigEntry<float> SittingDuckRadius;
        internal static ConfigEntry<float> SittingDuckCheckInterval;
        internal static ConfigEntry<float> SittingDuckAttention;
        internal static ConfigEntry<bool> SittingDuckAffectsUntargeted;
        internal static ConfigEntry<float> DragonPunchReignDamage;
        internal static ConfigEntry<float> DragonPunchReignConeAngle;
        internal static ConfigEntry<float> DragonPunchReignConeRadius;
        internal static ConfigEntry<float> DragonPunchReignProc;
        internal static ConfigEntry<float> DragonPunchReignCooldownReductionPerKill;
        internal static ConfigEntry<float> DragonPunchReignFlightTime;
        internal static ConfigEntry<float> DragonPunchReignHitCooldown;
        internal static ConfigEntry<float> DragonPunchReignDamageGrowthPerHit;
        internal static ConfigEntry<float> DragonPunchReignMaxDamageMultiplier;
        internal static ConfigEntry<float> DragonPunchReignKillDurationBonus;
        internal static ConfigEntry<float> DragonPunchReignKillDurationFalloff;
        internal static ConfigEntry<float> DragonPunchReignHitStop;
        internal static ConfigEntry<float> DragonPunchReignStartSpeedFactor;
        internal static ConfigEntry<float> DragonPunchReignMaxSpeedFactor;
        internal static ConfigEntry<float> DragonPunchReignMaxRadiusFactor;
        internal static ConfigEntry<float> DragonPunchImpactHitStop;
        internal static ConfigEntry<float> DragonPunchImpactShakeAmplitude;
        internal static ConfigEntry<float> DragonPunchImpactShakeDuration;
        internal static ConfigEntry<float> DragonPunchImpactShakeRadius;

        internal static ConfigEntry<float> BoosterFuelPerExtraJump;
        internal static ConfigEntry<float> BoosterAimPitchOffset;
        internal static ConfigEntry<float> BoosterFuelCapacity;
        internal static ConfigEntry<float> BoosterFuelDrainRate;
        internal static ConfigEntry<float> BoosterFuelRefillDelay;
        internal static ConfigEntry<float> BoosterFuelRefillRate;
        internal static ConfigEntry<float> BoosterOverspeedDrag;
        internal static ConfigEntry<float> BoosterOverspeedDragMax;
        internal static ConfigEntry<float> BoosterOverspeedDragFullSpeed;
        internal static ConfigEntry<float> BoosterReactivationPercent;
        internal static ConfigEntry<float> BoosterGroundRefillMultiplier;
        internal static ConfigEntry<float> BoosterAirRefillMultiplier;
        internal static ConfigEntry<float> BoosterLiftAcceleration;
        internal static ConfigEntry<float> BoosterMaxLiftSpeed;
        internal static ConfigEntry<float> BoosterHorizontalAcceleration;
        internal static ConfigEntry<float> BoosterSteeringSpeed;
        internal static ConfigEntry<float> BoosterMaxHorizontalSpeed;
        internal static ConfigEntry<float> BoosterMoveSpeedBonusEffectiveness;
        internal static ConfigEntry<float> BoosterAirControlMultiplier;
        internal static ConfigEntry<float> NormalAirControlMultiplier;
        internal static ConfigEntry<bool> BoosterShowFuelHud;
        internal static ConfigEntry<bool> MawLookForAllSkins;

        internal static ConfigEntry<bool> AirAggroEnabled;
        internal static ConfigEntry<float> AirAggroChance;
        internal static ConfigEntry<float> AirAggroRadius;
        internal static ConfigEntry<float> AirAggroMaxDistanceRatio;
        internal static ConfigEntry<float> AirAggroAttentionDuration;
        internal static ConfigEntry<float> AirAggroCheckInterval;

        internal static bool IsDebugTagEnabled(string tag)
        {
            if (!DebugEnabled.Value)
                return false;
            switch (tag)
            {
                case "Abilities": return DebugAbilities.Value;
                case "Buffs": return DebugBuffs.Value;
                case "Loadouts": return DebugLoadouts.Value;
                case "Networking": return DebugNetworking.Value;
                case "Animation": return DebugAnimation.Value;
                case "Talents": return DebugTalents.Value;
                case "Booster": return DebugBooster.Value;
                case "Audio": return DebugAudio.Value;
                case "Vfx": return DebugVfx.Value;
                default: return DebugGeneral.Value;
            }
        }

        internal static void Init()
        {
            ConfigVersion = Config.MyConfig.Bind("Internal", "ConfigVersion", "", "[Internal] Config schema version. Do not touch this.");
            bool needsRebuild = string.IsNullOrEmpty(ConfigVersion.Value) || ConfigVersion.Value != ConfigSchemaVersion;
            if (needsRebuild)
            {
                Log.Warning("[Config] Config version '" + ConfigVersion.Value + "' -> '" + ConfigSchemaVersion + "'. Rebuilding config with defaults.");
                Config.MyConfig.Clear();
                Config.MyConfig.Save();
                ConfigVersion = Config.MyConfig.Bind("Internal", "ConfigVersion", ConfigSchemaVersion, "[Internal] Config schema version. Do not touch this.");
            }

            UseRoR2Facing = Config.BindAndOptions("General", "UseRoR2Facing", false,
                "[Local | Live] Use normal Risk of Rain 2 movement-facing instead of forcing the model to face the crosshair.");
            AimFacingYawOffset = Config.BindAndOptions("General", "AimFacingYawOffset", -20f,
                "[Local | Live] Model facing offset in degrees while crosshair-facing is active. Negative values turn the model left. The crosshair and projectiles do not change.");
            DebugEnabled = Config.BindAndOptions("Debug", "Enabled", false,
                "[Local | Live] Master switch for all Drogoz debug logs.");
            DebugGeneral = Config.BindAndOptions("Debug", "General", false,
                "[Local | Live] General setup and content debug logs.");
            DebugAbilities = Config.BindAndOptions("Debug", "Abilities", false,
                "[Local | Live] Ability activation, cooldowns, healing, and damage-effect logs.");
            DebugBuffs = Config.BindAndOptions("Debug", "Buffs", false,
                "[Local | Live] Buff creation, icons, application, Easy Target, and damage-reduction logs.");
            DebugLoadouts = Config.BindAndOptions("Debug", "Loadouts", false,
                "[Local | Live] Loadout-card rank, save, and validation logs.");
            DebugNetworking = Config.BindAndOptions("Debug", "Networking", false,
                "[Local | Live] Card loadout network sync logs.");
            DebugAnimation = Config.BindAndOptions("Debug", "Animation", false,
                "[Local | Live] Animation state and reload logs.");
            DebugTalents = Config.BindAndOptions("Debug", "Talents", false,
                "[Local | Live] Talent selection and talent-effect logs.");
            DebugBooster = Config.BindAndOptions("Debug", "Booster", false,
                "[Local | Live] Booster speed, fuel, and movement logs.");
            DebugAudio = Config.BindAndOptions("Debug", "Audio", false,
                "[Local | Live] Wwise and Unity audio debug logs.");
            DebugVfx = Config.BindAndOptions("Debug", "Vfx", false,
                "[Local | Live] Explosion and effect debug logs.");
            LoadoutCardsEnabled = Config.BindAndOptions("General", "LoadoutCardsEnabled", false,
                "[Restart required | Host/Server] Show the loadout-card screen and apply card effects.", true);
            LoadoutCardsEnabledAtStartup = LoadoutCardsEnabled.Value;
            AudioVolumeScale = Config.BindAndOptions("Audio", "VolumeScale", 1.0f,
                "[Local | Live] Multiplier for all Drogoz custom audio. 1.0 uses the authored level.");
            RocketDirectProc = Config.BindAndOptions("ProcCoefficients", "RocketDirect", 1f,
                "[Host/Server | Live] Proc coefficient for a direct Rocket Launcher hit.");
            RocketSplashProc = Config.BindAndOptions("ProcCoefficients", "RocketSplash", 0.5f,
                "[Host/Server | Live] Proc coefficient for Rocket Launcher splash hits.");
            SalvoDirectProc = Config.BindAndOptions("ProcCoefficients", "SalvoDirect", 0.65f,
                "[Host/Server | Live] Proc coefficient for direct Salvo rocket hits.");
            SalvoSplashProc = Config.BindAndOptions("ProcCoefficients", "SalvoSplash", 0.5f,
                "[Host/Server | Live] Proc coefficient for Salvo rocket splash hits.");
            FireSpitDirectProc = Config.BindAndOptions("ProcCoefficients", "FireSpitDirect", 1f,
                "[Host/Server | Live] Proc coefficient for a direct Fire Spit hit.");
            FireSpitDetonationProc = Config.BindAndOptions("ProcCoefficients", "FireSpitDetonation", 0.5f,
                "[Host/Server | Live] Proc coefficient for Fire Spit detonation splash.");
            RocketDamage = Config.BindAndOptions("RocketLauncher", "Damage", 4.8f,
                "[Host/Server | Live] Rocket damage coefficient. 4.8 is 480%.");
            RocketRadius = Config.BindAndOptions("RocketLauncher", "Radius", 6f,
                "[Host/Server | Live] Rocket explosion radius in meters. The explosion VFX uses the same scale.");
            RocketSpeed = Config.BindAndOptions("RocketLauncher", "Speed", 75f,
                "[Host/Server | Live] Rocket forward speed in meters per second.");
            RocketForce = Config.BindAndOptions("RocketLauncher", "Force", 600f,
                "[Host/Server | Live] Rocket knockback force against enemies.");
            RocketFireInterval = Config.BindAndOptions("RocketLauncher", "FireInterval", 0.85f,
                "[Host/Server | Live] Seconds between rockets before attack speed.");
            RocketReloadDuration = Config.BindAndOptions("RocketLauncher", "ReloadDuration", 2.5f,
                "[Host/Server | Live] Seconds for a full reload before attack speed.");
            RocketAutoReloadDelay = Config.BindAndOptions("RocketLauncher", "AutoReloadDelay", 1.5f,
                "[Host/Server | Live] Seconds after not shooting before a partial magazine auto reloads. Auto reload can be interrupted by Primary, Fire Spit, Salvo, and Salvo barrage.");
            RocketReloadCancelGrace = Config.BindAndOptions("RocketLauncher", "ReloadCancelGrace", 0.9f,
                "[Host/Server | Live] Reload progress fraction at or above which an interrupted reload completes instead of resetting. 0.9 is 90%. 0 disables it.");
            RocketDirectHitRadius = Config.BindAndOptions("RocketLauncher", "DirectHitAssistRadius", 0.15f,
                "[Host/Server | Live] Extra radius in meters for direct-hit detection along the rocket path, to catch small targets. 0 disables it. Capped at 0.35m.");
            RocketDirectHitHitmarker = Config.BindAndOptions("RocketLauncher", "DirectHitHitmarker", true,
                "[Host/Server | Live] Play a hitmarker sound for the owner when a Rocket Launcher or Salvo rocket hits a target directly.");
            RocketMaxStock = Config.BindAndOptions("RocketLauncher", "MaxStock", 6,
                "[Host/Server | Live] Maximum Rocket Launcher stocks.");
            RocketSelfKnockback = Config.BindAndOptions("RocketLauncher", "SelfKnockback", 720f,
                "[Host/Server | Live] Rocket jump force applied to Drogoz.");
            RocketSelfKnockbackHorizontal = Config.BindAndOptions("RocketLauncher", "SelfKnockbackHorizontal", 1.15f,
                "[Host/Server | Live] Horizontal multiplier for Drogoz rocket jumps.");
            RocketSelfDamage = Config.BindAndOptions("RocketLauncher", "SelfDamage", true,
                "[Host/Server | Live] Allow rockets to damage Drogoz.");
            RocketSelfDamageMultiplier = Config.BindAndOptions("RocketLauncher", "SelfDamageMultiplier", 0.15f,
                "[Host/Server | Live] Fraction of rocket damage dealt to Drogoz. 0.15 is 15%.");
            RocketUseFalloff = Config.BindAndOptions("RocketLauncher", "UseFalloff", true,
                "[Host/Server | Live] Use gradual HalfLinear damage falloff for rocket splash.");

            ThrustCooldown = Config.BindAndOptions("Thrust", "Cooldown", 11f,
                "[Host/Server | Live] Seconds for Thrust cooldown.");
            ThrustRefundPerEnemy = Config.BindAndOptions("Thrust", "RefundPerEnemy", 1.5f,
                "[Host/Server | Live] Seconds removed from Thrust cooldown for each enemy hit by a Fire Spit detonation.");
            ThrustUpwardVelocity = Config.BindAndOptions("Thrust", "UpwardVelocity", 22f,
                "[Host/Server | Live] Minimum upward speed in meters per second.");
            ThrustForwardVelocity = Config.BindAndOptions("Thrust", "ForwardVelocity", 6f,
                "[Host/Server | Live] Forward speed in meters per second.");
            ThrustForceMultiplier = Config.BindAndOptions("Thrust", "ForceMultiplier", 1.3f,
                "[Host/Server | Live] Multiplier for all Thrust impulse and velocity. 1.3 is 30% stronger.");
            ThrustMomentumOverride = Config.BindAndOptions("Thrust", "MomentumOverride", 0.55f,
                "[Host/Server | Live] Legacy additive-mode momentum removal. Thrust now redirects horizontal momentum and no longer uses this value.");
            ThrustRedirectMaxTurnAngle = Config.BindAndOptions("Thrust", "RedirectMaxTurnAngle", 135f,
                "[Host/Server | Live] Maximum degrees Thrust can turn existing horizontal momentum toward the crosshair in one activation.");
            ThrustBoosterRefillPercent = Config.BindAndOptions("Thrust", "BoosterRefillPercent", 0.25f,
                "[Host/Server | Live] Fraction of maximum booster fuel restored on each Thrust activation. 0.25 is 25%.");
            ThrustDuration = Config.BindAndOptions("Thrust", "Duration", 0.25f,
                "[Host/Server | Live] Seconds before Thrust returns to the main state.");
            ThrustMoveSpeedBonus = Config.BindAndOptions("Thrust", "MoveSpeedBonus", 0.2f,
                "[Host/Server | Live] Extra movement speed from Afterburner. 0.2 is 20% faster movement.");
            ThrustFuelEfficiencyReduction = Config.BindAndOptions("Thrust", "FuelEfficiencyReduction", 0.2f,
                "[Host/Server | Live] Fraction of Booster fuel drain removed by Afterburner. 0.2 is 20% less fuel use.");
            ThrustFuelEfficiencyDuration = Config.BindAndOptions("Thrust", "FuelEfficiencyDuration", 5f,
                "[Host/Server | Live] Seconds of Afterburner movement speed and reduced Booster fuel drain.");

            FireSpitCooldown = Config.BindAndOptions("FireSpit", "Cooldown", 8f,
                "[Host/Server | Live] Seconds for Fire Spit cooldown.");
            FireSpitDirectDamage = Config.BindAndOptions("FireSpit", "DirectDamage", 1.2f,
                "[Host/Server | Live] Direct-hit damage coefficient. 1.2 is 120%.");
            FireSpitDetonationDamage = Config.BindAndOptions("FireSpit", "DetonationDamage", 15f,
                "[Host/Server | Live] Detonation damage coefficient. 15 is 1500%.");
            FireSpitDetonationRadius = Config.BindAndOptions("FireSpit", "DetonationRadius", 15f,
                "[Host/Server | Live] Fire Spit detonation radius in meters.");
            FireSpitRocketDetonationRadius = Config.BindAndOptions("FireSpit", "RocketDetonationRadius", 15f,
                "[Host/Server | Live] Radius around a rocket explosion that detonates Fire Spit. This can be larger than the damage radius.");
            FireSpitUseFalloff = Config.BindAndOptions("FireSpit", "UseFalloff", true,
                "[Host/Server | Live] Use gradual HalfLinear damage falloff for Fire Spit detonation.");
            FireSpitSpeed = Config.BindAndOptions("FireSpit", "Speed", 20f,
                "[Host/Server | Live] Fire Spit projectile speed in meters per second.");
            FireSpitGravityScale = Config.BindAndOptions("FireSpit", "GravityScale", 0f,
                "[Host/Server | Live] Fire Spit gravity scale. Default 0 keeps it straight. Paladins stores 0.7.");
            FireSpitHitboxScale = Config.BindAndOptions("FireSpit", "HitboxScale", 1f,
                "[Host/Server | Live] Fire Spit collider size multiplier. 1 keeps the collider smaller than the visible blob.");
            FireSpitVisualScale = Config.BindAndOptions("FireSpit", "VisualScale", 1.75f,
                "[Host/Server | Live] Fire Spit model size multiplier.");
            FireSpitExplosionScale = Config.BindAndOptions("FireSpit", "ExplosionScale", 2f,
                "[Host/Server | Live] Fire Spit explosion effect size multiplier. 2 is 100% bigger.");
            FireSpitTerrormorphParticles = Config.BindAndOptions("FireSpit", "TerrormorphParticles", true,
                "[Host/Server | Live] Show the green particle layer for Terrormorph explosions. Disable it to keep only the green flash.");
            FireSpitLifetime = Config.BindAndOptions("FireSpit", "Lifetime", 5f,
                "[Host/Server | Live] Seconds before an untouched Fire Spit expires without detonating.");
            FireSpitForce = Config.BindAndOptions("FireSpit", "Force", 600f,
                "[Host/Server | Live] Fire Spit detonation force.");
            FireSpitCastDuration = Config.BindAndOptions("FireSpit", "CastDuration", 0.35f,
                "[Host/Server | Live] Fire Spit cast time in seconds before attack speed.");
            MarkDamageBonus = Config.BindAndOptions("FireSpit", "MarkDamageBonus", 0.3f,
                "[Host/Server | Live] Extra damage from all sources while Draconic Brand is active. 0.3 is 30%.");
            MarkDuration = Config.BindAndOptions("FireSpit", "MarkDuration", 4f,
                "[Host/Server | Live] Mark duration in seconds.");

            SalvoCooldown = Config.BindAndOptions("Salvo", "Cooldown", 20f,
                "[Host/Server | Live] Seconds for Salvo cooldown.");
            SalvoDamage = Config.BindAndOptions("Salvo", "Damage", 3.5f,
                "[Host/Server | Live] Damage coefficient per Salvo rocket. 3.5 is 350%.");
            SalvoRadius = Config.BindAndOptions("Salvo", "Radius", 9.5f,
                "[Host/Server | Live] Salvo rocket explosion radius in meters. Slightly larger than Rocket Launcher.");
            SalvoShotInterval = Config.BindAndOptions("Salvo", "ShotInterval", 0.08f,
                "[Host/Server | Live] Seconds between Salvo rockets.");
            SalvoReloadDelay = Config.BindAndOptions("Salvo", "ReloadDelay", 0.5f,
                "[Host/Server | Live] Seconds after the last Salvo rocket before reload starts.");
            SalvoShieldBonus = Config.BindAndOptions("Salvo", "ShieldBonus", 1f,
                "[Host/Server | Live] Extra Salvo damage against shielded targets. 1 is 100% extra. Set 0 to disable.");
            SalvoChargeMaxTime = Config.BindAndOptions("Salvo", "ChargeMaxTime", 2f,
                "[Host/Server | Live] Seconds to fully charge Salvo while holding Special. Default Salvo uses this for 1x..2x. 0.1 or higher.");
            SalvoChargeMaxMultiplier = Config.BindAndOptions("Salvo", "ChargeMaxMultiplier", 2f,
                "[Host/Server | Live] Max rocket-count multiplier for fully charged default Salvo. 2 means 2x rockets.");
            SalvoReignMultiplier = Config.BindAndOptions("Salvo", "ReignMultiplier", 2f,
                "[Host/Server | Live] Rocket-count multiplier for Enhanced Salvo (Reign of Terror) instant activation. 2 means 2x current primary max stock. Holding/charging doubles it again.");
            SalvoReignHitCooldownRefund = Config.BindAndOptions("Salvo", "ReignHitCooldownRefund", 0.25f,
                "[Host/Server | Live] Seconds of Salvo cooldown refunded per enemy hit during Enhanced Salvo (Reign of Terror). 0 disables it.");
            SalvoCooldownOnArm = Config.BindAndOptions("Salvo", "CooldownOnArm", false,
                "[Host/Server | Live] If true, Salvo cooldown starts when arming/charging is finished (locked). If false, cooldown starts when barrage ends (current behavior).");
            CombustibleBurnStacks = Config.BindAndOptions("Combustible", "BurnStacks", 3,
                "[Host/Server | Live] Number of vanilla Burn stacks applied per Combustible hit (3 hits, 9 total).");
            CombustibleBurnDuration = Config.BindAndOptions("Combustible", "BurnDuration", 4f,
                "[Host/Server | Live] Duration of each vanilla Burn stack in seconds.");
            CombustibleBurnDamageMultiplier = Config.BindAndOptions("Combustible", "BurnDamageMultiplier", 0.25f,
                "[Host/Server | Live] Vanilla Burn damage multiplier per stack.");
            CombustibleKnockbackForce = Config.BindAndOptions("Combustible", "KnockbackForce", 1800f,
                "[Host/Server | Live] Extra upward Fire Spit detonation knockback force for grounded targets.");
            CombustibleAirKnockbackForce = Config.BindAndOptions("Combustible", "AirKnockbackForce", 1200f,
                "[Host/Server | Live] Extra upward Fire Spit detonation knockback force for airborne targets.");
            WyrmJetsVerticalSpeedMultiplier = Config.BindAndOptions("WyrmJets", "VerticalSpeedMultiplier", 2f,
                "[Host/Server | Live] Booster maximum vertical speed multiplier per Wyrm Jets stack.");
            WyrmJetsVerticalAccelerationMultiplier = Config.BindAndOptions("WyrmJets", "VerticalAccelerationMultiplier", 1.57f,
                "[Host/Server | Live] Booster vertical acceleration multiplier per Wyrm Jets stack.");
            WyrmJetsHorizontalSpeedMultiplier = Config.BindAndOptions("WyrmJets", "HorizontalSpeedMultiplier", 2f,
                "[Host/Server | Live] Booster maximum horizontal speed multiplier with Wyrm Jets.");
            WyrmJetsSteeringMultiplier = Config.BindAndOptions("WyrmJets", "SteeringMultiplier", 1.3f,
                "[Host/Server | Live] Booster steering speed multiplier with Wyrm Jets.");
            WyrmJetsAirDamageReduction = Config.BindAndOptions("WyrmJets", "AirDamageReduction", 0.33f,
                "[Host/Server | Live] Fraction of incoming damage reduced while airborne with Wyrm Jets.");
            ReignOfTerrorAmmo = Config.BindAndOptions("ReignOfTerror", "Ammo", 6,
                "[Host/Server | Live] Primary ammo granted when Reign of Terror starts Salvo mode.");

            DragonPunchCooldown = Config.BindAndOptions("DragonPunch", "DragonPunchCooldown", 30f,
                "[Host/Server | Live] Seconds for Dragon Punch cooldown.");
            DragonPunchDamage = Config.BindAndOptions("DragonPunch", "DragonPunchDamage", 80f,
                "[Host/Server | Live] Damage multiplier on base damage. 80 is 8000%.");
            DragonPunchProc = Config.BindAndOptions("DragonPunch", "DragonPunchProc", 3f,
                "[Host/Server | Live] Proc coefficient for Dragon Punch.");
            DragonPunchChannel = Config.BindAndOptions("DragonPunch", "DragonPunchChannel", 2f,
                "[Host/Server | Live] Seconds Drogoz channels before the punch flight.");
            DragonPunchFlightTime = Config.BindAndOptions("DragonPunch", "DragonPunchFlightTime", 4f,
                "[Host/Server | Live] Maximum seconds the punch can fly.");
            DragonPunchSpeed = Config.BindAndOptions("DragonPunch", "DragonPunchSpeed", 35f,
                "[Host/Server | Live] Flight speed in meters per second.");
            DragonPunchRadius = Config.BindAndOptions("DragonPunch", "DragonPunchRadius", 1.6f,
                "[Host/Server | Live] Sphere radius for enemy hit detection.");
            DragonPunchExecuteThreshold = Config.BindAndOptions("DragonPunch", "DragonPunchExecuteThreshold", 0.35f,
                "[Host/Server | Live] Health fraction at or below which Dragon Punch executes after its damage.");
            DragonPunchRefund = Config.BindAndOptions("DragonPunch", "DragonPunchRefund", 0.30f,
                "[Host/Server | Live] Cooldown refund fraction on timeout or cancel.");
            DragonPunchCancelLockout = Config.BindAndOptions("DragonPunch", "DragonPunchCancelLockout", 0.5f,
                "[Host/Server | Live] Seconds after channeling before Dragon Punch can be canceled. Cancel is not allowed during channel.");
            DragonPunchKillRadius = Config.BindAndOptions("DragonPunch", "DragonPunchKillRadius", 6f,
                "[Host/Server | Live] Radius of the on-hit bonus payload.");
            DragonPunchKillDamage = Config.BindAndOptions("DragonPunch", "DragonPunchKillDamage", 4f,
                "[Host/Server | Live] Damage multiplier on base damage for the on-hit bonus payload. 4 is 400%.");
            SittingDuckRadius = Config.BindAndOptions("DragonPunch", "SittingDuckRadius", 80f,
                "[Host/Server | Live] Retarget radius while Dragon Punch is active.");
            SittingDuckCheckInterval = Config.BindAndOptions("DragonPunch", "SittingDuckCheckInterval", 0.15f,
                "[Host/Server | Live] Seconds between Sitting Duck retarget sweeps.");
            SittingDuckAttention = Config.BindAndOptions("DragonPunch", "SittingDuckAttention", 10f,
                "[Host/Server | Live] Seconds an enemy keeps Drogoz as its target after Sitting Duck retargeting.");
            SittingDuckAffectsUntargeted = Config.BindAndOptions("DragonPunch", "SittingDuckAffectsUntargeted", true,
                "[Host/Server | Live] Allow Sitting Duck to retarget enemies with no current target.");
            DragonPunchReignDamage = Config.BindAndOptions("DragonPunch", "DragonPunchReignDamage", 22f,
                "[Host/Server | Live] Reign of Terror ram damage multiplier on base damage. 22 is 2200%.");
            DragonPunchReignConeAngle = Config.BindAndOptions("DragonPunch", "DragonPunchReignConeAngle", 80f,
                "[Host/Server | Live] Full cone angle in degrees for Reign of Terror Dragon Punch.");
            DragonPunchReignConeRadius = Config.BindAndOptions("DragonPunch", "DragonPunchReignConeRadius", 12f,
                "[Host/Server | Live] Cone length in meters for Reign of Terror Dragon Punch.");
            DragonPunchReignProc = Config.BindAndOptions("DragonPunch", "DragonPunchReignProc", 1f,
                "[Host/Server | Live] Proc coefficient for each Reign of Terror Dragon Punch cone hit.");
            DragonPunchReignCooldownReductionPerKill = Config.BindAndOptions("DragonPunch", "DragonPunchReignCooldownReductionPerKill", 4f,
                "[Host/Server | Live] Seconds removed from Dragon Punch cooldown for each enemy killed by the Reign of Terror ram.");
            DragonPunchReignFlightTime = Config.BindAndOptions("DragonPunch", "DragonPunchReignFlightTime", 6f,
                "[Host/Server | Live] Base maximum seconds the Reign of Terror Dragon Punch ram can fly.");
            DragonPunchReignHitCooldown = Config.BindAndOptions("DragonPunch", "DragonPunchReignHitCooldown", 0.5f,
                "[Host/Server | Live] Seconds before the same enemy can be hit again by the Reign of Terror ram.");
            DragonPunchReignDamageGrowthPerHit = Config.BindAndOptions("DragonPunch", "DragonPunchReignDamageGrowthPerHit", 1.15f,
                "[Host/Server | Live] Damage multiplier growth per Reign of Terror ram hit.");
            DragonPunchReignMaxDamageMultiplier = Config.BindAndOptions("DragonPunch", "DragonPunchReignMaxDamageMultiplier", 3f,
                "[Host/Server | Live] Maximum damage multiplier for the Reign of Terror ram.");
            DragonPunchReignKillDurationBonus = Config.BindAndOptions("DragonPunch", "DragonPunchReignKillDurationBonus", 1.25f,
                "[Host/Server | Live] Seconds added to the Reign of Terror ram duration for the first kill.");
            DragonPunchReignKillDurationFalloff = Config.BindAndOptions("DragonPunch", "DragonPunchReignKillDurationFalloff", 0.75f,
                "[Host/Server | Live] Multiplier applied to the duration bonus for each kill after the first.");
            DragonPunchReignHitStop = Config.BindAndOptions("DragonPunch", "DragonPunchReignHitStop", 0.05f,
                "[Host/Server | Live] Seconds the Reign of Terror ram stops on each hit.");
            DragonPunchReignStartSpeedFactor = Config.BindAndOptions("DragonPunch", "DragonPunchReignStartSpeedFactor", 0.75f,
                "[Host/Server | Live] Reign of Terror ram starting speed as a fraction of Dragon Punch speed.");
            DragonPunchReignMaxSpeedFactor = Config.BindAndOptions("DragonPunch", "DragonPunchReignMaxSpeedFactor", 1.5f,
                "[Host/Server | Live] Maximum Reign of Terror ram speed as a fraction of Dragon Punch speed.");
            DragonPunchReignMaxRadiusFactor = Config.BindAndOptions("DragonPunch", "DragonPunchReignMaxRadiusFactor", 2.5f,
                "[Host/Server | Live] Maximum Reign of Terror ram hit radius multiplier.");
            DragonPunchImpactHitStop = Config.BindAndOptions("DragonPunch", "DragonPunchImpactHitStop", 0.08f,
                "[Host/Server | Live] Seconds the punch freezes after the main impact. 0 disables it.");
            DragonPunchImpactShakeAmplitude = Config.BindAndOptions("DragonPunch", "DragonPunchImpactShakeAmplitude", 1.2f,
                "[Host/Server | Live] Camera shake amplitude on Dragon Punch impact. 0 disables it.");
            DragonPunchImpactShakeDuration = Config.BindAndOptions("DragonPunch", "DragonPunchImpactShakeDuration", 0.25f,
                "[Host/Server | Live] Seconds the Dragon Punch impact camera shake lasts.");
            DragonPunchImpactShakeRadius = Config.BindAndOptions("DragonPunch", "DragonPunchImpactShakeRadius", 30f,
                "[Host/Server | Live] Camera shake reach in meters for the Dragon Punch impact.");

            BoosterFuelPerExtraJump = Config.BindAndOptions("Booster", "FuelPerExtraJump", 50f,
                "[Host/Server | Live] Fuel added for each extra jump stat. Default 50 = +50% of base 100 fuel.");
            BoosterAimPitchOffset = Config.BindAndOptions("Booster", "AimPitchOffset", 0.10714286f,
                "[Host/Server | Live] Vertical aim blend added while Booster is active. The default is about 7.5 degrees, 10 degrees less than the old 17.5-degree offset. Positive values aim higher.");
            BoosterFuelCapacity = Config.BindAndOptions("Booster", "FuelCapacity", 100f,
                "[Host/Server | Live] Maximum Booster fuel.");
            BoosterFuelDrainRate = Config.BindAndOptions("Booster", "FuelDrainRate", 31.25f,
                "[Host/Server | Live] Fuel used per second while flying. 100 fuel lasts 3.2 seconds.");
            BoosterFuelRefillDelay = Config.BindAndOptions("Booster", "FuelRefillDelay", 0f,
                "[Host/Server | Live] Seconds after the last fuel use before fuel refills. Default 0 starts refill immediately on the ground.");
            BoosterFuelRefillRate = Config.BindAndOptions("Booster", "FuelRefillRate", 34.2f,
                "[Host/Server | Live] Base fuel restored per second after the refill delay. With the 1.5 ground multiplier, max fuel takes 2.7 seconds including delay.");
            BoosterOverspeedDrag = Config.BindAndOptions("Booster", "OverspeedDrag", 0.75f,
                "[Host/Server | Live] Minimum speed reduction per second just above MaxHorizontalSpeed.");
            BoosterOverspeedDragMax = Config.BindAndOptions("Booster", "OverspeedDragMax", 15f,
                "[Host/Server | Live] Maximum speed reduction per second at OverspeedDragFullSpeed.");
            BoosterOverspeedDragFullSpeed = Config.BindAndOptions("Booster", "OverspeedDragFullSpeed", 45f,
                "[Host/Server | Live] Total horizontal speed where overspeed drag reaches its maximum.");
            BoosterGroundRefillMultiplier = Config.BindAndOptions("Booster", "GroundRefillMultiplier", 1f,
                "[Host/Server | Live] Fuel refill speed multiplier while grounded.");
            BoosterAirRefillMultiplier = Config.BindAndOptions("Booster", "AirRefillMultiplier", 1f,
                "[Host/Server | Live] Fuel refill speed multiplier while in the air.");
            BoosterReactivationPercent = Config.BindAndOptions("Booster", "ReactivationPercent", 0.15f,
                "[Host/Server | Live] Fuel percentage required to restart Booster after the tank reaches zero. 0.15 is 15%.");
            BoosterLiftAcceleration = Config.BindAndOptions("Booster", "LiftAcceleration", 40f,
                "[Host/Server | Live] Upward acceleration in meters per second squared.");
            BoosterMaxLiftSpeed = Config.BindAndOptions("Booster", "MaxLiftSpeed", 7f,
                "[Host/Server | Live] Maximum upward speed added by Booster.");
            BoosterHorizontalAcceleration = Config.BindAndOptions("Booster", "HorizontalAcceleration", 11.9f,
                "[Host/Server | Live] Horizontal acceleration while Booster is active. At or above MaxHorizontalSpeed, it adds speed-neutral strafing instead of more speed.");
            BoosterSteeringSpeed = Config.BindAndOptions("Booster", "SteeringSpeed", 30f,
                "[Host/Server | Live] Degrees per second Booster can turn horizontal velocity while at or above MaxHorizontalSpeed. This turn assist does not add speed.");
            BoosterMaxHorizontalSpeed = Config.BindAndOptions("Booster", "MaxHorizontalSpeed", 20f,
                "[Host/Server | Live] Base maximum total horizontal speed Booster can accelerate toward. Body movement-speed bonuses use MoveSpeedBonusEffectiveness. Wyrm Jets keeps its full effect. Existing momentum above the cap is kept and reduced by drag.");
            BoosterMoveSpeedBonusEffectiveness = Config.BindAndOptions("Booster", "MoveSpeedBonusEffectiveness", 0.25f,
                "[Host/Server | Live] Fraction of body movement-speed bonuses applied to the Booster cap. 0.25 uses one quarter of each bonus.");
            BoosterAirControlMultiplier = Config.BindAndOptions("Booster", "AirControlMultiplier", 0.054f,
                "[Host/Server | Live] Air control used while Booster is active. Lower this to reduce vanilla speed dampening. Movement-speed bonuses reduce this dampening further. The original value is restored on landing.");
            NormalAirControlMultiplier = Config.BindAndOptions("Booster", "NormalAirControlMultiplier", 0.036f,
                "[Host/Server | Live] Air control used while airborne without Booster. Lower this to reduce vanilla speed dampening. Movement-speed bonuses reduce this dampening further. The original value is restored on landing.");
            BoosterShowFuelHud = Config.BindAndOptions("Booster", "ShowFuelHud", true,
                "[Local | Live] Show the local player Booster fuel meter.");
            MawLookForAllSkins = Config.BindAndOptions("Skins", "MawLookForAllSkins", false,
                "[Restart required | Local] Apply the Maw material setup (low gloss and emission) to every skin and every body, head, and launcher material. Off keeps the flat skin01b body and head materials.");

            AirAggroEnabled = Config.BindAndOptions("AirAggro", "Enabled", true,
                "[Host/Server | Live] Give airborne Drogoz a small chance to be targeted by nearby enemies.");
            AirAggroChance = Config.BindAndOptions("AirAggro", "Chance", 0.15f,
                "[Host/Server | Live] Chance per nearby enemy check to target airborne Drogoz. 0.15 is 15%.");
            AirAggroRadius = Config.BindAndOptions("AirAggro", "Radius", 25f,
                "[Host/Server | Live] Maximum distance in meters for the airborne target bias.");
            AirAggroMaxDistanceRatio = Config.BindAndOptions("AirAggro", "MaxDistanceRatio", 1.5f,
                "[Host/Server | Live] Maximum Drogoz distance compared with the current target. A closer teammate keeps priority beyond this ratio.");
            AirAggroAttentionDuration = Config.BindAndOptions("AirAggro", "AttentionDuration", 2f,
                "[Host/Server | Live] Seconds an enemy keeps Drogoz as its attack target after a successful bias.");
            AirAggroCheckInterval = Config.BindAndOptions("AirAggro", "CheckInterval", 0.5f,
                "[Host/Server | Live] Seconds between airborne target checks.");

            ConfigVersion.Value = ConfigSchemaVersion;
            Config.MyConfig.Save();

            Config.MyConfig.SettingChanged += OnSettingChanged;
        }

        static void OnSettingChanged(object sender, SettingChangedEventArgs e)
        {
            if (e?.ChangedSetting?.Definition == null)
                return;

            // This changes content shape. It still needs restart.
            if (e.ChangedSetting.Definition.Section == "General" &&
                e.ChangedSetting.Definition.Key == "LoadoutCardsEnabled")
            {
                Log.Warning("[Config] LoadoutCardsEnabled was changed. Restart is required for this setting.");
                return;
            }

            try
            {
                DrogozSurvivor.Survivors.Drogoz.DrogozSurvivor.ApplyLiveConfig();
            }
            catch (System.Exception ex)
            {
                Log.Error("Live config apply failed (survivor): " + ex);
            }

            try
            {
                Projectiles.ApplyLiveConfig();
            }
            catch (System.Exception ex)
            {
                Log.Error("Live config apply failed (projectiles): " + ex);
            }
        }
    }
}
