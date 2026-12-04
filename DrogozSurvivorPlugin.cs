using BepInEx;
using DrogozSurvivor.Survivors.Drogoz;
using R2API;
using R2API.Utils;
using RoR2;
using System.Collections.Generic;
using System.Security;

[module: UnverifiableCode]

//rename this namespace
namespace DrogozSurvivor
{
    [BepInDependency("com.bepis.r2api")]
    [BepInDependency("com.bepis.r2api.prefab")]
    [BepInDependency("com.bepis.r2api.language")]
    [BepInDependency("com.bepis.r2api.networking")]
    [BepInDependency("com.bepis.r2api.damagetype")]
    [BepInDependency(R2API.RecalculateStatsAPI.PluginGUID)]
    [BepInDependency(R2API.SoundAPI.PluginGUID)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
    [BepInPlugin(MODUID, MODNAME, MODVERSION)]
    public class DrogozSurvivorPlugin : BaseUnityPlugin
    {
        // if you do not change this, you are giving permission to deprecate the mod-
        //  please change the names to your own stuff, thanks
        //   this shouldn't even have to be said
        public const string MODUID = "com.Personal.DrogozSurvivor";
        public const string MODNAME = "DrogozSurvivor";
        public const string MODVERSION = "0.2.6";

        // A prefix for name tokens to prevent conflicts.
        public const string DEVELOPER_PREFIX = "PERSONAL";

        public static DrogozSurvivorPlugin instance;

        void Awake()
        {
            instance = this;

            //easy to use logger
            Log.Init(Logger);

            Modules.DrogozConfig.Init();
            Modules.DrogozDamageTypes.Init();
            Modules.DrogozCards.Init();
            Modules.DrogozBodyHooks.Init();
            Modules.DrogozAfterburner.Init();
            Modules.DrogozEasyTarget.Init();
            Modules.DrogozSittingDuck.Init();
            Modules.DrogozIronclad.Init();
            Modules.DrogozMark.Init();
            Modules.DrogozTalents.Init();
            Modules.DrogozHooks.Init();
            Components.DrogozModelRestorer.Init();
            R2API.Networking.NetworkingAPI.RegisterMessageType<Networking.SyncThrustRefund>();
            R2API.Networking.NetworkingAPI.RegisterMessageType<Networking.SyncFireSpitRefund>();
            R2API.Networking.NetworkingAPI.RegisterMessageType<Networking.SyncSalvoRefund>();
            R2API.Networking.NetworkingAPI.RegisterMessageType<Networking.SyncDrogozCards>();
            R2API.Networking.NetworkingAPI.RegisterMessageType<Networking.SyncDragonPunchDamage>();
            R2API.Networking.NetworkingAPI.RegisterMessageType<Networking.SyncRocketDirectHit>();
            Modules.Projectiles.Init();

            // used when you want to properly set up language folders
            Modules.Language.Init();

            // character initialization
            new Survivors.Drogoz.DrogozSurvivor().Initialize();
            Modules.DrogozCardCatalog.InitIcons();
            Modules.DrogozCards.RefreshBuffIcons();
            Components.DrogozCardLoadoutRows.Init();

            // make a content pack and add it. this has to be last
            new Modules.ContentPacks().Initialize();
        }

    }
}
