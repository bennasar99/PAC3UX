using UnityEngine;
using UnityEngine.UI;

public class SubtitleOnOff : MonoBehaviour
{
    [SerializeField] private GameObject subtitles;

    private Toggle toggle;

    void Start()
    {
        toggle = GetComponent<Toggle>();

        toggle.onValueChanged.AddListener(OnToggleChanged);

        // Aplicar l'estat inicial
        subtitles.SetActive(toggle.isOn);
    }

    private void OnToggleChanged(bool isOn)
    {
        subtitles.SetActive(isOn);
    }
}
