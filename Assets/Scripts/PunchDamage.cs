using UnityEngine;

public class PunchDamage : MonoBehaviour
{
    public int damage = 10;
    public string targetTag = "Enemy"; // Set this to "Player" for enemy fists

    private bool canDealDamage = false;

    // Called by Animation Events
    public void EnableDamage()
    {
        canDealDamage = true;
    }

    public void DisableDamage()
    {
        canDealDamage = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (canDealDamage && other.CompareTag(targetTag))
        {
            HealthSystem health = other.GetComponent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage(damage);
                canDealDamage = false; // Prevent multiple hits in a single punch
            }
        }
    }
}
