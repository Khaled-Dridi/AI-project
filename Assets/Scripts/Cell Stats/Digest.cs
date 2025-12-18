using UnityEngine;
public class Digest : CellStat
{
    public float digestionRate = 1f;
    public bool isDigesting = false;
    public void InitializeDigestion()
    {
        Value = 0;
    }
    public void StartDigestion()
    {
        isDigesting = true;
        Value = Cap;
    }
    public void StopDigestion()
    {
        isDigesting = false;
    }
    public bool IsDigesting()
    {
        return isDigesting;
    }
    public void DepleteDigestion()
    {
        if (isDigesting)
        {
            Value -= digestionRate * GameManager.DeltaTime;
            Value = Mathf.Clamp(Value, 0, Cap);
            if (Value <= 0)
            {
                StopDigestion();
            }
        }
    }
}
