using UnityEngine;

namespace GravitySwitch.VFX
{
    /// <summary>
    /// Implements subtle orbital rotation and drift for background celestial bodies (e.g. gas giant planet).
    /// Creates an immersive living space environment outside the station window.
    /// </summary>
    public class PlanetOrbitFloat : MonoBehaviour
    {
        [Header("Drift Tuning")]
        [SerializeField] private float rotationSpeed = 0.5f;
        [SerializeField] private float bobSpeed = 0.4f;
        [SerializeField] private float bobAmount = 0.15f;

        private Vector3 initialPosition;

        private void Start()
        {
            initialPosition = transform.position;
        }

        private void Update()
        {
            // Subtle slow continuous rotation
            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

            // Subtle vertical floating bob
            float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            transform.position = initialPosition + new Vector3(0f, yOffset, 0f);
        }
    }
}
