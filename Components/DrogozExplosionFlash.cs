using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozExplosionFlash : MonoBehaviour
    {
        public float duration = 0.45f;
        public float maxScale = 3f;
        public bool billboard = true;

        MeshRenderer renderer;
        Material material;
        Color baseEmission;
        bool hasEmission;
        float baseAlpha;
        float age;

        void Awake()
        {
            renderer = GetComponent<MeshRenderer>();
            if (renderer)
            {
                material = renderer.material;
                if (material)
                {
                    baseAlpha = material.color.a;
                    hasEmission = material.HasProperty("_EmissionColor");
                    if (hasEmission)
                        baseEmission = material.GetColor("_EmissionColor");
                }
            }
        }

        void Update()
        {
            if (billboard)
            {
                Camera camera = Camera.current ? Camera.current : Camera.main;
                if (camera)
                    transform.rotation = camera.transform.rotation;
            }

            age += Time.deltaTime;
            float t = duration <= 0f ? 1f : Mathf.Clamp01(age / duration);
            float scale = Mathf.Lerp(0.4f, maxScale, 1f - (1f - t) * (1f - t));
            transform.localScale = Vector3.one * scale;

            if (material)
            {
                Color color = material.color;
                color.a = baseAlpha * (1f - t);
                material.color = color;
                if (hasEmission)
                {
                    Color emission = material.GetColor("_EmissionColor");
                    emission.a = baseEmission.a * (1f - t);
                    material.SetColor("_EmissionColor", emission);
                }
            }

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
