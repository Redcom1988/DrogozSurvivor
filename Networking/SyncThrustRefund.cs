using DrogozSurvivor.SkillStates;
using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Networking
{
    public class SyncThrustRefund : INetMessage
    {
        NetworkInstanceId bodyNetId;
        float seconds;

        public SyncThrustRefund()
        {
        }

        public SyncThrustRefund(NetworkInstanceId bodyNetId, float seconds)
        {
            this.bodyNetId = bodyNetId;
            this.seconds = seconds;
        }

        public void Serialize(NetworkWriter writer)
        {
            writer.Write(bodyNetId);
            writer.Write(seconds);
        }

        public void Deserialize(NetworkReader reader)
        {
            bodyNetId = reader.ReadNetworkId();
            seconds = reader.ReadSingle();
        }

        public void OnReceived()
        {
            if (NetworkServer.active || seconds <= 0f || float.IsNaN(seconds) || float.IsInfinity(seconds))
                return;
            GameObject bodyObject = Util.FindNetworkObject(bodyNetId);
            if (!bodyObject)
                return;
            CharacterBody body = bodyObject.GetComponent<CharacterBody>();
            if (body && body.hasAuthority)
                Thrust.ReduceCooldown(body, seconds);
        }
    }
}
