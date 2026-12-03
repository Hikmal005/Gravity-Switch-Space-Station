using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GravitySwitch.VFX
{
    /// <summary>
    /// Creates atmospheric sci-fi strobe and irregular flicker on red emergency lights.
    /// Used in damaged station sections and hazard areas.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public class EmergencyLightFlicker : MonoBehaviour
    {
        [Header("Strobe Tuning")]
        [SerializeField] private float baseIntensity = 1.0f;
        [SerializeField] private float flashIntensity = 2.0f;
        [SerializeField] private float strobeRate = 1.5f;
        [Range(0f, 1f)] [SerializeField] private float flickerChance = 0.15f;

        private Light2D targetLight;
        private float timer;

        private void Awake()
        {
            targetLight = GetComponent<Light2D>();
        }

        private void Update()
        {
            if (targetLight == null) return;

            timer += Time.deltaTime * strobeRate;
            float pulse = Mathf.Pow(Mathf.Sin(timer * Mathf.PI), 4f); // Sharp periodic beacon flash

            if (Random.value < flickerChance)
            {
                pulse *= Random.Range(0.2f, 0.8f); // Irregular glitch drop
            }

            targetLight.intensity = Mathf.Lerp(baseIntensity * 0.2f, flashIntensity, pulse);
        }
    }
}

