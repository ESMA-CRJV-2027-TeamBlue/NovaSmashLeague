using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    public float maxLife = 100f;
    public float currentLife;
    public bool isAlive;

    public UnityEvent OnDeath;
    public UnityEvent OnHealthChanged;
    
    private void Start()
    {
        currentLife = maxLife;
        isAlive = true;
    }

    public void TakeDamage(float damage)
    {
        OnHealthChanged?.Invoke();
        Die();
    }

    public void Die()
    {
        isAlive = false;
        OnDeath.Invoke();
    }
}
