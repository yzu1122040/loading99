using UnityEngine;

public class SituationBGMController : MonoBehaviour
{
    [Header("情境背景音樂")]
    public AudioClip situationBGM;

    [Range(0f, 1f)]
    public float volume = 0.5f;

    private AudioSource audioSource;
    private bool isPlaying = false;

    void Awake()
    {
        Init();
    }

    void Init()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.loop = true;
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }

    public void Play()
    {
        if (situationBGM == null)
        {
            Debug.LogWarning("【SituationBGMController】沒有拖情境音樂");
            return;
        }

        Init();

        if (isPlaying && audioSource.isPlaying && audioSource.clip == situationBGM)
        {
            Debug.Log("【SituationBGMController】情境音樂已經在播放，不重播");
            return;
        }

        if (Level2BGMManager.instance != null)
        {
            Level2BGMManager.instance.PauseMainBGM();
        }

        isPlaying = true;

        audioSource.Stop();
        audioSource.clip = situationBGM;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.Play();

        Debug.Log("【SituationBGMController】開始播放情境音樂");
    }

    public void StopOnly()
    {
        isPlaying = false;

        Init();

        audioSource.Stop();
        audioSource.clip = null;

        Debug.Log("【SituationBGMController】停止情境音樂，不恢復主背景");
    }

    public void StopAndResumeMainBGM()
    {
        StopOnly();

        if (Level2BGMManager.instance != null)
        {
            Level2BGMManager.instance.ResumeMainBGM();
        }

        Debug.Log("【SituationBGMController】停止情境音樂，恢復主背景");
    }

    public bool IsPlaying()
    {
        Init();
        return isPlaying && audioSource.isPlaying;
    }
}