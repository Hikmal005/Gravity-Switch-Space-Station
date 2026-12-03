using UnityEngine;
using UnityEngine.UI;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// In-world holographic terminal displaying tutorial instructions and station telemetry.
    /// Provides readable environmental guidance for movement, jumping, and gravity switching.
    /// </summary>
    public class TutorialSign : MonoBehaviour
    {
        [Header("Display Settings")]
        [SerializeField] private string title = "INSTRUCTION";
        [TextArea(2, 4)]
        [SerializeField] private string message = "[A / D] Move Astronaut";
        [SerializeField] private Color32 titleColor = new Color32(0x37, 0xD9, 0xFF, 0xFF); // Cyan
        [SerializeField] private Color32 messageColor = new Color32(0xDC, 0xE8, 0xF2, 0xFF); // Pale White

        [Header("Components")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text messageText;
        [SerializeField] private SpriteRenderer displayRenderer;

        public void Setup(string signTitle, string signMessage)
        {
            title = signTitle;
            message = signMessage;
            UpdateDisplay();
        }

        private void OnEnable()
        {
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (titleText != null)
            {
                titleText.text = title;
                titleText.color = titleColor;
            }

            if (messageText != null)
            {
                messageText.text = message;
                messageText.color = messageColor;
            }
        }
    }
}

