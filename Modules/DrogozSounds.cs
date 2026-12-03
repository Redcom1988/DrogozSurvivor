using static AkSoundEngine;
using R2API;
using RoR2;
using RoR2.ConVar;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    internal static class DrogozSounds
    {
        internal static bool UseWwise;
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
        internal static AudioClip[] DragonPunchLaunch;
        internal static AudioClip[] DragonPunchLoop;
        internal static AudioClip[] DragonPunchImpact;
        internal static AudioClip[] DragonPunchShutdown;
        internal static AudioClip[] DragonPunchVoice;
        internal static AudioClip[] DragonPunchVoiceTerrormorph;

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
        internal static string[] DragonPunchLaunchEvents;
        internal static string[] DragonPunchLoopEvents;
        internal static string[] DragonPunchImpactEvents;
        internal static string[] DragonPunchShutdownEvents;
        internal static string[] DragonPunchVoiceEvents;
        internal static string[] DragonPunchVoiceTerrormorphEvents;

        internal static void Init(AssetBundle bundle)
        {
            UseWwise = LoadSoundBank();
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
            DragonPunchLaunch = Find(all, "drogoz_dragonpunch_launch");
            DragonPunchLoop = Find(all, "drogoz_dragonpunch_loop");
            DragonPunchImpact = Find(all, "drogoz_dragonpunch_impact");
            DragonPunchShutdown = Find(all, "drogoz_dragonpunch_shutdown");
            // Paladins WWB_VOX_Drogoz s001 + WWB_VOX_Drogoz_Skin01 s001 -> these events.
            DragonPunchVoice = Find(all, "ultvoiceline_default");
            DragonPunchVoiceTerrormorph = Find(all, "ultvoiceline_terrormorph");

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
            DragonPunchLaunchEvents = EventNames(DragonPunchLaunch);
            DragonPunchLoopEvents = EventNames(DragonPunchLoop);
            DragonPunchImpactEvents = EventNames(DragonPunchImpact);
            DragonPunchShutdownEvents = EventNames(DragonPunchShutdown);
            DragonPunchVoiceEvents = EventNames(DragonPunchVoice);
            DragonPunchVoiceTerrormorphEvents = EventNames(DragonPunchVoiceTerrormorph);

            Log.Message($"Drogoz audio mode: {(UseWwise ? "Wwise" : "Unity fallback")}. " +
                $"shoot={Count(RocketShoot)}, impact={Count(RocketImpact)}, " +
                $"explosion={Count(RocketExplosion)}, thrust={Count(Thrust)}, salvo={Count(SalvoArm)}, " +
                $"spitShoot={Count(FireSpitShoot)}, spitBoom={Count(FireSpitExplosion)}, " +
                $"spitHit={Count(FireSpitImpact)}, walk={Count(Walk)}, booster={Count(BoosterLoop)}.");
            Log.Message($"Drogoz Dragon Punch audio: launch={Count(DragonPunchLaunch)}, " +
                $"loop={Count(DragonPunchLoop)}, impact={Count(DragonPunchImpact)}, " +
                $"shutdown={Count(DragonPunchShutdown)}.");
        }

        static bool LoadSoundBank()
        {
            string pluginDirectory = System.IO.Path.GetDirectoryName(DrogozSurvivorPlugin.instance.Info.Location);
            string bankPath = System.IO.Path.Combine(pluginDirectory, "SoundBanks", "DrogozSoundbank.bnk");
            if (!File.Exists(bankPath))
                bankPath = System.IO.Path.Combine(pluginDirectory, "DrogozSoundbank.bnk");
            if (!File.Exists(bankPath))
            {
                Log.Warning("Drogoz Wwise soundbank is missing. Using Unity audio fallback.");
                return false;
            }

            byte[] bankData = File.ReadAllBytes(bankPath);
            if (bankData.Length < 12 || bankData[0] != 'B' || bankData[1] != 'K' ||
                bankData[2] != 'H' || bankData[3] != 'D')
            {
                Log.Warning("Drogoz Wwise soundbank header is invalid. Using Unity audio fallback.");
                return false;
            }

            uint bankVersion = BitConverter.ToUInt32(bankData, 8);
            if (bankVersion != 150)
            {
                Log.Warning($"Drogoz Wwise bank version {bankVersion} does not match the game's version 150. Using Unity audio fallback.");
                return false;
            }

            SoundAPI.SoundBanks.Add(bankData);
            Log.Message("Drogoz Wwise soundbank queued: " + bankPath);
            return true;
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

        internal static float GetVolumeScale()
        {
            // Wwise/Unity game audio is already routed through RoR2 volume settings.
            // Multiplying by volume_master/volume_sfx here makes sounds too quiet.
            return Mathf.Clamp01(DrogozConfig.AudioVolumeScale.Value);
        }

        static float GetVolumePercent(string commandName)
        {
            BaseConVar volume = RoR2.Console.instance ? RoR2.Console.instance.FindConVar(commandName) : null;
            if (volume == null)
                return 1f;
            string value = volume.GetString();
            if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float percent))
                return 1f;
            return Mathf.Clamp01(percent / 100f);
        }

        const float WwiseOneShotMaxVolume = 0.5f;
        const float WwiseCloseMinVolume = 0.12f;

        static void Play(AudioClip[] clips, string[] events, Vector3 position, float volume, float maxDistance,
            float closeRangeDistance = 0f)
        {
            if (clips == null || clips.Length == 0)
            {
                // No AudioClip. Try Wwise-only fallback.
                if (UseWwise && events != null && events.Length > 0)
                {
                    int eIndex = UnityEngine.Random.Range(0, events.Length);
                    PlayWwiseEvent(events[eIndex], position, 4f);
                }
                return;
            }

            int index = UnityEngine.Random.Range(0, clips.Length);
            AudioClip clip = clips[index];
            string eventName = events != null && index < events.Length ? events[index] : null;

            if (UseWwise && !string.IsNullOrEmpty(eventName))
            {
                GameObject sourceObject = new GameObject("DrogozOneShotSound");
                sourceObject.transform.position = position;
                sourceObject.AddComponent<AkGameObj>();
                float wwiseScale = ApplyWwiseCloseRangeScale(sourceObject, position, closeRangeDistance);
                uint playingId = Util.PlaySound(eventName, sourceObject);
                if (playingId != 0)
                {
                    Log.Debug("Audio", $"Drogoz Wwise sound started: {eventName}, id={playingId}, volumeScale={wwiseScale:0.00}.");
                    float destroyAfter = clip ? clip.length + 0.1f : 4f;
                    UnityEngine.Object.Destroy(sourceObject, destroyAfter);
                    return;
                }
                UnityEngine.Object.Destroy(sourceObject);
                Log.Debug("Audio", $"Drogoz Wwise event missing, falling back to Unity: {eventName}.");
            }

            if (clip)
            {
                PlayUnity(clip, position, volume, maxDistance);
            }
        }

        static float ApplyWwiseCloseRangeScale(GameObject sourceObject, Vector3 position, float distance)
        {
            float defaultScale = Mathf.Clamp01(DrogozConfig.AudioVolumeScale.Value);
            AkAudioListener listener = null;
            List<AkAudioListener> listeners = AkAudioListener.DefaultListeners.ListenerList;
            for (int i = 0; i < listeners.Count; i++)
            {
                if (listeners[i])
                {
                    listener = listeners[i];
                    break;
                }
            }
            if (!listener)
                return defaultScale;

            float scale = defaultScale;
            if (distance > 0f)
            {
                float listenerDistance = Vector3.Distance(position, listener.transform.position);
                float fade = Mathf.Clamp01(listenerDistance / distance);
                scale *= Mathf.Lerp(WwiseCloseMinVolume, WwiseOneShotMaxVolume, fade);
            }
            AkSoundEngine.SetGameObjectOutputBusVolume(sourceObject, listener.gameObject, scale);
            return scale;
        }

        internal static void ApplyWwiseDefaultVolume(GameObject sourceObject)
        {
            ApplyWwiseCloseRangeScale(sourceObject, sourceObject.transform.position, 0f);
        }

        static UnityEngine.Audio.AudioMixerGroup sfxMixerGroup;

        static UnityEngine.Audio.AudioMixerGroup GetSfxMixerGroup()
        {
            if (sfxMixerGroup)
                return sfxMixerGroup;
            try
            {
                UnityEngine.Audio.AudioMixerGroup[] groups = Resources.FindObjectsOfTypeAll<UnityEngine.Audio.AudioMixerGroup>();
                for (int i = 0; i < groups.Length; i++)
                {
                    string name = groups[i] ? groups[i].name : null;
                    if (string.IsNullOrEmpty(name)) continue;
                    if (name.IndexOf("SFX", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Gameplay", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        sfxMixerGroup = groups[i];
                        return sfxMixerGroup;
                    }
                }
                for (int i = 0; i < groups.Length; i++)
                {
                    if (groups[i]) { sfxMixerGroup = groups[i]; return sfxMixerGroup; }
                }
            }
            catch { }
            return null;
        }

        static void PlayUnity(AudioClip clip, Vector3 position, float volume, float maxDistance)
        {
            GameObject sourceObject = new GameObject("DrogozOneShotSound");
            sourceObject.transform.position = position;
            AudioSource source = sourceObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.volume = Mathf.Max(0f, volume) * GetVolumeScale();
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = Mathf.Max(3f, maxDistance);
            source.rolloffMode = AudioRolloffMode.Linear;
            source.dopplerLevel = 0f;
            UnityEngine.Audio.AudioMixerGroup mixerGroup = GetSfxMixerGroup();
            if (mixerGroup)
                source.outputAudioMixerGroup = mixerGroup;
            source.Play();
            Log.Debug("Audio", $"Drogoz Unity sound started: {clip.name}, global={GetVolumeScale():0.00}, mixer={mixerGroup?.name ?? "none"}.");
            UnityEngine.Object.Destroy(sourceObject, clip.length + 0.1f);
        }

        internal static void PlayRocketShoot(Vector3 position) => Play(RocketShoot, RocketShootEvents, position, 0.22f, 45f);
        internal static void PlayRocketImpact(Vector3 position) => Play(RocketImpact, RocketImpactEvents, position, 0.28f, 40f, 6f);
        internal static void PlayRocketExplosion(Vector3 position) => Play(RocketExplosion, RocketExplosionEvents, position, 0.45f, 55f, 8f);
        internal static void PlayThrust(Vector3 position) => Play(Thrust, ThrustEvents, position, 0.3f, 40f);
        internal static void PlaySalvoArm(Vector3 position) => Play(SalvoArm, SalvoArmEvents, position, 0.3f, 35f);
        internal static void PlayFireSpitShoot(Vector3 position) => Play(FireSpitShoot, FireSpitShootEvents, position, 0.28f, 40f);
        internal static void PlayFireSpitExplosion(Vector3 position) => Play(FireSpitExplosion, FireSpitExplosionEvents, position, 0.45f, 55f, 8f);
        internal static void PlayFireSpitImpact(Vector3 position) => Play(FireSpitImpact, FireSpitImpactEvents, position, 0.3f, 35f, 6f);
        internal static void PlayWalk(Vector3 position) => Play(Walk, WalkEvents, position, 0.15f, 18f);

        internal static void PlayDirectHitHitmarker()
        {
            if (!DrogozConfig.RocketDirectHitHitmarker.Value)
                return;
            if (!RoR2Application.instance)
                return;
            Util.PlaySound("Play_UI_hit", RoR2Application.instance.gameObject);
        }

        internal static void PlayDragonPunchLaunch(Vector3 position) =>
            Play(DragonPunchLaunch, DragonPunchLaunchEvents, position, 0.45f, 60f);

        internal static void PlayDragonPunchVoice(CharacterBody body)
        {
            Vector3 position = body ? body.corePosition : Vector3.zero;
            bool skin01 = body && body.skinIndex >= 1;
            if (skin01)
            {
                Play(DragonPunchVoiceTerrormorph, DragonPunchVoiceTerrormorphEvents, position, 0.55f, 60f);
                return;
            }
            Play(DragonPunchVoice, DragonPunchVoiceEvents, position, 0.55f, 60f);
        }

        static void PlayWwiseEvent(string eventName, Vector3 position, float destroyAfterSeconds)
        {
            if (string.IsNullOrEmpty(eventName))
                return;
            GameObject sourceObject = new GameObject("DrogozWwiseSound");
            sourceObject.transform.position = position;
            sourceObject.AddComponent<AkGameObj>();
            ApplyWwiseDefaultVolume(sourceObject);
            uint playingId = Util.PlaySound(eventName, sourceObject);
            if (playingId != 0)
            {
                Log.Debug("Audio", $"Drogoz Wwise sound started: {eventName}, id={playingId}, volumeScale={GetVolumeScale():0.00}.");
                UnityEngine.Object.Destroy(sourceObject, Mathf.Max(0.1f, destroyAfterSeconds));
                return;
            }
            UnityEngine.Object.Destroy(sourceObject);
            Log.Debug("Audio", $"Drogoz Wwise event failed: {eventName}.");
        }

        internal static void PlayDragonPunchImpact(Vector3 position) =>
            Play(DragonPunchImpact, DragonPunchImpactEvents, position, 0.65f, 80f, 8f);

        internal static void PlayDragonPunchShutdown(Vector3 position) =>
            Play(DragonPunchShutdown, DragonPunchShutdownEvents, position, 0.3f, 40f);

        internal static GameObject StartDragonPunchLoop(GameObject owner)
        {
            if (!owner || DragonPunchLoop == null || DragonPunchLoop.Length == 0)
                return null;

            GameObject loopObject = new GameObject("DrogozDragonPunchLoop");
            loopObject.transform.SetParent(owner.transform, false);
            loopObject.transform.localPosition = Vector3.zero;

            if (UseWwise && DragonPunchLoopEvents != null &&
                DragonPunchLoopEvents.Length == DragonPunchLoop.Length)
            {
                loopObject.AddComponent<AkGameObj>();
                ApplyWwiseDefaultVolume(loopObject);
                int index = UnityEngine.Random.Range(0, DragonPunchLoopEvents.Length);
                uint playingId = Util.PlaySound(DragonPunchLoopEvents[index], loopObject);
                if (playingId != 0)
                {
                    Log.Debug("Audio", "Drogoz dragon punch loop started: " + DragonPunchLoopEvents[index]);
                    return loopObject;
                }
                StopAll(loopObject);
                UnityEngine.Object.Destroy(loopObject.GetComponent<AkGameObj>());
                Log.Debug("Audio", $"Drogoz Wwise loop event missing, falling back to Unity: {DragonPunchLoopEvents[index]}.");
            }

            AudioSource source = loopObject.AddComponent<AudioSource>();
            source.clip = DragonPunchLoop[UnityEngine.Random.Range(0, DragonPunchLoop.Length)];
            source.loop = true;
            source.volume = 0.5f * GetVolumeScale();
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = 60f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.dopplerLevel = 0f;
            source.Play();
            Log.Debug("Audio", "Drogoz dragon punch loop started: " + source.clip.name);
            return loopObject;
        }

        internal static void StopDragonPunchLoop(GameObject loopObject)
        {
            if (!loopObject)
                return;
            if (UseWwise)
                StopAll(loopObject);
            UnityEngine.Object.Destroy(loopObject);
            Log.Debug("Audio", "Drogoz dragon punch loop stopped.");
        }
    }
}
