using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class FamilyTransitionPlayer : MonoBehaviour
{
    [Header("轉場總 Panel")]
    public GameObject transitionPanel;

    [Header("顯示影片的 RawImage")]
    public RawImage rawImage;

    [Header("影片播放器")]
    public VideoPlayer videoPlayer;

    [Header("唯一轉場影片")]
    public VideoClip transitionClip;

    [Header("影片播放秒數")]
    public float transitionTime = 2.5f;

    public void PlayTransition(System.Action onFinished)
    {
        // 開啟轉場畫面
        if (transitionPanel != null)
            transitionPanel.SetActive(true);

        // 顯示影片
        if (rawImage != null)
            rawImage.enabled = true;

        // 沒影片播放器直接跳過
        if (videoPlayer == null)
        {
            onFinished?.Invoke();
            return;
        }

        // 指定影片
        videoPlayer.clip = transitionClip;

        // 停止之前 Coroutine
        StopAllCoroutines();

        // 開始播放
        StartCoroutine(PlayVideo(onFinished));
    }

    IEnumerator PlayVideo(System.Action onFinished)
    {
        // 重播
        videoPlayer.Stop();
        videoPlayer.time = 0;

        // 播放影片
        videoPlayer.Play();

        // 等影片時間
        yield return new WaitForSecondsRealtime(transitionTime);

        // 關影片
        videoPlayer.Stop();

        // 隱藏影片
        if (rawImage != null)
            rawImage.enabled = false;

        // 關閉轉場 Panel
        if (transitionPanel != null)
            transitionPanel.SetActive(false);

        // 立刻顯示身份卡（此時會同步播放出卡音效）
        onFinished?.Invoke();
    }
}