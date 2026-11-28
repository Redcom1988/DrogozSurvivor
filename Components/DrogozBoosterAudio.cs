using static AkSoundEngine;
using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozBoosterAudio : MonoBehaviour
    {
        public string[] clips;
        public float volume = 0.09f;

        CharacterBody body;
        CharacterMotor motor;
        DrogozBooster booster;
        uint playingId;
        bool playing;

        void Start()
        {
            body = GetComponent<CharacterBody>();
            motor = body ? body.characterMotor : null;
            booster = GetComponent<DrogozBooster>();
            if (!GetComponent<AkGameObj>())
                gameObject.AddComponent<AkGameObj>();
        }

        void Update()
        {
            bool active = body && body.isPlayerControlled && body.inputBank &&
                body.healthComponent && body.healthComponent.alive && motor && booster &&
                body.inputBank.jump.down && !motor.isGrounded && booster.Fuel > 0.001f;
            if (active == playing)
                return;
            playing = active;
            if (playing && clips != null && clips.Length > 0)
            {
                string eventName = clips[Random.Range(0, clips.Length)];
                playingId = Util.PlaySound(eventName, gameObject);
                Log.Debug("Drogoz booster loop started: " + eventName);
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
            Log.Debug("Drogoz booster loop stopped.");
        }

        void OnDisable()
        {
            Stop();
            playing = false;
        }
    }
}
