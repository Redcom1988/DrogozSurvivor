using DrogozSurvivor.Modules;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozCardLoadoutComponent : MonoBehaviour
    {
        CardLoadout loadout = new CardLoadout();
        CharacterBody body;
        bool initialized;
        int hotSwapFailures;
        int concussiveFailures;
        float lastHealthPercent = -1f;
        float nextAdrenalineTime;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
        }

        void FixedUpdate()
        {
            if (!initialized && DrogozCards.InitializeBodyLoadout(body))
                initialized = true;
            if (!initialized || !body || !body.healthComponent || body.maxHealth <= 0f)
                return;

            float healthPercent = Mathf.Clamp01(body.healthComponent.health / body.maxHealth);
            if (lastHealthPercent > 0.30f && healthPercent <= 0.30f && Time.time >= nextAdrenalineTime)
            {
                int rank = DrogozCards.GetRank(body, "booster_capacity");
                if (rank > 0 && DrogozCards.adrenalineBuff)
                {
                    body.AddTimedBuff(DrogozCards.adrenalineBuff, 2f);
                    nextAdrenalineTime = Time.time + 10f;
                    Log.Debug("Buffs", $"Adrenaline applied body={body.name} rank={rank} speedBonus={0.10f * rank:0.00} duration=2s");
                }
            }
            lastHealthPercent = healthPercent;
        }

        public void SetLoadout(CardLoadout value)
        {
            bool valid = value != null && value.IsComplete();
            loadout = valid ? value.Clone() : new CardLoadout();
            initialized = true;
            Log.Debug("Loadouts", $"{name} loadout accepted={valid} requestedPoints={(value != null ? value.TotalPoints() : 0)}/{DrogozCardCatalog.PointLimit} requested={Describe(value)} active={Describe(loadout)}");
        }

        static string Describe(CardLoadout value)
        {
            if (value == null || value.Slots == null)
                return "none";
            string text = "";
            for (int i = 0; i < value.Slots.Length; i++)
            {
                CardSlot slot = value.Slots[i];
                text += (i > 0 ? ", " : "") + (slot != null && !string.IsNullOrEmpty(slot.CardId)
                    ? slot.CardId + ":R" + slot.Rank : "empty");
            }
            return text;
        }

        public CardLoadout GetLoadout()
        {
            return loadout.Clone();
        }

        public int GetRank(string cardId)
        {
            return loadout != null ? loadout.GetRank(cardId) : 0;
        }

        public int HotSwapFailures => hotSwapFailures;

        public void RegisterHotSwapAttempt(bool success)
        {
            hotSwapFailures = success ? 0 : hotSwapFailures + 1;
        }

        public int ConcussiveFailures => concussiveFailures;

        public void RegisterConcussiveAttempt(bool success)
        {
            concussiveFailures = success ? 0 : concussiveFailures + 1;
        }

        internal float NextConcussiveTime;
        internal float NextScentTrailTime;
    }
}
