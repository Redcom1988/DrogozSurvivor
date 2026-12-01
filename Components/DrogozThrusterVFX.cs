using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozThrusterVFX : MonoBehaviour
    {
        static readonly string[] EmitterNames =
        {
            "l_wingfx_01_bn", "l_wingfx_02_bn", "l_wingfx_03_bn",
            "r_wingfx_01_bn", "r_wingfx_02_bn", "r_wingfx_03_bn"
        };

        public GameObject effectPrefab;

        CharacterBody body;
        DrogozBooster booster;
        DrogozDragonPunchComponent dragonPunch;
        GameObject[] effects;
        ParticleSystem[][] particles;
        bool active;
        bool stopping;

        void Start()
        {
            body = GetComponent<CharacterBody>();
            booster = GetComponent<DrogozBooster>();
            dragonPunch = GetComponent<DrogozDragonPunchComponent>();
            if (!body || !booster || !effectPrefab || !body.modelLocator || !body.modelLocator.modelTransform)
                return;

            ChildLocator locator = body.modelLocator.modelTransform.GetComponent<ChildLocator>();
            if (!locator)
                return;

            effects = new GameObject[EmitterNames.Length];
            particles = new ParticleSystem[EmitterNames.Length][];
            for (int i = 0; i < EmitterNames.Length; i++)
            {
                Transform emitter = locator.FindChild(EmitterNames[i]);
                if (!emitter)
                    continue;

                GameObject effect = Instantiate(effectPrefab, emitter, false);
                effect.name = "DrogozThrusterFX";
                effect.transform.localPosition = Vector3.zero;
                effect.transform.localRotation = Quaternion.identity;

                // The character model uses a 0.02 final scale. Cancel the bone
                // scale so the particle sizes stay in normal world units.
                float boneScale = Mathf.Max(0.0001f, emitter.lossyScale.y);
                effect.transform.localScale = Vector3.one / boneScale;
                effect.SetActive(false);

                effects[i] = effect;
                particles[i] = effect.GetComponentsInChildren<ParticleSystem>(true);
            }
        }

        void Update()
        {
            if (!body || !booster || effects == null)
                return;

            bool shouldPlay = body.healthComponent && body.healthComponent.alive &&
                (booster.IsBoosting || booster.IsThrustActive || (dragonPunch && dragonPunch.IsActive));
            if (shouldPlay)
            {
                if (!active || stopping)
                    StartEffects();
                return;
            }

            if (active)
                StopEffects();
            if (stopping)
                FinishFadeWhenDone();
        }

        void StartEffects()
        {
            active = true;
            stopping = false;
            for (int i = 0; i < effects.Length; i++)
            {
                if (!effects[i])
                    continue;
                effects[i].SetActive(true);
                if (particles[i] == null)
                    continue;
                for (int j = 0; j < particles[i].Length; j++)
                {
                    if (particles[i][j])
                        particles[i][j].Play();
                }
            }
        }

        void StopEffects()
        {
            active = false;
            stopping = true;
            for (int i = 0; i < effects.Length; i++)
            {
                if (!effects[i] || particles[i] == null)
                    continue;
                for (int j = 0; j < particles[i].Length; j++)
                {
                    if (particles[i][j])
                        particles[i][j].Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }
            }
        }

        void FinishFadeWhenDone()
        {
            bool anyAlive = false;
            for (int i = 0; i < effects.Length; i++)
            {
                if (!effects[i] || particles[i] == null)
                    continue;
                for (int j = 0; j < particles[i].Length; j++)
                {
                    if (particles[i][j] && particles[i][j].IsAlive(true))
                    {
                        anyAlive = true;
                        break;
                    }
                }
                if (anyAlive)
                    break;
            }

            if (anyAlive)
                return;
            for (int i = 0; i < effects.Length; i++)
            {
                if (effects[i])
                    effects[i].SetActive(false);
            }
            stopping = false;
        }

        void OnDisable()
        {
            active = false;
            stopping = false;
            if (effects == null)
                return;
            for (int i = 0; i < effects.Length; i++)
            {
                if (effects[i])
                    effects[i].SetActive(false);
            }
        }
    }
}
