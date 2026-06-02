using UnityEngine;

public class Level2BGMManager : MonoBehaviour
{
    public static Level2BGMManager instance;

    [Header("背景音樂 AudioSource")]
    public AudioSource bgmSource;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (bgmSource != null)
        {
            bgmSource.loop = true;

            if (!bgmSource.isPlaying)
                bgmSource.Play();
        }
    }

    public void PauseMainBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Pause();
        }
    }

    public void ResumeMainBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.UnPause();
        }
    }
}