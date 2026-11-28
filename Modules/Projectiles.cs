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
                rocketController.startSound = string.Empty;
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
            explosion.impactEffect = Addressables.LoadAssetAsync<GameObject>(
                "RoR2/Base/Common/VFX/OmniExplosionVFXQuick.prefab").WaitForCompletion();
            explosion.blastAttackerFiltering = AttackerFiltering.NeverHitSelf;
            explosion.falloffModel = DrogozConfig.RocketUseFalloff.Value ?
                BlastAttack.FalloffModel.HalfLinear : BlastAttack.FalloffModel.None;

            DrogozRocketComponent rocket = RocketPrefab.AddComponent<DrogozRocketComponent>();
            rocket.selfKnockbackForce = Mathf.Max(0f, DrogozConfig.RocketSelfKnockback.Value);
            rocket.selfKnockbackHorizontal = Mathf.Max(0f, DrogozConfig.RocketSelfKnockbackHorizontal.Value);
            rocket.selfKnockbackRadius = explosion.blastRadius;
            rocket.allowSelfDamage = DrogozConfig.RocketSelfDamage.Value;
            rocket.selfDamageMultiplier = Mathf.Max(0f, DrogozConfig.RocketSelfDamageMultiplier.Value);

            Content.AddProjectilePrefab(RocketPrefab);
            Log.Message("Created the Drogoz rocket projectile.");

            SalvoRocketPrefab = PrefabAPI.InstantiateClone(RocketPrefab, "DrogozSalvoRocketProjectile", true);
            ProjectileImpactExplosion salvoExplosion = SalvoRocketPrefab.GetComponent<ProjectileImpactExplosion>();
            salvoExplosion.blastRadius = Mathf.Max(0.5f, DrogozConfig.SalvoRadius.Value);
            salvoExplosion.falloffModel = BlastAttack.FalloffModel.QuarterLinear;
            DrogozRocketComponent salvoRocket = SalvoRocketPrefab.GetComponent<DrogozRocketComponent>();
            if (salvoRocket)
            {
                salvoRocket.selfKnockbackRadius = salvoExplosion.blastRadius;
                salvoRocket.salvo = true;
            }
            Content.AddProjectilePrefab(SalvoRocketPrefab);
            Log.Message("Created the Drogoz Salvo rocket projectile.");

            CreateFireSpitPrefab(source);
            DrogozSounds.Init(Asset.LoadAssetBundle("drogozassetbundle"));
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
            if (omniExplosion)
            {
                GameObject greenExplosion = PrefabAPI.InstantiateClone(omniExplosion,
                    "DrogozFireSpitOmniExplosion", true);
                try
                {
                    TintExplosionGreen(greenExplosion);
                }
                catch (System.Exception exception)
                {
                    Log.Warning("Drogoz Fire Spit explosion tint failed: " + exception);
                }

                if (!greenExplosion.GetComponent<DestroyOnTimer>())
                    greenExplosion.AddComponent<DestroyOnTimer>().duration = 1.5f;
                EffectComponent effectComponent = greenExplosion.GetComponent<EffectComponent>();
                if (!effectComponent)
                    effectComponent = greenExplosion.AddComponent<EffectComponent>();
                effectComponent.applyScale = true;
                if (!greenExplosion.GetComponent<NetworkIdentity>())
                    greenExplosion.AddComponent<NetworkIdentity>();
                if (!greenExplosion.GetComponent<VFXAttributes>())
                {
                    VFXAttributes attributes = greenExplosion.AddComponent<VFXAttributes>();
                    attributes.vfxPriority = VFXAttributes.VFXPriority.Always;
                }
                Content.CreateAndAddEffectDef(greenExplosion);
                spit.explosionEffect = greenExplosion;
            }
            else
            {
                spit.explosionEffect = null;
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

            Content.AddProjectilePrefab(FireSpitPrefab);
            Log.Message("Created the Drogoz Fire Spit projectile.");
        }

        static void TintExplosionGreen(GameObject effect)
        {
            Color tint = new Color(0.35f, 1f, 0.08f);
            Renderer[] renderers = effect.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] sourceMaterials = renderers[i].sharedMaterials;
                Material[] tintedMaterials = new Material[sourceMaterials.Length];
                for (int materialIndex = 0; materialIndex < sourceMaterials.Length; materialIndex++)
                {
                    Material sourceMaterial = sourceMaterials[materialIndex];
                    if (!sourceMaterial)
                        continue;
                    Material material = new Material(sourceMaterial);
                    if (material.HasProperty("_Color"))
                        material.SetColor("_Color", MakeGreen(material.GetColor("_Color"), tint));
                    if (material.HasProperty("_EmissionColor"))
                        material.SetColor("_EmissionColor", MakeGreen(material.GetColor("_EmissionColor"), tint));
                    if (material.HasProperty("_TintColor"))
                        material.SetColor("_TintColor", MakeGreen(material.GetColor("_TintColor"), tint));
                    tintedMaterials[materialIndex] = material;
                }
                renderers[i].sharedMaterials = tintedMaterials;
            }

            ParticleSystem[] systems = effect.GetComponentsInChildren<ParticleSystem>(true);
            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem.MainModule main = systems[i].main;
                main.startColor = TintMinMaxGradient(main.startColor, tint);

                ParticleSystem.ColorOverLifetimeModule color = systems[i].colorOverLifetime;
                if (color.enabled)
                    color.color = TintMinMaxGradient(color.color, tint);
            }

            Light[] lights = effect.GetComponentsInChildren<Light>(true);
            for (int i = 0; i < lights.Length; i++)
                lights[i].color = MakeGreen(lights[i].color, tint);
        }

        static ParticleSystem.MinMaxGradient TintMinMaxGradient(ParticleSystem.MinMaxGradient source, Color tint)
        {
            switch (source.mode)
            {
                case ParticleSystemGradientMode.TwoColors:
                    return new ParticleSystem.MinMaxGradient(
                        MakeGreen(source.colorMin, tint), MakeGreen(source.colorMax, tint));
                case ParticleSystemGradientMode.Gradient:
                    return new ParticleSystem.MinMaxGradient(TintGradient(source.gradientMin, tint));
                case ParticleSystemGradientMode.TwoGradients:
                    return new ParticleSystem.MinMaxGradient(
                        TintGradient(source.gradientMin, tint), TintGradient(source.gradientMax, tint));
                default:
                    return new ParticleSystem.MinMaxGradient(MakeGreen(source.color, tint));
            }
        }

        static Gradient TintGradient(Gradient source, Color tint)
        {
            if (source == null)
            {
                return new Gradient
                {
                    colorKeys = new[]
                    {
                        new GradientColorKey(MakeGreen(Color.white, tint), 0f),
                        new GradientColorKey(MakeGreen(Color.white, tint), 1f)
                    },
                    alphaKeys = new[]
                    {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(0f, 1f)
                    }
                };
            }

            GradientColorKey[] colorKeys = source.colorKeys;
            for (int i = 0; i < colorKeys.Length; i++)
                colorKeys[i].color = MakeGreen(colorKeys[i].color, tint);
            return new Gradient
            {
                colorKeys = colorKeys,
                alphaKeys = source.alphaKeys
            };
        }

        static Color MakeGreen(Color color, Color tint)
        {
            float intensity = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
            return new Color(tint.r * intensity, tint.g * intensity, tint.b * intensity, color.a);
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
