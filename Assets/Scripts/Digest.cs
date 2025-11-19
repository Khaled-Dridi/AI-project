using UnityEngine;
public class Digest : CellStat
{
    public int maxDigestion = 100;
    public float digestionRate = 1f;
    public float currentDigestion = 0f;
    public bool isDigesting = false;
    public void InitializeDigestion()
    {
        currentDigestion = 0;
         Cap = maxDigestion;
        Value = currentDigestion;
    }
    public void StartDigestion()
    {
        isDigesting = true;
        currentDigestion = maxDigestion;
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
            currentDigestion -= digestionRate * Time.deltaTime;
            currentDigestion = Mathf.Clamp(currentDigestion, 0, maxDigestion);
            if (currentDigestion <= 0)
            {
                StopDigestion();
            }
        }
    }
}
