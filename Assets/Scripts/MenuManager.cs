using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("UI Sliders")]
    [SerializeField] private Slider musicSlider;  // Slider untuk mengatur volume musik
    [SerializeField] private Slider sfxSlider;    // Slider untuk mengatur volume SFX

    private void Start()
    {
        // Mengatur nilai awal slider sesuai dengan pengaturan di AudioManager
        musicSlider.value = AudioManager.Instance.musicVolume;
        sfxSlider.value = AudioManager.Instance.sfxVolume;

        // Menambahkan listener ke slider untuk mengubah volume saat slider digeser
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    // Fungsi untuk mengubah volume musik
    public void SetMusicVolume(float volume)
    {
        AudioManager.Instance.SetMusicVolume(volume);
    }

    // Fungsi untuk mengubah volume SFX
    public void SetSfxVolume(float volume)
    {
        AudioManager.Instance.SetSfxVolume(volume);
    }
}
