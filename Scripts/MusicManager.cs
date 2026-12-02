using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioClip bgMusic;
    [Range(0f, 1f)]
    public float volume = 0.5f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        PlayMusic(bgMusic);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null)
            return;

        if (clip != null)
            bgMusic = clip;

        if (bgMusic == null)
            return;

        musicSource.clip = bgMusic;
        musicSource.loop = true;
        musicSource.volume = volume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void PauseMusic()
    {
        if (musicSource != null)
            musicSource.Pause();
    }

    public void ResumeMusic()
    {
        if (musicSource != null)
            musicSource.UnPause();
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (musicSource != null)
            musicSource.volume = volume;
    }
}