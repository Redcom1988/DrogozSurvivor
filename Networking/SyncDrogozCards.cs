using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Networking
{
    public class SyncDrogozCards : INetMessage
    {
        NetworkInstanceId bodyNetId;
        byte[] cardIndices = new byte[DrogozCardCatalog.SlotCount];
        byte[] ranks = new byte[DrogozCardCatalog.SlotCount];

        public SyncDrogozCards()
        {
        }

        public SyncDrogozCards(NetworkInstanceId bodyNetId, CardLoadout loadout)
        {
            this.bodyNetId = bodyNetId;
            for (int i = 0; i < DrogozCardCatalog.SlotCount; i++)
            {
                CardSlot slot = loadout != null && loadout.Slots != null ? loadout.Slots[i] : null;
                int index = slot != null ? DrogozCardCatalog.IndexOf(slot.CardId) : -1;
                cardIndices[i] = (byte)(index >= 0 ? index : 255);
                ranks[i] = (byte)(slot != null ? Mathf.Clamp(slot.Rank, 0,
                    DrogozCardCatalog.MaxRank) : 0);
            }
        }

        public void Serialize(NetworkWriter writer)
        {
            writer.Write(bodyNetId);
            for (int i = 0; i < DrogozCardCatalog.SlotCount; i++)
            {
                writer.Write(cardIndices[i]);
                writer.Write(ranks[i]);
            }
        }

        public void Deserialize(NetworkReader reader)
        {
            bodyNetId = reader.ReadNetworkId();
            for (int i = 0; i < DrogozCardCatalog.SlotCount; i++)
            {
                cardIndices[i] = reader.ReadByte();
                ranks[i] = reader.ReadByte();
            }
        }

        public void OnReceived()
        {
            if (!NetworkServer.active)
                return;
            GameObject bodyObject = Util.FindNetworkObject(bodyNetId);
            if (!bodyObject)
                return;
            DrogozCardLoadoutComponent component =
                bodyObject.GetComponent<DrogozCardLoadoutComponent>();
            if (!component)
                component = bodyObject.AddComponent<DrogozCardLoadoutComponent>();

            CardLoadout loadout = new CardLoadout();
            for (int i = 0; i < DrogozCardCatalog.SlotCount; i++)
            {
                int index = cardIndices[i];
                if (index >= DrogozCardCatalog.Cards.Length)
                    continue;
                loadout.SetSlot(i, DrogozCardCatalog.Cards[index].Id, ranks[i]);
            }
            component.SetLoadout(loadout);
            Log.Debug("Networking", $"Received card loadout for netId={bodyNetId} complete={loadout.IsComplete()} points={loadout.TotalPoints()}");
        }
    }
}
