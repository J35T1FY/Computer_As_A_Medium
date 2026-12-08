
using UnityEngine;
using System.Collections;

public class Trap : MonoBehaviour
{
    public PlayerHealth playerHealth;

    [Header("Hole Settings")]
    public float disappearDuration = 1f;
    public float teleportDistance = 2f;

    private bool playerTrapped = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Feet") && !playerTrapped)
        {
            playerTrapped = true;

            // Find the actual player (parent of Feet collider)
            GameObject player = other.transform.root.gameObject;

            // Damage player
            playerHealth.health -= 10;

            // Start falling effect
            StartCoroutine(FallIntoHole(player));
        }
    }

    IEnumerator FallIntoHole(GameObject player)
    {
        // Get player components
        SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();
        Collider2D playerCollider = player.GetComponent<Collider2D>();
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        // Find the sword
        GameObject sword = GameObject.FindGameObjectWithTag("Sword");

        // Remember original position
        Vector3 originalPosition = player.transform.position;

        // Stop all momentum and physics
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        // Disable movement and collision
        if (movement != null)
            movement.enabled = false;

        if (playerCollider != null)
            playerCollider.enabled = false;

        // Hide player
        if (sprite != null)
            sprite.enabled = false;

        // Hide sword
        if (sword != null)
            sword.SetActive(false);

        // Wait while player is in the hole
        yield return new WaitForSeconds(disappearDuration);

        // Calculate direction away from trap
        Vector2 direction =
            (originalPosition - transform.position).normalized;

        // Move player away from trap
        player.transform.position =
            originalPosition + (Vector3)(direction * teleportDistance);

        // Restore physics
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = true;
        }

        // Show player
        if (sprite != null)
            sprite.enabled = true;

        if (playerCollider != null)
            playerCollider.enabled = true;

        // Show sword
        if (sword != null)
            sword.SetActive(true);

        // Restore movement
        if (movement != null)
            movement.enabled = true;

        playerTrapped = false;
    }
}
