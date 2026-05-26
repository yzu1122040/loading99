using UnityEngine;

public class Level2BGMManager : MonoBehaviour
{
    [Header("背景音樂 AudioSource")]
    public AudioSource bgmSource;

    void Start()
    {
        if (bgmSource != null)
        {
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }
}