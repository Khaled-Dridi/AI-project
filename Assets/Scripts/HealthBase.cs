using UnityEngine;
using UnityEngine.Events;
public class HealthBase : MonoBehaviour
{
    public int maxHealth;
    public float currentHealth;
    protected UnityEvent onDeathEvent = new UnityEvent();
    public void InitializeHealth(UnityEvent onDeathEvent)
    {
        currentHealth = maxHealth;
        this.onDeathEvent = onDeathEvent;
    }
    public virtual void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public virtual void Die()
    {
        // Default die behavior
        onDeathEvent.Invoke();
    }
}