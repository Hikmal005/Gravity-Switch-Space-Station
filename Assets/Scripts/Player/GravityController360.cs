using System;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GravitySwitch.Player
{
    /// <summary>
    /// Advanced 360-degree gravity controller supporting 4 cardinal orientations (Down, Left, Up, Right),
    /// arbitrary vector gravity, smooth visual rotation, and radial gravity zones.
    /// Seamlessly inherits from GravityController to maintain full backwards compatibility with Levels 1 & 2.
    /// </summary>
    public class GravityController360 : GravityController
    {
        [Header("360 Degree Gravity Tuning")]
        [Tooltip("Enable 4-direction (Q/E/R) gravity controls. When false, behaves as standard UP/DOWN controller.")]
        [SerializeField] private bool enable360Controls = true;

        [Tooltip("Acceleration magnitude in units/s^2 for custom gravity simulation.")]
        [SerializeField] private float customGravityStrength = 24.525f; // 2.5 * 9.81 m/s^2

        [Tooltip("Maximum terminal falling speed along the gravity direction.")]
        [SerializeField] private float maxFallSpeed = 22f;

        [Tooltip("Speed in degrees/second to smoothly rotate the visual astronaut sprite.")]
        [SerializeField] private float rotationSmoothSpeed = 720f;

        [Tooltip("Optional transform for astronaut visual model/sprite to rotate independently of the physics collider.")]
        [SerializeField] private Transform visualTransform;

        // Runtime 360 and Radial State
        private Vector2 currentGravityDirection = Vector2.down;
        private CardinalGravity currentCardinal = CardinalGravity.Down;
        private float currentVisualAngle = 0f;
        private float targetVisualAngle = 0f;

        // Radial gravity tracking
        private bool isInsideRadialZone = false;
        private Transform radialCenterTransform;
        private bool radialAttractToCenter = true;
        private float radialStrengthMultiplier = 1f;

        // Events
        public event Action<Vector2> OnGravityVectorChanged;
        public event Action<CardinalGravity> OnCardinalDirectionChanged;
        public event Action<bool> OnRadialZoneStatusChanged;

        // Overridden properties
        public override Vector2 GravityDirection => currentGravityDirection;
        public override Vector2 GravityUp => -currentGravityDirection;
        public override Vector2 MovementTangent => GravityDirectionHelper.GetMovementTangent(currentGravityDirection);
        public override CardinalGravity CardinalDirection => currentCardinal;
        public override bool Is360Active => enable360Controls || isInsideRadialZone;
        public override bool IsRadialActive => isInsideRadialZone;
        public override float VisualAngle => currentVisualAngle;

        public bool Enable360Controls
        {
            get => enable360Controls;
            set => enable360Controls = value;
        }

        private void Start()
        {
            // Levels 1-2 use UP/DOWN gravity; Level 3 onward (3..30) introduce UP/DOWN/LEFT/RIGHT 4-direction gravity
            string sceneName = SceneManager.GetActiveScene().name;
            int levelNum = Gameplay.LevelProgressManager.GetLevelIndexFromSceneName(sceneName);
            if (levelNum >= 3 || sceneName.Contains("360"))
            {
                enable360Controls = true;
            }
            else if (levelNum == 1 || levelNum == 2)
            {
                enable360Controls = false;
            }

            if (visualTransform == null)
            {
                SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
                if (sr != null) visualTransform = sr.transform;
            }

            // Initialize to Downward gravity
            SetCardinalGravity(CardinalGravity.Down, false);
        }

        protected override void Update()
        {
            base.Update();
            Handle360Input();
            UpdateVisualRotation();
        }

        private void FixedUpdate()
        {
            if (Is360Active)
            {
                ApplyCustom360Physics();
            }
        }

        protected override void ApplyGravityState(bool handleVelocitySafety)
        {
            if (Is360Active)
            {
                if (Rb != null)
                {
                    Rb.gravityScale = 0f;
                }
                return;
            }

            base.ApplyGravityState(handleVelocitySafety);
        }

        private void Handle360Input()
        {
            if (!enable360Controls || isInsideRadialZone) return;

            bool rotateCWPressed = false;
            bool rotateCCWPressed = false;
            bool resetPressed = false;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.eKey.wasPressedThisFrame) rotateCWPressed = true;
                if (keyboard.qKey.wasPressedThisFrame) rotateCCWPressed = true;
                if (keyboard.rKey.wasPressedThisFrame) resetPressed = true;
            }
#else
            if (Input.GetKeyDown(KeyCode.E)) rotateCWPressed = true;
            if (Input.GetKeyDown(KeyCode.Q)) rotateCCWPressed = true;
            if (Input.GetKeyDown(KeyCode.R)) resetPressed = true;
#endif

            if (rotateCWPressed && CanSwitch)
            {
                RotateGravityCW();
            }
            else if (rotateCCWPressed && CanSwitch)
            {
                RotateGravityCCW();
            }
            else if (resetPressed && CanSwitch && currentCardinal != CardinalGravity.Down)
            {
                ResetGravityToDown();
            }
        }

        /// <summary>
        /// Rotates cardinal gravity 90 degrees clockwise (E key).
        /// Down -> Left -> Up -> Right -> Down.
        /// </summary>
        public bool RotateGravityCW()
        {
            if (!enable360Controls || !CanSwitch) return false;
            CardinalGravity next = currentCardinal.RotateCW();
            SetCardinalGravity(next, true);
            return true;
        }

        /// <summary>
        /// Rotates cardinal gravity 90 degrees counter-clockwise (Q key).
        /// Down -> Right -> Up -> Left -> Down.
        /// </summary>
        public bool RotateGravityCCW()
        {
            if (!enable360Controls || !CanSwitch) return false;
            CardinalGravity next = currentCardinal.RotateCCW();
            SetCardinalGravity(next, true);
            return true;
        }

        /// <summary>
        /// Resets gravity direction to the standard downward vector (R key).
        /// </summary>
        public bool ResetGravityToDown()
        {
            if (!enable360Controls || !CanSwitch) return false;
            SetCardinalGravity(CardinalGravity.Down, true);
            return true;
        }

        /// <summary>
        /// 180-degree flip (Space key) inverting current gravity direction.
        /// </summary>
        public override bool SwitchGravity()
        {
            if (!CanSwitch) return false;

            if (isInsideRadialZone)
            {
                radialAttractToCenter = !radialAttractToCenter;
                UpdateRadialVector();
                CooldownTimer = SwitchCooldown;
                Audio.AudioManager.Instance?.PlayGravitySwitch();
                return true;
            }

            if (!enable360Controls)
            {
                return base.SwitchGravity();
            }

            // Invert current vector (180 degree flip)
            Vector2 invertedDir = -currentGravityDirection;
            CardinalGravity nextCardinal = GravityDirectionHelper.FromVector2(invertedDir);
            SetCardinalGravity(nextCardinal, true);
            return true;
        }

        public override void SetGravityState(GravityState newState, bool playAudio = true)
        {
            base.SetGravityState(newState, playAudio);
            if (newState == GravityState.Normal)
            {
                currentCardinal = CardinalGravity.Down;
                currentGravityDirection = Vector2.down;
                targetVisualAngle = 0f;
                if (!Is360Active)
                {
                    currentVisualAngle = 0f;
                    if (visualTransform != null) visualTransform.localRotation = Quaternion.identity;
                }
            }
            else if (newState == GravityState.Inverted)
            {
                currentCardinal = CardinalGravity.Up;
                currentGravityDirection = Vector2.up;
                targetVisualAngle = 180f;
                if (!Is360Active)
                {
                    currentVisualAngle = 180f;
                    if (visualTransform != null) visualTransform.localRotation = Quaternion.identity;
                }
            }
        }

        /// <summary>
        /// Sets a specific cardinal gravity direction with velocity safety and cooldown.
        /// </summary>
        public void SetCardinalGravity(CardinalGravity cardinal, bool playAudio = true)
        {
            currentCardinal = cardinal;
            Vector2 newDir = cardinal.ToVector2();
            SetGravityVector(newDir, playAudio);
            OnCardinalDirectionChanged?.Invoke(currentCardinal);
        }

        /// <summary>
        /// Sets an arbitrary normalized gravity vector.
        /// </summary>
        public void SetGravityVector(Vector2 newDir, bool playAudio = true)
        {
            if (newDir.sqrMagnitude < 0.001f) newDir = Vector2.down;
            newDir.Normalize();

            currentGravityDirection = newDir;
            targetVisualAngle = GravityDirectionHelper.ToVisualAngle(currentGravityDirection);
            CooldownTimer = SwitchCooldown;

            ApplyVelocitySafety();

            // Notify base class state for UI/HUD compatibility
            bool isUpward = currentGravityDirection.y > 0.5f;
            base.SetGravityState(isUpward ? GravityState.Inverted : GravityState.Normal, false);

            OnGravityVectorChanged?.Invoke(currentGravityDirection);

            if (playAudio)
            {
                Audio.AudioManager.Instance?.PlayGravitySwitch();
            }
        }

        /// <summary>
        /// Activates radial gravity attracted toward (or repelled from) a center point.
        /// </summary>
        public void SetRadialGravity(Transform center, bool attractToCenter = true, float strengthMult = 1f)
        {
            radialCenterTransform = center;
            radialAttractToCenter = attractToCenter;
            radialStrengthMultiplier = strengthMult;
            isInsideRadialZone = true;

            currentCardinal = CardinalGravity.Radial;
            OnRadialZoneStatusChanged?.Invoke(true);
            OnCardinalDirectionChanged?.Invoke(CardinalGravity.Radial);

            UpdateRadialVector();
        }

        /// <summary>
        /// Clears radial gravity and snaps back to nearest cardinal direction.
        /// </summary>
        public void ClearRadialGravity()
        {
            if (!isInsideRadialZone) return;

            isInsideRadialZone = false;
            radialCenterTransform = null;
            OnRadialZoneStatusChanged?.Invoke(false);

            // Snap to nearest cardinal
            CardinalGravity nearest = GravityDirectionHelper.FromVector2(currentGravityDirection);
            SetCardinalGravity(nearest, false);
        }

        public void UpdateRadialVector()
        {
            if (radialCenterTransform == null) return;

            Vector2 playerPos = Rb != null ? Rb.position : (Vector2)transform.position;
            Vector2 centerPos = radialCenterTransform.position;
            Vector2 diff = centerPos - playerPos;

            if (diff.sqrMagnitude > 0.001f)
            {
                Vector2 dir = diff.normalized;
                currentGravityDirection = radialAttractToCenter ? dir : -dir;
                targetVisualAngle = GravityDirectionHelper.ToVisualAngle(currentGravityDirection);
                OnGravityVectorChanged?.Invoke(currentGravityDirection);
            }
        }

        private void ApplyCustom360Physics()
        {
            if (Rb == null) return;

            if (isInsideRadialZone)
            {
                UpdateRadialVector();
            }

            // Zero out standard global/linear gravity scale so custom acceleration governs
            Rb.gravityScale = 0f;

            // Apply custom acceleration along currentGravityDirection (F = m * a)
            float effectiveStrength = customGravityStrength * (isInsideRadialZone ? radialStrengthMultiplier : 1f);
            Vector2 gravityForce = currentGravityDirection * effectiveStrength;
            Rb.AddForce(gravityForce * Rb.mass, ForceMode2D.Force);

            // Velocity safety: clamp terminal fall speed along gravity direction
#if UNITY_6000_0_OR_NEWER
            Vector2 currentVel = Rb.linearVelocity;
#else
            Vector2 currentVel = Rb.velocity;
#endif
            float fallSpeed = Vector2.Dot(currentVel, currentGravityDirection);
            if (fallSpeed > maxFallSpeed)
            {
                Vector2 excessVel = currentGravityDirection * (fallSpeed - maxFallSpeed);
#if UNITY_6000_0_OR_NEWER
                Rb.linearVelocity -= excessVel;
#else
                Rb.velocity -= excessVel;
#endif
            }
        }

        private void ApplyVelocitySafety()
        {
            if (Rb == null) return;

#if UNITY_6000_0_OR_NEWER
            Vector2 currentVel = Rb.linearVelocity;
#else
            Vector2 currentVel = Rb.velocity;
#endif

            // If current velocity opposes the new gravity direction (i.e. moving away from new surface),
            // cancel that opposing component to eliminate slingshots
            float opposingComponent = Vector2.Dot(currentVel, -currentGravityDirection);
            if (opposingComponent > 0f)
            {
                Vector2 opposingVel = -currentGravityDirection * opposingComponent;
#if UNITY_6000_0_OR_NEWER
                Rb.linearVelocity -= opposingVel;
#else
                Rb.velocity -= opposingVel;
#endif
            }
        }

        private void UpdateVisualRotation()
        {
            if (!Is360Active) return;

            currentVisualAngle = Mathf.MoveTowardsAngle(currentVisualAngle, targetVisualAngle, rotationSmoothSpeed * Time.deltaTime);

            if (visualTransform != null)
            {
                visualTransform.localRotation = Quaternion.Euler(0f, 0f, currentVisualAngle);
            }
        }
    }
}

