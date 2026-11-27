using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozBoosterAudio : NetworkBehaviour
    {
        public AudioClip[] clips;
        public float volume = 0.35f;

        [SyncVar(hook = nameof(OnBoostingChanged))]
        bool boosting;
        AudioSource source;

        void Start()
        {
            source = GetComponent<AudioSource>();
            if (!source)
                source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = 25f;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.volume = Mathf.Max(0f, volume);
            if (clips != null && clips.Length > 0)
            {
                AudioClip clip = clips[Random.Range(0, clips.Length)];
                if (clip)
                    source.clip = clip;
            }
            ApplyPlayback();
        }

        public void SetBoosting(bool value)
        {
            if (!isServer || boosting == value)
                return;
            boosting = value;
            OnBoostingChanged(!value, value);
        }

        void OnBoostingChanged(bool oldValue, bool newValue)
        {
            ApplyPlayback();
        }

        void ApplyPlayback()
        {
            if (!source)
                return;
            if (boosting && source.clip)
            {
                if (!source.isPlaying)
                    source.Play();
            }
            else if (source.isPlaying)
            {
                source.Stop();
            }
        }

        void OnDisable()
        {
            if (source)
                source.Stop();
        }
    }
}
