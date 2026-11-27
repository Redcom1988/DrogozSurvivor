using DrogozSurvivor.Components;
using DrogozSurvivor.Modules;
using EntityStates;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.SkillStates
{
    public class Salvo : BaseSkillState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            PlayAnimation("FullBody, Override", "SalvoArm");
            StartAimMode(GetAimRay(), 1f);
            DrogozSounds.Play(DrogozSounds.SalvoArm,
                characterBody ? characterBody.corePosition : transform.position);

            if (!isAuthority)
                return;

            GenericSkill primary = skillLocator ? skillLocator.primary : null;
            DrogozMiscComponent misc = GetComponent<DrogozMiscComponent>();
            bool reignOfTerror = misc && misc.HasReignOfTerror;
            if (!primary)
                return;
            if (!reignOfTerror && primary.stock <= 0)
            {
                if (activatorSkillSlot)
                    activatorSkillSlot.AddOneStock();
                return;
            }

            DrogozSalvoModeComponent mode = GetComponent<DrogozSalvoModeComponent>();
            if (!mode)
                mode = gameObject.AddComponent<DrogozSalvoModeComponent>();
            int? armedAmmo = reignOfTerror ? (int?)null : primary.stock;
            mode.Begin(characterBody, armedAmmo);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (isAuthority && fixedAge >= 0.15f)
                outer.SetNextStateToMain();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
