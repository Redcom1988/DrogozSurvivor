using DrogozSurvivor.Modules;
using DrogozSurvivor.Modules.Characters;
using DrogozSurvivor.SkillStates;
using EntityStates;
using R2API;
using RoR2;
using RoR2.Skills;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace DrogozSurvivor.Survivors.Drogoz
{
    public class DrogozSurvivor
    {
        public const float ModelScale = 2.1f;
        public const string BodyName = "DrogozBody";
        public const string DisplayName = "DrogozDisplay";
        public const string TokenPrefix = DrogozSurvivorPlugin.DEVELOPER_PREFIX + "_DROGOZ_";

        public static DrogozSurvivor instance;

        public GameObject bodyPrefab;
        public GameObject displayPrefab;
        public SurvivorDef survivorDef;
        public CharacterBody prefabCharacterBody;
        public CharacterModel prefabCharacterModel;
        public AssetBundle assetBundle;
        public GameObject modelPrefab;
        GameObject displayModelRoot;

        public SkillDef RocketLauncherDef;
        public SkillDef FireSpitDef;
        public SkillDef ThrustDef;
        public SkillDef SalvoDef;
        public SkillDef SalvoBarrageDef;
        public SkillDef DragonPunchDef;
        public SkillDef DragonPunchCancelDef;
        public SkillDef CombustibleDef;
        public SkillDef FusilladeDef;
        public SkillDef WyrmJetsDef;
        public SkillDef ReignOfTerrorDef;

        public void Initialize()
        {
            instance = this;
            RegisterLanguage();
            RegisterStates();

            assetBundle = Modules.Asset.LoadAssetBundle("drogozassetbundle");
            modelPrefab = assetBundle ? assetBundle.LoadAsset<GameObject>("mdlDrogoz") : null;
            Modules.DrogozUnlockables.Init();
            if (modelPrefab)
                CreateModelBody();
            else
                CreatePlaceholderBody();

            SetupBooster();
            InitializeEntityStateMachines();
            InitializeSkills();
            SetupSkillTransformation();
            CreateDisplay();
            InitializeCharacterMaster();
            RegisterSurvivor();
        }

        void RegisterLanguage()
        {
            Modules.Language.Add(TokenPrefix + "NAME", "Drogoz");
            Modules.Language.Add(TokenPrefix + "SUBTITLE", "Dragon Rocketman");
            Modules.Language.Add(TokenPrefix + "DESCRIPTION",
                "Drogoz is an agile survivor capable of flying and dealing high damage. " +
                "He excels at fighting large groups of enemies due to his abundance of area-of-effect attacks, " +
                "although his aerial playstyle leaves him more exposed and vulnerable to incoming damage, " +
                "making him an easier target for enemies to track and hit.<style=cSub>\r\n\r\n" +
                "< ! > Booster is a pair of crystal-fueled mechanical wings that allow Drogoz to fly and maneuver through the air while retaining his momentum.\r\n\r\n" +
                "< ! > Rocket Launcher fires high-damage explosive projectiles that can also be used to propel yourself through the air using their blast. " +
                "It is more ammo-limited in the sense that it only reloads after emptying the entire magazine.\r\n\r\n" +
                "< ! > Fire Spit launches a glob of draconic mucus that debuffs enemies hit, causing them to take increased damage. " +
                "Alternatively, it can be detonated by shooting it with an explosive projectile, dealing damage in a large area.\r\n\r\n" +
                "< ! > Thrust activates a set of jets that propel Drogoz upwards and forwards, providing a powerful burst of vertical and horizontal momentum.\r\n\r\n" +
                "< ! > Salvo loads your entire magazine into a single payload of rockets that are rapidly fired, dealing high burst damage over an area. " +
                "Salvo deals additional damage to barriers and shields and, just like Rocket Launcher, can be used to propel yourself using its explosions, " +
                "allowing you to achieve exceptionally high speeds.");
            Modules.Language.Add(TokenPrefix + "OUTRO_FLAVOR", "The dragon takes flight.");
            Modules.Language.Add(TokenPrefix + "OUTRO_FAILURE", "The dragon falls.");
            Modules.Language.Add(TokenPrefix + "SKIN_DEFAULT", "Default");
            Modules.Language.Add(TokenPrefix + "SKIN_DREADHUNTER", "Dreadhunter");
            Modules.Language.Add(TokenPrefix + "SKIN_TERRORMORPH", "Terrormorph");
            Modules.Language.Add(TokenPrefix + "UNLOCK_SURVIVOR_NAME", "Drogoz");
            Modules.Language.Add(TokenPrefix + "UNLOCK_DREADHUNTER_NAME", "Dreadhunter Drogoz");
            Modules.Language.Add("ACHIEVEMENT_" + Modules.DrogozUnlockables.SurvivorAchievementIdentifier.ToUpperInvariant() + "_NAME",
                "Dragon Rocketman");
            Modules.Language.Add("ACHIEVEMENT_" + Modules.DrogozUnlockables.SurvivorAchievementIdentifier.ToUpperInvariant() + "_DESCRIPTION",
                "Reach stage 3.");
            Modules.Language.Add("ACHIEVEMENT_" + Modules.DrogozUnlockables.DreadhunterAchievementIdentifier.ToUpperInvariant() + "_NAME",
                "Apex Predator");
            Modules.Language.Add("ACHIEVEMENT_" + Modules.DrogozUnlockables.DreadhunterAchievementIdentifier.ToUpperInvariant() + "_DESCRIPTION",
                "Complete a run as Drogoz on Monsoon or higher, or on Eclipse.");
            Modules.Language.Add(TokenPrefix + "PASSIVE_NAME", "Booster");
            Modules.Language.Add(TokenPrefix + "EASY_TARGET", "Easy Target");
            Modules.Language.Add(TokenPrefix + "SITTING_DUCK", "Sitting Duck");
            string easyTargetKeyword = "<style=cKeywordName>Easy Target</style><style=cSub>While airborne, " +
                "enemies are more likely to target you.</style>";
            Modules.Language.Add(TokenPrefix + "KEYWORD_EASY_TARGET", easyTargetKeyword);
            Modules.Language.Add(TokenPrefix + "KEYWORD_SITTING_DUCK",
                "<style=cKeywordName>Sitting Duck</style><style=cSub>Enemies strongly prefer to attack you while you channel Dragon Punch.</style>");
            Modules.Language.Add(TokenPrefix + "KEYWORD_IRONCLAD",
                "<style=cKeywordName>Ironclad</style><style=cSub>Immune to crowd control effects and gain <style=cIsHealing>20% damage reduction</style>.</style>");
            Modules.Language.Add(TokenPrefix + "PASSIVE_DESCRIPTION",
                "<style=cIsDamage>Easy Target</style>. " +
                "Hold jump in the air to fly. Booster uses fuel and refills shortly after you stop using it.");
            Modules.Language.Add(TokenPrefix + "PRIMARY_NAME", "Rocket Launcher");
            Modules.Language.Add(TokenPrefix + "PRIMARY_DESCRIPTION",
                "<style=cIsUtility>Agile</style>. Fire a rocket for <style=cIsDamage>" +
                Percent(Modules.DrogozConfig.RocketDamage.Value) + " damage</style>. Attack speed improves fire rate and reload speed. Hold up to " +
                Modules.DrogozConfig.RocketMaxStock.Value + ".");
            Modules.Language.Add(TokenPrefix + "SECONDARY_NAME", "Fire Spit");
            Modules.Language.Add(TokenPrefix + "SECONDARY_DESCRIPTION",
                "<style=cIsUtility>Agile</style>. Spit a flammable orb for <style=cIsDamage>" +
                Percent(Modules.DrogozConfig.FireSpitDirectDamage.Value) + " damage</style>. Direct hits apply " +
                "<style=cIsHealth>Draconic Brand</style> for " + Number(Modules.DrogozConfig.MarkDuration.Value) +
                " seconds, causing enemies to take <style=cIsDamage>" +
                Percent(Modules.DrogozConfig.MarkDamageBonus.Value) + " more damage</style> from all sources. " +
                "Shoot the orb to detonate it for <style=cIsDamage>" +
                Percent(Modules.DrogozConfig.FireSpitDetonationDamage.Value) + " damage</style>.");
            Modules.Language.Add(TokenPrefix + "DRACONIC_BRAND", "Draconic Brand");
            Modules.Language.Add(TokenPrefix + "KEYWORD_DRACONIC_BRAND",
                "<style=cKeywordName>Draconic Brand</style><style=cSub>Enemies hit by Fire Spit take " +
                "<style=cIsDamage>" + Percent(Modules.DrogozConfig.MarkDamageBonus.Value) +
                " more damage</style> from all sources for <style=cIsUtility>" +
                Number(Modules.DrogozConfig.MarkDuration.Value) + " seconds</style>.</style>");
            Modules.Language.Add(TokenPrefix + "AFTERBURNER", "Afterburner");
            Modules.Language.Add(TokenPrefix + "THRUST_PLATING", "Thrust Plating");
            Modules.Language.Add(TokenPrefix + "IRONCLAD", "Ironclad");
            Modules.Language.Add(TokenPrefix + "KEYWORD_AFTERBURNER",
                "<style=cKeywordName>Afterburner</style><style=cSub>Move <style=cIsUtility>" +
                Percent(Modules.DrogozConfig.ThrustMoveSpeedBonus.Value) + " faster</style> and use <style=cIsUtility>" +
                Percent(Modules.DrogozConfig.ThrustFuelEfficiencyReduction.Value) + " less Booster fuel</style> for <style=cIsUtility>" +
                Number(Modules.DrogozConfig.ThrustFuelEfficiencyDuration.Value) + " seconds</style>.</style>");
            Modules.Language.Add(TokenPrefix + "UTILITY_NAME", "Thrust");
            Modules.Language.Add(TokenPrefix + "UTILITY_DESCRIPTION",
                "<style=cIsUtility>Agile</style>. Launch into the air, granting <style=cIsUtility>Afterburner</style>. " +
                "Hitting enemies with Fire Spit detonation reduces its cooldown by " +
                Number(Modules.DrogozConfig.ThrustRefundPerEnemy.Value) + "s each.");
            Modules.Language.Add(TokenPrefix + "SPECIAL_NAME", "Salvo");
            Modules.Language.Add(TokenPrefix + "SPECIAL_DESCRIPTION",
                "Arm all loaded rockets. Tap to arm and fire the currently loaded rockets. Hold to charge the loaded rockets up to <style=cIsDamage>" +
                Number(Modules.DrogozConfig.SalvoChargeMaxMultiplier.Value) +
                "x</style>. Release to fire a rapid barrage for " +
                "<style=cIsDamage>" + Percent(Modules.DrogozConfig.SalvoDamage.Value) + " damage</style> each. " +
                "Salvo deals " + Percent(Modules.DrogozConfig.SalvoShieldBonus.Value) +
                " extra damage to shields and barriers.");
            Modules.Language.Add(TokenPrefix + "SPECIAL_DRAGON_PUNCH_NAME", "Dragon Punch");
            Modules.Language.Add(TokenPrefix + "SPECIAL_DRAGON_PUNCH_DESCRIPTION",
                "Channel for " + Number(Modules.DrogozConfig.DragonPunchChannel.Value) +
                " seconds, then jet through the air and hunt an enemy for <style=cIsDamage>" +
                Percent(Modules.DrogozConfig.DragonPunchDamage.Value) + " base damage</style>. " +
                "<style=cIsDamage>Stunning</style> for 2 seconds. " +
                "<style=cIsDamage>Executes</style> enemies below <style=cIsHealth>" +
                Percent(Modules.DrogozConfig.DragonPunchExecuteThreshold.Value) + " health</style>. " +
                "Grants <style=cIsUtility>Ironclad</style>. " +
                "After channeling, you can cancel. Cancel or timeout refunds <style=cIsUtility>" + Percent(Modules.DrogozConfig.DragonPunchRefund.Value) +
                " cooldown</style>.");
            Modules.Language.Add(TokenPrefix + "SPECIAL_DRAGON_PUNCH_CANCEL_DESCRIPTION",
                "Cancel Dragon Punch, maintain momentum, and refund <style=cIsUtility>" +
                Percent(Modules.DrogozConfig.DragonPunchRefund.Value) + " cooldown</style>.");
            Modules.Language.Add(TokenPrefix + "TALENT", "Talent");
            Modules.Language.Add(TokenPrefix + "TALENT_2", "Talent 2");
            Modules.Language.Add(TokenPrefix + "TALENT_COMBUSTIBLE_NAME", "Combustible");
            float combustibleHitDamage = Modules.DrogozConfig.FireSpitDirectDamage.Value;
            Modules.Language.Add(TokenPrefix + "TALENT_COMBUSTIBLE_DESCRIPTION",
                "Reduces Fire Spit detonation damage to <style=cIsDamage>900%</style>. Detonations now knock enemies back and inflict a series of successive hits, dealing <style=cIsDamage>" +
                Percent(combustibleHitDamage * 5f) + "</style> total damage and <style=cIsDamage>Igniting</style> enemies.");
            Modules.Language.Add(TokenPrefix + "TALENT_FUSILLADE_NAME", "Fusillade");
            Modules.Language.Add(TokenPrefix + "TALENT_FUSILLADE_DESCRIPTION",
                "Direct hits with Rocket Launcher and Salvo are critical hits. Every other rocket heals for <style=cIsHealing>10% of damage dealt</style>.");
            Modules.Language.Add(TokenPrefix + "SALVO_BARRAGE_DESCRIPTION",
                "<style=cIsUtility>Agile</style>. Fire the armed Salvo barrage for <style=cIsDamage>" +
                Percent(Modules.DrogozConfig.SalvoDamage.Value) + " damage</style> each. Reload starts after the barrage.");
            Modules.Language.Add(TokenPrefix + "KEYWORD_HEAT_SHIELDING",
                "<style=cKeywordName>Heat Shielding</style><style=cSub>Gain " +
                Percent(Modules.DrogozConfig.WyrmJetsAirDamageReduction.Value) + " damage reduction.</style>");
            Modules.Language.Add(TokenPrefix + "MISC_WYRM_JETS_NAME", "Wyrm Jets");
            Modules.Language.Add(TokenPrefix + "MISC_WYRM_JETS_DESCRIPTION",
                "Booster overall speed and thrust is increased. Provides <style=cIsHealing>Heat Shielding</style> while airborne.");
            Modules.Language.Add(TokenPrefix + "MISC_REIGN_OF_TERROR_NAME", "Reign of Terror");
            Modules.Language.Add(TokenPrefix + "MISC_REIGN_OF_TERROR_DESCRIPTION",
                "Improves your Special. Grants <style=cIsUtility>Enhanced Salvo</style> or " +
                "<style=cIsUtility>Enhanced Dragon Punch</style>.");
            Modules.Language.Add(TokenPrefix + "KEYWORD_ENHANCED_SALVO",
                "<style=cKeywordName>Enhanced Salvo</style><style=cSub>Salvo refills ammo to <style=cIsDamage>" +
                Number(Modules.DrogozConfig.SalvoReignMultiplier.Value) +
                "x</style> and activates instantly. Charging Salvo can double that refilled ammo. Each Salvo hit reduces Salvo cooldown by <style=cIsUtility>" +
                Number(Modules.DrogozConfig.SalvoReignHitCooldownRefund.Value) + "s</style>. Reload starts after the barrage.</style>");
            Modules.Language.Add(TokenPrefix + "KEYWORD_ENHANCED_DRAGON_PUNCH",
                "<style=cKeywordName>Enhanced Dragon Punch</style><style=cSub>Dragon Punch becomes a ram that does not end on hit and does not stun. " +
                "It deals <style=cIsDamage>" + Percent(Modules.DrogozConfig.DragonPunchReignDamage.Value) +
                " base damage</style>, grows stronger and larger with each hit. Each kill extends duration by <style=cIsUtility>" +
                Number(Modules.DrogozConfig.DragonPunchReignKillDurationBonus.Value) +
                "s</style> (75% effectiveness per next kill) and reduces cooldown by <style=cIsUtility>" +
                Number(Modules.DrogozConfig.DragonPunchReignCooldownReductionPerKill.Value) +
                "s</style>. While Enhanced Dragon Punch is active, <style=cIsHealing>Ironclad</style> grants <style=cIsHealing>33% damage reduction</style>.</style>");
        }

        static string Percent(float value)
        {
            return Number(value * 100f) + "%";
        }

        static string Number(float value)
        {
            return value.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
        }

        void RegisterStates()
        {
            Modules.Content.AddEntityState(typeof(DrogozMainState));
            Modules.Content.AddEntityState(typeof(RocketLauncher));
            Modules.Content.AddEntityState(typeof(FireSpit));
            Modules.Content.AddEntityState(typeof(Thrust));
            Modules.Content.AddEntityState(typeof(Salvo));
            Modules.Content.AddEntityState(typeof(SalvoBarrage));
            Modules.Content.AddEntityState(typeof(DragonPunch));
            Modules.Content.AddEntityState(typeof(DragonPunchCancel));
            Modules.Content.AddEntityState(typeof(TalentState));
        }

        BodyInfo CreateBodyInfo()
        {
            CharacterBody commando = LegacyResourcesAPI.Load<GameObject>(
                "Prefabs/CharacterBodies/CommandoBody").GetComponent<CharacterBody>();
            return new BodyInfo
            {
                bodyName = BodyName,
                bodyNameToken = TokenPrefix + "NAME",
                subtitleNameToken = TokenPrefix + "SUBTITLE",
                characterPortrait = LoadBundleSprite("drogoz_loadout_portrait")?.texture ?? commando.portraitIcon,
                bodyColor = new Color(1f, 0.45f, 0.1f),
                sortPosition = 100f,
                crosshair = Modules.Asset.LoadCrosshair("Standard"),
                podPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/NetworkedObjects/SurvivorPod"),
                maxHealth = 110f,
                healthRegen = 1f,
                armor = 10f,
                damage = 12f,
                attackSpeed = 1f,
                crit = 1f,
                moveSpeed = 7f,
                acceleration = 80f,
                jumpPower = 15f,
                jumpCount = 1,
                cameraParamsDepth = -11f
            };
        }

        void CreateModelBody()
        {
            bodyPrefab = Modules.Prefabs.CreateBodyPrefab(modelPrefab, CreateBodyInfo());
            prefabCharacterBody = bodyPrefab.GetComponent<CharacterBody>();
            Transform modelTransform = bodyPrefab.GetComponent<ModelLocator>().modelTransform;
            modelTransform.localScale *= ModelScale;
            GroundScaledModel(modelTransform);
            SetupModelAttachments();
            prefabCharacterModel = Modules.Prefabs.SetupCharacterModel(bodyPrefab,
                CreateRendererInfos());
            Material mawMaterial = assetBundle ? assetBundle.LoadAsset<Material>("matDrogozTerrormorphMaw") : null;
            for (int i = 0; i < prefabCharacterModel.baseRendererInfos.Length; i++)
            {
                Material material = prefabCharacterModel.baseRendererInfos[i].defaultMaterial;
                if (!material)
                    continue;
                material.SetSpecular(0.08f, 12f);
                material.SetNormal(0.55f);
                Renderer renderer = prefabCharacterModel.baseRendererInfos[i].renderer;
                if (DrogozConfig.MawLookForAllSkins.Value && mawMaterial && renderer &&
                    (renderer.gameObject.name == "DrogozBody" ||
                     renderer.gameObject.name == "DrogozHead" ||
                     renderer.gameObject.name == "40_MICWEPDrogozV2_1_0_0"))
                    ApplyMawMaterialStyle(material, mawMaterial);
                Log.Message("Drogoz material shader: " + material.shader.name);
            }
            SetupBodySkin();
            ForceCoreTransform(prefabCharacterBody, modelTransform);
            Log.Message($"Drogoz core transform={prefabCharacterBody.coreTransform.name}, model={modelTransform.name}, hurtbox={(prefabCharacterBody.mainHurtBox ? prefabCharacterBody.mainHurtBox.name : "none")}.");
            Log.Message("Created the Drogoz body from the asset bundle.");
        }

        void GroundScaledModel(Transform modelTransform)
        {
            ModelLocator locator = bodyPrefab.GetComponent<ModelLocator>();
            Transform modelBase = locator ? locator.modelBaseTransform : modelTransform.parent;
            if (!modelBase)
                return;

            SkinnedMeshRenderer[] renderers = modelTransform.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (renderers.Length == 0)
                return;
            Physics.SyncTransforms();
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            // Ground to the model base, then center horizontally on the body root.
            Vector3 position = modelTransform.localPosition;
            position.y += (modelBase.position.y - bounds.min.y) /
                Mathf.Max(0.01f, modelBase.lossyScale.y);
            Vector3 worldDelta = modelBase.position - bounds.center;
            Vector3 localDelta = modelBase.InverseTransformDirection(worldDelta);
            Vector3 modelBaseScale = modelBase.lossyScale;
            position.x += localDelta.x / Mathf.Max(0.0001f, Mathf.Abs(modelBaseScale.x));
            position.z += localDelta.z / Mathf.Max(0.0001f, Mathf.Abs(modelBaseScale.z));
            modelTransform.localPosition = position;
            Physics.SyncTransforms();
            Log.Message($"Grounded and centered Drogoz model at scale {modelTransform.localScale.y:0.###}, center offset={modelTransform.localPosition}.");
        }

        Modules.CustomRendererInfo[] CreateRendererInfos()
        {
            GameObject modelRoot = bodyPrefab.GetComponent<ModelLocator>().modelTransform.gameObject;
            SkinnedMeshRenderer[] renderers = modelRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Modules.CustomRendererInfo[] infos = new Modules.CustomRendererInfo[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
                infos[i] = new Modules.CustomRendererInfo
                {
                    childName = renderers[i].gameObject.name,
                    ignoreOverlays = false
                };
            return infos;
        }

        void SetupBodySkin()
        {
            Animator animator = prefabCharacterModel.GetComponentInChildren<Animator>();
            ModelSkinController skinController = prefabCharacterModel.GetComponent<ModelSkinController>();
            if (!skinController)
                skinController = prefabCharacterModel.gameObject.AddComponent<ModelSkinController>();
            Sprite defaultSkinIcon = Modules.Skins.CreatePaletteIcon(
                new Color(0.85f, 0.08f, 0.06f),
                new Color(1f, 0.42f, 0.05f),
                new Color(0.12f, 0.55f, 0.16f),
                new Color(1f, 0.78f, 0.12f));
            SkinDef defaultSkin = Modules.Skins.CreateSkinDef("DrogozDefault", defaultSkinIcon,
                prefabCharacterModel.baseRendererInfos, prefabCharacterModel.gameObject);
            defaultSkin.nameToken = TokenPrefix + "SKIN_DEFAULT";
            SetMeshReplacementsToCurrent(defaultSkin,
                bodyPrefab.GetComponent<ModelLocator>().modelTransform);
            SetGameObjectActivation(defaultSkin,
                bodyPrefab.GetComponent<ModelLocator>().modelTransform, "7_MICGlass_1_0_0", true);

            SkinDef[] skins = { defaultSkin };
            GameObject dreadhunterPrefab = assetBundle ?
                assetBundle.LoadAsset<GameObject>("mdlDrogozTerrormorph") : null;
            if (dreadhunterPrefab)
            {
                Sprite dreadhunterIcon = Modules.Skins.CreatePaletteIcon(
                    new Color(0.20f, 0.70f, 0.20f),
                    new Color(0.08f, 0.35f, 0.10f),
                    new Color(0.55f, 0.55f, 0.55f),
                    new Color(0.18f, 0.18f, 0.18f));
                SkinDef dreadhunterSkin = BuildDreadhunterSkin(dreadhunterIcon, dreadhunterPrefab,
                    bodyPrefab.GetComponent<ModelLocator>().modelTransform,
                    prefabCharacterModel.baseRendererInfos, prefabCharacterModel.gameObject);
                if (dreadhunterSkin)
                {
                    dreadhunterSkin.unlockableDef = Modules.DrogozUnlockables.DreadhunterUnlockable;
                    skins = new[] { defaultSkin, dreadhunterSkin };
                }

                // skin01b Terrormorph. No own mesh. Recolor of skin01a. Needs
                // matDrogozTerrormorphSkin01BBody / matDrogozTerrormorphSkin01BHead
                // in the asset bundle (see BuildDrogozTerrormorphSkin01B.cs).
                Sprite terrormorphIcon = Modules.Skins.CreatePaletteIcon(
                    new Color(0.80f, 0.05f, 0.05f),
                    new Color(0.35f, 0.02f, 0.03f),
                    new Color(0.45f, 0.45f, 0.45f),
                    new Color(0.12f, 0.12f, 0.12f));
                SkinDef terrormorphSkin = BuildTerrormorphSkin01B(
                    terrormorphIcon, dreadhunterPrefab, assetBundle,
                    bodyPrefab.GetComponent<ModelLocator>().modelTransform,
                    prefabCharacterModel.baseRendererInfos, prefabCharacterModel.gameObject);
                if (terrormorphSkin)
                {
                    System.Collections.Generic.List<SkinDef> list =
                        new System.Collections.Generic.List<SkinDef>(skins);
                    list.Add(terrormorphSkin);
                    skins = list.ToArray();
                }
            }
            skinController.skins = skins;
            if (animator)
            {
                skinController.animatorControllerRef.directRef = animator.runtimeAnimatorController;
                skinController.avatarRef.directRef = animator.avatar;
            }
        }

        SkinDef BuildDreadhunterSkin(Sprite icon, GameObject sourcePrefab,
            Transform targetRoot, CharacterModel.RendererInfo[] baseRendererInfos,
            GameObject rootObject, float materialBrightness = 1f,
            float emissionScale = 1f)
        {
            SkinnedMeshRenderer targetBody = FindRenderer(targetRoot, "DrogozBody");
            SkinnedMeshRenderer targetHead = FindRenderer(targetRoot, "DrogozHead");
            SkinnedMeshRenderer targetLauncher = FindRenderer(targetRoot, "40_MICWEPDrogozV2_1_0_0");
            SkinnedMeshRenderer targetGlass = FindRenderer(targetRoot, "7_MICGlass_1_0_0");
            SkinnedMeshRenderer sourceBody = FindRenderer(sourcePrefab.transform, "DrogozBody");
            SkinnedMeshRenderer sourceHead = FindRenderer(sourcePrefab.transform, "DrogozHead");
            SkinnedMeshRenderer sourceMaw = FindRenderer(sourcePrefab.transform, "Drogoz_TerrormorphMaw");
            if (!targetBody || !targetHead || !targetLauncher || !targetGlass ||
                !sourceBody || !sourceHead || !sourceMaw ||
                !sourceBody.sharedMesh || !sourceHead.sharedMesh || !sourceMaw.sharedMesh)
            {
                Log.Error("Terrormorph skin setup failed: a body, head, Maw, or base renderer is missing.");
                return null;
            }

            SkinDef skin = Modules.Skins.CreateSkinDef("DrogozDreadhunter", icon,
                baseRendererInfos, rootObject);
            skin.nameToken = TokenPrefix + "SKIN_DREADHUNTER";
            skin.unlockableDef = null;
            CharacterModel.RendererInfo[] rendererInfos =
                (CharacterModel.RendererInfo[])skin.skinDefParams.rendererInfos.Clone();
            for (int i = 0; i < rendererInfos.Length; i++)
            {
                SkinnedMeshRenderer source = null;
                string diffFile = null;
                string specFile = null;
                if (rendererInfos[i].renderer == targetBody)
                {
                    source = sourceBody;
                    diffFile = "t_pc_drogoz_id1_skin01a_diff.png";
                    specFile = "t_pc_drogoz_id1_skin01a_spc.png";
                }
                else if (rendererInfos[i].renderer == targetHead)
                {
                    source = sourceHead;
                    diffFile = "t_pc_drogoz_id2_skin01a_diff.png";
                    specFile = "t_pc_drogoz_id2_skin01a_spc.png";
                }
                else if (rendererInfos[i].renderer == targetLauncher)
                {
                    source = sourceMaw;
                    diffFile = "t_wep_drogoz_skin01a_1p_diff.png";
                    specFile = "t_wep_drogoz_skin01a_1p_spc.png";
                }
                if (source)
                {
                    Material material = CreateSkinMaterial(source.sharedMaterial,
                        materialBrightness, emissionScale);
                    ApplyHighResTextures(material, diffFile, specFile);
                    if (DrogozConfig.MawLookForAllSkins.Value && sourceMaw && sourceMaw.sharedMaterial)
                        ApplyMawMaterialStyle(material, sourceMaw.sharedMaterial);
                    rendererInfos[i].defaultMaterial = material;
                }
            }
            skin.skinDefParams.rendererInfos = rendererInfos;
            skin.skinDefParams.meshReplacements = new[]
            {
                new SkinDefParams.MeshReplacement
                {
                    renderer = targetBody,
                    mesh = sourceBody.sharedMesh
                },
                new SkinDefParams.MeshReplacement
                {
                    renderer = targetHead,
                    mesh = sourceHead.sharedMesh
                },
                new SkinDefParams.MeshReplacement
                {
                    renderer = targetLauncher,
                    mesh = sourceMaw.sharedMesh
                }
            };
            skin.skinDefParams.gameObjectActivations = new[]
            {
                new SkinDefParams.GameObjectActivation
                {
                    gameObject = targetGlass.gameObject,
                    shouldActivate = false
                }
            };
            return skin;
        }

        static Material CreateSkinMaterial(Material source, float brightness, float emissionScale)
        {
            if (!source) return null;
            Material material = new Material(source) { name = source.name + "_SkinInstance" };

            if (material.HasProperty("_Color"))
            {
                Color color = material.GetColor("_Color");
                color.r *= brightness;
                color.g *= brightness;
                color.b *= brightness;
                material.SetColor("_Color", color);
            }

            ScaleEmission(material, emissionScale);

            if (emissionScale <= 0f)
            {
                DisableEmission(material);
                DisableRim(material);
            }

            BoostColorSharpness(material, 1.06f, 1.03f);
            return material;
        }

        static void ApplyMawMaterialStyle(Material material, Material maw)
        {
            if (!material || !maw)
                return;
            if (material.HasProperty("_Glossiness") && maw.HasProperty("_Glossiness"))
                material.SetFloat("_Glossiness", maw.GetFloat("_Glossiness"));
            if (material.HasProperty("_Color") && maw.HasProperty("_Color"))
                material.SetColor("_Color", maw.GetColor("_Color"));
            if (material.HasProperty("_EmissionColor") && maw.HasProperty("_EmissionColor"))
                material.SetColor("_EmissionColor", maw.GetColor("_EmissionColor"));
            if (material.HasProperty("_EmissionMap"))
            {
                if (!material.GetTexture("_EmissionMap") && material.HasProperty("_MainTex"))
                    material.SetTexture("_EmissionMap", material.GetTexture("_MainTex"));
                material.EnableKeyword("_EMISSION");
            }
        }

        static void ScaleEmission(Material material, float scale)
        {
            if (!material) return;
            string[] colorProps = { "_EmissionColor", "_EmColor" };
            for (int i = 0; i < colorProps.Length; i++)
            {
                string p = colorProps[i];
                if (!material.HasProperty(p)) continue;
                Color c = material.GetColor(p);
                c.r *= scale; c.g *= scale; c.b *= scale;
                material.SetColor(p, c);
            }
            if (material.HasProperty("_EmPower"))
                material.SetFloat("_EmPower", material.GetFloat("_EmPower") * scale);
        }

        static void DisableEmission(Material material)
        {
            if (!material) return;
            material.DisableKeyword("_EMISSION");
            if (material.HasProperty("_EmissionMap")) material.SetTexture("_EmissionMap", null);
            if (material.HasProperty("_EmTex")) material.SetTexture("_EmTex", null);
            if (material.HasProperty("_EmPower")) material.SetFloat("_EmPower", 0f);
        }

        static void DisableRim(Material material)
        {
            if (!material) return;
            if (material.HasProperty("_RimColor")) material.SetColor("_RimColor", Color.black);
            if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", 0f);
            if (material.HasProperty("_RimPower")) material.SetFloat("_RimPower", 0f);
            if (material.HasProperty("_FresnelEmissionEnabled")) material.SetFloat("_FresnelEmissionEnabled", 0f);
            if (material.HasProperty("_FresnelPower")) material.SetFloat("_FresnelPower", 0f);
        }

        static void BoostColorSharpness(Material material, float saturation = 1.08f, float contrast = 1.04f)
        {
            if (!material || !material.HasProperty("_Color")) return;
            Color c = material.GetColor("_Color");
            float gray = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
            c.r = Mathf.Clamp01((gray + (c.r - gray) * saturation - 0.5f) * contrast + 0.5f);
            c.g = Mathf.Clamp01((gray + (c.g - gray) * saturation - 0.5f) * contrast + 0.5f);
            c.b = Mathf.Clamp01((gray + (c.b - gray) * saturation - 0.5f) * contrast + 0.5f);
            material.SetColor("_Color", c);
        }

        SkinDef BuildTerrormorphSkin01B(Sprite icon, GameObject sourcePrefab, AssetBundle assetBundle,
            Transform targetRoot, CharacterModel.RendererInfo[] baseRendererInfos, GameObject rootObject)
        {
            if (!sourcePrefab)
                return null;

            SkinnedMeshRenderer sourceBody = FindRenderer(sourcePrefab.transform, "DrogozBody");
            SkinnedMeshRenderer sourceHead = FindRenderer(sourcePrefab.transform, "DrogozHead");
            SkinnedMeshRenderer sourceMaw = FindRenderer(sourcePrefab.transform, "Drogoz_TerrormorphMaw");
            SkinnedMeshRenderer targetBody = FindRenderer(targetRoot, "DrogozBody");
            SkinnedMeshRenderer targetHead = FindRenderer(targetRoot, "DrogozHead");
            SkinnedMeshRenderer targetLauncher = FindRenderer(targetRoot, "40_MICWEPDrogozV2_1_0_0");
            SkinnedMeshRenderer targetGlass = FindRenderer(targetRoot, "7_MICGlass_1_0_0");

            Material skin01bBody = assetBundle ? assetBundle.LoadAsset<Material>("matDrogozTerrormorphSkin01BBody") : null;
            Material skin01bHead = assetBundle ? assetBundle.LoadAsset<Material>("matDrogozTerrormorphSkin01BHead") : null;
            Material skin01bWeapon = assetBundle ? assetBundle.LoadAsset<Material>("matDrogozTerrormorphSkin01BWeapon") : null;
            if (!skin01bBody)
                skin01bBody = CreateSkin01BMaterialRuntime(sourceBody ? sourceBody.sharedMaterial : null,
                    "t_pc_drogoz_id1_skin01b_diff.png", "t_pc_drogoz_id1_skin01b_spc.png");
            if (!skin01bHead)
                skin01bHead = CreateSkin01BMaterialRuntime(sourceHead ? sourceHead.sharedMaterial : null,
                    "t_pc_drogoz_id2_skin01b_diff.png", "t_pc_drogoz_id2_skin01b_spc.png");
            if (!skin01bWeapon)
                skin01bWeapon = CreateSkin01BMaterialRuntime(skin01bBody ? skin01bBody : (sourceMaw ? sourceMaw.sharedMaterial : null),
                    "t_wep_drogoz_skin01b_1p_diff.png", "t_wep_drogoz_skin01b_1p_spc.png");

            if (DrogozConfig.MawLookForAllSkins.Value && sourceMaw && sourceMaw.sharedMaterial)
            {
                Material maw = sourceMaw.sharedMaterial;
                Material body = CreateSkin01BMaterialRuntime(maw,
                    "t_pc_drogoz_id1_skin01b_diff.png", "t_pc_drogoz_id1_skin01b_spc.png",
                    "drogoz_body_normal.png", true);
                Material head = CreateSkin01BMaterialRuntime(maw,
                    "t_pc_drogoz_id2_skin01b_diff.png", "t_pc_drogoz_id2_skin01b_spc.png",
                    "drogoz_head_normal.png", true);
                Material weapon = CreateSkin01BMaterialRuntime(maw,
                    "t_wep_drogoz_skin01b_1p_diff.png", "t_wep_drogoz_skin01b_1p_spc.png");
                if (body)
                    skin01bBody = body;
                if (head)
                    skin01bHead = head;
                if (weapon)
                    skin01bWeapon = weapon;
            }

            if (!targetBody || !targetHead || !targetLauncher || !targetGlass ||
                !sourceBody || !sourceHead || !sourceMaw ||
                !sourceBody.sharedMesh || !sourceHead.sharedMesh || !sourceMaw.sharedMesh ||
                !skin01bBody || !skin01bHead)
            {
                Log.Error("Terrormorph skin01b setup failed: a body/head/maw renderer, mesh, or material is missing.");
                return null;
            }

            SkinDef skin = Modules.Skins.CreateSkinDef("DrogozTerrormorph", icon, baseRendererInfos, rootObject);
            skin.nameToken = TokenPrefix + "SKIN_TERRORMORPH";
            skin.unlockableDef = null;

            CharacterModel.RendererInfo[] rendererInfos =
                (CharacterModel.RendererInfo[])skin.skinDefParams.rendererInfos.Clone();
            for (int i = 0; i < rendererInfos.Length; i++)
            {
                if (rendererInfos[i].renderer == targetBody)
                    rendererInfos[i].defaultMaterial = skin01bBody;
                else if (rendererInfos[i].renderer == targetHead)
                    rendererInfos[i].defaultMaterial = skin01bHead;
                else if (rendererInfos[i].renderer == targetLauncher)
                    rendererInfos[i].defaultMaterial = skin01bWeapon ? skin01bWeapon : sourceMaw.sharedMaterial;
            }
            skin.skinDefParams.rendererInfos = rendererInfos;

            // skin01b has no own mesh. Same skeleton/mesh as skin01a. Recolor only.
            skin.skinDefParams.meshReplacements = new[]
            {
                new SkinDefParams.MeshReplacement { renderer = targetBody, mesh = sourceBody.sharedMesh },
                new SkinDefParams.MeshReplacement { renderer = targetHead, mesh = sourceHead.sharedMesh },
                new SkinDefParams.MeshReplacement { renderer = targetLauncher, mesh = sourceMaw.sharedMesh }
            };
            skin.skinDefParams.gameObjectActivations = new[]
            {
                new SkinDefParams.GameObjectActivation
                {
                    gameObject = targetGlass.gameObject,
                    shouldActivate = false
                }
            };

            return skin;
        }

        static Material CreateSkin01BMaterialRuntime(Material sourceMaterial, string diffFile, string specFile,
            string normalFile = null, bool useDiffAsEmission = false)
        {
            if (!sourceMaterial)
                return null;

            Texture2D diff = LoadTextureFromPluginFolder(diffFile, false);
            Texture2D spec = LoadTextureFromPluginFolder(specFile, true);
            if (!diff)
            {
                Log.Warning($"Terrormorph skin01b: missing texture '{diffFile}'.");
                return null;
            }

            Material material = new Material(sourceMaterial);
            material.name = sourceMaterial.name + "_Skin01B_Runtime";
            ApplyTexturesToMaterial(material, diff, spec);
            if (!string.IsNullOrEmpty(normalFile))
            {
                Texture2D normal = LoadTextureFromPluginFolder(normalFile, true);
                if (normal && material.HasProperty("_BumpMap"))
                    material.SetTexture("_BumpMap", normal);
            }
            if (useDiffAsEmission && material.HasProperty("_EmissionMap"))
                material.SetTexture("_EmissionMap", diff);
            // Keep source emission map for depth/contour, but darken emission to avoid glow.
            ScaleEmission(material, 0.2f);
            if (material.HasProperty("_EmissionColor") || material.HasProperty("_EmColor") || material.HasProperty("_EmPower"))
                material.EnableKeyword("_EMISSION");
            BoostColorSharpness(material, 1.08f, 1.04f);
            return material;
        }

        static void ApplyHighResTextures(Material material, string diffFile, string specFile)
        {
            if (!material || string.IsNullOrEmpty(diffFile))
                return;
            Texture2D diff = LoadTextureFromPluginFolder(diffFile, false);
            Texture2D spec = string.IsNullOrEmpty(specFile) ? null : LoadTextureFromPluginFolder(specFile, true);
            if (!diff)
                return;
            ApplyTexturesToMaterial(material, diff, spec);
        }

        static void ApplyTexturesToMaterial(Material material, Texture2D diff, Texture2D spec)
        {
            if (!material)
                return;
            if (diff && material.HasProperty("_MainTex"))
                material.SetTexture("_MainTex", diff);
            if (spec)
            {
                if (material.HasProperty("_SpecGlossMap"))
                    material.SetTexture("_SpecGlossMap", spec);
                if (material.HasProperty("_MetallicGlossMap"))
                    material.SetTexture("_MetallicGlossMap", spec);
            }
        }

        static Texture2D LoadTextureFromPluginFolder(string fileName, bool linear = false)
        {
            try
            {
                AssetBundle bundle = Modules.Asset.LoadAssetBundle("drogozassetbundle");
                if (bundle)
                {
                    Texture2D bundled = bundle.LoadAsset<Texture2D>(System.IO.Path.GetFileNameWithoutExtension(fileName));
                    if (bundled)
                        return bundled;
                }

                System.Collections.Generic.List<string> roots =
                    new System.Collections.Generic.List<string>();

                string assemblyDir = System.IO.Path.GetDirectoryName(typeof(DrogozSurvivorPlugin).Assembly.Location);
                if (!string.IsNullOrEmpty(assemblyDir)) roots.Add(assemblyDir);

                string pluginInfoLoc = DrogozSurvivorPlugin.instance?.Info?.Location;
                if (!string.IsNullOrEmpty(pluginInfoLoc))
                {
                    string infoDir = System.IO.Path.GetDirectoryName(pluginInfoLoc);
                    if (!string.IsNullOrEmpty(infoDir) && !roots.Contains(infoDir)) roots.Add(infoDir);
                }

                string bepPlugins = BepInEx.Paths.PluginPath;
                if (!string.IsNullOrEmpty(bepPlugins))
                {
                    string[] known =
                    {
                        System.IO.Path.Combine(bepPlugins, "DrogozSurvivor", "DrogozSurvivor"),
                        System.IO.Path.Combine(bepPlugins, "FFTeam-DrogozSurvivor", "DrogozSurvivor"),
                        System.IO.Path.Combine(bepPlugins, "DrogozSurvivor"),
                        System.IO.Path.Combine(bepPlugins, "FFTeam-DrogozSurvivor")
                    };
                    for (int k = 0; k < known.Length; k++)
                        if (System.IO.Directory.Exists(known[k]) && !roots.Contains(known[k])) roots.Add(known[k]);
                }

                for (int r = 0; r < roots.Count; r++)
                {
                    string dir = roots[r];
                    string[] candidates =
                    {
                        System.IO.Path.Combine(dir, "Skin01B", fileName),
                        System.IO.Path.Combine(dir, "Skin01A", fileName),
                        System.IO.Path.Combine(dir, fileName)
                    };
                    for (int i = 0; i < candidates.Length; i++)
                    {
                        string path = candidates[i];
                        if (!System.IO.File.Exists(path))
                            continue;
                        byte[] bytes = System.IO.File.ReadAllBytes(path);
                        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true, linear);
                        if (tex.LoadImage(bytes))
                        {
                            tex.name = System.IO.Path.GetFileNameWithoutExtension(fileName);
                            tex.filterMode = FilterMode.Trilinear;
                            tex.anisoLevel = 8;
                            tex.wrapMode = TextureWrapMode.Repeat;
                            return tex;
                        }
                        UnityEngine.Object.Destroy(tex);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Warning($"Terrormorph skin01b: failed to load '{fileName}': {e.Message}");
            }
            return null;
        }

        static void SetMeshReplacementsToCurrent(SkinDef skin, Transform root)
        {
            SkinnedMeshRenderer[] renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            SkinDefParams.MeshReplacement[] replacements =
                new SkinDefParams.MeshReplacement[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                replacements[i] = new SkinDefParams.MeshReplacement
                {
                    renderer = renderers[i],
                    mesh = renderers[i].sharedMesh
                };
            }
            skin.skinDefParams.meshReplacements = replacements;
        }

        static void SetGameObjectActivation(SkinDef skin, Transform root, string name, bool active)
        {
            SkinnedMeshRenderer renderer = FindRenderer(root, name);
            if (!renderer)
                return;
            skin.skinDefParams.gameObjectActivations = new[]
            {
                new SkinDefParams.GameObjectActivation
                {
                    gameObject = renderer.gameObject,
                    shouldActivate = active
                }
            };
        }

        static SkinnedMeshRenderer FindRenderer(Transform root, string name)
        {
            SkinnedMeshRenderer[] renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].gameObject.name == name)
                    return renderers[i];
            }
            return null;
        }

        void SetupBooster()
        {
            if (!bodyPrefab.GetComponent<Components.DrogozBooster>())
                bodyPrefab.AddComponent<Components.DrogozBooster>();
            if (!bodyPrefab.GetComponent<Components.DrogozCameraFacing>())
                bodyPrefab.AddComponent<Components.DrogozCameraFacing>();
            Components.DrogozBoosterAudio boosterAudio =
                bodyPrefab.GetComponent<Components.DrogozBoosterAudio>();
            if (!boosterAudio)
                boosterAudio = bodyPrefab.AddComponent<Components.DrogozBoosterAudio>();
            boosterAudio.clips = Modules.DrogozSounds.BoosterLoopEvents;
            if (!bodyPrefab.GetComponent<Components.DrogozMiscComponent>())
                bodyPrefab.AddComponent<Components.DrogozMiscComponent>();
            if (!bodyPrefab.GetComponent<Components.DrogozWyrmJetsComponent>())
                bodyPrefab.AddComponent<Components.DrogozWyrmJetsComponent>();
            if (!bodyPrefab.GetComponent<Components.DrogozCardLoadoutComponent>())
                bodyPrefab.AddComponent<Components.DrogozCardLoadoutComponent>();
            if (!bodyPrefab.GetComponent<Components.DrogozAirAggroComponent>())
                bodyPrefab.AddComponent<Components.DrogozAirAggroComponent>();
            if (!bodyPrefab.GetComponent<Components.DrogozSittingDuckComponent>())
                bodyPrefab.AddComponent<Components.DrogozSittingDuckComponent>();
            if (!bodyPrefab.GetComponent<Components.DrogozDragonPunchComponent>())
                bodyPrefab.AddComponent<Components.DrogozDragonPunchComponent>();
            if (!bodyPrefab.GetComponent<Components.DrogozAIController>())
                bodyPrefab.AddComponent<Components.DrogozAIController>();

            GameObject thrusterEffect = assetBundle ?
                assetBundle.LoadAsset<GameObject>("fxDrogozThrust") : null;
            if (thrusterEffect)
            {
                Components.DrogozThrusterVFX thrusterVfx =
                    bodyPrefab.GetComponent<Components.DrogozThrusterVFX>();
                if (!thrusterVfx)
                    thrusterVfx = bodyPrefab.AddComponent<Components.DrogozThrusterVFX>();
                thrusterVfx.effectPrefab = thrusterEffect;
            }
        }

        void SetupModelAttachments()
        {
            GameObject modelRoot = bodyPrefab.GetComponent<ModelLocator>().modelTransform.gameObject;
            Physics.SyncTransforms();
            ChildLocator locator = modelRoot.GetComponent<ChildLocator>();
            if (!locator)
                locator = modelRoot.AddComponent<ChildLocator>();

            SkinnedMeshRenderer[] renderers = modelRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (renderers.Length == 0)
                throw new InvalidOperationException("Drogoz model has no SkinnedMeshRenderer.");
            Bounds bounds = new Bounds();
            bool hasBodyBounds = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                locator.AddChild(renderers[i].gameObject.name, renderers[i].transform);
                if (renderers[i].gameObject.name != "DrogozBody" &&
                    renderers[i].gameObject.name != "DrogozHead")
                    continue;
                if (!hasBodyBounds)
                {
                    bounds = renderers[i].bounds;
                    hasBodyBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }
            if (!hasBodyBounds)
                throw new InvalidOperationException("Drogoz body bounds are missing.");

            GameObject hurtboxObject = new GameObject("MainHurtbox");
            Transform bodyRoot = bodyPrefab.transform;
            hurtboxObject.transform.SetParent(bodyRoot, false);
            Vector3 localCenter = bodyRoot.InverseTransformPoint(bounds.center);
            hurtboxObject.transform.localPosition = localCenter;
            hurtboxObject.transform.localRotation = Quaternion.identity;
            hurtboxObject.transform.localScale = Vector3.one;
            CapsuleCollider capsule = hurtboxObject.AddComponent<CapsuleCollider>();
            Vector3 bodyScale = bodyRoot.lossyScale;
            float horizontalScale = Mathf.Max(0.0001f,
                Mathf.Max(Mathf.Abs(bodyScale.x), Mathf.Abs(bodyScale.z)));
            float verticalScale = Mathf.Max(0.0001f, Mathf.Abs(bodyScale.y));
            capsule.height = Mathf.Max(0.2f, bounds.size.y / verticalScale);
            capsule.radius = Mathf.Max(0.1f,
                Mathf.Min(bounds.size.x, bounds.size.z) * 0.3f / horizontalScale);
            capsule.direction = 1;
            capsule.center = Vector3.zero;
            capsule.isTrigger = true;

            ChildLocator bodyRootLocator = bodyPrefab.GetComponent<ChildLocator>();
            if (!bodyRootLocator)
                bodyRootLocator = bodyPrefab.AddComponent<ChildLocator>();
            bodyRootLocator.AddChild("MainHurtbox", hurtboxObject.transform);

            CharacterBody body = bodyPrefab.GetComponent<CharacterBody>();
            if (body)
                body.overrideCoreTransform = hurtboxObject.transform;

            string[] thrusterBones =
            {
                "l_wingfx_01_bn", "l_wingfx_02_bn", "l_wingfx_03_bn",
                "r_wingfx_01_bn", "r_wingfx_02_bn", "r_wingfx_03_bn"
            };
            for (int i = 0; i < thrusterBones.Length; i++)
            {
                Transform bone = FindTransform(modelRoot.transform, thrusterBones[i]);
                if (bone)
                    locator.AddChild(thrusterBones[i], bone);
            }
        }

        static void ForceCoreTransform(CharacterBody body, Transform modelTransform)
        {
            if (!body)
                return;
            System.Reflection.MethodInfo method = typeof(CharacterBody).GetMethod("OnModelChanged",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (method == null)
                return;
            try
            {
                method.Invoke(body, new object[] { modelTransform });
            }
            catch (Exception exception)
            {
                Log.Warning($"Failed to refresh Drogoz core transform: {exception.Message}");
            }
        }

        static Transform FindTransform(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindTransform(root.GetChild(i), name);
                if (found)
                    return found;
            }
            return null;
        }

        void CreatePlaceholderBody()
        {
            GameObject commandoBody = LegacyResourcesAPI.Load<GameObject>(
                "Prefabs/CharacterBodies/CommandoBody");
            if (!commandoBody)
                throw new InvalidOperationException("Could not load the Commando body.");

            bodyPrefab = PrefabAPI.InstantiateClone(commandoBody, BodyName);
            prefabCharacterBody = bodyPrefab.GetComponent<CharacterBody>();
            prefabCharacterBody.baseNameToken = TokenPrefix + "NAME";
            prefabCharacterBody.subtitleNameToken = TokenPrefix + "SUBTITLE";
            prefabCharacterBody.bodyColor = new Color(1f, 0.45f, 0.1f);
            prefabCharacterModel = bodyPrefab.GetComponentInChildren<CharacterModel>();
            Modules.Content.AddCharacterBodyPrefab(bodyPrefab);
            Log.Message("Created the Drogoz Commando placeholder body.");
        }

        void InitializeEntityStateMachines()
        {
            Modules.Prefabs.ClearEntityStateMachines(bodyPrefab);
            Modules.Prefabs.AddMainEntityStateMachine(bodyPrefab, "Body",
                typeof(DrogozMainState), typeof(SpawnTeleporterState));
            Modules.Prefabs.AddEntityStateMachine(bodyPrefab, "Weapon");
            // Thrust gets its own machine so it never interrupts the Weapon skills.
            Modules.Prefabs.AddEntityStateMachine(bodyPrefab, "Thrust");
            CharacterDeathBehavior deathBehavior = bodyPrefab.GetComponent<CharacterDeathBehavior>();
            if (deathBehavior)
                deathBehavior.deathState = new EntityStates.SerializableEntityStateType(typeof(EntityStates.GenericCharacterDeath));
        }

        void InitializeSkills()
        {
            Modules.Skills.ClearGenericSkills(bodyPrefab);
            GenericSkill talent = Modules.Skills.CreateGenericSkillWithSkillFamily(
                bodyPrefab, "Talent", false);
            talent.loadoutTitleToken = TokenPrefix + "TALENT";
            Modules.Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Primary);
            Modules.Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Secondary);
            Modules.Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Utility);
            Modules.Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Special);

            RocketLauncherDef = CreateSkill("DrogozRocketLauncher",
                TokenPrefix + "PRIMARY_NAME", TokenPrefix + "PRIMARY_DESCRIPTION",
                typeof(RocketLauncher), Mathf.Max(1, Modules.DrogozConfig.RocketMaxStock.Value),
                Modules.DrogozConfig.RocketReloadDuration.Value, 1, 1, true, lysateReloadScaling: true);
            FireSpitDef = CreateSkill("DrogozFireSpit",
                TokenPrefix + "SECONDARY_NAME", TokenPrefix + "SECONDARY_DESCRIPTION",
                typeof(FireSpit), 1, Modules.DrogozConfig.FireSpitCooldown.Value, 1, 1, true);
            FireSpitDef.dontAllowPastMaxStocks = false;
            FireSpitDef.mustKeyPress = true;
            FireSpitDef.keywordTokens = new[]
            {
                "KEYWORD_AGILE",
                TokenPrefix + "KEYWORD_DRACONIC_BRAND"
            };
            ThrustDef = CreateSkill("DrogozThrust",
                TokenPrefix + "UTILITY_NAME", TokenPrefix + "UTILITY_DESCRIPTION",
                typeof(Thrust), 1, Modules.DrogozConfig.ThrustCooldown.Value, 1, 1, false,
                thrustSkill: true);
            SalvoDef = CreateSkill("DrogozSalvo",
                TokenPrefix + "SPECIAL_NAME", TokenPrefix + "SPECIAL_DESCRIPTION",
                typeof(Salvo), 1, Modules.DrogozConfig.SalvoCooldown.Value, 1, 1, true, true);
            SalvoDef.dontAllowPastMaxStocks = false;
            // Vanilla charged-skill behavior: starting a sprint cancels the charge,
            // so the player cannot sprint and charge at the same time.
            SalvoDef.canceledFromSprinting = true;
            SalvoBarrageDef = CreateSkill("DrogozSalvoBarrage",
                TokenPrefix + "SPECIAL_NAME", TokenPrefix + "SALVO_BARRAGE_DESCRIPTION",
                typeof(SalvoBarrage), Mathf.Max(1, Modules.DrogozConfig.ReignOfTerrorAmmo.Value),
                0f, 0, 0, true, false, true);
            SalvoBarrageDef.rechargeStock = 0;
            Salvo.barrageSkillDef = SalvoBarrageDef;

            DragonPunchDef = Modules.Skills.CreateSkillDef<DragonPunchSkillDef>(new Modules.SkillDefInfo
            {
                skillName = "DrogozDragonPunch",
                skillNameToken = TokenPrefix + "SPECIAL_DRAGON_PUNCH_NAME",
                skillDescriptionToken = TokenPrefix + "SPECIAL_DRAGON_PUNCH_DESCRIPTION",
                activationState = new SerializableEntityStateType(typeof(DragonPunch)),
                activationStateMachineName = "Weapon",
                interruptPriority = InterruptPriority.Skill,
                baseMaxStock = 1,
                baseRechargeInterval = Mathf.Max(0.5f, DrogozConfig.DragonPunchCooldown.Value),
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,
                resetCooldownTimerOnUse = true,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = true,
                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
                keywordTokens = new[]
                {
                    "KEYWORD_STUNNING",
                    TokenPrefix + "KEYWORD_SITTING_DUCK",
                    TokenPrefix + "KEYWORD_IRONCLAD"
                }
            });

            DragonPunchCancelDef = Modules.Skills.CreateSkillDef<DragonPunchCancelSkillDef>(new Modules.SkillDefInfo
            {
                skillName = "DrogozDragonPunchCancel",
                skillNameToken = TokenPrefix + "SPECIAL_DRAGON_PUNCH_NAME",
                skillDescriptionToken = TokenPrefix + "SPECIAL_DRAGON_PUNCH_CANCEL_DESCRIPTION",
                activationState = new SerializableEntityStateType(typeof(DragonPunchCancel)),
                activationStateMachineName = "Weapon",
                interruptPriority = InterruptPriority.Skill,
                baseMaxStock = 1,
                baseRechargeInterval = 0f,
                rechargeStock = 0,
                requiredStock = 1,
                stockToConsume = 0,
                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = false,
                dontAllowPastMaxStocks = true,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = false,
                isCombatSkill = false,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false
            });

            RocketLauncherDef.cancelSprintingOnActivation = false;
            RocketLauncherDef.attackSpeedBuffsRestockSpeed = true;
            RocketLauncherDef.attackSpeedBuffsRestockSpeed_Multiplier = 1f;
            RocketLauncherDef.keywordTokens = new[] { "KEYWORD_AGILE" };
            FireSpitDef.cancelSprintingOnActivation = false;
            ThrustDef.cancelSprintingOnActivation = false;
            ThrustDef.activationStateMachineName = "Thrust";
            ThrustDef.keywordTokens = new[]
            {
                "KEYWORD_AGILE",
                TokenPrefix + "KEYWORD_AFTERBURNER"
            };
            SalvoBarrageDef.cancelSprintingOnActivation = false;
            SalvoBarrageDef.keywordTokens = new[] { "KEYWORD_AGILE" };

            RocketLauncherDef.icon = LoadBundleSprite("skill_rocketlauncher");
            FireSpitDef.icon = LoadBundleSprite("skill_firespit");
            ThrustDef.icon = LoadBundleSprite("skill_thrust");
            SalvoDef.icon = LoadBundleSprite("skill_salvo");
            SalvoBarrageDef.icon = LoadBundleSprite("skill_salvo");
            DragonPunchDef.icon = DrogozIcons.LoadEmbeddedSprite("dragonpunch.png") ??
                LoadBundleSprite("skill_dragonpunch") ?? LoadBundleSprite("skill_salvo");
            DragonPunchCancelDef.icon = DragonPunchDef.icon;
            RocketLauncherDef.rechargeStock = Mathf.Max(1, Modules.DrogozConfig.RocketMaxStock.Value);
            Modules.Skills.AddPrimarySkills(bodyPrefab, RocketLauncherDef);
            Modules.Skills.AddSecondarySkills(bodyPrefab, FireSpitDef);
            Modules.Skills.AddUtilitySkills(bodyPrefab, ThrustDef);
            Modules.Skills.AddSpecialSkills(bodyPrefab, SalvoDef, DragonPunchDef);

            CombustibleDef = CreateSkill("DrogozCombustible",
                TokenPrefix + "TALENT_COMBUSTIBLE_NAME",
                TokenPrefix + "TALENT_COMBUSTIBLE_DESCRIPTION",
                typeof(TalentState), 0, 0f, 0, 0, false);
            FusilladeDef = CreateSkill("DrogozFusillade",
                TokenPrefix + "TALENT_FUSILLADE_NAME",
                TokenPrefix + "TALENT_FUSILLADE_DESCRIPTION",
                typeof(TalentState), 0, 0f, 0, 0, false);
            CombustibleDef.icon = LoadBundleSprite("talent_combustible");
            CombustibleDef.keywordTokens = new[] { "KEYWORD_IGNITE" };
            FusilladeDef.icon = LoadBundleSprite("talent_fusillade");
            WyrmJetsDef = CreateSkill("DrogozWyrmJets",
                TokenPrefix + "MISC_WYRM_JETS_NAME",
                TokenPrefix + "MISC_WYRM_JETS_DESCRIPTION",
                typeof(TalentState), 0, 0f, 0, 0, false);
            ReignOfTerrorDef = CreateSkill("DrogozReignOfTerror",
                TokenPrefix + "MISC_REIGN_OF_TERROR_NAME",
                TokenPrefix + "MISC_REIGN_OF_TERROR_DESCRIPTION",
                typeof(TalentState), 0, 0f, 0, 0, false);
            WyrmJetsDef.keywordTokens = new[] { TokenPrefix + "KEYWORD_HEAT_SHIELDING" };
            ReignOfTerrorDef.keywordTokens = new[]
            {
                TokenPrefix + "KEYWORD_ENHANCED_SALVO",
                TokenPrefix + "KEYWORD_ENHANCED_DRAGON_PUNCH"
            };
            WyrmJetsDef.icon = LoadBundleSprite("talent_wyrmjets");
            ReignOfTerrorDef.icon = LoadBundleSprite("talent_reign_of_terror");
            Modules.Skills.AddSkillsToFamily(talent.skillFamily,
                CombustibleDef, FusilladeDef, WyrmJetsDef, ReignOfTerrorDef);

            if (!bodyPrefab.GetComponent<Components.DrogozMagazineRechargeComponent>())
                bodyPrefab.AddComponent<Components.DrogozMagazineRechargeComponent>();

            bodyPrefab.GetComponent<SkillLocator>().passiveSkill = new SkillLocator.PassiveSkill
            {
                enabled = true,
                skillNameToken = TokenPrefix + "PASSIVE_NAME",
                skillDescriptionToken = TokenPrefix + "PASSIVE_DESCRIPTION",
                keywordToken = TokenPrefix + "KEYWORD_EASY_TARGET",
                icon = LoadBundleSprite("skill_thrust")
            };
        }

        Sprite LoadBundleSprite(string textureName)
        {
            Texture2D texture = assetBundle ? assetBundle.LoadAsset<Texture2D>(textureName) : null;
            if (!texture)
                return null;
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f);
        }

        SkillDef CreateSkill(string name, string nameToken, string descriptionToken,
            Type stateType, int maxStock, float cooldown, int requiredStock,
            int stockToConsume, bool combatSkill, bool requirePrimaryStock = false,
            bool salvoBarrage = false, bool lysateReloadScaling = false, bool thrustSkill = false)
        {
            Modules.SkillDefInfo info = new Modules.SkillDefInfo
            {
                skillName = name,
                skillNameToken = nameToken,
                skillDescriptionToken = descriptionToken,
                activationState = new SerializableEntityStateType(stateType),
                activationStateMachineName = "Weapon",
                interruptPriority = InterruptPriority.Skill,
                baseMaxStock = maxStock,
                baseRechargeInterval = cooldown,
                rechargeStock = 1,
                requiredStock = requiredStock,
                stockToConsume = stockToConsume,
                resetCooldownTimerOnUse = true,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,
                isCombatSkill = combatSkill,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = true,
                forceSprintDuringState = false
            };
            if (requirePrimaryStock)
                return Modules.Skills.CreateSkillDef<SalvoSkillDef>(info);
            if (salvoBarrage)
                return Modules.Skills.CreateSkillDef<SalvoBarrageSkillDef>(info);
            if (lysateReloadScaling)
                return Modules.Skills.CreateSkillDef<DrogozRocketLauncherSkillDef>(info);
            if (thrustSkill)
                return Modules.Skills.CreateSkillDef<ThrustSkillDef>(info);
            return Modules.Skills.CreateSkillDef(info);
        }

        void SetupSkillTransformation()
        {
            SkillTransformationController controller;
            if (!SkillTransformationController.TryFindByCustomName(bodyPrefab, "Salvo", out controller) || !controller)
                controller = bodyPrefab.AddComponent<SkillTransformationController>();
            controller.customName = "Salvo";
            if (controller.transformationSkillDefs == null)
                controller.transformationSkillDefs = new List<SkillTransformationController.SkillDefRelationship>();

            Components.DrogozSalvoModeComponent salvoMode =
                bodyPrefab.GetComponent<Components.DrogozSalvoModeComponent>();
            if (!salvoMode)
                salvoMode = bodyPrefab.AddComponent<Components.DrogozSalvoModeComponent>();
            salvoMode.primarySkillOverride = SalvoBarrageDef;

            // Match EnforcerAlts: keep existing relationships and add or update ours.
            foreach (SkillTransformationController.SkillDefRelationship relationship in controller.transformationSkillDefs)
            {
                if (relationship.skillDef != RocketLauncherDef)
                    continue;
                relationship.overrideSkillDef = SalvoBarrageDef;
                relationship.priority = GenericSkill.SkillOverridePriority.Upgrade;
                return;
            }

            controller.transformationSkillDefs.Add(new SkillTransformationController.SkillDefRelationship
            {
                skillDef = RocketLauncherDef,
                overrideSkillDef = SalvoBarrageDef,
                priority = GenericSkill.SkillOverridePriority.Upgrade
            });
        }

        void CreateDisplay()
        {
            GameObject bundledDisplay = assetBundle ? assetBundle.LoadAsset<GameObject>(DisplayName) : null;
            if (bundledDisplay)
            {
                // Load a real prefab asset. Do not create an active display GameObject at startup.
                displayPrefab = bundledDisplay;
                Transform modelTransform = displayPrefab.transform.Find("DrogozDisplayModel");
                displayModelRoot = modelTransform ? modelTransform.gameObject : null;
                CharacterSelectSurvivorPreviewDisplayController displayPreview =
                    displayPrefab.GetComponent<CharacterSelectSurvivorPreviewDisplayController>();
                if (!displayPreview)
                    displayPreview = displayPrefab.AddComponent<CharacterSelectSurvivorPreviewDisplayController>();
                displayPreview.bodyPrefab = bodyPrefab;
                SetupDisplayModel();
                return;
            }

            if (modelPrefab)
            {
                displayPrefab = new GameObject(DisplayName);
                displayModelRoot = PrefabAPI.InstantiateClone(modelPrefab, "DrogozDisplayModel", false);
                displayModelRoot.transform.SetParent(displayPrefab.transform, false);
                CharacterSelectSurvivorPreviewDisplayController displayPreview =
                    displayPrefab.AddComponent<CharacterSelectSurvivorPreviewDisplayController>();
                displayPreview.bodyPrefab = bodyPrefab;
                SetupDisplayModel();
                displayPrefab.SetActive(false);
                return;
            }

            GameObject commandoDisplay = Addressables.LoadAssetAsync<GameObject>(
                "RoR2/Base/Commando/CommandoDisplay.prefab").WaitForCompletion();
            if (!commandoDisplay)
                throw new InvalidOperationException("Could not load the Commando display.");

            displayPrefab = PrefabAPI.InstantiateClone(commandoDisplay, DisplayName, false);
            CharacterSelectSurvivorPreviewDisplayController preview =
                displayPrefab.GetComponent<CharacterSelectSurvivorPreviewDisplayController>();
            if (preview)
                preview.bodyPrefab = bodyPrefab;
        }

        void SetupDisplayModel()
        {
            GameObject modelRoot = displayModelRoot ? displayModelRoot : displayPrefab;
            modelRoot.transform.localScale *= 1.45f;
            CharacterModel characterModel = modelRoot.GetComponentInChildren<CharacterModel>();
            if (!characterModel)
                characterModel = modelRoot.AddComponent<CharacterModel>();
            characterModel.body = null;
            characterModel.visibility = VisibilityLevel.Visible;
            characterModel.temporaryOverlays.Clear();
            SkinnedMeshRenderer[] renderers = modelRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (renderers.Length == 0)
                throw new InvalidOperationException("Drogoz display has no SkinnedMeshRenderer.");

            CharacterModel.RendererInfo[] rendererInfos = new CharacterModel.RendererInfo[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                rendererInfos[i] = new CharacterModel.RendererInfo
                {
                    renderer = renderers[i],
                    defaultMaterial = renderers[i].sharedMaterial,
                    ignoreOverlays = false
                };
            }
            characterModel.baseRendererInfos = rendererInfos;
            characterModel.autoPopulateLightInfos = true;
            characterModel.baseLightInfos = Array.Empty<CharacterModel.LightInfo>();

            if (!modelRoot.GetComponent<Components.DrogozDisplayAnimation>())
                modelRoot.AddComponent<Components.DrogozDisplayAnimation>();

            Animator animator = displayPrefab.GetComponentInChildren<Animator>();
            ModelSkinController skinController = characterModel.GetComponent<ModelSkinController>();
            if (!skinController)
                skinController = characterModel.gameObject.AddComponent<ModelSkinController>();
            ModelSkinController bodySkinController = prefabCharacterModel.GetComponent<ModelSkinController>();
            SkinDef[] bodySkins = bodySkinController ? bodySkinController.skins : null;
            SkinDef displayDefault = Modules.Skins.CreateSkinDef("DrogozDefault", null,
                characterModel.baseRendererInfos, characterModel.gameObject);
            if (bodySkins != null && bodySkins.Length > 0 && bodySkins[0])
            {
                displayDefault.icon = bodySkins[0].icon;
                displayDefault.nameToken = bodySkins[0].nameToken;
            }
            SetMeshReplacementsToCurrent(displayDefault, modelRoot.transform);
            SetGameObjectActivation(displayDefault, modelRoot.transform, "7_MICGlass_1_0_0", true);
            System.Collections.Generic.List<SkinDef> displaySkinList =
                new System.Collections.Generic.List<SkinDef> { displayDefault };
            if (bodySkins != null && bodySkins.Length > 1 && bodySkins[1])
            {
                GameObject dreadhunterPrefab = assetBundle ?
                    assetBundle.LoadAsset<GameObject>("mdlDrogozTerrormorph") : null;
                if (dreadhunterPrefab)
                {
                    SkinDef displayDreadhunter = BuildDreadhunterSkin(bodySkins[1].icon,
                        dreadhunterPrefab, modelRoot.transform, characterModel.baseRendererInfos,
                        characterModel.gameObject, 0.55f, 0f);
                    if (displayDreadhunter)
                    {
                        displayDreadhunter.unlockableDef = Modules.DrogozUnlockables.DreadhunterUnlockable;
                        displaySkinList.Add(displayDreadhunter);
                    }

                    if (bodySkins.Length > 2 && bodySkins[2])
                    {
                        SkinDef displayTerrormorph = BuildTerrormorphSkin01B(bodySkins[2].icon,
                            dreadhunterPrefab, assetBundle, modelRoot.transform,
                            characterModel.baseRendererInfos, characterModel.gameObject);
                        if (displayTerrormorph)
                            displaySkinList.Add(displayTerrormorph);
                    }
                }
            }
            skinController.skins = displaySkinList.ToArray();
            if (animator)
            {
                skinController.animatorControllerRef.directRef = animator.runtimeAnimatorController;
                skinController.avatarRef.directRef = animator.avatar;
                animator.Rebind();
                for (int i = 0; i < animator.layerCount; i++)
                {
                    if (animator.GetLayerName(i) == "Aim")
                        animator.SetLayerWeight(i, 0f);
                }
                animator.Play("Idle", 0, 0f);
                animator.Update(0f);
                animator.enabled = false;
            }

            Bounds displayBounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                displayBounds.Encapsulate(renderers[i].bounds);
            Vector3 modelPosition = modelRoot.transform.localPosition;
            modelPosition.y -= displayBounds.min.y / Mathf.Max(0.01f, displayPrefab.transform.lossyScale.y);
            modelRoot.transform.localPosition = modelPosition;
        }

        void InitializeCharacterMaster()
        {
            GameObject master = Modules.Prefabs.CloneDopplegangerMaster(bodyPrefab, "DrogozMonsterMaster", "Commando");
            Modules.DrogozAI.Configure(master);
        }

        public bool ReduceThrustCooldown(CharacterBody body, float seconds)
        {
            return SkillStates.Thrust.ReduceCooldown(body, seconds);
        }

        public static void ApplyLiveConfig()
        {
            DrogozSurvivor s = instance;
            if (s == null) return;

            if (s.RocketLauncherDef)
            {
                s.RocketLauncherDef.baseMaxStock = Mathf.Max(1, Modules.DrogozConfig.RocketMaxStock.Value);
                s.RocketLauncherDef.rechargeStock = s.RocketLauncherDef.baseMaxStock;
            }

            if (s.FireSpitDef)
            {
                s.FireSpitDef.baseRechargeInterval = Mathf.Max(0.1f, Modules.DrogozConfig.FireSpitCooldown.Value);
            }

            if (s.ThrustDef)
            {
                s.ThrustDef.baseRechargeInterval = Mathf.Max(0.1f, Modules.DrogozConfig.ThrustCooldown.Value);
            }

            if (s.SalvoDef)
            {
                s.SalvoDef.baseRechargeInterval = Mathf.Max(0.1f, Modules.DrogozConfig.SalvoCooldown.Value);
            }

            if (s.SalvoBarrageDef)
            {
                s.SalvoBarrageDef.baseMaxStock = Mathf.Max(1, Modules.DrogozConfig.ReignOfTerrorAmmo.Value);
            }

            if (s.DragonPunchDef)
            {
                s.DragonPunchDef.baseRechargeInterval = Mathf.Max(0.5f, Modules.DrogozConfig.DragonPunchCooldown.Value);
            }
        }

        void RegisterSurvivor()
        {
            survivorDef = ScriptableObject.CreateInstance<SurvivorDef>();
            survivorDef.bodyPrefab = bodyPrefab;
            survivorDef.displayPrefab = displayPrefab;
            survivorDef.primaryColor = new Color(1f, 0.45f, 0.1f);
            survivorDef.cachedName = "Drogoz";
            survivorDef.displayNameToken = TokenPrefix + "NAME";
            survivorDef.descriptionToken = TokenPrefix + "DESCRIPTION";
            survivorDef.outroFlavorToken = TokenPrefix + "OUTRO_FLAVOR";
            survivorDef.mainEndingEscapeFailureFlavorToken = TokenPrefix + "OUTRO_FAILURE";
            survivorDef.desiredSortPosition = 100f;
            survivorDef.unlockableDef = Modules.DrogozUnlockables.SurvivorUnlockable;
            Modules.Content.AddSurvivorDef(survivorDef);
            Log.Message("Registered the Drogoz survivor and skill loadout.");
        }
    }
}
