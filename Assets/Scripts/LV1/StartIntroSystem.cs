using UnityEngine;
using UnityEngine.Video;

public class StartIntroSystem : MonoBehaviour
{
    [Header("開場 Panel")]
    public GameObject introPanel;

    [Header("影片播放器")]
    public VideoPlayer introVideo;

    [Header("開始按鈕")]
    public GameObject startButton;

    [Header("背景音樂")]
    public AudioSource backgroundMusic;

    private bool introPlaying = true;

    void Awake()
    {
        Time.timeScale = 0f;
    }

    void Start()
    {
        Debug.Log("StartIntroSystem 有跑");
        introPlaying = true;
        Time.timeScale = 0f;

        // 顯示開場 Panel
        if (introPanel != null)
        {
            introPanel.SetActive(true);
            introPanel.transform.SetAsLastSibling();
        }

        // Start 按鈕一開始就顯示
        if (startButton != null)
            startButton.SetActive(true);

        // 背景音樂先停
        if (backgroundMusic != null)
            backgroundMusic.Pause();

        // 播影片
        if (introVideo != null)
        {
            introVideo.Stop();
            introVideo.time = 0;
            introVideo.Play();
        }
    }

    void Update()
    {
        // 開場期間強制暫停遊戲，但影片用 Unscaled Game Time 所以可以播
        if (introPlaying)
        {
            Time.timeScale = 0f;
        }
    }

    public void StartGame()
    {
        introPlaying = false;

        // 停止影片
        if (introVideo != null)
        {
            introVideo.Stop();
        }

        // 關閉整個開場畫面
        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }

        // 恢復遊戲
        Time.timeScale = 1f;

        // 播背景音樂
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
        }
    }
}