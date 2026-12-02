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

        public SyncDragonPunchDamage()
        {
        }

        public SyncDragonPunchDamage(NetworkInstanceId attackerNetId, NetworkInstanceId victimNetId,
            float damage, float proc, Vector3 position)
        {
            this.attackerNetId = attackerNetId;
            this.victimNetId = victimNetId;
            this.damage = damage;
            this.proc = proc;
            this.position = position;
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
        }

        public void Deserialize(NetworkReader reader)
        {
            attackerNetId = reader.ReadNetworkId();
            victimNetId = reader.ReadNetworkId();
            damage = reader.ReadSingle();
            proc = reader.ReadSingle();
            position = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        }

        public void OnReceived()
        {
            if (!NetworkServer.active)
                return;
            GameObject attackerObject = Util.FindNetworkObject(attackerNetId);
            GameObject victimObject = Util.FindNetworkObject(victimNetId);
            HealthComponent victim = victimObject ? victimObject.GetComponent<HealthComponent>() : null;
            if (!victim || !victim.alive)
                return;

            DamageInfo info = new DamageInfo
            {
                attacker = attackerObject,
                inflictor = attackerObject,
                damage = damage,
                position = position,
                force = Vector3.zero,
                crit = false,
                damageColorIndex = DamageColorIndex.Default,
                procCoefficient = proc,
                damageType = new DamageTypeCombo(DamageType.Generic, DamageTypeExtended.Generic, DamageSource.Special)
            };
            victim.TakeDamage(info);
            GlobalEventManager.instance.OnHitEnemy(info, victimObject);
            GlobalEventManager.instance.OnHitAll(info, victimObject);
        }
    }
}
