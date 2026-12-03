using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using R2API;
using RoR2;
using RoR2.Projectile;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class SalvoBarrage : BaseSkillState
    {
        const float FirstShotDelay = 0.12f;
        const float AmmoRefundGrace = 4f;

        DrogozSalvoModeComponent mode;
        float nextShotTime;
        int shotIndex;
        bool waitingForRefund;
        float refundDeadline;

        public override void OnEnter()
        {
            base.OnEnter();
            StartAimMode(GetAimRay(), 1f);
            PlayCrossfade("Gesture, Override", "Salvo", 0.10f);
            mode = GetComponent<DrogozSalvoModeComponent>();
            if (!mode)
                mode = gameObject.AddComponent<DrogozSalvoModeComponent>();
            mode.StartCooldown();
            DrogozMagazineRechargeComponent reload = GetComponent<DrogozMagazineRechargeComponent>();
            if (reload)
                reload.InterruptReload(1f);
            if (isAuthority)
                mode.BeginCardBarrage();
            Log.Debug("Abilities", $"Salvo started body={characterBody.name} primaryStock={(skillLocator && skillLocator.primary ? skillLocator.primary.stock : 0)} hotSwapRank={DrogozCards.GetRank(characterBody, "hot_swap")} spitfireRank={DrogozCards.GetRank(characterBody, "salvo_recycling")} baskRank={DrogozCards.GetRank(characterBody, "bask")} hyperRank={DrogozCards.GetRank(characterBody, "hyper_boost")}");
            nextShotTime = FirstShotDelay;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!isAuthority)
                return;
            if (!skillLocator || !skillLocator.primary)
            {
                outer.SetNextStateToMain();
                return;
            }

            int ammo = mode ? mode.TotalAmmo(skillLocator.primary) : skillLocator.primary.stock;
            if (ammo <= 0)
            {
                if (DrogozCards.GetRank(characterBody, "hot_swap") <= 0)
                {
                    outer.SetNextStateToMain();
                    return;
                }
                if (!waitingForRefund)
                {
                    waitingForRefund = true;
                    refundDeadline = fixedAge + AmmoRefundGrace;
                }
                if (mode && mode.HasPendingRockets && fixedAge < refundDeadline)
                    return;
                Log.Debug("Abilities", $"Salvo ended body={characterBody.name} primaryStock={skillLocator.primary.stock} bonusAmmo={(mode ? mode.CardAmmo : 0)} pending={(mode ? mode.PendingRocketCount : 0)} refundUsed={(mode ? mode.CardRefundUsed : 0f):0.00}");
                outer.SetNextStateToMain();
                return;
            }

            waitingForRefund = false;
            if (fixedAge < nextShotTime)
                return;

            Log.Debug("Abilities", $"Salvo fired body={characterBody.name} shot={shotIndex + 1} totalAmmo={ammo} primaryStock={skillLocator.primary.stock} bonusAmmo={(mode ? mode.CardAmmo : 0)} pending={(mode ? mode.PendingRocketCount : 0)}");
            FireRocket(ammo);
            if (skillLocator.primary.stock > 0)
                skillLocator.primary.stock--;
            else if (mode)
                mode.ConsumeCardAmmo();
            nextShotTime = fixedAge + Mathf.Max(0.02f, DrogozConfig.SalvoShotInterval.Value);
        }

        void FireRocket(int remaining)
        {
            Ray aim = GetAimRay();
            string animationState = remaining <= 1 ? "SalvoLast" :
                (shotIndex % 2 == 0 ? "Salvo" : "SalvoAlt");
            PlayCrossfade("Gesture, Override", animationState, 0.05f);
            shotIndex++;
            DrogozProjectileAim.GetMuzzleAim(gameObject, aim, out Vector3 origin, out Vector3 direction);
            DrogozSounds.PlayRocketShoot(origin);
            DamageTypeCombo damageType = new DamageTypeCombo(DamageType.Generic,
                DamageTypeExtended.Generic, DamageSource.Primary);
            DamageAPI.AddModdedDamageType(ref damageType, DrogozDamageTypes.SalvoRocket);
            if (remaining <= 1)
                DamageAPI.AddModdedDamageType(ref damageType, DrogozDamageTypes.SalvoLastRocket);
            DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
            if (misc && misc.HasFusillade && skillLocator && skillLocator.primary)
            {
                int maxStock = Mathf.Max(1, skillLocator.primary.maxStock);
                if (skillLocator.primary.stock <= Mathf.CeilToInt(maxStock * 0.5f))
                    DamageAPI.AddModdedDamageType(ref damageType, DrogozDamageTypes.FusilladeLifesteal);
            }
            float salvoDamage = Mathf.Max(0f, DrogozConfig.SalvoDamage.Value);
            if (mode && mode.EnhancedDamageBoost)
                salvoDamage = Mathf.Max(salvoDamage, 4.0f);
            ProjectileManager.instance.FireProjectile(
                Projectiles.SalvoRocketPrefab,
                origin,
                Util.QuaternionSafeLookRotation(direction),
                gameObject,
                damageStat * salvoDamage,
                Mathf.Max(0f, DrogozConfig.RocketForce.Value),
                RollCrit(),
                DamageColorIndex.Default,
                null,
                -1f,
                damageType);
            if (mode)
                mode.RegisterRocket();
        }

        public override void OnExit()
        {
            base.OnExit();
            if (mode)
                mode.End();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
