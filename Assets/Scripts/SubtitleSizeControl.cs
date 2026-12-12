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

        // Guardar la mida original
        originalSize = subtitleText.fontSize;

        // Configurar el rang del Slider
        slider.minValue = 0.5f;
        slider.maxValue = 1.5f;
        slider.value = 1f;

        // Escoltar canvis
        slider.onValueChanged.AddListener(ChangeSubtitleSize);

        // Aplicar mida inicial
        ChangeSubtitleSize(slider.value);
    }

    private void ChangeSubtitleSize(float value)
    {
        subtitleText.fontSize = originalSize * value;
    }
}
