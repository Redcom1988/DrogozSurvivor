using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozExplosionFlash : MonoBehaviour
    {
        public float duration = 0.45f;
        public float maxScale = 8f;

        MeshRenderer renderer;
        Material material;
        float age;

        void Awake()
        {
            renderer = GetComponent<MeshRenderer>();
            if (renderer)
                material = renderer.material;
        }

        void Update()
        {
            age += Time.deltaTime;
            float t = duration <= 0f ? 1f : Mathf.Clamp01(age / duration);
            float scale = Mathf.Lerp(0.4f, maxScale, 1f - (1f - t) * (1f - t));
            transform.localScale = Vector3.one * scale;

            if (material)
            {
                Color color = material.color;
                color.a = 1f - t;
                material.color = color;
                Color emission = material.GetColor("_EmissionColor");
                emission.a = 1f - t;
                material.SetColor("_EmissionColor", emission);
            }

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
