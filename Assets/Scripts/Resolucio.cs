
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class Resolucio : MonoBehaviour
{
    private TMP_Dropdown dropdown;

    private Resolution[] resolutions;
    private List<Resolution> availableResolutions;

    void Start()
    {
        dropdown = GetComponent<TMP_Dropdown>();

        // Obtenir resolucions disponibles i eliminar duplicats
        resolutions = Screen.resolutions;

        availableResolutions = resolutions
            .GroupBy(r => new { r.width, r.height })
            .Select(g => g.OrderByDescending(r => r.refreshRateRatio.value).First())
            .OrderBy(r => r.width)
            .ThenBy(r => r.height)
            .ToList();

        // Crear opcions del Dropdown
        List<string> options = new List<string>();

        foreach (Resolution resolution in availableResolutions)
        {
            options.Add($"{resolution.width} x {resolution.height}");
        }

        dropdown.ClearOptions();
        dropdown.AddOptions(options);

        // Seleccionar la resolució actual
        int currentIndex = availableResolutions.FindIndex(r =>
            r.width == Screen.width && r.height == Screen.height);

        dropdown.value = currentIndex >= 0 ? currentIndex : 0;
        dropdown.RefreshShownValue();

        // Escoltar canvis
        dropdown.onValueChanged.AddListener(ChangeResolution);
    }

    private void ChangeResolution(int index)
    {
        Resolution resolution = availableResolutions[index];

        Screen.SetResolution(
            resolution.width,
            resolution.height,
            Screen.fullScreenMode,
            resolution.refreshRateRatio
        );
    }
}
