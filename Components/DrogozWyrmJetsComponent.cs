using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozWyrmJetsComponent : MonoBehaviour
    {
        CharacterBody body;
        DrogozMiscComponent talents;
        bool lastActive;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            talents = GetComponent<DrogozMiscComponent>();
        }

        void FixedUpdate()
        {
            if (!body || !DrogozCards.wyrmJetsAirBuff)
                return;
            if (!NetworkServer.active && !body.hasEffectiveAuthority)
                return;

            bool active = talents && talents.HasWyrmJets &&
                body.healthComponent && body.healthComponent.alive &&
                body.characterMotor && !body.characterMotor.isGrounded;
            if (active == lastActive)
                return;

            lastActive = active;
            body.SetBuffCount(DrogozCards.wyrmJetsAirBuff.buffIndex, active ? 1 : 0);
        }

        void OnDisable()
        {
            if (body && DrogozCards.wyrmJetsAirBuff)
                body.SetBuffCount(DrogozCards.wyrmJetsAirBuff.buffIndex, 0);
        }
    }
}
