using static AkSoundEngine;
using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozBoosterAudio : MonoBehaviour
    {
        public string[] clips;
        public AudioClip[] unityClips;
        public float volume = 0.09f;

        CharacterBody body;
        CharacterMotor motor;
        DrogozBooster booster;
        AudioSource source;
        uint playingId;
        bool playing;
        float cachedVolumeScale = 1f;
        float nextVolumeUpdate;

        void Start()
        {
            body = GetComponent<CharacterBody>();
            motor = body ? body.characterMotor : null;
            booster = GetComponent<DrogozBooster>();
            if (!GetComponent<AkGameObj>())
                gameObject.AddComponent<AkGameObj>();

            source = GetComponent<AudioSource>();
            if (!source)
                source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = 22f;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
        }

        void Update()
        {
            if (Time.unscaledTime >= nextVolumeUpdate)
            {
                cachedVolumeScale = DrogozSounds.GetVolumeScale();
                nextVolumeUpdate = Time.unscaledTime + 0.25f;
            }
            if (source)
                source.volume = Mathf.Max(0f, volume) * cachedVolumeScale;

            bool active = body && body.isPlayerControlled && body.inputBank &&
                body.healthComponent && body.healthComponent.alive && motor && booster &&
                body.inputBank.jump.down && !motor.isGrounded && booster.Fuel > 0.001f;
            if (active == playing)
                return;
            playing = active;
            if (playing)
            {
                if (DrogozSounds.UseWwise && clips != null && clips.Length > 0)
                {
                    string eventName = clips[Random.Range(0, clips.Length)];
                    DrogozSounds.ApplyWwiseDefaultVolume(gameObject);
                    playingId = Util.PlaySound(eventName, gameObject);
                    Log.Debug("Audio", "Drogoz booster loop started: " + eventName);
                }
                else if (unityClips != null && unityClips.Length > 0)
                {
                    source.clip = unityClips[Random.Range(0, unityClips.Length)];
                    source.Play();
                    Log.Debug("Audio", "Drogoz booster loop started: " + source.clip.name);
                }
            }
            else
            {
                Stop();
            }
        }

        void Stop()
        {
            if (playingId != 0)
            {
                AkSoundEngine.StopPlayingID(playingId);
                playingId = 0;
            }
            if (source)
                source.Stop();
            Log.Debug("Audio", "Drogoz booster loop stopped.");
        }

        public void StopForDeath()
        {
            Stop();
            playing = false;
        }

        void OnDisable()
        {
            Stop();
            playing = false;
        }
    }
}
