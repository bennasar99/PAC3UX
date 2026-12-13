using UnityEngine;
using UnityEngine.InputSystem;

public class HUD : MonoBehaviour
{
    [SerializeField] private GameObject objectToActivate;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            objectToActivate.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}