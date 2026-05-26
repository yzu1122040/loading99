using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class FamilyTransitionPlayer : MonoBehaviour
{
    public GameObject transitionPanel;
    public CanvasGroup transitionCanvasGroup;
    public RawImage rawImage;
    public VideoPlayer videoPlayer;

    public VideoClip moneyFamilyClip;
    public VideoClip eliteFamilyClip;
    public VideoClip loveFamilyClip;

    public float transitionTime = 4f;

    private bool isPlaying = false;

    void Awake()
    {
        HideTransition();

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.Stop();
            videoPlayer.SetDirectAudioMute(0, true);
        }
    }

    public void PlayTransition(System.Action onFinished)
    {
        if (isPlaying) return;
        StartCoroutine(PlayTransitionRoutine(onFinished));
    }

    IEnumerator PlayTransitionRoutine(System.Action onFinished)
    {
        isPlaying = true;

        ShowTransition();

        VideoClip selectedClip = GetFamilyClip();

        if (videoPlayer != null && selectedClip != null)
        {
            videoPlayer.Stop();
            videoPlayer.clip = selectedClip;
            videoPlayer.time = 0;
            videoPlayer.SetDirectAudioMute(0, false);
            videoPlayer.Play();
        }

        yield return new WaitForSecondsRealtime(transitionTime);

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.SetDirectAudioMute(0, true);
        }

        HideTransition();

        isPlaying = false;
        onFinished?.Invoke();
    }

    VideoClip GetFamilyClip()
    {
        if (GameManager.instance != null)
        {
            if (GameManager.instance.finalFamily == "豪門家庭")
                return moneyFamilyClip;

            if (GameManager.instance.finalFamily == "菁英家庭")
                return eliteFamilyClip;

            if (GameManager.instance.finalFamily == "溫馨家庭")
                return loveFamilyClip;
        }

        return loveFamilyClip;
    }

    void ShowTransition()
    {
        if (transitionPanel != null)
            transitionPanel.SetActive(true);

        if (transitionCanvasGroup != null)
        {
            transitionCanvasGroup.alpha = 1f;
            transitionCanvasGroup.interactable = true;
            transitionCanvasGroup.blocksRaycasts = true;
        }

        if (rawImage != null)
            rawImage.enabled = true;
    }

    void HideTransition()
    {
        if (transitionPanel != null)
            transitionPanel.SetActive(true);

        if (transitionCanvasGroup != null)
        {
            transitionCanvasGroup.alpha = 0f;
            transitionCanvasGroup.interactable = false;
            transitionCanvasGroup.blocksRaycasts = false;
        }

        if (rawImage != null)
            rawImage.enabled = false;
    }
}