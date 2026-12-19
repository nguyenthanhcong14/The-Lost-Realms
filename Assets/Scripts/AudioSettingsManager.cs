using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class AudioSettingsManager : MonoBehaviour
{
    [Header("UI Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private Bus musicBus;
    private Bus sfxBus;

    private const string MUSIC_PREF_KEY = "MusicVolume";
    private const string SFX_PREF_KEY = "SFXVolume";

    private void Awake()
    {
        // Lấy tham chiếu 2 Bus từ FMOD
        musicBus = RuntimeManager.GetBus("bus:/BGM");
        sfxBus = RuntimeManager.GetBus("bus:/SFX");
    }

    private void Start()
    {
        // Tải mức âm lượng đã lưu từ lần trước (mặc định là 0.8 nếu mở lần đầu)
        float savedMusicVol = PlayerPrefs.GetFloat(MUSIC_PREF_KEY, 0.8f);
        float savedSfxVol = PlayerPrefs.GetFloat(SFX_PREF_KEY, 0.8f);

        // Cập nhật vị trí thanh kéo và áp dụng âm lượng ngay khi mở UI
        if (musicSlider != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;
            musicSlider.value = savedMusicVol;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;
            sfxSlider.value = savedSfxVol;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        SetMusicVolume(savedMusicVol);
        SetSFXVolume(savedSfxVol);
    }

    public void SetMusicVolume(float volume)
    {
        musicBus.setVolume(volume);
        PlayerPrefs.SetFloat(MUSIC_PREF_KEY, volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        sfxBus.setVolume(volume);
        PlayerPrefs.SetFloat(SFX_PREF_KEY, volume);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        // Gỡ sự kiện để tránh lỗi khi đóng/chuyển Scene
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
    }
}