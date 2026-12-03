using UnityEngine;
using GravitySwitch.Audio;

namespace GravitySwitch.Player
{
    /// <summary>
    /// Handles astronaut visual orientation, 7-state sprite animation
    /// (Idle, Run, Jump, Fall, Landing, Gravity Reversal, Death),
    /// dynamic squash & stretch feedback, and footstep pacing.
    /// Inverts the sprite vertically when gravity flips without rotating the physics Rigidbody2D.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerAnimation : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("SpriteRenderer to flip vertically/horizontally.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Tooltip("Optional Animator controller.")]
        [SerializeField] private Animator animator;

        [Header("Sci-Fi Astronaut Sprites (7 Animation States)")]
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite idleBreathSprite;
        [SerializeField] private Sprite[] runSprites;
        [SerializeField] private Sprite jumpSprite;
        [SerializeField] private Sprite fallSprite;
        [SerializeField] private Sprite landingSprite;
        [SerializeField] private Sprite flipSprite;
        [SerializeField] private Sprite deathSprite;

        [Header("Animation Tuning")]
        [SerializeField] private float runFramesPerSecond = 9f;
        [SerializeField] private float idleBreathRate = 1.8f;
        [SerializeField] private float footstepInterval = 0.30f;

        [Header("Procedural Feel")]
        [SerializeField] private bool enableSquashStretch = true;

        // Dependencies
        private GravityController gravityController;
        private PlayerController playerController;
        private GroundDetector groundDetector;
        private PlayerHealth playerHealth;

        // Runtime animation tracking
        private float runTimer;
        private float idleTimer;
        private int currentRunFrame;
        private float footstepTimer;
        private bool wasGroundedLastFrame = true;
        private Vector3 baseScale = Vector3.one;
        private float transitionVisualTimer = 0f;
        private float landingVisualTimer = 0f;

        // Animator parameter hashes
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
        private static readonly int IsInvertedHash = Animator.StringToHash("IsInverted");

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            gravityController = GetComponent<GravityController>();
            playerController = GetComponent<PlayerController>();
            groundDetector = GetComponent<GroundDetector>();
            playerHealth = GetComponent<PlayerHealth>();
            baseScale = transform.localScale;

            LoadSpritesIfMissing();
        }

        private void LoadSpritesIfMissing()
        {
#if UNITY_EDITOR
            if (idleSprite == null)
                idleSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_idle.png");
            if (idleBreathSprite == null)
                idleBreathSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_idle2.png");

            if (runSprites == null || runSprites.Length == 0)
            {
                runSprites = new Sprite[4];
                for (int i = 0; i < 4; i++)
                {
                    runSprites[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Characters/Astronaut/astronaut_run{i + 1}.png");
                }
            }

            if (jumpSprite == null)
                jumpSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_jump.png");

            if (fallSprite == null)
                fallSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_fall.png");

            if (landingSprite == null)
                landingSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_land.png");

            if (flipSprite == null)
                flipSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_flip.png");

            if (deathSprite == null)
                deathSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_death.png");
#endif
        }

        private void OnEnable()
        {
            if (gravityController != null)
            {
                gravityController.OnGravityStateChanged += HandleGravityStateChanged;
            }
        }

        private void OnDisable()
        {
            if (gravityController != null)
            {
                gravityController.OnGravityStateChanged -= HandleGravityStateChanged;
            }
        }

        private void Start()
        {
            if (gravityController != null)
            {
                HandleGravityStateChanged(gravityController.IsInverted);
            }
        }

        private void Update()
        {
            UpdateFacingDirection();
            UpdateSquashAndStretch();
            UpdateSpriteAnimation();
            UpdateFootsteps();
            UpdateAnimator();
        }

        /// <summary>
        /// Flips the sprite vertically when gravity inverts without altering Rigidbody2D rotation.
        /// </summary>
        public void HandleGravityStateChanged(bool isInverted)
        {
            if (spriteRenderer != null)
            {
                if (gravityController != null && gravityController.Is360Active)
                {
                    spriteRenderer.flipY = false;
                }
                else
                {
                    spriteRenderer.flipY = isInverted;
                }
            }

            Transform chestLight = transform.Find("Suit_Chest_Light");
            if (chestLight != null)
            {
                chestLight.localPosition = new Vector3(0f, isInverted ? -0.2f : 0.2f, 0f);
            }

            transitionVisualTimer = 0.16f;

            if (animator != null && animator.isActiveAndEnabled)
            {
                animator.SetBool(IsInvertedHash, isInverted);
            }
        }

        private void UpdateFacingDirection()
        {
            if (spriteRenderer == null || playerController == null) return;
            if (playerHealth != null && playerHealth.IsDead) return;

            float moveInput = playerController.HorizontalInput;
            if (moveInput > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (moveInput < -0.01f)
            {
                spriteRenderer.flipX = true;
            }
        }

        private void UpdateSpriteAnimation()
        {
            if (spriteRenderer == null) return;

            if (animator != null && animator.runtimeAnimatorController != null && animator.isActiveAndEnabled)
            {
                return;
            }

            // 1. Death State
            if (playerHealth != null && playerHealth.IsDead)
            {
                if (deathSprite != null)
                {
                    spriteRenderer.sprite = deathSprite;
                    return;
                }
            }

            bool isGrounded = groundDetector != null && groundDetector.IsGrounded;
            float velY = playerController != null ? playerController.VerticalVelocity : 0f;
            bool isInverted = gravityController != null && gravityController.IsInverted;
            float logicalVelY = isInverted ? -velY : velY;

            // 2. Gravity Reversal / Flip State
            if (transitionVisualTimer > 0f)
            {
                transitionVisualTimer -= Time.deltaTime;
                if (flipSprite != null)
                {
                    spriteRenderer.sprite = flipSprite;
                    return;
                }
            }

            // 3. Airborne States (Jump / Fall)
            if (!isGrounded)
            {
                landingVisualTimer = 0f;
                if (logicalVelY > 0.4f && jumpSprite != null)
                {
                    spriteRenderer.sprite = jumpSprite;
                    return;
                }
                else if (fallSprite != null)
                {
                    spriteRenderer.sprite = fallSprite;
                    return;
                }
            }

            // 4. Landing State (brief impact crouch on touchdown)
            if (landingVisualTimer > 0f)
            {
                landingVisualTimer -= Time.deltaTime;
                if (landingSprite != null)
                {
                    spriteRenderer.sprite = landingSprite;
                    return;
                }
            }

            // 5. Ground Movement (Run Cycle)
            float moveInput = playerController != null ? Mathf.Abs(playerController.HorizontalInput) : 0f;
            if (isGrounded && moveInput > 0.1f && runSprites != null && runSprites.Length > 0)
            {
                runTimer += Time.deltaTime * runFramesPerSecond * (moveInput * 1.15f);
                currentRunFrame = (int)runTimer % runSprites.Length;
                if (runSprites[currentRunFrame] != null)
                {
                    spriteRenderer.sprite = runSprites[currentRunFrame];
                    return;
                }
            }

            // 6. Ground Idle (with subtle 2-frame breathing pulse)
            idleTimer += Time.deltaTime * idleBreathRate;
            bool useBreathFrame = (Mathf.Sin(idleTimer * Mathf.PI) > 0.35f) && (idleBreathSprite != null);
            if (useBreathFrame)
            {
                spriteRenderer.sprite = idleBreathSprite;
            }
            else if (idleSprite != null)
            {
                spriteRenderer.sprite = idleSprite;
            }
        }

        private void UpdateSquashAndStretch()
        {
            if (!enableSquashStretch) return;

            bool isGrounded = groundDetector != null && groundDetector.IsGrounded;

            if (!wasGroundedLastFrame && isGrounded)
            {
                landingVisualTimer = 0.13f;
                transform.localScale = new Vector3(baseScale.x * 1.08f, baseScale.y * 0.92f, baseScale.z);
                AudioManager.Instance?.PlayLand();
            }
            else if (!isGrounded)
            {
                float vVel = playerController != null ? Mathf.Abs(playerController.VerticalVelocity) : 0f;
                float stretchY = Mathf.Clamp(1.0f + vVel * 0.015f, 1.0f, 1.14f);
                float squashX = 1.0f / stretchY;
                transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(baseScale.x * squashX, baseScale.y * stretchY, baseScale.z), Time.deltaTime * 10f);
            }
            else
            {
                transform.localScale = Vector3.Lerp(transform.localScale, baseScale, Time.deltaTime * 12f);
            }

            wasGroundedLastFrame = isGrounded;
        }

        private void UpdateFootsteps()
        {
            bool isGrounded = groundDetector != null && groundDetector.IsGrounded;
            float moveInput = playerController != null ? Mathf.Abs(playerController.HorizontalInput) : 0f;

            if (isGrounded && moveInput > 0.15f)
            {
                footstepTimer -= Time.deltaTime;
                if (footstepTimer <= 0f)
                {
                    footstepTimer = footstepInterval;
                    AudioManager.Instance?.PlayFootstep();
                }
            }
            else
            {
                footstepTimer = 0.05f;
            }
        }

        private void UpdateAnimator()
        {
            if (animator == null || !animator.isActiveAndEnabled) return;

            float speed = playerController != null ? Mathf.Abs(playerController.HorizontalInput) : 0f;
            bool isGrounded = groundDetector != null && groundDetector.IsGrounded;
            float velY = playerController != null ? playerController.VerticalVelocity : 0f;

            animator.SetFloat(SpeedHash, speed);
            animator.SetBool(IsGroundedHash, isGrounded);
            animator.SetFloat(VerticalVelocityHash, velY);
        }
    }
}
