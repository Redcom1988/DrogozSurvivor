using DrogozSurvivor.Components;
using R2API;
using RoR2;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozSounds
    {
        internal static GameObject RocketShoot;
        internal static GameObject RocketImpact;
        internal static GameObject RocketExplosion;
        internal static GameObject Thrust;
        internal static GameObject SalvoArm;
        internal static GameObject FireSpitShoot;
        internal static GameObject Walk;
        internal static AudioClip[] WalkClips;
        internal static AudioClip[] BoosterLoopClips;

        internal static void Init(AssetBundle bundle)
        {
            if (!bundle)
                return;

            AudioClip[] allClips = bundle.LoadAllAssets<AudioClip>();
            RocketShoot = CreateCue("DrogozRocketShootSound",
                FindClips(allClips, "drogoz_rocket_shoot"), 0.9f);
            RocketImpact = CreateCue("DrogozRocketImpactSound",
                FindClips(allClips, "drogoz_rocket_impact"), 0.9f);
            RocketExplosion = CreateCue("DrogozRocketExplosionSound",
                FindClips(allClips, "drogoz_rocket_explosion"), 1f);
            Thrust = CreateCue("DrogozThrustSound",
                FindClips(allClips, "drogoz_thrust", "drogoz_thrust_loop"), 1f);
            SalvoArm = CreateCue("DrogozSalvoArmSound",
                FindClips(allClips, "drogoz_salvo_arm", "drogoz_salvo_arm_steam"), 1f);
            FireSpitShoot = CreateCue("DrogozFireSpitShootSound",
                FindClips(allClips, "drogoz_firespit_shoot"), 0.9f);
            WalkClips = FindClips(allClips, "drogoz_walk_", "drogoz_walk_1p_");
            Walk = CreateCue("DrogozWalkSound", WalkClips, 0.35f, 20f);
            BoosterLoopClips = FindClips(allClips, "drogoz_booster_loop_3p");
        }

        static AudioClip[] FindClips(AudioClip[] allClips, string prefix, string excludePrefix = null)
        {
            List<AudioClip> matches = new List<AudioClip>();
            for (int i = 0; i < allClips.Length; i++)
            {
                AudioClip clip = allClips[i];
                if (!clip || !clip.name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!string.IsNullOrEmpty(excludePrefix) &&
                    clip.name.StartsWith(excludePrefix, StringComparison.OrdinalIgnoreCase))
                    continue;
                matches.Add(clip);
            }
            matches.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return matches.ToArray();
        }

        static GameObject CreateCue(string name, AudioClip[] clips, float volume, float maxDistance = 60f)
        {
            if (clips == null || clips.Length == 0)
            {
                Log.Warning("No audio clips found for " + name + ".");
                return null;
            }

            GameObject cue = new GameObject(name);
            AudioSource source = cue.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = Mathf.Max(3f, maxDistance);
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;

            DrogozAudioCue audio = cue.AddComponent<DrogozAudioCue>();
            audio.clips = clips;
            audio.volume = Mathf.Max(0f, volume);
            audio.minDistance = 2f;
            audio.maxDistance = Mathf.Max(3f, maxDistance);
            audio.armed = true;

            DestroyOnTimer timer = cue.AddComponent<DestroyOnTimer>();
            timer.duration = audio.ClipDuration + 0.1f;
            timer.enabled = false;
            cue.AddComponent<EffectComponent>();
            cue.AddComponent<NetworkIdentity>();
            VFXAttributes attributes = cue.AddComponent<VFXAttributes>();
            attributes.vfxPriority = VFXAttributes.VFXPriority.Always;
            Content.CreateAndAddEffectDef(cue);
            return cue;
        }

        internal static void Play(GameObject cue, Vector3 position, float scale = 1f)
        {
            if (!cue || !NetworkServer.active)
                return;
            EffectData effectData = new EffectData
            {
                origin = position,
                scale = Mathf.Max(0.01f, scale)
            };
            EffectManager.SpawnEffect(cue, effectData, true);
        }
    }
}
