
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Button closeButton;

    const string VolumeKey = "volume";
    const string QualityKey = "quality";

    // dipanggil MainMenu saat scene mulai
    public static void ApplySaved()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        int q = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()),
                            0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(q);
    }

    void Awake()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));

        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;

        volumeSlider.onValueChanged.AddListener(v =>
        {
            AudioListener.volume = v;
            PlayerPrefs.SetFloat(VolumeKey, v);
        });
        qualityDropdown.onValueChanged.AddListener(i =>
        {
            QualitySettings.SetQualityLevel(i);
            PlayerPrefs.SetInt(QualityKey, i);
        });
        closeButton.onClick.AddListener(Close);
    }

    void OnEnable()
    {
        // tampilkan nilai tersimpan tiap panel dibuka
        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(VolumeKey, 1f));
        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
    }

    public void Open() => gameObject.SetActive(true);

    public void Close()
    {
        PlayerPrefs.Save();
        gameObject.SetActive(false);
    }
}