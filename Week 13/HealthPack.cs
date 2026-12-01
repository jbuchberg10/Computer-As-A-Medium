using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public int healAmount = 10;
    public int maxHealth = 100;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // DEBUG: tells us in the Console what touched the pack
        Debug.Log("Health pack touched by: " + other.name + " (tag: " + other.tag + ")");

        // WEEK 13: the health pack is a prefab that spawns at runtime,
        // so it can't have the Player dragged into a slot ahead of time.
        // Look for PlayerHealth on whatever touched it, or on its parent
        // (in case the collider that touched it is a child of the Player).
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null)
        {
            return;
        }

        // Already at full health? Do nothing.
        if (playerHealth.health >= maxHealth)
        {
            Debug.Log("Player is already at full health, pack stays.");
            return;
        }

        // Heal, but never go above maxHealth
        playerHealth.health += healAmount;
        if (playerHealth.health > maxHealth)
        {
            playerHealth.health = maxHealth;
        }
        Debug.Log("Healed! Health is now " + playerHealth.health);

        // Health pack destroys itself
        Destroy(gameObject);
    }
}
