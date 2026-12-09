using DrogozSurvivor.Components;
using R2API;
using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class Projectiles
    {
        internal static GameObject RocketPrefab;
        internal static GameObject SalvoRocketPrefab;
        internal static GameObject FireSpitPrefab;
        internal static GameObject FireSpitPrefabDefault;

        internal static void Init()
        {
            if (RocketPrefab)
                return;

            GameObject source = Addressables.LoadAssetAsync<GameObject>(
                "RoR2/Base/Toolbot/ToolbotGrenadeLauncherProjectile.prefab").WaitForCompletion();
            if (!source)
            {
                Log.Error("Could not load the Toolbot rocket projectile.");
                return;
            }

            RocketPrefab = PrefabAPI.InstantiateClone(source, "DrogozRocketProjectile", true);
            ProjectileController rocketController = RocketPrefab.GetComponent<ProjectileController>();
            if (rocketController)
            {
                rocketController.startSound = string.Empty;
                rocketController.procCoefficient = 1f;
            }
            ProjectileDamage damage = RocketPrefab.GetComponent<ProjectileDamage>();
            damage.damageType = new DamageTypeCombo(DamageType.Generic,
                DamageTypeExtended.Generic, DamageSource.Primary);
            damage.force = Mathf.Max(0f, DrogozConfig.RocketForce.Value);

            ProjectileSimple simple = RocketPrefab.GetComponent<ProjectileSimple>();
            simple.desiredForwardSpeed = Mathf.Max(1f, DrogozConfig.RocketSpeed.Value);
            simple.lifetime = 20f;
            simple.updateAfterFiring = false;

            ProjectileImpactExplosion explosion = RocketPrefab.GetComponent<ProjectileImpactExplosion>();
            explosion.blastDamageCoefficient = 1f;
            explosion.blastProcCoefficient = 1f;
            explosion.blastRadius = Mathf.Max(0.5f, DrogozConfig.RocketRadius.Value);
            explosion.bonusBlastForce = Vector3.zero;
            explosion.childrenCount = 0;
            explosion.childrenDamageCoefficient = 0f;
            explosion.childrenProjectilePrefab = null;
            explosion.fireChildren = false;
            explosion.applyDot = false;
            explosion.destroyOnEnemy = true;
            explosion.detonateOnEnemy = false;
            explosion.destroyOnWorld = true;
            explosion.impactOnWorld = true;
            explosion.lifetime = 12f;
            explosion.lifetimeRandomOffset = 0f;
            explosion.lifetimeAfterImpact = 0f;
            explosion.timerAfterImpact = false;
            explosion.lifetimeExpiredSound = null;
            GameObject rocketExplosionEffect = Addressables.LoadAssetAsync<GameObject>(
                "RoR2/Base/Common/VFX/OmniExplosionVFXQuick.prefab").WaitForCompletion();
            explosion.impactEffect = null;
            explosion.explosionEffect = null;
            explosion.blastAttackerFiltering = AttackerFiltering.NeverHitSelf;
            explosion.falloffModel = DrogozConfig.RocketUseFalloff.Value ?
                BlastAttack.FalloffModel.HalfLinear : BlastAttack.FalloffModel.None;

            DrogozRocketComponent rocket = RocketPrefab.AddComponent<DrogozRocketComponent>();
            rocket.selfKnockbackForce = Mathf.Max(0f, DrogozConfig.RocketSelfKnockback.Value);
            rocket.selfKnockbackHorizontal = Mathf.Max(0f, DrogozConfig.RocketSelfKnockbackHorizontal.Value);
            rocket.selfKnockbackRadius = explosion.blastRadius;
            rocket.allowSelfDamage = DrogozConfig.RocketSelfDamage.Value;
            rocket.selfDamageMultiplier = Mathf.Max(0f, DrogozConfig.RocketSelfDamageMultiplier.Value);
            rocket.explosionEffect = rocketExplosionEffect;
            if (!RocketPrefab.GetComponent<DrogozSalvoCardTracker>())
                RocketPrefab.AddComponent<DrogozSalvoCardTracker>();

            Content.AddProjectilePrefab(RocketPrefab);
            Log.Message("Created the Drogoz rocket projectile.");

            SalvoRocketPrefab = PrefabAPI.InstantiateClone(RocketPrefab, "DrogozSalvoRocketProjectile", true);
            ProjectileController salvoController = SalvoRocketPrefab.GetComponent<ProjectileController>();
            if (salvoController)
                salvoController.procCoefficient = 1f;
            ProjectileImpactExplosion salvoExplosion = SalvoRocketPrefab.GetComponent<ProjectileImpactExplosion>();
            salvoExplosion.blastRadius = Mathf.Max(0.5f, DrogozConfig.SalvoRadius.Value);
            salvoExplosion.falloffModel = BlastAttack.FalloffModel.QuarterLinear;
            DrogozRocketComponent salvoRocket = SalvoRocketPrefab.GetComponent<DrogozRocketComponent>();
            if (salvoRocket)
            {
                salvoRocket.selfKnockbackRadius = salvoExplosion.blastRadius;
                salvoRocket.salvo = true;
            }
            if (!SalvoRocketPrefab.GetComponent<DrogozSalvoCardTracker>())
                SalvoRocketPrefab.AddComponent<DrogozSalvoCardTracker>();
            Content.AddProjectilePrefab(SalvoRocketPrefab);
            Log.Message("Created the Drogoz Salvo rocket projectile.");

            CreateFireSpitPrefab(source);
            DrogozSounds.Init();
        }

        static void CreateFireSpitPrefab(GameObject source)
        {
            FireSpitPrefab = PrefabAPI.InstantiateClone(source, "DrogozFireSpitProjectile", true);
            AssetBundle bundle = Asset.LoadAssetBundle("drogozassetbundle");
            GameObject blobSource = bundle ? bundle.LoadAsset<GameObject>("mdlDrogozFireSpit") : null;
            if (blobSource)
            {
                // The cloned rocket mesh stays on the live prefab unless it is hidden.
                Renderer[] oldRenderers = FireSpitPrefab.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < oldRenderers.Length; i++)
                    oldRenderers[i].enabled = false;

                GameObject liveVisual = UnityEngine.Object.Instantiate(
                    blobSource, FireSpitPrefab.transform, false);
                liveVisual.name = "DrogozFireSpitBlob";
                ConfigureFireSpitVisual(liveVisual);
            }
            else
            {
                Log.Warning("Drogoz Fire Spit blob model was not found in the asset bundle.");
            }

            MonoBehaviour[] components = FireSpitPrefab.GetComponents<MonoBehaviour>();
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] is ProjectileExplosion || components[i] is ProjectileSingleTargetImpact)
                    UnityEngine.Object.DestroyImmediate(components[i]);
            }

            ProjectileDamage damage = FireSpitPrefab.GetComponent<ProjectileDamage>();
            damage.damageType = new DamageTypeCombo(DamageType.Generic,
                DamageTypeExtended.Generic, DamageSource.Secondary);
            damage.force = Mathf.Max(0f, DrogozConfig.FireSpitForce.Value);

            Rigidbody rigidbody = FireSpitPrefab.GetComponent<Rigidbody>();
            if (rigidbody)
                rigidbody.useGravity = false;

            float hitboxScale = Mathf.Max(1f, DrogozConfig.FireSpitHitboxScale.Value);
            Collider[] spitColliders = FireSpitPrefab.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < spitColliders.Length; i++)
            {
                Collider collider = spitColliders[i];
                if (collider is SphereCollider sphere)
                    sphere.radius *= hitboxScale;
                else if (collider is CapsuleCollider capsule)
                {
                    capsule.radius *= hitboxScale;
                    capsule.height *= hitboxScale;
                }
                else if (collider is BoxCollider box)
                    box.size *= hitboxScale;
            }
            if (spitColliders.Length == 0)
            {
                SphereCollider sphere = FireSpitPrefab.AddComponent<SphereCollider>();
                sphere.radius = 0.4f * hitboxScale;
                sphere.isTrigger = true;
            }

            ProjectileSimple simple = FireSpitPrefab.GetComponent<ProjectileSimple>();
            simple.desiredForwardSpeed = Mathf.Max(1f, DrogozConfig.FireSpitSpeed.Value);
            simple.lifetime = 20f;
            simple.updateAfterFiring = false;

            DrogozFireSpitComponent spit = FireSpitPrefab.AddComponent<DrogozFireSpitComponent>();
            GameObject omniExplosion = Addressables.LoadAssetAsync<GameObject>(
                "RoR2/Base/Common/VFX/OmniExplosionVFXQuick.prefab").WaitForCompletion();
            spit.vanillaExplosionEffect = omniExplosion;
            spit.explosionEffect = omniExplosion;
            GameObject terrormorphExplosion = bundle ?
                bundle.LoadAsset<GameObject>("fxDrogozFireSpitExplosion") : null;
            if (terrormorphExplosion)
            {
                if (!terrormorphExplosion.GetComponent<DestroyOnTimer>())
                    terrormorphExplosion.AddComponent<DestroyOnTimer>().duration = 1.5f;
                EffectComponent greenEffectComponent = terrormorphExplosion.GetComponent<EffectComponent>();
                if (!greenEffectComponent)
                    greenEffectComponent = terrormorphExplosion.AddComponent<EffectComponent>();
                greenEffectComponent.applyScale = true;
                if (!terrormorphExplosion.GetComponent<NetworkIdentity>())
                    terrormorphExplosion.AddComponent<NetworkIdentity>();
                if (!terrormorphExplosion.GetComponent<VFXAttributes>())
                {
                    VFXAttributes attributes = terrormorphExplosion.AddComponent<VFXAttributes>();
                    attributes.vfxPriority = VFXAttributes.VFXPriority.Always;
                }
                bool showGreenParticles = DrogozConfig.FireSpitTerrormorphParticles.Value;
                ParticleSystem[] greenParticles = terrormorphExplosion.GetComponentsInChildren<ParticleSystem>(true);
                for (int i = 0; i < greenParticles.Length; i++)
                {
                    ParticleSystem.MainModule main = greenParticles[i].main;
                    main.playOnAwake = showGreenParticles;
                    if (showGreenParticles)
                    {
                        main.startSize = ScaleMinMaxCurve(main.startSize, 0.35f);
                        main.startSpeed = ScaleMinMaxCurve(main.startSpeed, 0.25f);
                        ParticleSystem.ShapeModule shape = greenParticles[i].shape;
                        shape.radius = shape.radius * 0.2f;
                    }
                    else
                    {
                        greenParticles[i].Clear();
                    }
                }
                ParticleSystemRenderer[] greenRenderers =
                    terrormorphExplosion.GetComponentsInChildren<ParticleSystemRenderer>(true);
                for (int i = 0; i < greenRenderers.Length; i++)
                    greenRenderers[i].enabled = showGreenParticles;

                Transform flash = terrormorphExplosion.transform.Find("Flash");
                if (flash)
                {
                    DrogozExplosionFlash flashEffect = flash.GetComponent<DrogozExplosionFlash>();
                    if (!flashEffect)
                        flashEffect = flash.gameObject.AddComponent<DrogozExplosionFlash>();
                    flashEffect.duration = 0.15f;
                }
                Content.CreateAndAddEffectDef(terrormorphExplosion);
                spit.terrormorphExplosionEffect = terrormorphExplosion;
                DrogozRocketComponent rocketVfx = RocketPrefab.GetComponent<DrogozRocketComponent>();
                if (rocketVfx)
                    rocketVfx.terrormorphExplosionEffect = terrormorphExplosion;
                DrogozRocketComponent salvoVfx = SalvoRocketPrefab.GetComponent<DrogozRocketComponent>();
                if (salvoVfx)
                    salvoVfx.terrormorphExplosionEffect = terrormorphExplosion;

                GameObject terrormorphRedExplosion = bundle.LoadAsset<GameObject>("fxDrogozFireSpitExplosion");
                if (terrormorphRedExplosion)
                {
                    terrormorphRedExplosion = PrefabAPI.InstantiateClone(terrormorphRedExplosion, "fxDrogozFireSpitRedExplosion", false);
                    if (!terrormorphRedExplosion.GetComponent<DestroyOnTimer>())
                        terrormorphRedExplosion.AddComponent<DestroyOnTimer>().duration = 1.5f;
                    EffectComponent redEffectComponent = terrormorphRedExplosion.GetComponent<EffectComponent>();
                    if (!redEffectComponent)
                        redEffectComponent = terrormorphRedExplosion.AddComponent<EffectComponent>();
                    redEffectComponent.applyScale = true;
                    if (!terrormorphRedExplosion.GetComponent<NetworkIdentity>())
                        terrormorphRedExplosion.AddComponent<NetworkIdentity>();
                    if (!terrormorphRedExplosion.GetComponent<VFXAttributes>())
                    {
                        VFXAttributes attributes = terrormorphRedExplosion.AddComponent<VFXAttributes>();
                        attributes.vfxPriority = VFXAttributes.VFXPriority.Always;
                    }
                    bool showRedParticles = DrogozConfig.FireSpitTerrormorphParticles.Value;
                    Color redTint = new Color(1f, 0.35f, 0.1f, 1f);
                    ParticleSystem[] redParticles = terrormorphRedExplosion.GetComponentsInChildren<ParticleSystem>(true);
                    for (int i = 0; i < redParticles.Length; i++)
                    {
                        ParticleSystem.MainModule main = redParticles[i].main;
                        main.playOnAwake = showRedParticles;
                        if (showRedParticles)
                        {
                            main.startSize = ScaleMinMaxCurve(main.startSize, 0.35f);
                            main.startSpeed = ScaleMinMaxCurve(main.startSpeed, 0.25f);
                            ParticleSystem.ShapeModule shape = redParticles[i].shape;
                            shape.radius = shape.radius * 0.2f;
                            TintParticleSystem(redParticles[i], redTint);
                        }
                        else
                        {
                            redParticles[i].Clear();
                        }
                    }
                    ParticleSystemRenderer[] redRenderers =
                        terrormorphRedExplosion.GetComponentsInChildren<ParticleSystemRenderer>(true);
                    for (int i = 0; i < redRenderers.Length; i++)
                        redRenderers[i].enabled = showRedParticles;
                    Transform redFlash = terrormorphRedExplosion.transform.Find("Flash");
                    if (redFlash)
                    {
                        DrogozExplosionFlash flashEffect = redFlash.GetComponent<DrogozExplosionFlash>();
                        if (!flashEffect)
                            flashEffect = redFlash.gameObject.AddComponent<DrogozExplosionFlash>();
                        flashEffect.duration = 0.15f;
                        flashEffect.color = new Color(1f, 0.45f, 0.15f, 1f);
                    }
                    Content.CreateAndAddEffectDef(terrormorphRedExplosion);
                    spit.terrormorphRedExplosionEffect = terrormorphRedExplosion;
                    if (rocketVfx)
                        rocketVfx.terrormorphRedExplosionEffect = terrormorphRedExplosion;
                    if (salvoVfx)
                        salvoVfx.terrormorphRedExplosionEffect = terrormorphRedExplosion;
                }
            }
            GameObject defaultExplosion = bundle ?
                bundle.LoadAsset<GameObject>("fxDrogozFireSpitOrangeExplosion") : null;
            if (defaultExplosion)
            {
                if (!defaultExplosion.GetComponent<DestroyOnTimer>())
                    defaultExplosion.AddComponent<DestroyOnTimer>().duration = 0.6f;
                EffectComponent defaultEffectComponent = defaultExplosion.GetComponent<EffectComponent>();
                if (!defaultEffectComponent)
                    defaultEffectComponent = defaultExplosion.AddComponent<EffectComponent>();
                defaultEffectComponent.applyScale = true;
                if (!defaultExplosion.GetComponent<NetworkIdentity>())
                    defaultExplosion.AddComponent<NetworkIdentity>();
                if (!defaultExplosion.GetComponent<VFXAttributes>())
                {
                    VFXAttributes attributes = defaultExplosion.AddComponent<VFXAttributes>();
                    attributes.vfxPriority = VFXAttributes.VFXPriority.Always;
                }
                ParticleSystem[] defaultParticles = defaultExplosion.GetComponentsInChildren<ParticleSystem>(true);
                for (int i = 0; i < defaultParticles.Length; i++)
                {
                    ParticleSystem.MainModule main = defaultParticles[i].main;
                    main.playOnAwake = false;
                    defaultParticles[i].Clear();
                }
                ParticleSystemRenderer[] defaultRenderers =
                    defaultExplosion.GetComponentsInChildren<ParticleSystemRenderer>(true);
                for (int i = 0; i < defaultRenderers.Length; i++)
                    defaultRenderers[i].enabled = false;
                Transform flash = defaultExplosion.transform.Find("Flash");
                if (flash)
                {
                    DrogozExplosionFlash flashEffect = flash.GetComponent<DrogozExplosionFlash>();
                    if (!flashEffect)
                        flashEffect = flash.gameObject.AddComponent<DrogozExplosionFlash>();
                    flashEffect.duration = 0.15f;
                }
                Content.CreateAndAddEffectDef(defaultExplosion);
                spit.defaultExplosionEffect = defaultExplosion;
                DrogozRocketComponent rocketVfx = RocketPrefab.GetComponent<DrogozRocketComponent>();
                if (rocketVfx)
                    rocketVfx.defaultExplosionEffect = defaultExplosion;
                DrogozRocketComponent salvoVfx = SalvoRocketPrefab.GetComponent<DrogozRocketComponent>();
                if (salvoVfx)
                    salvoVfx.defaultExplosionEffect = defaultExplosion;
            }
            GameObject impactEffect = bundle ?
                bundle.LoadAsset<GameObject>("fxDrogozFireSpitImpact") : null;
            if (impactEffect)
            {
                if (!impactEffect.GetComponent<DestroyOnTimer>())
                    impactEffect.AddComponent<DestroyOnTimer>().duration = 0.6f;
                if (!impactEffect.GetComponent<EffectComponent>())
                    impactEffect.AddComponent<EffectComponent>();
                if (!impactEffect.GetComponent<NetworkIdentity>())
                    impactEffect.AddComponent<NetworkIdentity>();
                Content.CreateAndAddEffectDef(impactEffect);
                spit.impactEffect = impactEffect;
            }
            ProjectileController spitController = FireSpitPrefab.GetComponent<ProjectileController>();
            if (spitController)
            {
                spitController.allowPrediction = false;
                spitController.startSound = string.Empty;
                GameObject visual = blobSource ?
                    PrefabAPI.InstantiateClone(blobSource, "DrogozFireSpitGhost", true) : null;
                if (visual)
                {
                    if (!visual.GetComponent<NetworkIdentity>())
                        visual.AddComponent<NetworkIdentity>();
                    if (!visual.GetComponent<ProjectileGhostController>())
                        visual.AddComponent<ProjectileGhostController>();
                    ConfigureFireSpitVisual(visual);
                    spitController.ghostPrefabAddress = new AssetReferenceT<GameObject>("");
#pragma warning disable CS0618 // Runtime-created ghosts cannot use an addressable asset reference.
                    spitController.ghostPrefab = visual;
#pragma warning restore CS0618
                }
            }

            Material defaultFireSpitMaterial = bundle ?
                bundle.LoadAsset<Material>("matDrogozFireSpitDefault") : null;
            if (defaultFireSpitMaterial)
            {
                FireSpitPrefabDefault = PrefabAPI.InstantiateClone(FireSpitPrefab,
                    "DrogozFireSpitDefaultProjectile", true);
                Renderer[] defaultRenderers = FireSpitPrefabDefault.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < defaultRenderers.Length; i++)
                {
                    if (defaultRenderers[i].enabled)
                        defaultRenderers[i].sharedMaterial = defaultFireSpitMaterial;
                }
                ProjectileController defaultController = FireSpitPrefabDefault.GetComponent<ProjectileController>();
#pragma warning disable CS0618 // Runtime-created ghosts cannot use an addressable asset reference.
                if (defaultController && spitController && spitController.ghostPrefab)
                {
                    GameObject defaultGhost = PrefabAPI.InstantiateClone(spitController.ghostPrefab,
                        "DrogozFireSpitDefaultGhost", true);
                    Renderer[] ghostRenderers = defaultGhost.GetComponentsInChildren<Renderer>(true);
                    for (int i = 0; i < ghostRenderers.Length; i++)
                        ghostRenderers[i].sharedMaterial = defaultFireSpitMaterial;
                    defaultController.ghostPrefabAddress = new AssetReferenceT<GameObject>("");
                    defaultController.ghostPrefab = defaultGhost;
                }
#pragma warning restore CS0618
                Content.AddProjectilePrefab(FireSpitPrefabDefault);
            }

            Content.AddProjectilePrefab(FireSpitPrefab);
            Log.Message("Created the Drogoz Fire Spit projectiles.");
        }

        static ParticleSystem.MinMaxCurve ScaleMinMaxCurve(ParticleSystem.MinMaxCurve source, float scale)
        {
            switch (source.mode)
            {
                case ParticleSystemCurveMode.Constant:
                    return new ParticleSystem.MinMaxCurve(source.constant * scale);
                case ParticleSystemCurveMode.TwoConstants:
                    return new ParticleSystem.MinMaxCurve(
                        source.constantMin * scale, source.constantMax * scale);
                case ParticleSystemCurveMode.Curve:
                    return new ParticleSystem.MinMaxCurve(scale, source.curve);
                case ParticleSystemCurveMode.TwoCurves:
                    return new ParticleSystem.MinMaxCurve(scale, source.curveMin, source.curveMax);
                default:
                    return source;
            }
        }

        static void TintParticleSystem(ParticleSystem ps, Color tint)
        {
            if (!ps) return;
            ParticleSystem.MainModule main = ps.main;
            main.startColor = TintMinMaxGradient(main.startColor, tint);

            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            if (col.enabled)
                col.color = TintMinMaxGradient(col.color, tint);

            ParticleSystem.ColorBySpeedModule cbs = ps.colorBySpeed;
            if (cbs.enabled)
                cbs.color = TintMinMaxGradient(cbs.color, tint);
        }

        static ParticleSystem.MinMaxGradient TintMinMaxGradient(ParticleSystem.MinMaxGradient g, Color tint)
        {
            switch (g.mode)
            {
                case ParticleSystemGradientMode.Color:
                    g.color = MultiplyColor(g.color, tint);
                    return g;
                case ParticleSystemGradientMode.TwoColors:
                    g.colorMin = MultiplyColor(g.colorMin, tint);
                    g.colorMax = MultiplyColor(g.colorMax, tint);
                    return g;
                case ParticleSystemGradientMode.Gradient:
                    g.gradient = TintGradient(g.gradient, tint);
                    return g;
                case ParticleSystemGradientMode.TwoGradients:
                    g.gradientMin = TintGradient(g.gradientMin, tint);
                    g.gradientMax = TintGradient(g.gradientMax, tint);
                    return g;
                default:
                    return g;
            }
        }

        static Gradient TintGradient(Gradient g, Color tint)
        {
            if (g == null) return g;
            GradientColorKey[] ck = g.colorKeys;
            for (int i = 0; i < ck.Length; i++)
                ck[i].color = MultiplyColor(ck[i].color, tint);
            g.colorKeys = ck;
            return g;
        }

        static Color MultiplyColor(Color c, Color tint)
        {
            return new Color(c.r * tint.r, c.g * tint.g, c.b * tint.b, c.a);
        }

        internal static void ApplyLiveConfig()
        {
            if (RocketPrefab)
            {
                ProjectileDamage damage = RocketPrefab.GetComponent<ProjectileDamage>();
                if (damage) damage.force = Mathf.Max(0f, DrogozConfig.RocketForce.Value);

                ProjectileSimple simple = RocketPrefab.GetComponent<ProjectileSimple>();
                if (simple) simple.desiredForwardSpeed = Mathf.Max(1f, DrogozConfig.RocketSpeed.Value);

                ProjectileImpactExplosion explosion = RocketPrefab.GetComponent<ProjectileImpactExplosion>();
                if (explosion)
                {
                    explosion.blastRadius = Mathf.Max(0.5f, DrogozConfig.RocketRadius.Value);
                    explosion.falloffModel = DrogozConfig.RocketUseFalloff.Value
                        ? BlastAttack.FalloffModel.HalfLinear : BlastAttack.FalloffModel.None;
                }

                DrogozRocketComponent rocket = RocketPrefab.GetComponent<DrogozRocketComponent>();
                if (rocket)
                {
                    rocket.selfKnockbackForce = Mathf.Max(0f, DrogozConfig.RocketSelfKnockback.Value);
                    rocket.selfKnockbackHorizontal = Mathf.Max(0f, DrogozConfig.RocketSelfKnockbackHorizontal.Value);
                    rocket.selfKnockbackRadius = explosion ? explosion.blastRadius : rocket.selfKnockbackRadius;
                    rocket.allowSelfDamage = DrogozConfig.RocketSelfDamage.Value;
                    rocket.selfDamageMultiplier = Mathf.Max(0f, DrogozConfig.RocketSelfDamageMultiplier.Value);
                }
            }

            if (SalvoRocketPrefab)
            {
                ProjectileImpactExplosion salvoExplosion = SalvoRocketPrefab.GetComponent<ProjectileImpactExplosion>();
                if (salvoExplosion)
                    salvoExplosion.blastRadius = Mathf.Max(0.5f, DrogozConfig.SalvoRadius.Value);

                DrogozRocketComponent salvoRocket = SalvoRocketPrefab.GetComponent<DrogozRocketComponent>();
                ProjectileImpactExplosion salvoBase = SalvoRocketPrefab.GetComponent<ProjectileImpactExplosion>();
                if (salvoRocket && salvoBase)
                    salvoRocket.selfKnockbackRadius = salvoBase.blastRadius;
            }

            ApplyFireSpitLiveConfig(FireSpitPrefab);
            ApplyFireSpitLiveConfig(FireSpitPrefabDefault);
        }

        static void ApplyFireSpitLiveConfig(GameObject prefab)
        {
            if (!prefab) return;

            ProjectileDamage damage = prefab.GetComponent<ProjectileDamage>();
            if (damage) damage.force = Mathf.Max(0f, DrogozConfig.FireSpitForce.Value);

            ProjectileSimple simple = prefab.GetComponent<ProjectileSimple>();
            if (simple) simple.desiredForwardSpeed = Mathf.Max(1f, DrogozConfig.FireSpitSpeed.Value);

            ProjectileImpactExplosion explosion = prefab.GetComponent<ProjectileImpactExplosion>();
            if (explosion)
            {
                explosion.blastRadius = Mathf.Max(0.5f, DrogozConfig.FireSpitDetonationRadius.Value);
                explosion.falloffModel = DrogozConfig.FireSpitUseFalloff.Value
                    ? BlastAttack.FalloffModel.HalfLinear : BlastAttack.FalloffModel.None;
            }

            // Fire spit detonation radii are read from config at runtime.
        }

        static void ConfigureFireSpitVisual(GameObject visual)
        {
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one *
                Mathf.Max(0.1f, DrogozConfig.FireSpitVisualScale.Value);

            MeshRenderer[] renderers = visual.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderers[i].receiveShadows = false;
            }
            if (!visual.GetComponent<DrogozFireSpitVisual>())
                visual.AddComponent<DrogozFireSpitVisual>();
        }
    }
}
