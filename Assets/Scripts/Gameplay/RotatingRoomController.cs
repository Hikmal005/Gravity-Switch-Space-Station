#pragma warning disable CS0067, CS0414
using System;
using System.Collections;
using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Controls the rotation of the entire square chamber around a central pivot.
    /// Manages smooth rotation transitions, player reference-frame synchronization,
    /// orientation tracking, and physics stability during room rotation.
    /// </summary>
    public class RotatingRoomController : MonoBehaviour
    {
        [Header("Chamber References")]
        [Tooltip("The parent transform containing all chamber geometry (walls, platforms, hazards). If null, uses this transform.")]
        [SerializeField] private Transform chamberRoot;

        [Tooltip("The pivot transform around which the chamber rotates. Defaults to chamberRoot position if null.")]
        [SerializeField] private Transform pivotTransform;

        [Header("Rotation Tuning")]
        [Tooltip("Duration in seconds for a 90-degree rotation animation.")]
        [SerializeField] private float rotationDuration90 = 1.0f;

        [Tooltip("Animation curve for smooth easing during chamber rotation.")]
        [SerializeField] private AnimationCurve rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("Synchronize player's position with the chamber's rotation around the pivot so they maintain relative placement.")]
        [SerializeField] private bool syncPlayerWithRotation = true;

        [Header("State")]
        [SerializeField] private float currentAngle = 0f;
        private bool isRotating = false;

        // Player reference
        private Rigidbody2D playerRb;
        private PlayerController playerController;

        // Events
        public event Action<float> OnRotationStarted;       // passes target angle
        public event Action<float> OnRotationCompleted;     // passes final angle
        public event Action<float> OnOrientationChanged;    // passes current angle

        public float CurrentAngle => currentAngle;
        public bool IsRotating => isRotating;
        public Vector2 PivotPosition => pivotTransform != null ? (Vector2)pivotTransform.position : (Vector2)transform.position;

        private void Awake()
        {
            if (chamberRoot == null) chamberRoot = transform;
            if (pivotTransform == null) pivotTransform = transform;
        }

        private void Start()
        {
            LocatePlayer();
        }

        private void LocatePlayer()
        {
            if (playerRb == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    playerRb = player.GetComponent<Rigidbody2D>();
                    playerController = player.GetComponent<PlayerController>();
                }
            }
        }

        /// <summary>
        /// Rotates the chamber by a relative delta angle (e.g. +90 for CW or -90 for CCW).
        /// </summary>
        public bool RotateRoom(float angleDelta)
        {
            // Rotating room mechanic removed per 30-Level stationary environment design.
            return false;
        }

        /// <summary>
        /// Rotates the chamber to an absolute target orientation (disabled).
        /// </summary>
        public bool RotateRoomTo(float targetAngle)
        {
            return false;
        }

        /// <summary>
        /// Disabled in stationary environment design.
        /// </summary>
        public void RotateRoomInstant(float targetAngle)
        {
            currentAngle = 0f;
        }

        private IEnumerator RotateChamberRoutine(float startAngle, float endAngle, float duration)
        {
            isRotating = true;
            LocatePlayer();

            float normalizedEndAngle = Mathf.Repeat(endAngle, 360f);
            OnRotationStarted?.Invoke(normalizedEndAngle);
            Audio.AudioManager.Instance?.PlayGravitySwitch();

            Vector2 pivot = PivotPosition;
            float elapsed = 0f;

            // Temporarily disable player input controls during rotation animation to prevent collision glitches
            if (playerController != null)
            {
                playerController.enabled = false;
            }

            float prevAngle = startAngle;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float curveT = rotationCurve.Evaluate(t);
                float angleThisFrame = Mathf.Lerp(startAngle, endAngle, curveT);
                float deltaAngle = angleThisFrame - prevAngle;
                prevAngle = angleThisFrame;

                // Rotate chamber root around pivot
                chamberRoot.RotateAround(pivot, Vector3.forward, deltaAngle);

                // Synchronize player position and velocity with the rotating reference frame
                if (syncPlayerWithRotation && playerRb != null)
                {
                    Vector2 playerOffset = (Vector2)playerRb.position - pivot;
                    Vector2 rotatedOffset = (Vector2)(Quaternion.Euler(0f, 0f, deltaAngle) * playerOffset);
                    playerRb.position = pivot + rotatedOffset;

#if UNITY_6000_0_OR_NEWER
                    playerRb.linearVelocity = (Vector2)(Quaternion.Euler(0f, 0f, deltaAngle) * playerRb.linearVelocity);
#else
                    playerRb.velocity = (Vector2)(Quaternion.Euler(0f, 0f, deltaAngle) * playerRb.velocity);
#endif
                }

                currentAngle = Mathf.Repeat(angleThisFrame, 360f);
                OnOrientationChanged?.Invoke(currentAngle);
                yield return null;
            }

            // Snap final angle cleanly
            float finalAngleSnap = Mathf.Round(Mathf.Repeat(endAngle, 360f));
            chamberRoot.rotation = Quaternion.Euler(0f, 0f, finalAngleSnap);
            currentAngle = finalAngleSnap;

            // Restore player control safely
            if (playerController != null)
            {
                playerController.enabled = true;
            }

            isRotating = false;
            OnRotationCompleted?.Invoke(currentAngle);
            OnOrientationChanged?.Invoke(currentAngle);
        }
    }
}
