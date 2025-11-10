using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Scaling Transformation (Pulsating)")]
    public float scaleSpeed = 2f;
    public float scaleAmount = 0.5f;
    private Vector3 originalScale;

    [Header("Translation Transformation (Movement)")]
    public float moveSpeed = 1.5f;
    public float moveRadius = 3f;
    public Vector3 centerPoint; // Define the center of the movement area

    void Start()
    {
        // Store the initial scale for the pulsating effect base
        originalScale = transform.localScale;

        // Set the movement center to the starting position of the enemy
        centerPoint = transform.position;
    }

    void Update()
    {
        // --- 1. Scaling Transformation (Pulsating Effect) ---
        ApplyScalingTransformation();

        // --- 2. Translation Transformation (Circular Movement) ---
        ApplyMovementTransformation();
    }

    // Implements the pulsating (scaling) transformation
    private void ApplyScalingTransformation()
    {
        // Use the Sine function to generate a smooth, oscillating value between -1 and 1
        float pulse = Mathf.Sin(Time.time * scaleSpeed) * scaleAmount;

        // Apply the pulse to the original scale
        // This is a vector multiplication (uniform scaling matrix application conceptually)
        Vector3 newScale = originalScale + new Vector3(pulse, pulse, pulse);

        // Apply the transformation
        transform.localScale = newScale;
    }

    // Implements the movement (translation) transformation
    private void ApplyMovementTransformation()
    {
        // Use sine and cosine to generate coordinates for circular movement
        float xOffset = Mathf.Cos(Time.time * moveSpeed) * moveRadius;
        float zOffset = Mathf.Sin(Time.time * moveSpeed) * moveRadius;

        // Create the new position vector (Translation Matrix application conceptually)
        Vector3 newPosition = centerPoint + new Vector3(xOffset, 0, zOffset);

        // Apply the transformation
        transform.position = newPosition;
    }
}