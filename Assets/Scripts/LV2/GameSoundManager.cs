using UnityEngine;

public class GameSoundManager : MonoBehaviour
{
    public static GameSoundManager instance;

    [Header("泥巴音效")]
    public AudioClip mudSound;
    public float mudSoundDuration = 3f;

    [Header("施工區音效")]
    public AudioClip constructionSound;
    public float constructionSoundDuration = 2f;

    [Header("音量")]
    [Range(0f, 1f)]
    public float volume = 1f;

    void Awake()
    {
        instance = this;
    }

    public void PlayMudSound()
    {
        PlaySoundLimited(mudSound, mudSoundDuration);
    }

    public void PlayConstructionSound()
    {
        PlaySoundLimited(constructionSound, constructionSoundDuration);
    }

    void PlaySoundLimited(AudioClip clip, float duration)
    {
        if (clip == null)
        {
            Debug.LogWarning("音效沒有放！");
            return;
        }

        GameObject temp = new GameObject("TempAudio");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.clip = clip;
        audio.volume = volume;
        audio.spatialBlend = 0f;
        audio.Play();

        Destroy(temp, duration);
    }
}