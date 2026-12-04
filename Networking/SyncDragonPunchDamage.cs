using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace DrogozSurvivor.Networking
{
    public class SyncDragonPunchDamage : INetMessage
    {
        NetworkInstanceId attackerNetId;
        NetworkInstanceId victimNetId;
        float damage;
        float proc;
        Vector3 position;
        bool crit;
        float executeThreshold;

        public SyncDragonPunchDamage()
        {
        }

        public SyncDragonPunchDamage(NetworkInstanceId attackerNetId, NetworkInstanceId victimNetId,
            float damage, float proc, Vector3 position, bool crit, float executeThreshold)
        {
            this.attackerNetId = attackerNetId;
            this.victimNetId = victimNetId;
            this.damage = damage;
            this.proc = proc;
            this.position = position;
            this.crit = crit;
            this.executeThreshold = executeThreshold;
        }

        public void Serialize(NetworkWriter writer)
        {
            writer.Write(attackerNetId);
            writer.Write(victimNetId);
            writer.Write(damage);
            writer.Write(proc);
            writer.Write(position.x);
            writer.Write(position.y);
            writer.Write(position.z);
            writer.Write(crit);
            writer.Write(executeThreshold);
        }

        public void Deserialize(NetworkReader reader)
        {
            attackerNetId = reader.ReadNetworkId();
            victimNetId = reader.ReadNetworkId();
            damage = reader.ReadSingle();
            proc = reader.ReadSingle();
            position = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            crit = reader.ReadBoolean();
            executeThreshold = reader.ReadSingle();
        }

        public void OnReceived()
        {
            if (!NetworkServer.active)
                return;
            GameObject attackerObject = Util.FindNetworkObject(attackerNetId);
            GameObject victimObject = Util.FindNetworkObject(victimNetId);
            HealthComponent victim = victimObject ? victimObject.GetComponent<HealthComponent>() : null;
            ApplyDamage(attackerObject, victim, damage, proc, position, crit, executeThreshold);
        }

        // Server-only. Applies the hit, then executes if the target is at or below
        // the threshold after the hit. The execute is a zero-proc follow-up, so it
        // does not double item procs.
        public static bool ApplyDamage(GameObject attackerObject, HealthComponent victim,
            float damage, float proc, Vector3 position, bool crit, float executeThreshold)
        {
            if (!victim || !victim.alive)
                return false;

            DamageInfo info = new DamageInfo
            {
                attacker = attackerObject,
                inflictor = attackerObject,
                damage = damage,
                position = position,
                force = Vector3.zero,
                crit = crit,
                damageColorIndex = DamageColorIndex.Default,
                procCoefficient = Mathf.Max(0f, proc),
                damageType = new DamageTypeCombo(DamageType.Generic, DamageTypeExtended.Generic, DamageSource.Special)
            };
            victim.TakeDamage(info);
            GlobalEventManager.instance.OnHitEnemy(info, victim.gameObject);
            GlobalEventManager.instance.OnHitAll(info, victim.gameObject);

            float threshold = Mathf.Clamp01(executeThreshold);
            if (threshold > 0f && victim.alive)
                SetStateOnHurt.SetStunOnObject(victim.gameObject, 2f);

            if (!victim.alive || victim.health <= 0f)
                return true;
            bool immune = victim.body &&
                (victim.body.bodyFlags & CharacterBody.BodyFlags.ImmuneToExecutes) != 0;
            if (threshold > 0f && !immune && victim.combinedHealthFraction <= threshold)
            {
                DamageInfo executeInfo = new DamageInfo
                {
                    attacker = attackerObject,
                    inflictor = attackerObject,
                    damage = victim.combinedHealth + victim.fullCombinedHealth + 1f,
                    position = position,
                    force = Vector3.zero,
                    crit = false,
                    damageColorIndex = DamageColorIndex.Default,
                    procCoefficient = 0f,
                    damageType = new DamageTypeCombo(DamageType.Generic, DamageTypeExtended.Generic, DamageSource.Special)
                };
                victim.TakeDamage(executeInfo);
                GlobalEventManager.instance.OnHitEnemy(executeInfo, victim.gameObject);
                GlobalEventManager.instance.OnHitAll(executeInfo, victim.gameObject);
            }

            return !victim.alive || victim.health <= 0f;
        }
    }
}
