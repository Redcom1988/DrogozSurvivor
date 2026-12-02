using DrogozSurvivor.Survivors.Drogoz;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public static class DrogozModelRestorer
    {
        static bool hooked;

        public static void Init()
        {
            if (hooked)
                return;
            hooked = true;
            CharacterBody.onBodyAwakeGlobal += OnBodyAwake;
        }

        static void OnBodyAwake(CharacterBody body)
        {
            try
            {
                if (!body || body.bodyIndex != BodyCatalog.FindBodyIndex(Survivors.Drogoz.DrogozSurvivor.BodyName))
                    return;
                Restore(body);
            }
            catch
            {
                // Never break CharacterBody.Awake; downstream systems need the body registered.
            }
        }

        public static void Restore(CharacterBody body)
        {
            if (!body)
                return;

            ModelLocator modelLocator = body.modelLocator;
            Transform model = modelLocator ? modelLocator.modelTransform : null;
            if (model)
            {
                CharacterModel characterModel = model.GetComponent<CharacterModel>();
                if (characterModel)
                {
                    characterModel.enabled = true;
                    characterModel.invisibilityCount = 0;
                }

                Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < renderers.Length; i++)
                    renderers[i].enabled = true;

                Animator animator = model.GetComponent<Animator>();
                if (animator)
                    animator.enabled = true;
            }

            Transform hurtbox = body.gameObject.transform.Find("MainHurtbox");
            if (hurtbox)
            {
                hurtbox.gameObject.SetActive(true);
                HurtBox hurtBox = hurtbox.GetComponent<HurtBox>();
                if (hurtBox)
                    hurtBox.enabled = true;
            }
        }
    }
}
