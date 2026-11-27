using RoR2;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozSounds
    {
        internal static AudioClip[] RocketShoot;
        internal static AudioClip[] RocketImpact;
        internal static AudioClip[] RocketExplosion;
        internal static AudioClip[] Thrust;
        internal static AudioClip[] SalvoArm;
        internal static AudioClip[] FireSpitShoot;
        internal static AudioClip[] FireSpitExplosion;
        internal static AudioClip[] FireSpitImpact;
        internal static AudioClip[] Walk;
        internal static AudioClip[] BoosterLoop;

        internal static void Init(AssetBundle bundle)
        {
            if (!bundle)
                return;
            AudioClip[] all = bundle.LoadAllAssets<AudioClip>();
            RocketShoot = Find(all, "drogoz_rocket_shoot_3p_");
            RocketImpact = Find(all, "drogoz_rocket_impact_");
            RocketExplosion = Find(all, "drogoz_rocket_explosion_");
            Thrust = Find(all, "drogoz_thrust", "drogoz_thrust_loop");
            SalvoArm = Find(all, "drogoz_salvo_arm", "drogoz_salvo_arm_steam");
            FireSpitShoot = Find(all, "drogoz_firespit_shoot", "drogoz_firespit_shoot_");
            FireSpitExplosion = Find(all, "drogoz_firespit_explosion_");
            FireSpitImpact = Find(all, "drogoz_firespit_impact");
            Walk = Find(all, "drogoz_walk_", "drogoz_walk_1p_");
            BoosterLoop = Find(all, "drogoz_booster_loop_3p");
            Log.Message($"Drogoz audio loaded: shoot={Count(RocketShoot)}, impact={Count(RocketImpact)}, " +
                $"explosion={Count(RocketExplosion)}, thrust={Count(Thrust)}, salvo={Count(SalvoArm)}, " +
                $"spitShoot={Count(FireSpitShoot)}, spitBoom={Count(FireSpitExplosion)}, " +
                $"spitHit={Count(FireSpitImpact)}, walk={Count(Walk)}, booster={Count(BoosterLoop)}.");
        }

        static AudioClip[] Find(AudioClip[] all, string prefix, string exclude = null)
        {
            List<AudioClip> result = new List<AudioClip>();
            for (int i = 0; i < all.Length; i++)
            {
                AudioClip clip = all[i];
                if (!clip || !clip.name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!string.IsNullOrEmpty(exclude) &&
                    clip.name.StartsWith(exclude, StringComparison.OrdinalIgnoreCase))
                    continue;
                result.Add(clip);
            }
            result.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return result.ToArray();
        }

        static int Count(AudioClip[] clips) => clips == null ? 0 : clips.Length;

        static void Play(AudioClip[] clips, Vector3 position, float volume, float maxDistance)
        {
            if (clips == null || clips.Length == 0)
                return;
            AudioClip clip = clips[UnityEngine.Random.Range(0, clips.Length)];
            if (!clip)
                return;

            GameObject sourceObject = new GameObject("DrogozOneShotSound");
            sourceObject.transform.position = position;
            AudioSource source = sourceObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.volume = Mathf.Max(0f, volume);
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = Mathf.Max(3f, maxDistance);
            source.rolloffMode = AudioRolloffMode.Linear;
            source.dopplerLevel = 0f;
            source.Play();
            Log.Debug($"Drogoz sound started: {clip.name}, volume={volume:0.00}, max={maxDistance:0}.");
            UnityEngine.Object.Destroy(sourceObject, clip.length + 0.1f);
        }

        internal static void PlayRocketShoot(Vector3 position) => Play(RocketShoot, position, 0.22f, 45f);
        internal static void PlayRocketImpact(Vector3 position) => Play(RocketImpact, position, 0.28f, 40f);
        internal static void PlayRocketExplosion(Vector3 position) => Play(RocketExplosion, position, 0.45f, 55f);
        internal static void PlayThrust(Vector3 position) => Play(Thrust, position, 0.3f, 40f);
        internal static void PlaySalvoArm(Vector3 position) => Play(SalvoArm, position, 0.3f, 35f);
        internal static void PlayFireSpitShoot(Vector3 position) => Play(FireSpitShoot, position, 0.28f, 40f);
        internal static void PlayFireSpitExplosion(Vector3 position) => Play(FireSpitExplosion, position, 0.45f, 55f);
        internal static void PlayFireSpitImpact(Vector3 position) => Play(FireSpitImpact, position, 0.3f, 35f);
        internal static void PlayWalk(Vector3 position) => Play(Walk, position, 0.15f, 18f);
    }
}
