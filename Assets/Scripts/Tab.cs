
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Tab : MonoBehaviour
{
    private TMP_Text[] texts;
    private Color[] originalColors;

    public GameObject panelToOpen;

    private Toggle toggle;

    [SerializeField] private Color selectedColor = Color.white;

    void Start()
    {
        texts = GetComponentsInChildren<TMP_Text>();

        originalColors = new Color[texts.Length];

        for (int i = 0; i < texts.Length; i++)
        {
            originalColors[i] = texts[i].color;
        }

        toggle = GetComponent<Toggle>();

        toggle.onValueChanged.AddListener(OnToggleChanged);

        OnToggleChanged(toggle.isOn);
    }

    private void OnToggleChanged(bool isOn)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].color = isOn ? selectedColor : originalColors[i];
        }

        if (isOn)
        {
            OnPressed();
        }
    }

    private void OnPressed()
    {
        Tab[] siblingTabs = transform.parent.GetComponentsInChildren<Tab>();

        foreach (Tab tab in siblingTabs)
        {
            if (tab != this && tab.panelToOpen != null)
            {
                tab.panelToOpen.SetActive(false);
            }
        }

        panelToOpen.SetActive(true);
    }
}
