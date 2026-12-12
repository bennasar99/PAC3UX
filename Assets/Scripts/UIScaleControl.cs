using UnityEngine;
using UnityEngine.UI;

public class UIScaleControl : MonoBehaviour
{
    [SerializeField] private CanvasScaler canvasScaler;

    private Slider slider;
    private Vector2 originalResolution;

    void Start()
    {
        slider = GetComponent<Slider>();

        originalResolution = canvasScaler.referenceResolution;

        slider.minValue = 0.5f;
        slider.maxValue = 1.5f;
        slider.value = 1f;

        slider.onValueChanged.AddListener(ChangeUIScale);

        ChangeUIScale(slider.value);
    }

    private void ChangeUIScale(float value)
    {
        canvasScaler.referenceResolution = originalResolution / (Mathf.Sqrt(value));
    }
}