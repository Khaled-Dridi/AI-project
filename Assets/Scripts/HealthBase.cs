using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class HealthBase
{
    public float maxHealth;
    public float currentHealth;
    [SerializeField] protected UnityEvent onDeathEvent = new UnityEvent();
    public void InitializeHealth(UnityEvent onDeathEvent)
    {
        currentHealth = maxHealth;
        this.onDeathEvent = onDeathEvent;
       
    }
    public virtual void TakeDamage(float amount)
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
        Debug.Log("Entity has died.");
        onDeathEvent.Invoke();
    }
}