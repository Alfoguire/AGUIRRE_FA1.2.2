using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float destructionDelay = 0.05f;

    void OnTriggerEnter(Collider other)
    {
        // Check if the projectile hit an Enemy
        Enemy enemy = other.GetComponent<Enemy>();

        if (enemy != null)
        {
            // The single projectile hit eliminates the enemy.
            // This satisfies the "Combat Interaction" requirement.
            enemy.TakeDamage(1);
        }
        
        // Destroy the bullet shortly after impact to simulate impact (even on miss)
        Destroy(gameObject, destructionDelay);
    }

    // If the bullet uses a Rigidbody and relies on physics, we might prefer OnCollisionEnter
    void OnCollisionEnter(Collision collision)
    {
        // Check if the projectile hit an Enemy
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();

        if (enemy != null)
        {
            // Single hit eliminates the enemy
            enemy.TakeDamage(1);
        }

        // Destroy the bullet shortly after impact
        Destroy(gameObject, destructionDelay);
    }
}