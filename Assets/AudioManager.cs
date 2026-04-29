using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public bool isMuted = false;

    public AudioSource musicSource; // 👈 drag this in inspector
    public AudioClip backgroundMusic;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        ApplyMute();

        PlayMusic();
    }

    void PlayMusic()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        ApplyMute();

        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    void ApplyMute()
    {
        AudioListener.pause = isMuted;
    }
}