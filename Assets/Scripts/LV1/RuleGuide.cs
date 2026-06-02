using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class Level2RuleGuide : MonoBehaviour
{
    public Image ruleImage;
    public Sprite[] ruleSprites;

    public Button previousButton;
    public Button nextButton;

    [Header("按鈕音效")]
    public AudioSource buttonAudioSource;
    public AudioClip buttonClip;

    [Header("規則音樂")]
    public AudioSource ruleMusic;

    public bool startGameAfterLastPage = false;
    public GameObject panelToClose;
    public GameObject player;
    public GameObject starSpawner;
    public GameObject questionSystem;

    public bool loadSceneAfterLastPage = false;
    public string nextSceneName = "Run2";

    private int currentIndex = 0;
    private bool finished = false;
    private bool canPlayRuleMusic = false;

    void Awake()
    {
        canPlayRuleMusic = false;

        if (buttonAudioSource != null)
        {
            buttonAudioSource.playOnAwake = false;
            buttonAudioSource.loop = false;
            buttonAudioSource.Stop();
        }

        if (ruleMusic != null)
        {
            ruleMusic.playOnAwake = false;
            ruleMusic.loop = true;
            ruleMusic.Stop();
            ruleMusic.enabled = false;   // 一開始直接禁止規則音樂
        }
    }

    void OnEnable()
    {
        currentIndex = 0;
        finished = false;

        InputSimulator.leftDown = false;
        InputSimulator.rightDown = false;
        InputSimulator.blockUntilRelease = true;
        ShowPage();

        if (!canPlayRuleMusic)
            StopRuleMusic();
    }

    void Start()
    {
        if (previousButton != null)
        {
            previousButton.onClick.RemoveAllListeners();
            previousButton.onClick.AddListener(PreviousPage);
        }

        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(NextPage);
        }

        UpdateButtonDisplay();
    }

     void Update()
    {
        if (finished) return;

         if (InputSimulator.blockUntilRelease)
    {
        if (!InputSimulator.leftPressed && !InputSimulator.rightPressed)
        {
            InputSimulator.blockUntilRelease = false;
        }
        else
        {
            return;
        }
    }

       if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
        {
            InputSimulator.leftDown = false;
            PreviousPage();
        }

        if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
        {
            InputSimulator.rightDown = false;
            NextPage();
        }
    }

    void PlayButtonSound()
    {
        if (buttonAudioSource != null && buttonClip != null)
            buttonAudioSource.PlayOneShot(buttonClip);
    }

    void PlayRuleMusic()
    {
        if (!canPlayRuleMusic) return;
        if (ruleMusic == null) return;

        ruleMusic.enabled = true;
        ruleMusic.playOnAwake = false;
        ruleMusic.loop = true;
        ruleMusic.Stop();
        ruleMusic.time = 0f;
        ruleMusic.Play();
    }

    void StopRuleMusic()
    {
        if (ruleMusic == null) return;

        ruleMusic.Stop();
        ruleMusic.time = 0f;
        ruleMusic.enabled = false;   // 沒進規則前完全關掉
    }

    public void OpenRules()
    {
        canPlayRuleMusic = true;

        gameObject.SetActive(true);

        currentIndex = 0;
        finished = false;

        ShowPage();
        PlayRuleMusic();
    }

    public void PreviousPage()
    {
        if (finished) return;
        if (ruleSprites == null || ruleSprites.Length == 0) return;
        if (currentIndex <= 0) return;

        PlayButtonSound();

        currentIndex--;
        ShowPage();
    }

    public void NextPage()
    {
        if (finished) return;
        if (ruleSprites == null || ruleSprites.Length == 0) return;

        PlayButtonSound();

        currentIndex++;

        if (currentIndex >= ruleSprites.Length)
        {
            FinishRules();
            return;
        }

        ShowPage();
    }

    void ShowPage()
    {
        if (ruleImage == null) return;
        if (ruleSprites == null || ruleSprites.Length == 0) return;

        ruleImage.sprite = ruleSprites[currentIndex];
        UpdateButtonDisplay();
    }

    void UpdateButtonDisplay()
    {
        if (previousButton != null)
            previousButton.gameObject.SetActive(currentIndex > 0);

        if (nextButton != null)
            nextButton.gameObject.SetActive(true);
    }

    void FinishRules()
    {
        if (finished) return;

        finished = true;
        canPlayRuleMusic = false;

        StopRuleMusic();

        if (startGameAfterLastPage)
        {
            if (panelToClose != null)
                panelToClose.SetActive(false);

            if (player != null)
                player.SetActive(true);

            if (starSpawner != null)
                starSpawner.SetActive(true);

            if (questionSystem != null)
                questionSystem.SetActive(true);

            StartIntroSystem intro = FindObjectOfType<StartIntroSystem>();

            if (intro != null)
                intro.ForceUnlockGame();
            else
                Time.timeScale = 1f;

            return;
        }

        if (loadSceneAfterLastPage)
        {
            Time.timeScale = 1f;
            StartCoroutine(LoadNextSceneDelay());
        }
    }

    IEnumerator LoadNextSceneDelay()
    {
        yield return null;
        SceneManager.LoadScene(nextSceneName);
    }
}