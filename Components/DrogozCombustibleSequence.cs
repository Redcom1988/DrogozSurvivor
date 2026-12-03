using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Components
{
    public class DrogozCombustibleSequence : MonoBehaviour
    {
        public CharacterBody attackerBody;
        public GameObject attackerObject;
        public GameObject inflictor;
        public CharacterBody victimBody;
        public HealthComponent victimHealth;
        public float damage;
        public bool crit;
        public float procCoefficient;
        public ProcChainMask procChainMask;
        public DamageColorIndex damageColorIndex;
        public DamageTypeCombo damageType;

        int hitsRemaining = 3;
        float timer;

        void FixedUpdate()
        {
            if (!NetworkServer.active)
            {
                Destroy(this);
                return;
            }
            if (!victimHealth || !victimHealth.alive || !victimBody)
            {
                Destroy(this);
                return;
            }

            timer -= Time.fixedDeltaTime;
            if (timer > 0f)
                return;

            timer = 0.12f;
            hitsRemaining--;

            DamageInfo damageInfo = new DamageInfo
            {
                attacker = attackerObject,
                inflictor = inflictor ? inflictor : attackerObject,
                damage = damage,
                crit = crit,
                position = victimBody.corePosition,
                procCoefficient = procCoefficient,
                procChainMask = procChainMask,
                damageColorIndex = damageColorIndex,
                damageType = damageType
            };
            victimHealth.TakeDamage(damageInfo);

            if (victimBody && victimBody.healthComponent && victimBody.healthComponent.alive)
            {
                for (int i = 0; i < 3; i++)
                {
                    InflictDotInfo dotInfo = new InflictDotInfo
                    {
                        victimObject = victimBody.gameObject,
                        attackerObject = attackerObject,
                        dotIndex = DotController.DotIndex.Burn,
                        duration = Mathf.Max(0.1f, DrogozSurvivor.Modules.DrogozConfig.CombustibleBurnDuration.Value),
                        damageMultiplier = Mathf.Max(0f, DrogozSurvivor.Modules.DrogozConfig.CombustibleBurnDamageMultiplier.Value),
                        hitHurtBox = victimBody.mainHurtBox
                    };
                    if (attackerBody && attackerBody.inventory)
                        StrengthenBurnUtils.CheckDotForUpgrade(attackerBody.inventory, ref dotInfo);
                    DotController.InflictDot(ref dotInfo);
                }
            }

            if (attackerBody)
                DrogozFireSpitComponent.RefundThrust(attackerBody,
                    Mathf.Max(0f, DrogozSurvivor.Modules.DrogozConfig.ThrustRefundPerEnemy.Value));

            if (hitsRemaining <= 0)
                Destroy(this);
        }
    }
}
