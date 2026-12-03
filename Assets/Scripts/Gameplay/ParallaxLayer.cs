using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Creates smooth parallax scrolling for background and machinery layers
    /// based on Main Camera displacement.
    /// </summary>
    public class ParallaxLayer : MonoBehaviour
    {
        [Header("Parallax Rates")]
        [Tooltip("Horizontal movement relative to camera. 0 = static with camera, 1 = static in world.")]
        [SerializeField] private float parallaxFactorX = 0.2f;

        [Tooltip("Vertical movement relative to camera.")]
        [SerializeField] private float parallaxFactorY = 0.05f;

        private Transform cameraTransform;
        private Vector3 lastCameraPos;

        private void Start()
        {
            if (Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
                lastCameraPos = cameraTransform.position;
            }
        }

        private void LateUpdate()
        {
            if (cameraTransform == null)
            {
                if (Camera.main != null)
                {
                    cameraTransform = Camera.main.transform;
                    lastCameraPos = cameraTransform.position;
                }
                return;
            }

            Vector3 delta = cameraTransform.position - lastCameraPos;
            transform.position += new Vector3(delta.x * (1f - parallaxFactorX), delta.y * (1f - parallaxFactorY), 0f);
            lastCameraPos = cameraTransform.position;
        }
    }
}

