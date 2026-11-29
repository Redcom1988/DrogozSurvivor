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
    //[BepInDependency("com.rune580.riskofoptions", BepInDependency.DependencyFlags.SoftDependency)]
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
        public const string MODVERSION = "0.1.12";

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
            Modules.DrogozAfterburner.Init();
            Modules.DrogozEasyTarget.Init();
            Modules.DrogozMark.Init();
            Modules.DrogozTalents.Init();
            R2API.Networking.NetworkingAPI.RegisterMessageType<Networking.SyncThrustRefund>();
            Modules.Projectiles.Init();

            // used when you want to properly set up language folders
            Modules.Language.Init();

            // character initialization
            new Survivors.Drogoz.DrogozSurvivor().Initialize();

            // make a content pack and add it. this has to be last
            new Modules.ContentPacks().Initialize();
        }
    }
}
