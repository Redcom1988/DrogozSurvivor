using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozBoosterAudio : MonoBehaviour
    {
        public string[] clips;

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
            if (playing)
            {
                if (DrogozSounds.UseWwise && clips != null && clips.Length > 0)
                {
                    string eventName = clips[Random.Range(0, clips.Length)];
                    DrogozSounds.ApplyWwiseDefaultVolume(gameObject);
                    playingId = Util.PlaySound(eventName, gameObject);
                    Log.Debug("Audio", "Drogoz booster loop started: " + eventName);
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
