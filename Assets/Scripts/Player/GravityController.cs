using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GravitySwitch.Player
{
    /// <summary>
    /// Represents the personal gravitational orientation of the astronaut.
    /// </summary>
    public enum GravityState
    {
        Normal,
        Inverted
    }

    /// <summary>
    /// Controls personal gravity inversion for the player.
    /// Reverses the player's personal Rigidbody2D.gravityScale while leaving global physics untouched.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class GravityController : MonoBehaviour
    {
        [Header("Gravity Tuning")]
        [Tooltip("Magnitude of personal gravity scale.")]
        [SerializeField] private float gravityMagnitude = 2.5f;

        [Tooltip("Cooldown duration between gravity switches in seconds.")]
        [SerializeField] private float switchCooldown = 0.4f;

        // Dependencies
        private Rigidbody2D rb;

        // State tracking
        private GravityState currentState = GravityState.Normal;
        private float cooldownTimer;

        // Events
        /// <summary>
        /// Invoked whenever the gravity state changes. Passes the new GravityState.
        /// </summary>
        public event Action<GravityState> OnGravityChanged;

        /// <summary>
        /// Invoked whenever the gravity state changes. Passes true if inverted, false if normal.
        /// </summary>
        public event Action<bool> OnGravityStateChanged;

        /// <summary>
        /// Current gravity state (Normal or Inverted).
        /// </summary>
        public GravityState CurrentState => currentState;

        /// <summary>
        /// True if gravity is currently pulling upward toward the ceiling.
        /// </summary>
        public bool IsInverted => currentState == GravityState.Inverted;

        /// <summary>
        /// Time remaining before next switch is allowed.
        /// </summary>
        public float CooldownRemaining => cooldownTimer;

        /// <summary>
        /// Normalized cooldown progress from 1.0 (cooling down) to 0.0 (ready).
        /// </summary>
        public float CooldownNormalized => switchCooldown > 0f ? Mathf.Clamp01(cooldownTimer / switchCooldown) : 0f;

        /// <summary>
        /// True if the player can currently switch gravity.
        /// </summary>
        public bool CanSwitch => cooldownTimer <= 0f;

        /// <summary>
        /// Current gravitational pull direction in world space.
        /// </summary>
        public virtual Vector2 GravityDirection => IsInverted ? Vector2.up : Vector2.down;

        /// <summary>
        /// Current logical up direction for the player in world space (opposite of GravityDirection).
        /// </summary>
        public virtual Vector2 GravityUp => -GravityDirection;

        /// <summary>
        /// Current gravitational pull direction in world space (Vector2.down when normal, Vector2.up when inverted).
        /// </summary>
        public virtual Vector2 GravityPullDirection => GravityDirection;

        /// <summary>
        /// Tangent direction along which horizontal movement input applies.
        /// </summary>
        public virtual Vector2 MovementTangent => GravityDirectionHelper.GetMovementTangent(GravityDirection);

        /// <summary>
        /// Current cardinal gravity enum orientation.
        /// </summary>
        public virtual CardinalGravity CardinalDirection => IsInverted ? CardinalGravity.Up : CardinalGravity.Down;

        /// <summary>
        /// True if advanced 360-degree gravity controls/orientation are active.
        /// </summary>
        public virtual bool Is360Active => false;

        /// <summary>
        /// True if currently under radial gravity influence.
        /// </summary>
        public virtual bool IsRadialActive => false;

        /// <summary>
        /// Visual rotation angle in degrees for the astronaut sprite.
        /// </summary>
        public virtual float VisualAngle => IsInverted ? 180f : 0f;

        protected Rigidbody2D Rb => rb;
        protected float CooldownTimer { get => cooldownTimer; set => cooldownTimer = value; }
        protected float GravityMagnitude => gravityMagnitude;
        public float SwitchCooldown => switchCooldown;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            ApplyGravityState(false);
        }

        private void Reset()
        {
            rb = GetComponent<Rigidbody2D>();
            ApplyGravityState(false);
        }

        protected virtual void Update()
        {
            UpdateCooldown();
            HandleInput();
        }

        protected void UpdateCooldown()
        {
            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer <= 0f)
                {
                    cooldownTimer = 0f;
                    Audio.AudioManager.Instance?.PlayGravityReady();
                }
            }
        }

        protected virtual void HandleInput()
        {
            bool switchRequested = false;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                switchRequested = true;
            }
#else
            if (Input.GetKeyDown(KeyCode.Space))
            {
                switchRequested = true;
            }
#endif

            if (switchRequested)
            {
                SwitchGravity();
            }
        }

        /// <summary>
        /// Resets the switch cooldown timer, making gravity switch immediately available.
        /// </summary>
        public void ResetCooldown()
        {
            cooldownTimer = 0f;
        }

        /// <summary>
        /// Inverts personal gravity if cooldown has elapsed.
        /// </summary>
        public virtual bool SwitchGravity()
        {
            if (!CanSwitch) return false;

            GravityState targetState = (currentState == GravityState.Normal) ? GravityState.Inverted : GravityState.Normal;
            SetGravityState(targetState);
            return true;
        }

        /// <summary>
        /// Sets the gravity state to a specific target state.
        /// </summary>
        public virtual void SetGravityState(GravityState newState, bool playAudio = true)
        {
            currentState = newState;
            cooldownTimer = switchCooldown;

            ApplyGravityState(true);

            OnGravityChanged?.Invoke(currentState);
            OnGravityStateChanged?.Invoke(IsInverted);
            if (playAudio)
            {
                Audio.AudioManager.Instance?.PlayGravitySwitch();
            }
        }

        protected virtual void ApplyGravityState(bool handleVelocitySafety)
        {
            if (rb == null)
            {
                rb = GetComponent<Rigidbody2D>();
                if (rb == null) return;
            }

            // Normal: gravity pulls downward (+gravityMagnitude in Unity 2D gravity convention)
            // Inverted: gravity pulls upward (-gravityMagnitude)
            float targetGravityScale = (currentState == GravityState.Normal) ? gravityMagnitude : -gravityMagnitude;
            rb.gravityScale = targetGravityScale;

            if (handleVelocitySafety)
            {
                // Safety: Avoid slingshots and excessive velocity counter to the new gravity direction
#if UNITY_6000_0_OR_NEWER
                Vector2 currentVel = rb.linearVelocity;
#else
                Vector2 currentVel = rb.velocity;
#endif
                float safeY = currentVel.y;

                if (currentState == GravityState.Inverted)
                {
                    // If switching to pull upward and currently moving downward, cancel downward velocity
                    if (safeY < 0f) safeY = 0f;
                }
                else
                {
                    // If switching to pull downward and currently moving upward, cancel upward velocity
                    if (safeY > 0f) safeY = 0f;
                }

#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = new Vector2(currentVel.x, safeY);
#else
                rb.velocity = new Vector2(currentVel.x, safeY);
#endif
            }
        }
    }
}

