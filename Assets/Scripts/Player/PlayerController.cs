using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GravitySwitch.Player
{
    /// <summary>
    /// Locomotion states for 2D platforming.
    /// </summary>
    public enum MovementState
    {
        Idle,
        Run,
        Jump,
        Fall
    }

    /// <summary>
    /// Handles player horizontal movement and gravity-aligned jumping using Rigidbody2D.
    /// Coordinates with GravityController for multi-directional platforming.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(GroundDetector))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Parameters")]
        [Tooltip("Horizontal movement speed in units/second.")]
        [SerializeField] private float moveSpeed = 5f;

        [Tooltip("Vertical impulse applied when jumping.")]
        [SerializeField] private float jumpImpulse = 8f;

        [Header("Responsiveness")]
        [Tooltip("Jump input buffer time in seconds.")]
        [SerializeField] private float jumpBufferDuration = 0.12f;

        [Tooltip("Coyote time allowance in seconds after stepping off a surface edge.")]
        [SerializeField] private float coyoteTimeDuration = 0.1f;

        [Header("Visuals")]
        [Tooltip("SpriteRenderer for facing direction flip.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        // Dependencies
        private Rigidbody2D rb;
        private GroundDetector groundDetector;
        private GravityController gravityController;

        // Input and state tracking
        private float moveInput;
        private float jumpBufferTimer;
        private float coyoteTimer;
        private MovementState currentState = MovementState.Idle;

        /// <summary>
        /// Current horizontal input axis value (-1 to +1).
        /// </summary>
        public float HorizontalInput => moveInput;

        /// <summary>
        /// Current velocity along the player's local gravity up vector.
        /// </summary>
        public float VerticalVelocity
        {
            get
            {
                if (rb == null) return 0f;
                Vector2 up = gravityController != null ? gravityController.GravityUp : Vector2.up;
#if UNITY_6000_0_OR_NEWER
                return Vector2.Dot(rb.linearVelocity, up);
#else
                return Vector2.Dot(rb.velocity, up);
#endif
            }
        }

        /// <summary>
        /// Current platforming state of the player.
        /// </summary>
        public MovementState CurrentState => currentState;

        /// <summary>
        /// True if the player is currently contacting a walkable surface.
        /// </summary>
        public bool IsGrounded => groundDetector != null && groundDetector.IsGrounded;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            groundDetector = GetComponent<GroundDetector>();
            gravityController = GetComponent<GravityController>();

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            ConfigurePhysics();
        }

        private void ConfigurePhysics()
        {
            if (rb == null) return;

            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        private void OnDisable()
        {
            moveInput = 0f;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        private void Update()
        {
            ReadMovementInput();
            HandleTimers();
            UpdateFacingDirection();
            UpdateState();
        }

        private void FixedUpdate()
        {
            ApplyHorizontalMovement();
            ApplyJumpPhysics();
        }

        private void ReadMovementInput()
        {
            moveInput = 0f;
            bool jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                {
                    moveInput -= 1f;
                }
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                {
                    moveInput += 1f;
                }

                if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
                {
                    jumpPressed = true;
                }
            }
#else
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                moveInput -= 1f;
            }
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                moveInput += 1f;
            }

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                jumpPressed = true;
            }
#endif

            if (jumpPressed)
            {
                jumpBufferTimer = jumpBufferDuration;
            }
        }

        private void HandleTimers()
        {
            // Coyote timer
            if (groundDetector != null && groundDetector.IsGrounded)
            {
                coyoteTimer = coyoteTimeDuration;
            }
            else
            {
                coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.deltaTime);
            }

            // Jump buffer timer
            jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - Time.deltaTime);
        }

        private void ApplyHorizontalMovement()
        {
            Vector2 gravDir = gravityController != null ? gravityController.GravityDirection : Vector2.down;
            Vector2 tangent = gravityController != null ? gravityController.MovementTangent : Vector2.right;
            Vector2 up = -gravDir;

#if UNITY_6000_0_OR_NEWER
            Vector2 currentVelocity = rb.linearVelocity;
#else
            Vector2 currentVelocity = rb.velocity;
#endif

            // Decompose velocity: preserve normal velocity (gravity fall / jump), set tangential movement
            float normalVel = Vector2.Dot(currentVelocity, up);
            float targetTangentialVel = moveInput * moveSpeed;

            Vector2 newVelocity = targetTangentialVel * tangent + normalVel * up;

#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = newVelocity;
#else
            rb.velocity = newVelocity;
#endif
        }

        private void ApplyJumpPhysics()
        {
            bool canJump = coyoteTimer > 0f;

            if (jumpBufferTimer > 0f && canJump)
            {
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;

                Vector2 gravDir = gravityController != null ? gravityController.GravityDirection : Vector2.down;
                Vector2 tangent = gravityController != null ? gravityController.MovementTangent : Vector2.right;
                Vector2 up = -gravDir;

#if UNITY_6000_0_OR_NEWER
                Vector2 currentVelocity = rb.linearVelocity;
#else
                Vector2 currentVelocity = rb.velocity;
#endif
                float currentTangentialVel = Vector2.Dot(currentVelocity, tangent);
                Vector2 targetJumpVel = currentTangentialVel * tangent + jumpImpulse * up;

#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = targetJumpVel;
#else
                rb.velocity = targetJumpVel;
#endif
                Audio.AudioManager.Instance?.PlayJump();
            }
        }

        private void UpdateFacingDirection()
        {
            if (spriteRenderer == null) return;

            if (moveInput > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (moveInput < -0.01f)
            {
                spriteRenderer.flipX = true;
            }
        }

        private void UpdateState()
        {
            float velAlongUp = VerticalVelocity;
            bool grounded = groundDetector != null && groundDetector.IsGrounded;

            if (grounded)
            {
                currentState = Mathf.Abs(moveInput) > 0.05f ? MovementState.Run : MovementState.Idle;
            }
            else
            {
                currentState = velAlongUp > 0.1f ? MovementState.Jump : MovementState.Fall;
            }
        }
    }
}
