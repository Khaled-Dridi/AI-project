using UnityEngine;

public abstract class CellAbilities : MonoBehaviour
{
    [SerializeField] private float StaminaValue;
    [SerializeField] private int SplitCount;
    [SerializeField] private int MaxSplitCount=2;
    public virtual float GetStaminaValue() { return StaminaValue; }
    public virtual int GetSplitCount() { return SplitCount; }
    public virtual void Split() { if (SplitCount < MaxSplitCount) return; }

}
