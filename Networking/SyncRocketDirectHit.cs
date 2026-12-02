using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine.Networking;

namespace DrogozSurvivor.Networking
{
    // Server tells the owning client that a rocket or Salvo rocket hit a target directly.
    public class SyncRocketDirectHit : INetMessage
    {
        NetworkInstanceId ownerNetId;

        public SyncRocketDirectHit()
        {
        }

        public SyncRocketDirectHit(NetworkInstanceId ownerNetId)
        {
            this.ownerNetId = ownerNetId;
        }

        public void Serialize(NetworkWriter writer)
        {
            writer.Write(ownerNetId);
        }

        public void Deserialize(NetworkReader reader)
        {
            ownerNetId = reader.ReadNetworkId();
        }

        public void OnReceived()
        {
            LocalUser localUser = LocalUserManager.GetFirstLocalUser();
            CharacterBody body = localUser != null ? localUser.cachedBody : null;
            if (!body)
                return;
            NetworkIdentity identity = body.GetComponent<NetworkIdentity>();
            if (!identity || identity.netId != ownerNetId)
                return;
            Modules.DrogozSounds.PlayDirectHitHitmarker();
        }
    }
}
