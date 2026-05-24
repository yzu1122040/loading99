using UnityEngine;
using System.Collections;

public class VideoToChoice : MonoBehaviour
{
    [Header("影片播放幾秒")]
    public float videoTime = 6f;

    [Header("影片畫面")]
    public GameObject videoScreen;

    [Header("播完後出現的選擇頁")]
    public GameObject choicePanel;

    void OnEnable()
    {
        StartCoroutine(SwitchToChoice());
    }

    IEnumerator SwitchToChoice()
    {
        if (choicePanel != null)
            choicePanel.SetActive(false);

        if (videoScreen != null)
            videoScreen.SetActive(true);

        yield return new WaitForSecondsRealtime(videoTime);

        if (videoScreen != null)
            videoScreen.SetActive(false);

        if (choicePanel != null)
            choicePanel.SetActive(true);
    }
}