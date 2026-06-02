using UnityEngine;

public class GameSoundManager : MonoBehaviour
{
    public static GameSoundManager instance;

    [Header("泥巴音效")]
    public AudioClip mudSound;
    public float mudSoundDuration = 3f;

    [Range(0f, 1f)]
    public float mudVolume = 1f;

    public float mudVolumeScale = 2f;

    [Header("施工區音效")]
    public AudioClip constructionSound;
    public float constructionSoundDuration = 2f;

    [Range(0f, 1f)]
    public float constructionVolume = 1f;

    public float constructionVolumeScale = 2f;

    void Awake()
    {
        instance = this;
    }

    public void PlayMudSound()
    {
        PlaySoundLimited(
            mudSound,
            mudSoundDuration,
            mudVolume,
            mudVolumeScale
        );
    }

    public void PlayConstructionSound()
    {
        PlaySoundLimited(
            constructionSound,
            constructionSoundDuration,
            constructionVolume,
            constructionVolumeScale
        );
    }

    void PlaySoundLimited(
        AudioClip clip,
        float duration,
        float volume,
        float volumeScale)
    {
        if (clip == null)
        {
            Debug.LogWarning("音效沒有放！");
            return;
        }

        GameObject temp = new GameObject("TempAudio");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.spatialBlend = 0f;
        audio.volume = volume;

        audio.PlayOneShot(clip, volumeScale);

        Destroy(temp, duration);
    }
}