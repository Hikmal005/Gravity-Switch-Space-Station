using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GravitySwitch.UI
{
    /// <summary>
    /// Provides subtle cinematic spacecraft parallax and zero-G drift animation
    /// on the Main Menu background, planet, astronaut, and right-side viewport HUD elements.
    /// </summary>
    public class MenuParallaxController : MonoBehaviour
    {
        [Header("World Space Parallax Targets")]
        [SerializeField] private Transform starfieldTransform;
        [SerializeField] private Transform planetTransform;
        [SerializeField] private Transform windowFrameTransform;
        [SerializeField] private Transform astronautTransform;

        [Header("UI Viewport Targets")]
        [SerializeField] private RectTransform viewportReticleRect;

        [Header("Parallax Intensity")]
        [SerializeField] private float mouseParallaxStrength = 0.45f;
        [SerializeField] private float smoothSpeed = 4.5f;

        private Vector3 starBasePos;
        private Vector3 planetBasePos;
        private Vector3 windowBasePos;
        private Vector3 astroBasePos;
        private Vector2 reticleBasePos;
        private Vector2 smoothedMouseOffset;

        private void Start()
        {
            if (starfieldTransform == null)
            {
                GameObject go = GameObject.Find("Menu_Background");
                if (go != null) starfieldTransform = go.transform;
            }
            if (planetTransform == null)
            {
                GameObject go = GameObject.Find("Menu_Planet");
                if (go != null) planetTransform = go.transform;
            }
            if (windowFrameTransform == null)
            {
                GameObject go = GameObject.Find("Menu_Window_Frame");
                if (go != null) windowFrameTransform = go.transform;
            }
            if (astronautTransform == null)
            {
                GameObject go = GameObject.Find("Menu_Astronaut_ZeroG");
                if (go != null) astronautTransform = go.transform;
            }

            if (starfieldTransform != null) starBasePos = starfieldTransform.position;
            if (planetTransform != null) planetBasePos = planetTransform.position;
            if (windowFrameTransform != null) windowBasePos = windowFrameTransform.position;
            if (astronautTransform != null) astroBasePos = astronautTransform.position;
            if (viewportReticleRect != null) reticleBasePos = viewportReticleRect.anchoredPosition;
        }

        private void Update()
        {
            Vector2 mouseNorm = GetNormalizedMousePosition();
            smoothedMouseOffset = Vector2.Lerp(smoothedMouseOffset, mouseNorm, Time.unscaledDeltaTime * smoothSpeed);

            float t = Time.unscaledTime;

            if (starfieldTransform != null)
            {
                Vector3 offset = new Vector3(-smoothedMouseOffset.x * 0.15f, -smoothedMouseOffset.y * 0.15f, 0f);
                starfieldTransform.position = starBasePos + offset;
            }

            if (planetTransform != null)
            {
                float driftY = Mathf.Sin(t * 0.4f) * 0.08f;
                Vector3 offset = new Vector3(-smoothedMouseOffset.x * mouseParallaxStrength * 0.45f, -smoothedMouseOffset.y * mouseParallaxStrength * 0.45f + driftY, 0f);
                planetTransform.position = planetBasePos + offset;
            }

            if (windowFrameTransform != null)
            {
                Vector3 offset = new Vector3(smoothedMouseOffset.x * mouseParallaxStrength * 0.25f, smoothedMouseOffset.y * mouseParallaxStrength * 0.25f, 0f);
                windowFrameTransform.position = windowBasePos + offset;
            }

            if (astronautTransform != null)
            {
                float bobY = Mathf.Sin(t * 1.15f) * 0.22f;
                float bobX = Mathf.Cos(t * 0.7f) * 0.12f;
                float rotZ = -16f + Mathf.Sin(t * 0.85f) * 6f;
                Vector3 offset = new Vector3(bobX + smoothedMouseOffset.x * mouseParallaxStrength * 0.7f, bobY + smoothedMouseOffset.y * mouseParallaxStrength * 0.7f, 0f);
                astronautTransform.position = astroBasePos + offset;
                astronautTransform.rotation = Quaternion.Euler(0f, 0f, rotZ);
            }

            if (viewportReticleRect != null)
            {
                viewportReticleRect.anchoredPosition = reticleBasePos + smoothedMouseOffset * 18f;
                viewportReticleRect.localRotation = Quaternion.Euler(0f, 0f, t * 4f);
            }
        }

        private Vector2 GetNormalizedMousePosition()
        {
            Vector2 mousePos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                mousePos = Mouse.current.position.ReadValue();
            }
#else
            mousePos = Input.mousePosition;
#endif
            float nx = (Screen.width > 0) ? Mathf.Clamp((mousePos.x / Screen.width) * 2f - 1f, -1f, 1f) : 0f;
            float ny = (Screen.height > 0) ? Mathf.Clamp((mousePos.y / Screen.height) * 2f - 1f, -1f, 1f) : 0f;
            return new Vector2(nx, ny);
        }
    }
}

