using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozAudioCue : MonoBehaviour
    {
        public AudioClip[] clips;
        public float volume = 1f;
        public float minDistance = 2f;
        public float maxDistance = 45f;
        public bool loop;
        public bool armed;

        AudioSource source;

        void Awake()
        {
            if (!armed)
                return;
            DestroyOnTimer timer = GetComponent<DestroyOnTimer>();
            if (timer)
                timer.enabled = true;
            source = GetComponent<AudioSource>();
            if (!source)
                source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = Mathf.Max(0.1f, minDistance);
            source.maxDistance = Mathf.Max(source.minDistance + 0.1f, maxDistance);
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.loop = loop;

            if (clips == null || clips.Length == 0)
                return;
            AudioClip clip = clips[Random.Range(0, clips.Length)];
            if (!clip)
                return;
            source.clip = clip;
            source.volume = Mathf.Max(0f, volume);
            source.Play();
        }

        public float ClipDuration
        {
            get
            {
                if (clips == null || clips.Length == 0)
                    return 0.5f;
                float duration = 0.5f;
                for (int i = 0; i < clips.Length; i++)
                {
                    if (clips[i])
                        duration = Mathf.Max(duration, clips[i].length);
                }
                return duration;
            }
        }
    }
}
