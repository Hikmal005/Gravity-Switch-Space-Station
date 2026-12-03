using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GravitySwitch.VFX
{
    /// <summary>
    /// Smoothly pulses Light2D intensity to create dynamic sci-fi glow.
    /// Used on lasers, reactor cores, and interactive terminals.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public class LightPulse2D : MonoBehaviour
    {
        [Header("Pulse Settings")]
        [SerializeField] private float minIntensity = 0.6f;
        [SerializeField] private float maxIntensity = 1.2f;
        [SerializeField] private float pulseSpeed = 2.5f;

        private Light2D targetLight;
        private float seed;

        private void Awake()
        {
            targetLight = GetComponent<Light2D>();
            seed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            if (targetLight == null) return;
            float t = (Mathf.Sin((Time.time + seed) * pulseSpeed) + 1f) * 0.5f;
            targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
        }
    }
}

