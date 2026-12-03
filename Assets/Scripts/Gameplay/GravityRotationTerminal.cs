#pragma warning disable CS0067, CS0414
using System;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Interactive console inside the rotating chamber.
    /// When triggered by the player pressing [F], causes the entire chamber to rotate by a designated angle.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class GravityRotationTerminal : MonoBehaviour
    {
        [Header("Chamber Binding")]
        [Tooltip("The RotatingRoomController to invoke. If null, locates the controller in the scene.")]
        [SerializeField] private RotatingRoomController roomController;

        [Header("Rotation Settings")]
        [Tooltip("Angle delta in degrees to rotate the chamber (+90 for CW, -90 for CCW, 180 for flip).")]
        [SerializeField] private float rotationAngle = 90f;

        [Tooltip("Human-readable title for this terminal.")]
        [SerializeField] private string terminalTitle = "ALIGNMENT TERMINAL";

        [Tooltip("Interaction prompt displayed to the player.")]
        [SerializeField] private string promptMessage = "[F] ROTATE CHAMBER 90° CW";

        [Tooltip("If true, can only be activated once.")]
        [SerializeField] private bool isOneShot = false;

        [Tooltip("Cooldown in seconds between repeated activations.")]
        [SerializeField] private float activationCooldown = 1.2f;

        [Header("Visual Feedback")]
        [SerializeField] private SpriteRenderer consoleRenderer;
        [SerializeField] private GameObject inWorldPrompt;
        [SerializeField] private Text promptText;

        private bool playerInRange = false;
        private bool hasTriggered = false;
        private float cooldownTimer = 0f;

        public event Action OnTerminalActivated;

        public string PromptMessage => promptMessage;
        public float RotationAngle => rotationAngle;
        public bool PlayerInRange => playerInRange;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;

            if (roomController == null)
            {
                roomController = FindFirstObjectByType<RotatingRoomController>();
            }

            if (consoleRenderer == null)
            {
                consoleRenderer = GetComponent<SpriteRenderer>();
            }

            if (inWorldPrompt != null)
            {
                inWorldPrompt.SetActive(false);
            }
        }

        private void Update()
        {
            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
            }

            if (playerInRange && (!isOneShot || !hasTriggered) && cooldownTimer <= 0f)
            {
                bool interactPressed = false;

#if ENABLE_INPUT_SYSTEM
                Keyboard kb = Keyboard.current;
                if (kb != null && (kb.fKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                {
                    interactPressed = true;
                }
#else
                if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Return))
                {
                    interactPressed = true;
                }
#endif

                if (interactPressed)
                {
                    ActivateTerminal();
                }
            }
        }

        public bool ActivateTerminal()
        {
            // Room rotation terminal mechanic removed per 30-level stationary environment design.
            return false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") || other.GetComponent<Player.PlayerController>() != null)
            {
                playerInRange = true;
                if (inWorldPrompt != null && (!isOneShot || !hasTriggered))
                {
                    inWorldPrompt.SetActive(true);
                    if (promptText != null) promptText.text = promptMessage;
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player") || other.GetComponent<Player.PlayerController>() != null)
            {
                playerInRange = false;
                if (inWorldPrompt != null)
                {
                    inWorldPrompt.SetActive(false);
                }
            }
        }
    }
}

