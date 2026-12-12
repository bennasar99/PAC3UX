using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Tabs : MonoBehaviour
{
    [SerializeField] private Toggle initialTab;

    private void Start()
    {
        initialTab.Select();
    }
}