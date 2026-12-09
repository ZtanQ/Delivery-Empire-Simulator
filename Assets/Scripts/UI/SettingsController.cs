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

    private void Awake()
    {
        if (vibrationToggle != null)
            vibrationToggle.onValueChanged.AddListener(SetVibration);

        if (masterSlider != null)
            masterSlider.onValueChanged.AddListener(SetMasterVolume);

        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(SetMusicVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    private void OnEnable()
    {
        if (masterSlider != null)
            masterSlider.SetValueWithoutNotify(GameSettings.Master);

        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(GameSettings.Music);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(GameSettings.Sfx);

        if (vibrationToggle != null)
            vibrationToggle.SetIsOnWithoutNotify(GameSettings.Vibration);

        UpdatePercentages();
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