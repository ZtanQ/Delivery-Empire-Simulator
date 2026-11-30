using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Percentage Labels")]
    [SerializeField] private TMP_Text masterPercent;
    [SerializeField] private TMP_Text musicPercent;
    [SerializeField] private TMP_Text sfxPercent;

    [Header("Vibration")]
    [SerializeField] private Toggle vibrationToggle;

    private void Start()
    {
        masterSlider.SetValueWithoutNotify(GameSettings.Master);
        musicSlider.SetValueWithoutNotify(GameSettings.Music);
        sfxSlider.SetValueWithoutNotify(GameSettings.Sfx);

        vibrationToggle.SetIsOnWithoutNotify(GameSettings.Vibration);
        vibrationToggle.onValueChanged.AddListener(SetVibration);

        UpdatePercentages();

        masterSlider.onValueChanged.AddListener(SetMasterVolume);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    private void SetMasterVolume(float value)
    {
        GameSettings.Master = value;
        UpdatePercentages();
    }

    private void SetMusicVolume(float value)
    {
        GameSettings.Music = value;
        UpdatePercentages();
    }

    private void SetSfxVolume(float value)
    {
        GameSettings.Sfx = value;
        UpdatePercentages();
    }

    private void UpdatePercentages()
    {
        masterPercent.text = $"{Mathf.RoundToInt(GameSettings.Master * 100f)}%";
        musicPercent.text = $"{Mathf.RoundToInt(GameSettings.Music * 100f)}%";
        sfxPercent.text = $"{Mathf.RoundToInt(GameSettings.Sfx * 100f)}%";
    }

    private void SetVibration(bool value)
    {
        GameSettings.Vibration = value;
    }
}