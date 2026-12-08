
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;

    [Header("Player Damage")]
    public int contactDamage = 10;
    public float knockbackForce = 5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sword damage
        if (other.CompareTag("Sword"))
        {
            enemyHealth -= 10;
        }

        // Bullet damage
        if (other.CompareTag("Bullet"))
        {
            enemyHealth -= 10;
            Destroy(other.gameObject);
        }

        // Player contact damage
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.health -= contactDamage;
            }

            PlayerMovement movement = other.GetComponent<PlayerMovement>();

            if (movement != null)
            {
                Vector2 knockbackDirection =
                    (other.transform.position - transform.position).normalized;

                movement.Knockback(knockbackDirection, knockbackForce);
            }
        }

        Death();
    }

    void Death()
    {
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
