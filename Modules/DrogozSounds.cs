using static AkSoundEngine;
using R2API;
using RoR2;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

        internal static string[] RocketShootEvents;
        internal static string[] RocketImpactEvents;
        internal static string[] RocketExplosionEvents;
        internal static string[] ThrustEvents;
        internal static string[] SalvoArmEvents;
        internal static string[] FireSpitShootEvents;
        internal static string[] FireSpitExplosionEvents;
        internal static string[] FireSpitImpactEvents;
        internal static string[] WalkEvents;
        internal static string[] BoosterLoopEvents;

        internal static void Init(AssetBundle bundle)
        {
            LoadSoundBank();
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

            RocketShootEvents = EventNames(RocketShoot);
            RocketImpactEvents = EventNames(RocketImpact);
            RocketExplosionEvents = EventNames(RocketExplosion);
            ThrustEvents = EventNames(Thrust);
            SalvoArmEvents = EventNames(SalvoArm);
            FireSpitShootEvents = EventNames(FireSpitShoot);
            FireSpitExplosionEvents = EventNames(FireSpitExplosion);
            FireSpitImpactEvents = EventNames(FireSpitImpact);
            WalkEvents = EventNames(Walk);
            BoosterLoopEvents = EventNames(BoosterLoop);

            Log.Message($"Drogoz Wwise audio loaded: shoot={Count(RocketShoot)}, impact={Count(RocketImpact)}, " +
                $"explosion={Count(RocketExplosion)}, thrust={Count(Thrust)}, salvo={Count(SalvoArm)}, " +
                $"spitShoot={Count(FireSpitShoot)}, spitBoom={Count(FireSpitExplosion)}, " +
                $"spitHit={Count(FireSpitImpact)}, walk={Count(Walk)}, booster={Count(BoosterLoop)}.");
        }

        static void LoadSoundBank()
        {
            string pluginDirectory = System.IO.Path.GetDirectoryName(DrogozSurvivorPlugin.instance.Info.Location);
            string bankPath = System.IO.Path.Combine(pluginDirectory, "SoundBanks", "DrogozSoundbank.bnk");
            if (!File.Exists(bankPath))
                throw new InvalidOperationException("Drogoz Wwise soundbank is missing: " + bankPath);
            byte[] bankData = File.ReadAllBytes(bankPath);
            SoundAPI.SoundBanks.Add(bankData);
            Log.Message("Drogoz Wwise soundbank loaded: " + bankPath);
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

        static string[] EventNames(AudioClip[] clips)
        {
            if (clips == null)
                return Array.Empty<string>();
            string[] events = new string[clips.Length];
            for (int i = 0; i < clips.Length; i++)
                events[i] = "Play_" + clips[i].name;
            return events;
        }

        static int Count(AudioClip[] clips) => clips == null ? 0 : clips.Length;

        static void Play(AudioClip[] clips, string[] events, Vector3 position)
        {
            if (clips == null || clips.Length == 0 || events == null || events.Length != clips.Length)
                return;
            int index = UnityEngine.Random.Range(0, clips.Length);
            AudioClip clip = clips[index];
            if (!clip)
                return;

            GameObject sourceObject = new GameObject("DrogozOneShotSound");
            sourceObject.transform.position = position;
            sourceObject.AddComponent<AkGameObj>();
            uint playingId = Util.PlaySound(events[index], sourceObject);
            Log.Debug($"Drogoz Wwise sound started: {events[index]}, id={playingId}, duration={clip.length:0.00}s.");
            UnityEngine.Object.Destroy(sourceObject, clip.length + 0.1f);
        }

        internal static void PlayRocketShoot(Vector3 position) => Play(RocketShoot, RocketShootEvents, position);
        internal static void PlayRocketImpact(Vector3 position) => Play(RocketImpact, RocketImpactEvents, position);
        internal static void PlayRocketExplosion(Vector3 position) => Play(RocketExplosion, RocketExplosionEvents, position);
        internal static void PlayThrust(Vector3 position) => Play(Thrust, ThrustEvents, position);
        internal static void PlaySalvoArm(Vector3 position) => Play(SalvoArm, SalvoArmEvents, position);
        internal static void PlayFireSpitShoot(Vector3 position) => Play(FireSpitShoot, FireSpitShootEvents, position);
        internal static void PlayFireSpitExplosion(Vector3 position) => Play(FireSpitExplosion, FireSpitExplosionEvents, position);
        internal static void PlayFireSpitImpact(Vector3 position) => Play(FireSpitImpact, FireSpitImpactEvents, position);
        internal static void PlayWalk(Vector3 position) => Play(Walk, WalkEvents, position);
    }
}
