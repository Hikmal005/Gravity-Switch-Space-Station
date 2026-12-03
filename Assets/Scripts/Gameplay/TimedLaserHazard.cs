using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Periodic Timed Laser hazard that cycles between active (lethal beam), telegraph warning, and inactive (safe passage).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TimedLaserHazard : MonoBehaviour
    {
        [SerializeField] private float activeDuration = 1.8f;
        [SerializeField] private float inactiveDuration = 1.6f;
        [SerializeField] private float phaseOffset = 0f;

        private Collider2D beamCollider;
        private SpriteRenderer beamRenderer;
        private HazardController hazardController;
        private bool isBeamActive = true;

        public bool IsBeamActive => isBeamActive;

        private void Awake()
        {
            beamCollider = GetComponent<Collider2D>();
            beamRenderer = GetComponent<SpriteRenderer>();
            hazardController = GetComponent<HazardController>();
        }

        public void ConfigureTiming(float onTime, float offTime, float offset = 0f)
        {
            activeDuration = Mathf.Max(0.4f, onTime);
            inactiveDuration = Mathf.Max(0.4f, offTime);
            phaseOffset = offset;
        }

        private void Update()
        {
            float cycle = activeDuration + inactiveDuration;
            float t = (Time.time + phaseOffset) % cycle;
            SetBeamState(t < activeDuration);
        }

        public void SetBeamState(bool active)
        {
            if (beamCollider == null) beamCollider = GetComponent<Collider2D>();
            if (beamRenderer == null) beamRenderer = GetComponent<SpriteRenderer>();
            if (hazardController == null) hazardController = GetComponent<HazardController>();

            isBeamActive = active;
            if (beamCollider != null) beamCollider.enabled = active;
            if (hazardController != null) hazardController.enabled = active;
            if (beamRenderer != null)
            {
                Color c = beamRenderer.color;
                c.a = active ? 1.0f : 0.18f;
                beamRenderer.color = c;
            }
        }
    }
}
