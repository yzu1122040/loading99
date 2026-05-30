using UnityEngine;
using UnityEngine.UI;

public class StartIntroSystem : MonoBehaviour
{
    public GameObject introPanel;
    public GameObject startButton;

    [Header("規則系統")]
    public Level2RuleGuide level2RuleGuide;

    [Header("遊戲背景音樂")]
    public AudioSource backgroundMusic;

    [Header("按鈕音效")]
    public AudioSource buttonAudioSource;
    public AudioClip buttonClip;

    private bool introLock = true;
    private bool canPressStart = false;

    void Awake()
    {
        Time.timeScale = 0f;

        if (buttonAudioSource != null)
        {
            buttonAudioSource.playOnAwake = false;
            buttonAudioSource.loop = false;
            buttonAudioSource.Stop();
        }

        if (backgroundMusic != null)
        {
            backgroundMusic.playOnAwake = false;
            backgroundMusic.Stop();
        }

        if (level2RuleGuide != null)
            level2RuleGuide.gameObject.SetActive(false);
    }

    void Start()
    {
        introLock = true;
        canPressStart = true;
        Time.timeScale = 0f;

        if (introPanel != null)
            introPanel.SetActive(true);

        if (startButton != null)
            startButton.SetActive(true);

        if (level2RuleGuide != null)
            level2RuleGuide.gameObject.SetActive(false);

        if (backgroundMusic != null)
            backgroundMusic.Stop();

        if (buttonAudioSource != null)
        {
            buttonAudioSource.playOnAwake = false;
            buttonAudioSource.loop = false;
            buttonAudioSource.Stop();
        }
    }

    void Update()
    {
        if (introLock)
            Time.timeScale = 0f;

        if (canPressStart && introPanel != null && introPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.A) || 
            Input.GetKeyDown(KeyCode.D) ||
            InputSimulator.leftDown ||
            InputSimulator.rightDown)
        {
            InputSimulator.leftDown = false;
            InputSimulator.rightDown = false;

            StartGame();
        }
        }
    }

    void PlayButtonSound()
    {
        if (buttonAudioSource != null && buttonClip != null)
            buttonAudioSource.PlayOneShot(buttonClip);
    }

    public void StartGame()
    {
        if (!canPressStart) return;

        canPressStart = false;

        PlayButtonSound();

        if (introPanel != null)
            introPanel.SetActive(false);

        if (startButton != null)
            startButton.SetActive(false);

        if (level2RuleGuide != null)
            level2RuleGuide.OpenRules();
    }

    public void ForceUnlockGame()
    {
        introLock = false;
        canPressStart = false;

        Time.timeScale = 1f;

        if (backgroundMusic != null)
            backgroundMusic.Play();
    }
}