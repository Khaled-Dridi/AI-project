using UnityEngine;
using UnityEngine.UI;

public class AbilityBar : MonoBehaviour
{
    public Image BarImage;
    public float maxBarValue;
    public float currentBarValue;
    void Start()
    {
        currentBarValue = maxBarValue;
    }
    void Update()
    {
        BarImage.fillAmount = currentBarValue / maxBarValue;
    }
}
