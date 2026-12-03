using UnityEngine;

namespace GravitySwitch.Player
{
    /// <summary>
    /// Interactive pickup pedestal placed in Level 5 ("First Contact") that unlocks the player's Energy Blaster.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class WeaponPickup : MonoBehaviour
    {
        private bool collected = false;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected) return;
            WeaponController wc = other.GetComponent<WeaponController>();
            if (wc == null) wc = other.GetComponentInParent<WeaponController>();

            if (wc != null)
            {
                collected = true;
                wc.UnlockWeapon();
                if (Application.isPlaying)
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
