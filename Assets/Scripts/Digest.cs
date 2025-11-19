using UnityEngine;
[System.Serializable]
public class Digest
{
    public float maxDigestion = 100f;
    public float digestionRate = 1f;
    public float currentDigestion = 0f;
    public bool isDigesting = false;
    public void InitializeDigestion()
    {
        currentDigestion = 0;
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
            currentDigestion -= digestionRate * Time.fixedDeltaTime;
            currentDigestion = Mathf.Clamp(currentDigestion, 0, maxDigestion);
            if (currentDigestion <= 0)
            {
                StopDigestion();
            }
        }
    }
}
