using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class Salvo : BaseSkillState
    {
        bool canArm;
        bool began;
        float armDuration;
        int? armedAmmo;
        DrogozSalvoModeComponent mode;

        public override void OnEnter()
        {
            base.OnEnter();
            PlayAnimation("FullBody, Override", "SalvoArm");
            StartAimMode(GetAimRay(), 1f);
            DrogozSounds.PlaySalvoArm(characterBody ? characterBody.corePosition : transform.position);

            if (!isAuthority)
                return;

            GenericSkill primary = skillLocator ? skillLocator.primary : null;
            DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
            bool reignOfTerror = misc && misc.HasReignOfTerror;
            armDuration = reignOfTerror ? 0.15f : 1f;
            if (!primary)
                return;
            if (!reignOfTerror && primary.stock <= 0)
            {
                if (activatorSkillSlot)
                    activatorSkillSlot.AddOneStock();
                return;
            }

            mode = GetComponent<DrogozSalvoModeComponent>();
            if (!mode)
                mode = gameObject.AddComponent<DrogozSalvoModeComponent>();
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
            if (!isAuthority || fixedAge < armDuration)
                return;

            BeginSalvo();
            outer.SetNextStateToMain();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
