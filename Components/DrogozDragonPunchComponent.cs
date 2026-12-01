using DrogozSurvivor.Modules;
using RoR2;
using RoR2.Skills;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozDragonPunchComponent : MonoBehaviour
    {
        public SkillDef specialCancelSkillDef;
        public bool IsActive { get; private set; }
        public bool IsFlying { get; private set; }
        bool cancelRequested;
        CharacterBody body;
        TemporaryOverlayInstance ironcladOverlay;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
        }

        void LateUpdate()
        {
            bool shouldShow = body && Modules.DrogozIronclad.buffDef &&
                body.HasBuff(Modules.DrogozIronclad.buffDef.buffIndex);
            if (shouldShow)
                EnsureOverlay();
            else
                RemoveOverlay();
        }

        internal void SetActive(bool value)
        {
            IsActive = value;
            if (!value)
            {
                IsFlying = false;
                cancelRequested = false;
            }
        }

        internal void SetFlying(bool value)
        {
            IsFlying = value;
            if (!value)
                cancelRequested = false;
        }

        internal void RequestCancel()
        {
            if (IsActive)
                cancelRequested = true;
        }

        internal bool ConsumeCancel()
        {
            bool value = cancelRequested;
            cancelRequested = false;
            return value;
        }

        void EnsureOverlay()
        {
            if (ironcladOverlay != null)
                return;
            ModelLocator modelLocator = body ? body.modelLocator : null;
            CharacterModel characterModel = modelLocator && modelLocator.modelTransform
                ? modelLocator.modelTransform.GetComponent<CharacterModel>()
                : null;
            if (!characterModel || !CharacterModel.energyShieldMaterial)
                return;

            ironcladOverlay = TemporaryOverlayManager.AddOverlay(modelLocator.modelTransform.gameObject);
            ironcladOverlay.duration = float.PositiveInfinity;
            ironcladOverlay.destroyComponentOnEnd = true;
            ironcladOverlay.originalMaterial = CharacterModel.energyShieldMaterial;
            ironcladOverlay.inspectorCharacterModel = characterModel;
            ironcladOverlay.alphaCurve = AnimationCurve.Constant(0f, 1f, 1f);
            ironcladOverlay.animateShaderAlpha = true;
            ironcladOverlay.transmit = false;
            ironcladOverlay.Start();

            if (ironcladOverlay.materialInstance)
            {
                Color gold = new Color(1f, 0.8f, 0.2f, 1f);
                if (ironcladOverlay.materialInstance.HasProperty("_Color"))
                    ironcladOverlay.materialInstance.SetColor("_Color", gold);
                if (ironcladOverlay.materialInstance.HasProperty("_TintColor"))
                    ironcladOverlay.materialInstance.SetColor("_TintColor", gold);
                if (ironcladOverlay.materialInstance.HasProperty("_EmissionColor"))
                    ironcladOverlay.materialInstance.SetColor("_EmissionColor", gold);
            }
        }

        void RemoveOverlay()
        {
            if (ironcladOverlay == null)
                return;
            ironcladOverlay.Destroy();
            ironcladOverlay = null;
        }

        void OnDisable()
        {
            RemoveOverlay();
        }
    }
}
