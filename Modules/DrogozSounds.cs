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
        static readonly Dictionary<string, float> eventDurations = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase)
        {
            { "Play_ultvoiceline_default", 2.877f },
            { "Play_ultvoiceline_terrormorph", 2.715f },
            { "Play_drogoz_booster_loop_3p", 33.708f },
            { "Play_drogoz_booster_loop_3p_01", 33.708f },
            { "Play_drogoz_booster_loop_3p_02", 33.708f },
            { "Play_drogoz_booster_loop_3p_03", 33.708f },
            { "Play_drogoz_booster_loop_3p_04", 33.708f },
            { "Play_drogoz_booster_loop_3p_05", 33.708f },
            { "Play_drogoz_booster_loop_3p_06", 33.708f },
            { "Play_drogoz_booster_loop_3p_07", 33.708f },
            { "Play_drogoz_booster_loop_3p_08", 33.708f },
            { "Play_drogoz_booster_loop_3p_09", 33.708f },
            { "Play_drogoz_booster_loop_3p_10", 33.708f },
            { "Play_drogoz_booster_loop_3p_11", 33.708f },
            { "Play_drogoz_booster_loop_3p_12", 33.708f },
            { "Play_drogoz_booster_loop_3p_13", 33.708f },
            { "Play_drogoz_booster_loop_3p_14", 33.708f },
            { "Play_drogoz_booster_loop_3p_15", 33.708f },
            { "Play_drogoz_booster_loop_3p_16", 33.708f },
            { "Play_drogoz_booster_loop_3p_17", 33.708f },
            { "Play_drogoz_booster_loop_3p_18", 33.708f },
            { "Play_drogoz_booster_loop_3p_19", 33.638f },
            { "Play_drogoz_booster_loop_3p_20", 33.638f },
            { "Play_drogoz_booster_loop_3p_21", 33.638f },
            { "Play_drogoz_booster_loop_3p_22", 33.176f },
            { "Play_drogoz_booster_loop_3p_23", 33.176f },
            { "Play_drogoz_booster_loop_3p_24", 33.176f },
            { "Play_drogoz_booster_loop_3p_25", 33.176f },
            { "Play_drogoz_booster_loop_3p_26", 33.176f },
            { "Play_drogoz_booster_loop_3p_27", 33.176f },
            { "Play_drogoz_booster_loop_3p_28", 33.638f },
            { "Play_drogoz_booster_loop_3p_29", 33.638f },
            { "Play_drogoz_booster_loop_3p_30", 33.638f },
            { "Play_drogoz_booster_loop_3p_31", 33.176f },
            { "Play_drogoz_booster_loop_3p_32", 33.176f },
            { "Play_drogoz_booster_loop_3p_33", 33.176f },
            { "Play_drogoz_booster_loop_3p_34", 33.176f },
            { "Play_drogoz_booster_loop_3p_35", 33.176f },
            { "Play_drogoz_booster_loop_3p_36", 33.176f },
            { "Play_drogoz_dragonpunch_impact_1p", 3.793f },
            { "Play_drogoz_dragonpunch_impact_3p", 6.614f },
            { "Play_drogoz_dragonpunch_launch_1p", 4.740f },
            { "Play_drogoz_dragonpunch_launch_3p", 7.271f },
            { "Play_drogoz_dragonpunch_loop", 16.481f },
            { "Play_drogoz_dragonpunch_shutdown_1p", 2.080f },
            { "Play_drogoz_dragonpunch_shutdown_3p", 2.007f },
            { "Play_drogoz_firespit_explosion", 2.575f },
            { "Play_drogoz_firespit_explosion_01", 2.575f },
            { "Play_drogoz_firespit_explosion_02", 2.575f },
            { "Play_drogoz_firespit_explosion_03", 2.575f },
            { "Play_drogoz_firespit_explosion_04", 2.699f },
            { "Play_drogoz_firespit_explosion_05", 2.699f },
            { "Play_drogoz_firespit_explosion_06", 2.699f },
            { "Play_drogoz_firespit_explosion_07", 5.260f },
            { "Play_drogoz_firespit_explosion_08", 5.260f },
            { "Play_drogoz_firespit_explosion_09", 5.260f },
            { "Play_drogoz_firespit_impact", 1.696f },
            { "Play_drogoz_firespit_shoot", 2.463f },
            { "Play_drogoz_firespit_shoot_01", 2.463f },
            { "Play_drogoz_firespit_shoot_02", 2.446f },
            { "Play_drogoz_rocket_explosion", 1.436f },
            { "Play_drogoz_rocket_explosion_01", 1.436f },
            { "Play_drogoz_rocket_explosion_02", 1.902f },
            { "Play_drogoz_rocket_explosion_03", 1.822f },
            { "Play_drogoz_rocket_impact", 0.886f },
            { "Play_drogoz_rocket_impact_01", 0.886f },
            { "Play_drogoz_rocket_impact_02", 0.922f },
            { "Play_drogoz_rocket_impact_03", 0.966f },
            { "Play_drogoz_rocket_impact_04", 0.906f },
            { "Play_drogoz_rocket_shoot", 1.193f },
            { "Play_drogoz_rocket_shoot_01", 1.193f },
            { "Play_drogoz_rocket_shoot_02", 1.298f },
            { "Play_drogoz_rocket_shoot_03", 1.168f },
            { "Play_drogoz_rocket_shoot_04", 1.304f },
            { "Play_drogoz_rocket_shoot_05", 1.379f },
            { "Play_drogoz_rocket_shoot_06", 1.193f },
            { "Play_drogoz_rocket_shoot_07", 1.298f },
            { "Play_drogoz_rocket_shoot_08", 1.182f },
            { "Play_drogoz_rocket_shoot_09", 1.304f },
            { "Play_drogoz_rocket_shoot_10", 1.379f },
            { "Play_drogoz_rocket_shoot_11", 1.193f },
            { "Play_drogoz_rocket_shoot_12", 1.298f },
            { "Play_drogoz_rocket_shoot_13", 1.168f },
            { "Play_drogoz_rocket_shoot_14", 1.304f },
            { "Play_drogoz_rocket_shoot_15", 1.379f },
            { "Play_drogoz_rocket_shoot_3p_01", 1.193f },
            { "Play_drogoz_rocket_shoot_3p_02", 1.298f },
            { "Play_drogoz_rocket_shoot_3p_03", 1.297f },
            { "Play_drogoz_rocket_shoot_3p_04", 1.361f },
            { "Play_drogoz_rocket_shoot_3p_05", 1.379f },
            { "Play_drogoz_rocket_shoot_3p_06", 1.364f },
            { "Play_drogoz_rocket_shoot_3p_07", 1.193f },
            { "Play_drogoz_rocket_shoot_3p_08", 1.298f },
            { "Play_drogoz_rocket_shoot_3p_09", 1.297f },
            { "Play_drogoz_rocket_shoot_3p_10", 1.361f },
            { "Play_drogoz_rocket_shoot_3p_11", 1.379f },
            { "Play_drogoz_rocket_shoot_3p_12", 1.364f },
            { "Play_drogoz_rocket_shoot_3p_13", 1.193f },
            { "Play_drogoz_rocket_shoot_3p_14", 1.298f },
            { "Play_drogoz_rocket_shoot_3p_15", 1.297f },
            { "Play_drogoz_rocket_shoot_3p_16", 1.361f },
            { "Play_drogoz_rocket_shoot_3p_17", 1.379f },
            { "Play_drogoz_rocket_shoot_3p_18", 1.364f },
            { "Play_drogoz_salvo_arm", 1.300f },
            { "Play_drogoz_salvo_arm_01", 1.300f },
            { "Play_drogoz_salvo_arm_02", 0.879f },
            { "Play_drogoz_salvo_arm_steam_1p", 4.900f },
            { "Play_drogoz_salvo_arm_steam_3p", 4.900f },
            { "Play_drogoz_thrust", 2.164f },
            { "Play_drogoz_thrust_01", 2.164f },
            { "Play_drogoz_thrust_02", 2.094f },
            { "Play_drogoz_thrust_loop", 34.156f },
            { "Play_drogoz_thrust_loop_01", 34.156f },
            { "Play_drogoz_thrust_loop_02", 34.156f },
            { "Play_drogoz_thrust_loop_03", 34.156f },
            { "Play_drogoz_thrust_loop_04", 33.282f },
            { "Play_drogoz_thrust_loop_05", 33.282f },
            { "Play_drogoz_thrust_loop_06", 33.282f },
            { "Play_drogoz_thrust_loop_07", 24.550f },
            { "Play_drogoz_thrust_loop_08", 23.643f },
            { "Play_drogoz_thrust_loop_09", 23.311f },
            { "Play_drogoz_walk", 0.656f },
            { "Play_drogoz_walk_01", 0.656f },
            { "Play_drogoz_walk_02", 0.635f },
            { "Play_drogoz_walk_03", 0.652f },
            { "Play_drogoz_walk_04", 0.589f },
            { "Play_drogoz_walk_05", 0.676f },
            { "Play_drogoz_walk_06", 0.603f },
            { "Play_drogoz_walk_07", 0.656f },
            { "Play_drogoz_walk_08", 0.635f },
            { "Play_drogoz_walk_09", 0.652f },
            { "Play_drogoz_walk_10", 0.589f },
            { "Play_drogoz_walk_11", 0.676f },
            { "Play_drogoz_walk_12", 0.603f },
            { "Play_drogoz_walk_13", 0.656f },
            { "Play_drogoz_walk_14", 0.635f },
            { "Play_drogoz_walk_15", 0.652f },
            { "Play_drogoz_walk_16", 0.589f },
            { "Play_drogoz_walk_17", 0.676f },
            { "Play_drogoz_walk_18", 0.603f },
            { "Play_drogoz_walk_19", 0.656f },
            { "Play_drogoz_walk_1p_01", 0.504f },
            { "Play_drogoz_walk_1p_02", 0.504f },
            { "Play_drogoz_walk_1p_03", 0.504f },
            { "Play_drogoz_walk_1p_04", 0.504f },
            { "Play_drogoz_walk_1p_05", 0.504f },
            { "Play_drogoz_walk_1p_06", 0.504f },
            { "Play_drogoz_walk_1p_07", 0.545f },
            { "Play_drogoz_walk_1p_08", 0.545f },
            { "Play_drogoz_walk_1p_09", 0.545f },
            { "Play_drogoz_walk_1p_10", 0.545f },
            { "Play_drogoz_walk_1p_11", 0.545f },
            { "Play_drogoz_walk_1p_12", 0.545f },
            { "Play_drogoz_walk_1p_13", 0.505f },
            { "Play_drogoz_walk_1p_14", 0.505f },
            { "Play_drogoz_walk_1p_15", 0.505f },
            { "Play_drogoz_walk_1p_16", 0.505f },
            { "Play_drogoz_walk_1p_17", 0.505f },
            { "Play_drogoz_walk_1p_18", 0.505f },
            { "Play_drogoz_walk_1p_19", 0.456f },
            { "Play_drogoz_walk_1p_20", 0.456f },
            { "Play_drogoz_walk_1p_21", 0.456f },
            { "Play_drogoz_walk_1p_22", 0.456f },
            { "Play_drogoz_walk_1p_23", 0.456f },
            { "Play_drogoz_walk_1p_24", 0.456f },
            { "Play_drogoz_walk_1p_25", 0.517f },
            { "Play_drogoz_walk_1p_26", 0.517f },
            { "Play_drogoz_walk_1p_27", 0.517f },
            { "Play_drogoz_walk_1p_28", 0.517f },
            { "Play_drogoz_walk_1p_29", 0.517f },
            { "Play_drogoz_walk_1p_30", 0.517f },
            { "Play_drogoz_walk_1p_31", 0.514f },
            { "Play_drogoz_walk_1p_32", 0.514f },
            { "Play_drogoz_walk_1p_33", 0.514f },
            { "Play_drogoz_walk_1p_34", 0.514f },
            { "Play_drogoz_walk_1p_35", 0.514f },
            { "Play_drogoz_walk_1p_36", 0.514f },
            { "Play_drogoz_walk_20", 0.635f },
            { "Play_drogoz_walk_21", 0.652f },
            { "Play_drogoz_walk_22", 0.589f },
            { "Play_drogoz_walk_23", 0.676f },
            { "Play_drogoz_walk_24", 0.603f },
            { "Play_drogoz_walk_25", 0.656f },
            { "Play_drogoz_walk_26", 0.635f },
            { "Play_drogoz_walk_27", 0.652f },
            { "Play_drogoz_walk_28", 0.589f },
            { "Play_drogoz_walk_29", 0.676f },
            { "Play_drogoz_walk_30", 0.603f },
            { "Play_drogoz_walk_31", 0.656f },
            { "Play_drogoz_walk_32", 0.635f },
            { "Play_drogoz_walk_33", 0.652f },
            { "Play_drogoz_walk_34", 0.589f },
            { "Play_drogoz_walk_35", 0.676f },
            { "Play_drogoz_walk_36", 0.603f },
        };

        internal static string[] RocketShootEvents = { "Play_drogoz_rocket_shoot_3p_01", "Play_drogoz_rocket_shoot_3p_02", "Play_drogoz_rocket_shoot_3p_03", "Play_drogoz_rocket_shoot_3p_04", "Play_drogoz_rocket_shoot_3p_05", "Play_drogoz_rocket_shoot_3p_06", "Play_drogoz_rocket_shoot_3p_07", "Play_drogoz_rocket_shoot_3p_08", "Play_drogoz_rocket_shoot_3p_09", "Play_drogoz_rocket_shoot_3p_10", "Play_drogoz_rocket_shoot_3p_11", "Play_drogoz_rocket_shoot_3p_12", "Play_drogoz_rocket_shoot_3p_13", "Play_drogoz_rocket_shoot_3p_14", "Play_drogoz_rocket_shoot_3p_15", "Play_drogoz_rocket_shoot_3p_16", "Play_drogoz_rocket_shoot_3p_17", "Play_drogoz_rocket_shoot_3p_18" };
        internal static string[] RocketImpactEvents = { "Play_drogoz_rocket_impact_01", "Play_drogoz_rocket_impact_02", "Play_drogoz_rocket_impact_03", "Play_drogoz_rocket_impact_04" };
        internal static string[] RocketExplosionEvents = { "Play_drogoz_rocket_explosion_01", "Play_drogoz_rocket_explosion_02", "Play_drogoz_rocket_explosion_03" };
        internal static string[] ThrustEvents = { "Play_drogoz_thrust", "Play_drogoz_thrust_01", "Play_drogoz_thrust_02" };
        internal static string[] SalvoArmEvents = { "Play_drogoz_salvo_arm", "Play_drogoz_salvo_arm_01", "Play_drogoz_salvo_arm_02" };
        internal static string[] FireSpitShootEvents = { "Play_drogoz_firespit_shoot" };
        internal static string[] FireSpitExplosionEvents = { "Play_drogoz_firespit_explosion_01", "Play_drogoz_firespit_explosion_02", "Play_drogoz_firespit_explosion_03", "Play_drogoz_firespit_explosion_04", "Play_drogoz_firespit_explosion_05", "Play_drogoz_firespit_explosion_06", "Play_drogoz_firespit_explosion_07", "Play_drogoz_firespit_explosion_08", "Play_drogoz_firespit_explosion_09" };
        internal static string[] FireSpitImpactEvents = { "Play_drogoz_firespit_impact" };
        internal static string[] WalkEvents = { "Play_drogoz_walk_01", "Play_drogoz_walk_02", "Play_drogoz_walk_03", "Play_drogoz_walk_04", "Play_drogoz_walk_05", "Play_drogoz_walk_06", "Play_drogoz_walk_07", "Play_drogoz_walk_08", "Play_drogoz_walk_09", "Play_drogoz_walk_10", "Play_drogoz_walk_11", "Play_drogoz_walk_12", "Play_drogoz_walk_13", "Play_drogoz_walk_14", "Play_drogoz_walk_15", "Play_drogoz_walk_16", "Play_drogoz_walk_17", "Play_drogoz_walk_18", "Play_drogoz_walk_19", "Play_drogoz_walk_20", "Play_drogoz_walk_21", "Play_drogoz_walk_22", "Play_drogoz_walk_23", "Play_drogoz_walk_24", "Play_drogoz_walk_25", "Play_drogoz_walk_26", "Play_drogoz_walk_27", "Play_drogoz_walk_28", "Play_drogoz_walk_29", "Play_drogoz_walk_30", "Play_drogoz_walk_31", "Play_drogoz_walk_32", "Play_drogoz_walk_33", "Play_drogoz_walk_34", "Play_drogoz_walk_35", "Play_drogoz_walk_36" };
        internal static string[] BoosterLoopEvents = { "Play_drogoz_booster_loop_3p", "Play_drogoz_booster_loop_3p_01", "Play_drogoz_booster_loop_3p_02", "Play_drogoz_booster_loop_3p_03", "Play_drogoz_booster_loop_3p_04", "Play_drogoz_booster_loop_3p_05", "Play_drogoz_booster_loop_3p_06", "Play_drogoz_booster_loop_3p_07", "Play_drogoz_booster_loop_3p_08", "Play_drogoz_booster_loop_3p_09", "Play_drogoz_booster_loop_3p_10", "Play_drogoz_booster_loop_3p_11", "Play_drogoz_booster_loop_3p_12", "Play_drogoz_booster_loop_3p_13", "Play_drogoz_booster_loop_3p_14", "Play_drogoz_booster_loop_3p_15", "Play_drogoz_booster_loop_3p_16", "Play_drogoz_booster_loop_3p_17", "Play_drogoz_booster_loop_3p_18", "Play_drogoz_booster_loop_3p_19", "Play_drogoz_booster_loop_3p_20", "Play_drogoz_booster_loop_3p_21", "Play_drogoz_booster_loop_3p_22", "Play_drogoz_booster_loop_3p_23", "Play_drogoz_booster_loop_3p_24", "Play_drogoz_booster_loop_3p_25", "Play_drogoz_booster_loop_3p_26", "Play_drogoz_booster_loop_3p_27", "Play_drogoz_booster_loop_3p_28", "Play_drogoz_booster_loop_3p_29", "Play_drogoz_booster_loop_3p_30", "Play_drogoz_booster_loop_3p_31", "Play_drogoz_booster_loop_3p_32", "Play_drogoz_booster_loop_3p_33", "Play_drogoz_booster_loop_3p_34", "Play_drogoz_booster_loop_3p_35", "Play_drogoz_booster_loop_3p_36" };
        internal static string[] DragonPunchLaunchEvents = { "Play_drogoz_dragonpunch_launch_1p", "Play_drogoz_dragonpunch_launch_3p" };
        internal static string[] DragonPunchLoopEvents = { "Play_drogoz_dragonpunch_loop" };
        internal static string[] DragonPunchImpactEvents = { "Play_drogoz_dragonpunch_impact_1p", "Play_drogoz_dragonpunch_impact_3p" };
        internal static string[] DragonPunchShutdownEvents = { "Play_drogoz_dragonpunch_shutdown_1p", "Play_drogoz_dragonpunch_shutdown_3p" };
        internal static string[] DragonPunchVoiceEvents = { "Play_ultvoiceline_default" };
        internal static string[] DragonPunchVoiceTerrormorphEvents = { "Play_ultvoiceline_terrormorph" };

        internal static void Init()
        {
            UseWwise = LoadSoundBank();
            Log.Message($"Drogoz audio mode: {(UseWwise ? "Wwise" : "Wwise unavailable")}. " +
                $"shoot={RocketShootEvents.Length}, impact={RocketImpactEvents.Length}, " +
                $"explosion={RocketExplosionEvents.Length}, thrust={ThrustEvents.Length}, salvo={SalvoArmEvents.Length}, " +
                $"spitShoot={FireSpitShootEvents.Length}, spitBoom={FireSpitExplosionEvents.Length}, " +
                $"spitHit={FireSpitImpactEvents.Length}, walk={WalkEvents.Length}, booster={BoosterLoopEvents.Length}, durations={eventDurations.Count}.");
            Log.Message($"Drogoz Dragon Punch audio: launch={DragonPunchLaunchEvents.Length}, " +
                $"loop={DragonPunchLoopEvents.Length}, impact={DragonPunchImpactEvents.Length}, " +
                $"shutdown={DragonPunchShutdownEvents.Length}, voice={DragonPunchVoiceEvents.Length}/{DragonPunchVoiceTerrormorphEvents.Length}.");
        }

        static bool LoadSoundBank()
        {
            string pluginDirectory = System.IO.Path.GetDirectoryName(DrogozSurvivorPlugin.instance.Info.Location);
            string bankPath = System.IO.Path.Combine(pluginDirectory, "SoundBanks", "DrogozSoundbank.bnk");
            if (!File.Exists(bankPath))
                bankPath = System.IO.Path.Combine(pluginDirectory, "DrogozSoundbank.bnk");
            if (!File.Exists(bankPath))
            {
                Log.Warning("Drogoz Wwise soundbank is missing. No audio will play.");
                return false;
            }

            byte[] bankData = File.ReadAllBytes(bankPath);
            if (bankData.Length < 12 || bankData[0] != 'B' || bankData[1] != 'K' ||
                bankData[2] != 'H' || bankData[3] != 'D')
            {
                Log.Warning("Drogoz Wwise soundbank header is invalid. No audio will play.");
                return false;
            }

            uint bankVersion = BitConverter.ToUInt32(bankData, 8);
            if (bankVersion != 150)
            {
                Log.Warning($"Drogoz Wwise bank version {bankVersion} does not match the game's version 150. No audio will play.");
                return false;
            }

            SoundAPI.SoundBanks.Add(bankData);
            Log.Message("Drogoz Wwise soundbank queued: " + bankPath);
            return true;
        }

        internal static float GetVolumeScale()
        {
            return Mathf.Clamp01(DrogozConfig.AudioVolumeScale.Value);
        }

        static void Play(string[] events, Vector3 position, float closeRangeDistance = 0f, float wwiseVolumeMultiplier = 1f)
        {
            if (!UseWwise || events == null || events.Length == 0)
                return;

            string eventName = events[UnityEngine.Random.Range(0, events.Length)];
            if (string.IsNullOrEmpty(eventName))
                return;

            GameObject sourceObject = new GameObject("DrogozOneShotSound");
            sourceObject.transform.position = position;
            sourceObject.AddComponent<AkGameObj>();
            float wwiseScale = ApplyWwiseCloseRangeScale(sourceObject, position, closeRangeDistance, wwiseVolumeMultiplier);
            uint playingId = Util.PlaySound(eventName, sourceObject);
            if (playingId != 0)
            {
                float destroyAfter = eventDurations.TryGetValue(eventName, out float duration) ? duration + 0.1f : 6f;
                Log.Debug("Audio", $"Drogoz Wwise sound started: {eventName}, id={playingId}, volumeScale={wwiseScale:0.00}, destroyAfter={destroyAfter:0.00}.");
                UnityEngine.Object.Destroy(sourceObject, destroyAfter);
                return;
            }
            UnityEngine.Object.Destroy(sourceObject);
            Log.Debug("Audio", $"Drogoz Wwise event failed: {eventName}.");
        }

        const float WwiseOneShotMaxVolume = 0.5f;
        const float WwiseCloseMinVolume = 0.12f;

        static float ApplyWwiseCloseRangeScale(GameObject sourceObject, Vector3 position, float distance, float volumeMultiplier = 1f)
        {
            float defaultScale = Mathf.Clamp01(DrogozConfig.AudioVolumeScale.Value) * Mathf.Max(0f, volumeMultiplier);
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

        internal static void PlayRocketShoot(Vector3 position) => Play(RocketShootEvents, position);
        internal static void PlayRocketImpact(Vector3 position) => Play(RocketImpactEvents, position, 6f);
        internal static void PlayRocketExplosion(Vector3 position) => Play(RocketExplosionEvents, position, 8f);
        internal static void PlayThrust(Vector3 position) => Play(ThrustEvents, position);
        internal static void PlaySalvoArm(Vector3 position) => Play(SalvoArmEvents, position);
        internal static void PlayFireSpitShoot(Vector3 position) => Play(FireSpitShootEvents, position);
        internal static void PlayFireSpitExplosion(Vector3 position) => Play(FireSpitExplosionEvents, position, 8f);
        internal static void PlayFireSpitImpact(Vector3 position) => Play(FireSpitImpactEvents, position, 6f);
        internal static void PlayWalk(Vector3 position) => Play(WalkEvents, position);

        internal static void PlayDirectHitHitmarker()
        {
            if (!DrogozConfig.RocketDirectHitHitmarker.Value)
                return;
            if (!RoR2Application.instance)
                return;
            Util.PlaySound("Play_UI_hit", RoR2Application.instance.gameObject);
        }

        internal static void PlayDragonPunchLaunch(Vector3 position) =>
            Play(DragonPunchLaunchEvents, position);

        internal static void PlayDragonPunchVoice(CharacterBody body)
        {
            Vector3 position = body ? body.corePosition : Vector3.zero;
            bool skin01 = body && body.skinIndex >= 1;
            if (skin01)
            {
                Play(DragonPunchVoiceTerrormorphEvents, position, 0f, 0.85f);
                return;
            }
            Play(DragonPunchVoiceEvents, position, 0f, 0.85f);
        }

        static void PlayWwiseEvent(string eventName, Vector3 position, float destroyAfterSeconds, float wwiseVolumeMultiplier = 1f)
        {
            if (string.IsNullOrEmpty(eventName))
                return;
            GameObject sourceObject = new GameObject("DrogozWwiseSound");
            sourceObject.transform.position = position;
            sourceObject.AddComponent<AkGameObj>();
            ApplyWwiseCloseRangeScale(sourceObject, position, 0f, wwiseVolumeMultiplier);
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
            Play(DragonPunchImpactEvents, position, 8f);

        internal static void PlayDragonPunchShutdown(Vector3 position) =>
            Play(DragonPunchShutdownEvents, position);

        internal static GameObject StartDragonPunchLoop(GameObject owner)
        {
            if (!owner)
                return null;
            if (!UseWwise || DragonPunchLoopEvents == null || DragonPunchLoopEvents.Length == 0)
                return null;

            GameObject loopObject = new GameObject("DrogozDragonPunchLoop");
            loopObject.transform.SetParent(owner.transform, false);
            loopObject.transform.localPosition = Vector3.zero;
            loopObject.AddComponent<AkGameObj>();
            ApplyWwiseDefaultVolume(loopObject);

            int index = UnityEngine.Random.Range(0, DragonPunchLoopEvents.Length);
            uint playingId = Util.PlaySound(DragonPunchLoopEvents[index], loopObject);
            if (playingId != 0)
            {
                Log.Debug("Audio", "Drogoz dragon punch loop started: " + DragonPunchLoopEvents[index]);
                return loopObject;
            }

            UnityEngine.Object.Destroy(loopObject);
            Log.Debug("Audio", $"Drogoz Wwise loop event failed: {DragonPunchLoopEvents[index]}.");
            return null;
        }

        internal static void StopDragonPunchLoop(GameObject loopObject)
        {
            if (!loopObject)
                return;
            StopAll(loopObject);
            UnityEngine.Object.Destroy(loopObject);
            Log.Debug("Audio", "Drogoz dragon punch loop stopped.");
        }
    }
}
