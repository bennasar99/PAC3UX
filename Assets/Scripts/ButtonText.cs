
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class ButtonText : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private TMP_Text[] texts;
    private Color[] originalColors;

    public GameObject panelToClose = null;

    public GameObject panelToOpen;

    private Button button;

    void Start()
    {
        texts = GetComponentsInChildren<TMP_Text>();

        originalColors = new Color[texts.Length];

        for (int i = 0; i < texts.Length; i++)
        {
            originalColors[i] = texts[i].color;
        }

        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnPressed);
        }
    }

    public void OnPressed()
    {
        if (panelToClose == null)
        {
            transform.parent.gameObject.SetActive(false);
        }
        else
        {
            panelToClose.SetActive(false);
        }

        panelToOpen.SetActive(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        foreach (TMP_Text text in texts)
        {
            text.color = Color.white;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].color = originalColors[i];
        }
    }
}
