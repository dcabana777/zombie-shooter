using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lightweight persistent options menu. Master volume uses AudioListener.volume,
/// so it affects every AudioSource regardless of mixer routing. Look sensitivity
/// is optional and currently affects first-person mouse look only.
/// </summary>
public class OptionsMenuController : MonoBehaviour
{
    public const string MasterVolumePlayerPrefsKey = "MasterVolume";

    public bool IsOpen => optionsPanel != null && optionsPanel.activeSelf;

    [Header("UI")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeValueText;

    [Header("Optional Sensitivity")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Text sensitivityValueText;

    [Header("Defaults")]
    [SerializeField, Range(0f, 1f)] private float defaultVolume = 1f;
    [SerializeField, Range(0.25f, 2f)] private float defaultSensitivity = 1f;

    private void Awake()
    {
        float volume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumePlayerPrefsKey, defaultVolume));
        float sensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(
            FirstPersonController.SensitivityPlayerPrefsKey,
            defaultSensitivity), 0.25f, 2f);

        ApplyVolume(volume);
        ApplySensitivity(sensitivity);

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.SetValueWithoutNotify(volume);
            volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = 0.25f;
            sensitivitySlider.maxValue = 2f;
            sensitivitySlider.SetValueWithoutNotify(sensitivity);
            sensitivitySlider.onValueChanged.AddListener(SetLookSensitivity);
        }

        UpdateLabels(volume, sensitivity);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(SetMasterVolume);

        if (sensitivitySlider != null)
            sensitivitySlider.onValueChanged.RemoveListener(SetLookSensitivity);
    }

    public void OpenOptions()
    {
        GameAudioController.PlayButtonClick();

        if (optionsPanel != null)
            optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        GameAudioController.PlayButtonClick();
        PlayerPrefs.Save();

        if (optionsPanel != null)
            optionsPanel.SetActive(false);
    }

    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterVolumePlayerPrefsKey, value);
        ApplyVolume(value);

        if (volumeValueText != null)
            volumeValueText.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }

    public void SetLookSensitivity(float value)
    {
        value = Mathf.Clamp(value, 0.25f, 2f);
        PlayerPrefs.SetFloat(FirstPersonController.SensitivityPlayerPrefsKey, value);
        ApplySensitivity(value);

        if (sensitivityValueText != null)
            sensitivityValueText.text = $"{value:0.00}x";
    }

    private static void ApplyVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
    }

    private static void ApplySensitivity(float value)
    {
        FirstPersonController controller = FindAnyObjectByType<FirstPersonController>();
        if (controller != null)
            controller.SetSensitivityMultiplier(value);
    }

    private void UpdateLabels(float volume, float sensitivity)
    {
        if (volumeValueText != null)
            volumeValueText.text = $"{Mathf.RoundToInt(volume * 100f)}%";

        if (sensitivityValueText != null)
            sensitivityValueText.text = $"{sensitivity:0.00}x";
    }
}
