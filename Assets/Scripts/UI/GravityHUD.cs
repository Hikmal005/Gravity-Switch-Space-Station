using UnityEngine;
using UnityEngine.UI;
using GravitySwitch.Player;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Displays real-time 360-degree and radial gravity orientation telemetry in the HUD.
    /// Features glowing directional feedback, arrow indicators (DOWN ↓, UP ↑, LEFT ←, RIGHT →, RADIAL ◉),
    /// and recharge progress.
    /// </summary>
    public class GravityHUD : MonoBehaviour
    {
        [Header("UI Labels")]
        [SerializeField] private Text gravityDirectionLabel;
        [SerializeField] private Text cooldownLabel;
        [SerializeField] private Image directionIndicatorIcon;

        [Header("Colors (Modern Industrial Sci-Fi)")]
        [SerializeField] private Color32 colorDown = new Color32(0x65, 0xC7, 0xD8, 0xFF);    // Primary Cyan
        [SerializeField] private Color32 colorUp = new Color32(0xD9, 0xB4, 0x77, 0xFF);      // Muted Amber
        [SerializeField] private Color32 colorLeft = new Color32(0x9B, 0xAA, 0xB8, 0xFF);    // Neutral Slate
        [SerializeField] private Color32 colorRight = new Color32(0x9B, 0xAA, 0xB8, 0xFF);   // Neutral Slate
        [SerializeField] private Color32 colorRadial = new Color32(0x65, 0xC7, 0xD8, 0xFF);  // Cyan

        private GravityController360 gravityController;
        private CardinalGravity lastCardinal = CardinalGravity.Down;

        private void Start()
        {
            LocateController();
            UpdateDisplay(true);
        }

        private void LocateController()
        {
            if (gravityController == null)
            {
                gravityController = FindFirstObjectByType<GravityController360>();
            }
        }

        private void Update()
        {
            if (gravityController == null)
            {
                LocateController();
                if (gravityController == null) return;
            }

            CardinalGravity current = gravityController.CardinalDirection;
            if (current != lastCardinal)
            {
                lastCardinal = current;
                UpdateDisplay(true);
            }
            else
            {
                UpdateCooldownDisplay();
            }
        }

        public void UpdateDisplay(bool pulseEffect = false)
        {
            if (gravityController == null) return;

            string textFormatted;
            Color32 tint;

            if (gravityController.IsRadialActive)
            {
                textFormatted = "Gravity: Radial ◉";
                tint = colorRadial;
            }
            else
            {
                switch (gravityController.CardinalDirection)
                {
                    case CardinalGravity.Up:
                        textFormatted = "Gravity: Inverted ↑";
                        tint = colorUp;
                        break;
                    case CardinalGravity.Left:
                        textFormatted = "Gravity: Left ←";
                        tint = colorLeft;
                        break;
                    case CardinalGravity.Right:
                        textFormatted = "Gravity: Right →";
                        tint = colorRight;
                        break;
                    case CardinalGravity.Down:
                    default:
                        textFormatted = "Gravity: Normal ↓";
                        tint = colorDown;
                        break;
                }
            }

            if (gravityDirectionLabel != null)
            {
                gravityDirectionLabel.text = textFormatted;
            }

            if (directionIndicatorIcon != null)
            {
                directionIndicatorIcon.color = tint;
                float angle = gravityController.VisualAngle;
                directionIndicatorIcon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -angle);
            }

            UpdateCooldownDisplay();
        }

        private void UpdateCooldownDisplay()
        {
            if (cooldownLabel == null || gravityController == null) return;

            if (gravityController.CanSwitch)
            {
                cooldownLabel.text = "Ready • [SPACE] Invert";
                cooldownLabel.color = new Color32(0x79, 0xB6, 0x9A, 0xFF); // Success Green
            }
            else
            {
                cooldownLabel.text = $"Recharging {gravityController.CooldownRemaining:F1}s";
                cooldownLabel.color = new Color32(0x9B, 0xAA, 0xB8, 0xFF); // Secondary Text
            }
        }
    }
}

