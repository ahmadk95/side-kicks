using UnityEngine;
using UnityEngine.UI;

public class StatusBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    public void SetValue(float value, float max)
    {
        fillImage.fillAmount = Mathf.Clamp01(value / max);
    }
}