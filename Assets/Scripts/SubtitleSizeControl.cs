using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SubtitleSizeControl : MonoBehaviour
{
    [SerializeField] private TMP_Text subtitleText;

    private Slider slider;
    private float originalSize;

    void Start()
    {
        slider = GetComponent<Slider>();

        // Mida original
        originalSize = subtitleText.fontSize;

        // Rangs
        slider.minValue = 0.5f;
        slider.maxValue = 1.5f;
        slider.value = 1f;

        slider.onValueChanged.AddListener(ChangeSubtitleSize);

        // Mida inicial
        ChangeSubtitleSize(slider.value);
    }

    private void ChangeSubtitleSize(float value)
    {
        subtitleText.fontSize = originalSize * value;
    }
}
