using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozFireSpitVisual : MonoBehaviour
    {
        public float pulseSpeed = 7f;
        public float pulseAmount = 0.09f;
        public float rotationSpeed = 95f;

        Vector3 baseScale;
        float phase;

        void Awake()
        {
            baseScale = transform.localScale;
            phase = Random.value * Mathf.PI * 2f;
        }

        void Update()
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed + phase) * pulseAmount;
            transform.localScale = baseScale * pulse;
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
            transform.Rotate(Vector3.right, rotationSpeed * 0.23f * Time.deltaTime, Space.Self);
        }
    }
}
