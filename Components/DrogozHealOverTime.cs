using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozHealOverTime : MonoBehaviour
    {
        HealthComponent health;
        float remainingAmount;
        float totalAmount;
        float duration;

        void Awake()
        {
            health = GetComponent<HealthComponent>();
        }

        public void AddHeal(float amount, float seconds)
        {
            if (amount <= 0f)
                return;
            remainingAmount += amount;
            totalAmount += amount;
            duration = Mathf.Max(0.05f, seconds);
        }

        void FixedUpdate()
        {
            if (!NetworkServer.active || !health || !health.alive)
            {
                Destroy(this);
                return;
            }

            float step = Mathf.Min(remainingAmount,
                totalAmount * Time.fixedDeltaTime / Mathf.Max(0.05f, duration));
            if (step > 0f)
            {
                health.Heal(step, default(ProcChainMask));
                remainingAmount -= step;
            }

            if (remainingAmount <= 0.0001f)
                Destroy(this);
        }
    }
}
