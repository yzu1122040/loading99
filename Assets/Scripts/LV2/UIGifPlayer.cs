using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIGifPlayer : MonoBehaviour
{
    public Image targetImage;
    public Sprite[] frames;

    public float frameRate = 12f;
    public bool playOnEnable = true;
    public bool loop = true;

    Coroutine playCoroutine;

    void OnEnable()
    {
        if (playOnEnable)
        {
            Play();
        }
    }

    void OnDisable()
    {
        Stop();
    }

    public void Play()
    {
        if (targetImage == null || frames == null || frames.Length == 0)
            return;

        Stop();

        playCoroutine = StartCoroutine(PlayRoutine());
    }

    public void Stop()
    {
        if (playCoroutine != null)
        {
            StopCoroutine(playCoroutine);
            playCoroutine = null;
        }
    }

    IEnumerator PlayRoutine()
    {
        int index = 0;
        float delay = 1f / frameRate;

        while (true)
        {
            targetImage.sprite = frames[index];

            yield return new WaitForSecondsRealtime(delay);

            index++;

            if (index >= frames.Length)
            {
                if (loop)
                {
                    index = 0;
                }
                else
                {
                    break;
                }
            }
        }

        playCoroutine = null;
    }
}