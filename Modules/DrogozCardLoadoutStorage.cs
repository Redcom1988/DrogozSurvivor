using BepInEx;
using System;
using System.IO;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    [Serializable]
    public class CardSlot
    {
        public string CardId = "";
        public int Rank;
    }

    [Serializable]
    public class CardLoadout
    {
        public CardSlot[] Slots = new CardSlot[DrogozCardCatalog.SlotCount];

        public CardLoadout()
        {
            for (int i = 0; i < Slots.Length; i++)
                Slots[i] = new CardSlot();
        }

        public bool IsComplete()
        {
            if (Slots == null || Slots.Length != DrogozCardCatalog.SlotCount || TotalPoints() != DrogozCardCatalog.PointLimit)
                return false;

            for (int i = 0; i < Slots.Length; i++)
            {
                CardSlot slot = Slots[i];
                if (slot == null || string.IsNullOrEmpty(slot.CardId) || slot.Rank <= 0 ||
                    DrogozCardCatalog.Find(slot.CardId) == null)
                    return false;
                for (int j = i + 1; j < Slots.Length; j++)
                {
                    if (Slots[j] != null && Slots[j].CardId == slot.CardId)
                        return false;
                }
            }
            return true;
        }

        public int TotalPoints()
        {
            if (Slots == null)
                return 0;
            int total = 0;
            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i] != null && !string.IsNullOrEmpty(Slots[i].CardId))
                    total += Mathf.Clamp(Slots[i].Rank, 0, DrogozCardCatalog.MaxRank);
            }
            return total;
        }

        public int GetRank(string cardId)
        {
            if (string.IsNullOrEmpty(cardId) || Slots == null)
                return 0;
            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i] != null && Slots[i].CardId == cardId)
                    return Mathf.Clamp(Slots[i].Rank, 0, DrogozCardCatalog.MaxRank);
            }
            return 0;
        }

        public int FindSlot(string cardId)
        {
            if (string.IsNullOrEmpty(cardId) || Slots == null)
                return -1;
            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i] != null && Slots[i].CardId == cardId)
                    return i;
            }
            return -1;
        }

        public bool CanSetRank(string cardId, int rank)
        {
            if (Slots == null || rank < 0 || rank > DrogozCardCatalog.MaxRank ||
                DrogozCardCatalog.Find(cardId) == null)
                return false;
            int oldRank = GetRank(cardId);
            return TotalPoints() - oldRank + rank <= DrogozCardCatalog.PointLimit;
        }

        public void SetSlot(int slotIndex, string cardId, int rank)
        {
            if (Slots == null || slotIndex < 0 || slotIndex >= Slots.Length)
                return;
            if (Slots[slotIndex] == null)
                Slots[slotIndex] = new CardSlot();

            if (rank <= 0 || string.IsNullOrEmpty(cardId) || DrogozCardCatalog.Find(cardId) == null)
            {
                ClearSlot(slotIndex);
                return;
            }

            rank = Mathf.Clamp(rank, 1, DrogozCardCatalog.MaxRank);
            int projectedTotal = TotalPoints();
            if (!string.IsNullOrEmpty(Slots[slotIndex].CardId))
                projectedTotal -= Mathf.Clamp(Slots[slotIndex].Rank, 0,
                    DrogozCardCatalog.MaxRank);
            for (int i = 0; i < Slots.Length; i++)
            {
                if (i != slotIndex && Slots[i] != null && Slots[i].CardId == cardId)
                    projectedTotal -= Mathf.Clamp(Slots[i].Rank, 0,
                        DrogozCardCatalog.MaxRank);
            }
            if (projectedTotal + rank > DrogozCardCatalog.PointLimit)
                return;

            for (int i = 0; i < Slots.Length; i++)
            {
                if (i != slotIndex && Slots[i] != null && Slots[i].CardId == cardId)
                    ClearSlot(i);
            }
            Slots[slotIndex].CardId = cardId;
            Slots[slotIndex].Rank = rank;
        }

        public void ClearSlot(int slotIndex)
        {
            if (Slots == null || slotIndex < 0 || slotIndex >= Slots.Length)
                return;
            if (Slots[slotIndex] == null)
                Slots[slotIndex] = new CardSlot();
            Slots[slotIndex].CardId = "";
            Slots[slotIndex].Rank = 0;
        }

        public CardLoadout Clone()
        {
            CardLoadout clone = new CardLoadout();
            if (Slots == null || Slots.Length != DrogozCardCatalog.SlotCount)
                return clone;
            for (int i = 0; i < Slots.Length; i++)
            {
                clone.Slots[i].CardId = Slots[i] != null ? Slots[i].CardId : "";
                clone.Slots[i].Rank = Slots[i] != null ? Slots[i].Rank : 0;
            }
            return clone;
        }

        public void Save()
        {
            DrogozCardLoadoutStorage.Save(this);
        }
    }

    internal static class DrogozCardLoadoutStorage
    {
        static readonly string FilePath = Path.Combine(Paths.ConfigPath,
            DrogozSurvivorPlugin.MODUID + ".cards.json");
        static CardLoadout current;
        internal static event System.Action Changed;

        internal static CardLoadout Current
        {
            get
            {
                if (current == null)
                    current = Load();
                return current;
            }
            set
            {
                current = Normalize(value);
            }
        }

        internal static CardLoadout Load()
        {
            if (!File.Exists(FilePath))
            {
                Log.Debug("Loadouts", "No saved card loadout file. Using empty loadout.");
                return new CardLoadout();
            }

            try
            {
                CardLoadout loaded = JsonUtility.FromJson<CardLoadout>(File.ReadAllText(FilePath));
                CardLoadout normalized = Normalize(loaded);
                Log.Debug("Loadouts", $"Loaded card loadout complete={normalized.IsComplete()} points={normalized.TotalPoints()}/{DrogozCardCatalog.PointLimit}");
                return normalized;
            }
            catch (Exception exception)
            {
                Log.Warning("Could not load Drogoz cards: " + exception.Message);
                return new CardLoadout();
            }
        }

        internal static void Save(CardLoadout loadout)
        {
            if (loadout == null || !loadout.IsComplete())
            {
                Log.Debug("Loadouts", $"Refused to save invalid card loadout complete={(loadout != null && loadout.IsComplete())} points={(loadout != null ? loadout.TotalPoints() : 0)}/{DrogozCardCatalog.PointLimit}");
                return;
            }
            current = Normalize(loadout);
            Log.Debug("Loadouts", $"Saved valid card loadout points={current.TotalPoints()}/{DrogozCardCatalog.PointLimit}");
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(FilePath, JsonUtility.ToJson(current, true));
            }
            catch (Exception exception)
            {
                Log.Warning("Could not save Drogoz cards: " + exception.Message);
            }
            Changed?.Invoke();
        }

        static CardLoadout Normalize(CardLoadout loadout)
        {
            if (loadout == null || loadout.Slots == null ||
                loadout.Slots.Length != DrogozCardCatalog.SlotCount)
                return new CardLoadout();
            CardLoadout result = loadout.Clone();

            for (int i = 0; i < result.Slots.Length; i++)
            {
                if (result.Slots[i] == null)
                    result.Slots[i] = new CardSlot();
                if (DrogozCardCatalog.Find(result.Slots[i].CardId) == null)
                    result.ClearSlot(i);
                else
                    result.Slots[i].Rank = Mathf.Clamp(result.Slots[i].Rank, 0,
                        DrogozCardCatalog.MaxRank);
                if (result.Slots[i].Rank <= 0)
                    result.ClearSlot(i);
            }

            for (int i = 0; i < result.Slots.Length; i++)
            {
                for (int j = i + 1; j < result.Slots.Length; j++)
                {
                    if (!string.IsNullOrEmpty(result.Slots[i].CardId) &&
                        result.Slots[i].CardId == result.Slots[j].CardId)
                    {
                        result.ClearSlot(j);
                    }
                }
            }

            while (result.TotalPoints() > DrogozCardCatalog.PointLimit)
            {
                bool reduced = false;
                for (int i = result.Slots.Length - 1; i >= 0; i--)
                {
                    if (result.Slots[i].Rank <= 0)
                        continue;
                    result.Slots[i].Rank--;
                    if (result.Slots[i].Rank <= 0)
                        result.ClearSlot(i);
                    reduced = true;
                    break;
                }
                if (!reduced)
                    break;
            }
            return result;
        }
    }
}
