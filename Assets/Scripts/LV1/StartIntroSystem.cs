using UnityEngine;
using UnityEngine.Video;

public class StartIntroSystem : MonoBehaviour
{
    [Header("開場 Panel")]
    public GameObject introPanel;

    [Header("開場影片播放器")]
    public VideoPlayer introVideo;

    [Header("開始按鈕")]
    public GameObject startButton;

    [Header("規則影片 Panel")]
    public GameObject ruleVideoPanel;

    [Header("規則影片播放器")]
    public VideoPlayer ruleVideo;

    [Header("規則圖片 Panel")]
    public GameObject ruleImagePanel;

    [Header("下一步按鈕")]
    public GameObject nextButton;

    [Header("背景音樂")]
    public AudioSource backgroundMusic;

    [Header("正式遊戲物件")]
    public GameObject player;
    public GameObject starSpawner;
    public GameObject questionSystem;

    private bool introLock = true;

    void Awake()
    {
        Time.timeScale = 0f;
    }

    void Start()
    {
        introLock = true;
        Time.timeScale = 0f;

        if (introPanel != null)
            introPanel.SetActive(true);

        if (startButton != null)
            startButton.SetActive(true);

        if (ruleVideoPanel != null)
            ruleVideoPanel.SetActive(false);

        if (ruleImagePanel != null)
            ruleImagePanel.SetActive(false);

        if (nextButton != null)
            nextButton.SetActive(false);

        if (player != null)
            player.SetActive(false);

        if (starSpawner != null)
            starSpawner.SetActive(false);

        if (questionSystem != null)
            questionSystem.SetActive(false);

        if (backgroundMusic != null)
            backgroundMusic.Pause();

        if (introVideo != null)
        {
            introVideo.time = 0;
            introVideo.Play();
        }

        if (ruleVideo != null)
        {
            ruleVideo.Stop();
            ruleVideo.loopPointReached -= OnRuleVideoFinished;
            ruleVideo.loopPointReached += OnRuleVideoFinished;
        }
    }

    void Update()
    {
        if (introLock)
            Time.timeScale = 0f;
    }

    public void StartGame()
    {
        PlayRuleVideo();
    }

    public void PlayRuleVideo()
    {
        if (introVideo != null)
            introVideo.Stop();

        if (introPanel != null)
            introPanel.SetActive(false);

        if (startButton != null)
            startButton.SetActive(false);

        if (ruleImagePanel != null)
            ruleImagePanel.SetActive(false);

        if (nextButton != null)
            nextButton.SetActive(false);

        if (ruleVideoPanel != null)
            ruleVideoPanel.SetActive(true);

        if (ruleVideo != null)
        {
            ruleVideo.time = 0;
            ruleVideo.Play();
        }
        else
        {
            ShowRuleImage();
        }
    }

    void OnRuleVideoFinished(VideoPlayer vp)
    {
        ShowRuleImage();
    }

    public void ShowRuleImage()
    {
        if (ruleVideo != null)
            ruleVideo.Stop();

        if (ruleVideoPanel != null)
            ruleVideoPanel.SetActive(false);

        if (ruleImagePanel != null)
            ruleImagePanel.SetActive(true);

        if (nextButton != null)
            nextButton.SetActive(true);
    }

    public void StartRealGame()
    {
        introLock = false;

        if (introPanel != null)
            introPanel.SetActive(false);

        if (ruleVideoPanel != null)
            ruleVideoPanel.SetActive(false);

        if (ruleImagePanel != null)
            ruleImagePanel.SetActive(false);

        if (nextButton != null)
            nextButton.SetActive(false);

        if (player != null)
            player.SetActive(true);

        if (starSpawner != null)
            starSpawner.SetActive(true);

        if (questionSystem != null)
            questionSystem.SetActive(true);

        Time.timeScale = 1f;

        if (backgroundMusic != null)
            backgroundMusic.Play();
    }
}