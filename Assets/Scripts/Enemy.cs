using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Configuration")]
    public EnemyType type = EnemyType.A; // Default to type A
    private int scoreValue;

    void Start()
    {
        // Fetch configuration from GameManager based on the assigned type
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager Instance is missing!");
            return;
        }

        EnemyProps props = new EnemyProps();
        bool found = false;

        // Find the matching configuration
        foreach (var config in GameManager.Instance.enemyConfigurations)
        {
            if (config.type == type)
            {
                props = config;
                found = true;
                break;
            }
        }

        if (found)
        {
            scoreValue = props.scoreValue;
            // Apply color to the default Unity object material
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = props.color;
            }
        }
        else
        {
            Debug.LogWarning($"Configuration for Enemy Type {type} not found. Defaulting to 1 point.");
            scoreValue = 1;
        }

        // Ensure the Enemy has the movement script for the lab requirement
        if (GetComponent<EnemyMovement>() == null)
        {
             gameObject.AddComponent<EnemyMovement>();
        }
    }

    // Public method called by the Bullet script
    public void TakeDamage(int damageAmount)
    {
        // Since it's a single-shot elimination, we don't need health tracking.
        // Just report the score and destroy the enemy.

        // Add score before destroying the object
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }

        // Destroy the enemy object
        Destroy(gameObject);
    }
}