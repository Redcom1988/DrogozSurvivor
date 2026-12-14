using System;
using System.Reflection;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    // Vanilla CharacterModel can call SceneCamera pre-render with hurtBoxInfos
    // whose stored Transform is destroyed on death. Disable it and clear hurtBoxInfos.
    public class DrogozCharacterModelGuard : MonoBehaviour
    {
        CharacterModel characterModel;

        void Awake()
        {
            characterModel = GetComponent<CharacterModel>();
        }

        void LateUpdate()
        {
            if (!characterModel)
                return;

            CharacterBody body = characterModel.body;
            if (body && body.healthComponent && !body.healthComponent.alive)
                Silence();
        }

        void OnDisable()
        {
            Silence();
        }

        void OnDestroy()
        {
            Silence();
        }

        void Silence()
        {
            if (!characterModel)
                return;

            characterModel.enabled = false;

            try
            {
                FieldInfo field = typeof(CharacterModel).GetField(
                    "hurtBoxInfos", BindingFlags.NonPublic | BindingFlags.Instance);
                Array current = field?.GetValue(characterModel) as Array;
                if (field != null && current != null)
                    field.SetValue(characterModel, Array.CreateInstance(current.GetType().GetElementType(), 0));
            }
            catch
            {
                // Best-effort cleanup; disabling CharacterModel should already unsubscribe.
            }

            DrogozAnimationLayerController layerController = GetComponent<DrogozAnimationLayerController>();
            if (layerController)
                layerController.enabled = false;

            Animator animator = GetComponentInChildren<Animator>(true);
            if (animator)
            {
                animator.SetLayerWeight(0, 1f);
                for (int i = 1; i < animator.layerCount; i++)
                    animator.SetLayerWeight(i, 0f);
            }
        }
    }
}
