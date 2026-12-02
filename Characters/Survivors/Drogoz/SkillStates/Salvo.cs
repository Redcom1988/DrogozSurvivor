using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class Salvo : BaseSkillState
    {
        // SubSkillsDisplay reads this to link the Salvo Barrage transformation to the Salvo special.
        public static SkillDef barrageSkillDef;

        bool canArm;
        bool began;
        float armDuration;
        int? armedAmmo;
        DrogozSalvoModeComponent mode;

        public override void OnEnter()
        {
            base.OnEnter();
            PlayCrossfade("FullBody, Override", "SalvoArm", 0.10f);
            StartAimMode(GetAimRay(), 1f);
            DrogozSounds.PlaySalvoArm(characterBody ? characterBody.corePosition : transform.position);

            DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
            bool reignOfTerror = misc && misc.HasReignOfTerror;
            armDuration = reignOfTerror ? 0.15f : 1f;
            DrogozMagazineRechargeComponent reload = GetComponent<DrogozMagazineRechargeComponent>();
            if (reload)
                reload.InterruptReload(armDuration);
            mode = GetComponent<DrogozSalvoModeComponent>();
            if (!mode)
                mode = gameObject.AddComponent<DrogozSalvoModeComponent>();
            GenericSkill special = skillLocator ? skillLocator.special : null;
            if (special && special.skillDef && special.skillDef.skillName == "DrogozSalvo")
                mode.DeferCooldown(special);
            if (!isAuthority)
                return;

            GenericSkill primary = skillLocator ? skillLocator.primary : null;
            if (!primary)
            {
                mode.StartCooldown();
                return;
            }
            if (!reignOfTerror && primary.stock <= 0)
            {
                if (activatorSkillSlot)
                    activatorSkillSlot.AddOneStock();
                mode.StartCooldown();
                return;
            }

            armedAmmo = reignOfTerror ? (int?)null : primary.stock;
            canArm = true;
            if (reignOfTerror)
                BeginSalvo();
        }

        void BeginSalvo()
        {
            if (began || !canArm || !mode)
                return;
            began = mode.Begin(characterBody, armedAmmo);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge < armDuration)
                return;

            if (!isAuthority)
                return;

            BeginSalvo();
            outer.SetNextStateToMain();
        }

        public override void OnExit()
        {
            base.OnExit();
            if (!isAuthority || began || !canArm || !mode)
                return;
            mode.StartCooldown();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return fixedAge >= 0.15f ? InterruptPriority.Skill : InterruptPriority.PrioritySkill;
        }
    }
}
