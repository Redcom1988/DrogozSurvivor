using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozExplosionFlash : MonoBehaviour
    {
        public float duration = 0.45f;
        public float maxScale = 3f;
        public bool billboard = true;
        public Color color = Color.white;

        MeshRenderer renderer;
        Material material;
        Color baseColor;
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
                    baseColor = material.color;
                    if (color != Color.white)
                    {
                        baseColor.r *= color.r;
                        baseColor.g *= color.g;
                        baseColor.b *= color.b;
                    }
                    baseAlpha = baseColor.a;
                    hasEmission = material.HasProperty("_EmissionColor");
                    if (hasEmission)
                    {
                        baseEmission = material.GetColor("_EmissionColor");
                        if (color != Color.white)
                        {
                            baseEmission.r *= color.r;
                            baseEmission.g *= color.g;
                            baseEmission.b *= color.b;
                        }
                    }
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
                Color c = baseColor;
                c.a = baseAlpha * (1f - t);
                material.color = c;
                if (hasEmission)
                {
                    Color emission = baseEmission;
                    emission.a = baseEmission.a * (1f - t);
                    material.SetColor("_EmissionColor", emission);
                }
            }

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
