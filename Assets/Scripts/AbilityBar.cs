using UnityEngine;
using UnityEngine.UI;

public class AbilityBar : MonoBehaviour
{
    public Image BarImage;
    public float maxBarValue;
    public float currentBarValue;
    private float lastBarValue;
    
    void Start()
    {
        currentBarValue = maxBarValue;
        lastBarValue = currentBarValue;
        UpdateBar();
    }
    
    void Update()
    {
        // Only update UI when value changes (avoid unnecessary canvas rebuilds)
        if (Mathf.Abs(currentBarValue - lastBarValue) > 0.01f)
        {
            UpdateBar();
            lastBarValue = currentBarValue;
        }
    }
    
    private void UpdateBar()
    {
        BarImage.fillAmount = currentBarValue / maxBarValue;
    }
}
