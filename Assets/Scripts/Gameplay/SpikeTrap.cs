using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Spike Trap hazard mounted on floors, walls, or ceilings of the rotating chamber.
    /// Deals instant death on player contact and features a danger-red warning visual.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SpikeTrap : MonoBehaviour
    {
        [Header("Spike Configuration")]
        [Tooltip("Whether the spikes periodically extend and retract.")]
        [SerializeField] private bool periodicCycle = false;
        [SerializeField] private float activeDuration = 2f;
        [SerializeField] private float inactiveDuration = 2f;
        [SerializeField] private float cycleOffset = 0f;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer spikeRenderer;
        [SerializeField] private Color activeColor = new Color(1f, 0.2f, 0.2f, 1f);
        [SerializeField] private Color warningColor = new Color(1f, 0.6f, 0.1f, 0.8f);
        [SerializeField] private Color inactiveColor = new Color(0.4f, 0.4f, 0.4f, 0.4f);

        private Collider2D spikeCollider;
        private bool isSpikeActive = true;
        private float timer;

        private void Awake()
        {
            spikeCollider = GetComponent<Collider2D>();
            if (spikeCollider != null)
            {
                spikeCollider.isTrigger = true;
            }

            if (spikeRenderer == null)
            {
                spikeRenderer = GetComponent<SpriteRenderer>();
            }

            timer = cycleOffset;
        }

        private void Update()
        {
            if (!periodicCycle) return;

            timer += Time.deltaTime;
            float totalPeriod = activeDuration + inactiveDuration;
            float currentMod = timer % totalPeriod;

            if (currentMod < activeDuration)
            {
                if (!isSpikeActive)
                {
                    SetActiveState(true);
                }
            }
            else
            {
                if (isSpikeActive)
                {
                    SetActiveState(false);
                }
            }
        }

        public void SetActiveState(bool active)
        {
            isSpikeActive = active;
            if (spikeCollider != null)
            {
                spikeCollider.enabled = active;
            }

            if (spikeRenderer != null)
            {
                spikeRenderer.color = active ? activeColor : inactiveColor;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isSpikeActive) return;
            HandleContact(other.gameObject);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!isSpikeActive) return;
            HandleContact(other.gameObject);
        }

        private void HandleContact(GameObject target)
        {
            PlayerHealth health = target.GetComponent<PlayerHealth>();
            if (health == null)
            {
                health = target.GetComponentInParent<PlayerHealth>();
            }

            if (health != null && !health.IsDead)
            {
                health.Die();
            }
        }
    }
}

