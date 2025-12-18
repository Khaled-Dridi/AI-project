using UnityEngine;
using UnityEngine.Events;
public class HealthBase : CellStat
{
    protected UnityEvent onDeathEvent = new UnityEvent();
    public void InitializeHealth(UnityEvent onDeathEvent)
    {
        Value = Cap;
        this.onDeathEvent = onDeathEvent;
    }
    public virtual void TakeDamage(int amount)
    {
        Value -= amount;
        Value = Mathf.Clamp(Value, 0, Cap);
        if (Value <= 0)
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