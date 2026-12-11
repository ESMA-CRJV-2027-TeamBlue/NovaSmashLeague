using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    [Tooltip("The maximum health")]
    public float maxHealth = 100f;
    [Tooltip("The current health, if it reaches 0 this component is dead")]
    public float currentHealth;
    public bool isAlive => currentHealth > 0;

    [Header("Events")]
    [Tooltip("Fired when this component updated its value")]
    public UnityEvent OnHealthChanged;
    
    private void Start()
    {
        FullHeal();
    }

    /// <summary>
    /// Sets the health to the maximum
    /// </summary>
    public void FullHeal()
    {
        ChangeHealth(maxHealth);
    }

    /// <summary>
    /// Remove health from the current amount
    /// </summary>
    /// <param name="damage">How much health to remove</param>
    public void TakeDamage(float damage)
    {
        ChangeHealth(currentHealth - damage);
    }

    /// <summary>
    /// Set currentHealth to a new amount.
    /// It will be clamped between 0 and maximumHealth
    /// </summary>
    /// <param name="newHealth">The new health</param>
    public void ChangeHealth(float newHealth)
    {
        currentHealth = Mathf.Clamp(newHealth, 0 , maxHealth);
        OnHealthChanged?.Invoke();
    }

    /// <summary>
    /// Set health to 0
    /// </summary>
    public void Kill()
    {
        ChangeHealth(0);
    }
}
