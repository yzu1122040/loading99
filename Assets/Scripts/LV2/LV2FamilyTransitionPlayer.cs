using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class LV2FamilyTransitionPlayer : MonoBehaviour
{
    [Header("轉場總 Panel")]
    public GameObject transitionPanel;

    [Header("Canvas Group")]
    public CanvasGroup transitionCanvasGroup;

    [Header("影片 RawImage")]
    public RawImage rawImage;

    [Header("影片播放器")]
    public VideoPlayer videoPlayer;

    [Header("豪門影片")]
    public VideoClip moneyFamilyClip;

    [Header("菁英影片")]
    public VideoClip eliteFamilyClip;

    [Header("溫馨影片")]
    public VideoClip loveFamilyClip;

    [Header("播放秒數")]
    public float transitionTime = 4f;

    private bool isPlaying = false;

    void Awake()
    {
        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.Stop();
            videoPlayer.SetDirectAudioMute(0, true);
        }

        HideTransition();
    }

    public void StartFamilyTransition(System.Action onFinished)
    {
        if (isPlaying) return;

        StartCoroutine(TransitionRoutine(onFinished));
    }

    IEnumerator TransitionRoutine(System.Action onFinished)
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
            string family = GameManager.instance.finalFamily;

            if (family == "豪門家庭")
                return moneyFamilyClip;

            if (family == "菁英家庭")
                return eliteFamilyClip;

            if (family == "溫馨家庭")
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
            transitionCanvasGroup.blocksRaycasts = true;
            transitionCanvasGroup.interactable = true;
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
            transitionCanvasGroup.blocksRaycasts = false;
            transitionCanvasGroup.interactable = false;
        }

        if (rawImage != null)
            rawImage.enabled = false;
    }
}