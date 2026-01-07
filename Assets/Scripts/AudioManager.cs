using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;  // Sumber audio untuk musik latar
    public AudioSource sfxSource;    // Sumber audio untuk SFX

    [Range(0, 1)]
    public float musicVolume = 0.5f; // Volume default untuk musik
    [Range(0, 1)]
    public float sfxVolume = 1f;   // Volume default untuk SFX

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Pastikan AudioManager tetap ada di setiap scene
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject); // Hapus instance duplikat
            return;
        }

        // Set volume awal
        SetMusicVolume(musicVolume);
        SetSfxVolume(sfxVolume);
        sfxSource.Stop(); 
    }

    // Mengatur volume musik
    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        musicSource.volume = musicVolume;

        // Hentikan musik jika volume 0, atau mainkan jika lebih besar dari 0
        if (musicVolume <= 0)
        {
            musicSource.Pause();
        }
        else
        {
            if (!musicSource.isPlaying) 
            {
                musicSource.Play();
            }
        }
    }

    // Mengatur volume SFX
    public void SetSfxVolume(float volume)
    {
        sfxVolume = volume;
        sfxSource.volume = sfxVolume;

        // Logika Play/Pause untuk SFX
        if (sfxVolume <= 0)
        {
            sfxSource.Pause();
        }
        else
        {
            if (!sfxSource.isPlaying) 
            {
                sfxSource.Play();
            }
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
    {
        sfxSource.PlayOneShot(clip, sfxSource.volume);
    }
    }
}
