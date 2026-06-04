using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndingController : MonoBehaviour
{
    public static EndingController instance;

    [Header("成功統計 UI Panel")]
    public GameObject idolEndingPanel;

    [Header("成功統計 UI 腳本")]
    public IdolEndingUI idolEndingUI;

    [Header("成功 UI 停留幾秒後播放成功影片")]
    public float successUIShowTime = 3f;

    [Header("成功影片")]
    public GameObject successVideoPanel;
    public VideoPlayer successVideoPlayer;

    [Header("失敗影片")]
    public GameObject failVideoPanel;
    public VideoPlayer failVideoPlayer;

    [Header("成功結束後自動回封面 Scene")]
    public string startSceneName = "Run_1(0430)";

    [Header("成功影片播完後延遲幾秒回封面")]
    public float returnDelayAfterVideo = 0.5f;

    private bool successStarted = false;
    private bool failStarted = false;
    private bool returningToStart = false;

    private Coroutine successVideoRoutine;
    private Coroutine returnRoutine;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (idolEndingPanel != null)
            idolEndingPanel.SetActive(false);

        if (successVideoPanel != null)
            successVideoPanel.SetActive(false);

        if (failVideoPanel != null)
            failVideoPanel.SetActive(false);

        if (successVideoPlayer != null)
        {
            successVideoPlayer.playOnAwake = false;
            successVideoPlayer.isLooping = false;
            successVideoPlayer.Stop();

            successVideoPlayer.loopPointReached -= OnSuccessVideoFinished;
            successVideoPlayer.loopPointReached += OnSuccessVideoFinished;
        }

        if (failVideoPlayer != null)
        {
            failVideoPlayer.playOnAwake = false;
            failVideoPlayer.isLooping = false;
            failVideoPlayer.Stop();

            failVideoPlayer.loopPointReached -= OnFailVideoFinished;
            failVideoPlayer.loopPointReached += OnFailVideoFinished;
        }

        Debug.Log("【EndingController】Start 完成");
    }

    public void ShowIdolEnding()
    {
        Debug.Log("【EndingController】收到 ShowIdolEnding()");

        if (failStarted)
        {
            Debug.LogWarning("【EndingController】已經進入失敗流程，不顯示成功 UI");
            return;
        }

        successStarted = true;

        if (failVideoPlayer != null)
            failVideoPlayer.Stop();

        if (failVideoPanel != null)
            failVideoPanel.SetActive(false);

        if (successVideoPanel != null)
            successVideoPanel.SetActive(false);

        if (idolEndingPanel != null)
        {
            idolEndingPanel.SetActive(true);
            idolEndingPanel.transform.SetAsLastSibling();
            Debug.Log("【EndingController】IdolEndingPanel 已打開");
        }
        else
        {
            Debug.LogWarning("【EndingController】IdolEndingPanel 沒有拖");
        }

        if (idolEndingUI != null)
        {
            idolEndingUI.ShowStats();
            Debug.Log("【EndingController】IdolEndingUI.ShowStats() 已執行");
        }
        else
        {
            Debug.LogWarning("【EndingController】IdolEndingUI 沒有拖");
        }

        if (successVideoRoutine != null)
            StopCoroutine(successVideoRoutine);

        successVideoRoutine = StartCoroutine(PlaySuccessVideoAfterDelay());
    }

    IEnumerator PlaySuccessVideoAfterDelay()
    {
        Debug.Log("【EndingController】成功 UI 停留 " + successUIShowTime + " 秒");

        yield return new WaitForSecondsRealtime(successUIShowTime);

        PlaySuccessVideo();
    }

    void PlaySuccessVideo()
    {
        if (failStarted) return;

        Debug.Log("【EndingController】播放成功影片");

        if (idolEndingPanel != null)
            idolEndingPanel.SetActive(false);

        if (failVideoPanel != null)
            failVideoPanel.SetActive(false);

        if (successVideoPanel != null)
        {
            successVideoPanel.SetActive(true);
            successVideoPanel.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogWarning("【EndingController】SuccessVideoPanel 沒有拖");
        }

        if (successVideoPlayer != null)
        {
            successVideoPlayer.gameObject.SetActive(true);
            successVideoPlayer.Stop();
            successVideoPlayer.time = 0;
            successVideoPlayer.Play();

            Debug.Log("【EndingController】SuccessVideoPlayer 已播放");
        }
        else
        {
            Debug.LogWarning("【EndingController】SuccessVideoPlayer 沒有拖，直接回封面");
            ReturnToStartScene();
        }
    }

    public void ShowFailEnding()
    {
        Debug.Log("【EndingController】收到 ShowFailEnding()");

        if (failStarted)
        {
            Debug.LogWarning("【EndingController】失敗流程已經開始過");
            return;
        }

        failStarted = true;
        successStarted = false;

        if (successVideoRoutine != null)
        {
            StopCoroutine(successVideoRoutine);
            successVideoRoutine = null;
        }

        if (successVideoPlayer != null)
            successVideoPlayer.Stop();

        if (idolEndingPanel != null)
            idolEndingPanel.SetActive(false);

        if (successVideoPanel != null)
            successVideoPanel.SetActive(false);

        if (failVideoPanel != null)
        {
            failVideoPanel.SetActive(true);
            failVideoPanel.transform.SetAsLastSibling();
            Debug.Log("【EndingController】FailVideoPanel 已打開");
        }
        else
        {
            Debug.LogWarning("【EndingController】FailVideoPanel 沒有拖");
        }

        if (failVideoPlayer != null)
        {
            failVideoPlayer.gameObject.SetActive(true);
            failVideoPlayer.Stop();
            failVideoPlayer.time = 0;
            failVideoPlayer.Play();

            Debug.Log("【EndingController】FailVideoPlayer 已播放");
        }
        else
        {
            Debug.LogWarning("【EndingController】FailVideoPlayer 沒有拖，直接顯示重玩選單");
            ShowRestartPanelAfterFailVideo();
        }
    }

    void OnSuccessVideoFinished(VideoPlayer vp)
    {
        Debug.Log("【EndingController】成功影片播放完畢，準備回封面");
        ReturnToStartScene();
    }

    void OnFailVideoFinished(VideoPlayer vp)
    {
        Debug.Log("【EndingController】失敗影片播放完畢，顯示重玩選單");
        ShowRestartPanelAfterFailVideo();
    }

    void ShowRestartPanelAfterFailVideo()
    {
        if (failVideoPlayer != null)
            failVideoPlayer.Stop();

        if (failVideoPanel != null)
            failVideoPanel.SetActive(false);

        FailRestartController restartController = FindObjectOfType<FailRestartController>();

        if (restartController != null)
        {
            restartController.ShowRestartPanelOnly();
        }
        else
        {
            Debug.LogWarning("【EndingController】找不到 FailRestartController，請確認場景有 FailRestartSystem");
        }
    }

    void ReturnToStartScene()
    {
        if (returningToStart) return;

        returningToStart = true;

        if (returnRoutine != null)
            StopCoroutine(returnRoutine);

        returnRoutine = StartCoroutine(ReturnToStartRoutine());
    }

    IEnumerator ReturnToStartRoutine()
    {
        yield return new WaitForSecondsRealtime(returnDelayAfterVideo);

        Debug.Log("【EndingController】回到封面 Scene：" + startSceneName);

        Time.timeScale = 1f;

        ResetStaticStates();

        SceneManager.LoadScene(startSceneName);
    }

    void ResetStaticStates()
    {
        if (GameManager2.instance != null)
        {
            GameManager2.instance.gameEnded = false;
        }

        PlayerStatus.stopItemMove = false;
        PlayerStatus.itemMoveSpeedMultiplier = 1f;
        PlayerStatus.mudCount = 0;

        InputSimulator.leftPressed = false;
        InputSimulator.rightPressed = false;
        InputSimulator.leftDown = false;
        InputSimulator.rightDown = false;
        InputSimulator.blockUntilRelease = false;

        FamilySkillManager.eliteSprintActive = false;
        FamilySkillManager.magnetActive = false;
        FamilySkillManager.ignoreObstacle = false;
        FamilySkillManager.itemSpawnPaused = false;
        FamilySkillManager.obstacleSpawnPaused = false;
    }
}