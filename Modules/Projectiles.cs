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
            ProjectileDamage damage = RocketPrefab.GetComponent<ProjectileDamage>();
            damage.damageType = DamageTypeCombo.GenericPrimary;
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
            damage.damageType = DamageTypeCombo.GenericSecondary;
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
            GameObject explosion = bundle ?
                bundle.LoadAsset<GameObject>("fxDrogozFireSpitExplosion") : null;
            if (explosion)
            {
                AudioClip[] explosionClips = LoadFireSpitExplosionClips(bundle);
                ConfigureFireSpitAudio(explosion, explosionClips, 1f);
                DrogozAudioCue explosionAudio = explosion.GetComponent<DrogozAudioCue>();
                if (!explosion.GetComponent<DestroyOnTimer>())
                {
                    DestroyOnTimer timer = explosion.AddComponent<DestroyOnTimer>();
                    timer.duration = Mathf.Max(1.5f, explosionAudio.ClipDuration + 0.2f);
                }
                if (!explosion.GetComponent<EffectComponent>())
                    explosion.AddComponent<EffectComponent>();
                if (!explosion.GetComponent<NetworkIdentity>())
                    explosion.AddComponent<NetworkIdentity>();
                if (!explosion.GetComponent<VFXAttributes>())
                {
                    VFXAttributes attributes = explosion.AddComponent<VFXAttributes>();
                    attributes.vfxPriority = VFXAttributes.VFXPriority.Always;
                }
                Transform flash = explosion.transform.Find("Flash");
                if (flash && !flash.GetComponent<DrogozExplosionFlash>())
                    flash.gameObject.AddComponent<DrogozExplosionFlash>();
                Content.CreateAndAddEffectDef(explosion);
                spit.explosionEffect = explosion;
            }
            else
            {
                spit.explosionEffect = Addressables.LoadAssetAsync<GameObject>(
                    "RoR2/Base/Common/VFX/OmniExplosionVFXQuick.prefab").WaitForCompletion();
            }

            GameObject impactEffect = bundle ?
                bundle.LoadAsset<GameObject>("fxDrogozFireSpitImpact") : null;
            if (impactEffect)
            {
                AudioClip impactClip = bundle.LoadAsset<AudioClip>("drogoz_firespit_impact");
                ConfigureFireSpitAudio(impactEffect, new[] { impactClip }, 0.9f);
                DrogozAudioCue impactAudio = impactEffect.GetComponent<DrogozAudioCue>();
                if (!impactEffect.GetComponent<DestroyOnTimer>())
                {
                    DestroyOnTimer timer = impactEffect.AddComponent<DestroyOnTimer>();
                    timer.duration = impactAudio.ClipDuration + 0.1f;
                }
                if (!impactEffect.GetComponent<EffectComponent>())
                    impactEffect.AddComponent<EffectComponent>();
                if (!impactEffect.GetComponent<NetworkIdentity>())
                    impactEffect.AddComponent<NetworkIdentity>();
                if (!impactEffect.GetComponent<VFXAttributes>())
                {
                    VFXAttributes attributes = impactEffect.AddComponent<VFXAttributes>();
                    attributes.vfxPriority = VFXAttributes.VFXPriority.Always;
                }
                Content.CreateAndAddEffectDef(impactEffect);
                spit.impactEffect = impactEffect;
            }
            ProjectileController spitController = FireSpitPrefab.GetComponent<ProjectileController>();
            if (spitController)
            {
                spitController.allowPrediction = false;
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
                    spitController.ghostPrefab = visual;
                }
            }

            Content.AddProjectilePrefab(FireSpitPrefab);
            Log.Message("Created the Drogoz Fire Spit projectile.");
        }

        static AudioClip[] LoadFireSpitExplosionClips(AssetBundle bundle)
        {
            AudioClip[] clips = new AudioClip[FireSpitExplosionClipNames.Length];
            for (int i = 0; i < FireSpitExplosionClipNames.Length; i++)
                clips[i] = bundle.LoadAsset<AudioClip>(FireSpitExplosionClipNames[i]);
            return clips;
        }

        static readonly string[] FireSpitExplosionClipNames =
        {
            "drogoz_firespit_explosion_01",
            "drogoz_firespit_explosion_02",
            "drogoz_firespit_explosion_03",
            "drogoz_firespit_explosion_04",
            "drogoz_firespit_explosion_05",
            "drogoz_firespit_explosion_06",
            "drogoz_firespit_explosion_07",
            "drogoz_firespit_explosion_08",
            "drogoz_firespit_explosion_09"
        };

        static void ConfigureFireSpitAudio(GameObject effect, AudioClip[] clips, float volume)
        {
            AudioSource source = effect.GetComponent<AudioSource>();
            if (!source)
                source = effect.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = 45f;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;

            DrogozAudioCue audio = effect.GetComponent<DrogozAudioCue>();
            if (!audio)
                audio = effect.AddComponent<DrogozAudioCue>();
            audio.clips = clips;
            audio.volume = Mathf.Max(0f, volume);
            audio.armed = true;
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
