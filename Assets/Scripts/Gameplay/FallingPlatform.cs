using System.Collections;
using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Collapsing / Falling Platform that shakes when stepped on, drops after a brief delay,
    /// and respawns back at its initial position so the level never becomes soft-locked.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class FallingPlatform : MonoBehaviour
    {
        [SerializeField] private float collapseDelay = 0.65f;
        [SerializeField] private float respawnDelay = 2.8f;

        private Vector3 initialPosition;
        private Collider2D platformCollider;
        private SpriteRenderer platformRenderer;
        private bool isTriggered = false;
        private bool isCollapsed = false;

        public bool IsCollapsed => isCollapsed;

        private void Awake()
        {
            initialPosition = transform.position;
            platformCollider = GetComponent<Collider2D>();
            platformRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!isTriggered && collision.gameObject.CompareTag("Player"))
            {
                TriggerCollapse();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isTriggered && other.CompareTag("Player"))
            {
                TriggerCollapse();
            }
        }

        public void TriggerCollapse()
        {
            if (isTriggered) return;
            isTriggered = true;
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(CollapseRoutine());
            }
            else
            {
                isCollapsed = true;
            }
        }

        private IEnumerator CollapseRoutine()
        {
            float elapsed = 0f;
            while (elapsed < collapseDelay)
            {
                elapsed += Time.deltaTime;
                float shakeX = Mathf.Sin(elapsed * 45f) * 0.06f;
                transform.position = initialPosition + new Vector3(shakeX, 0f, 0f);
                yield return null;
            }

            isCollapsed = true;
            if (platformCollider != null) platformCollider.enabled = false;
            if (platformRenderer != null)
            {
                Color c = platformRenderer.color;
                c.a = 0.2f;
                platformRenderer.color = c;
            }

            yield return new WaitForSeconds(respawnDelay);

            transform.position = initialPosition;
            if (platformCollider != null) platformCollider.enabled = true;
            if (platformRenderer != null)
            {
                Color c = platformRenderer.color;
                c.a = 1.0f;
                platformRenderer.color = c;
            }
            isCollapsed = false;
            isTriggered = false;
        }
    }
}
