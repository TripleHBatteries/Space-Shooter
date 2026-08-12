using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public RectTransform healthBarRect;  // Reference to the RectTransform of the health bar image
    public float maxHealth = 10000f;  // Max health value
    public float maxBarWidth = 245f;  // The max width of the health bar in pixels

    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);  // Prevent health from going negative
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        // Calculate the health percentage based on the current health
        float healthPercentage = currentHealth / maxHealth;
        
        // Update the width of the health bar based on the health percentage, but cap it to the maxBarWidth
        healthBarRect.sizeDelta = new Vector2(healthPercentage * maxBarWidth, healthBarRect.sizeDelta.y);
    }
}
