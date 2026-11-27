using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozBoosterAudio : MonoBehaviour
    {
        public AudioClip[] clips;
        public float volume = 0.09f;

        CharacterBody body;
        CharacterMotor motor;
        DrogozBooster booster;
        AudioSource source;
        bool playing;

        void Start()
        {
            body = GetComponent<CharacterBody>();
            motor = body ? body.characterMotor : null;
            booster = GetComponent<DrogozBooster>();
            source = GetComponent<AudioSource>();
            if (!source)
                source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = 22f;
            source.dopplerLevel = 0f;
            source.volume = Mathf.Max(0f, volume);
            source.rolloffMode = AudioRolloffMode.Linear;

            AudioLowPassFilter filter = gameObject.AddComponent<AudioLowPassFilter>();
            filter.cutoffFrequency = 1200f;
            filter.lowpassResonanceQ = 0.7f;

            if (clips != null && clips.Length > 0)
            {
                AudioClip clip = clips[Random.Range(0, clips.Length)];
                if (clip)
                {
                    source.clip = clip;
                    Log.Debug("Drogoz booster loop loaded: " + clip.name);
                }
            }
        }

        void Update()
        {
            bool active = body && body.isPlayerControlled && body.inputBank &&
                body.healthComponent && body.healthComponent.alive && motor && booster &&
                body.inputBank.jump.down && !motor.isGrounded && booster.Fuel > 0.001f;
            if (active == playing)
                return;
            playing = active;
            if (playing && source && source.clip)
            {
                source.Play();
                Log.Debug("Drogoz booster loop started.");
            }
            else if (source)
            {
                source.Stop();
                Log.Debug("Drogoz booster loop stopped.");
            }
        }

        void OnDisable()
        {
            if (source)
                source.Stop();
            playing = false;
        }
    }
}
