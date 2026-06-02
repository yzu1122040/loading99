using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class L2_PromoEvent : MonoBehaviour, ISpecialMiniGame, ISpecialMiniGamePreview
{
    [Header("UI 面板")]
    public GameObject promoGamePanel;
    public GameObject promoQuestionPanel;

    [Header("主圖")]
    public Image promoImage;
    public Sprite blockSprite; // 宣傳人員擋住
    public Sprite openSprite;  // 宣傳人員退開

    [Header("指令箭頭")]
    public Image[] arrowImages;
    public Sprite leftArrowSprite;
    public Sprite rightArrowSprite;

    [Header("答對換圖停留時間")]
    public float normalOpenShowTime = 0.4f;
    public float finalOpenShowTime = 1.2f;

    public Color normalColor = Color.white;
    public Color correctColor = Color.yellow;
    public Color wrongColor = Color.red;

    [Header("成功效果")]
    public GameObject successText;
    public AudioClip footstepSound;

    [Header("宣傳人員 NPC 出場")]
    public PromoNPCSpawner promoNPCSpawner;

    [Header("QA 選項")]
    public Image leftOptionImage;
    public Image rightOptionImage;
    public Color optionNormalColor = Color.white;
    public Color optionSelectedColor = Color.yellow;
    public AudioClip selectSound;
    [Range(0f, 1f)] public float selectSoundVolume = 1f;

    [Header("指令題目設定")]
    public int totalQuestionCount = 4;
    public int commandCountPerQuestion = 6;

    [Header("題數顯示")]
    public TextMeshProUGUI progressText;

    [Header("獎勵提示 UI")]
    public GameObject rewardPopup;
    public Image rewardIcon;
    public TextMeshProUGUI rewardText;

    [Header("獎勵圖示")]
    public Sprite eliteSprite;
    public Sprite timeSprite;

    [Header("獎勵提示時間")]
    public float popupShowTime = 1.2f;

    [Header("Reward Popup 第二排")]
    public Image rewardIcon2;
    public TextMeshProUGUI rewardText2;

    [Header("特殊關卡規則流程")]
    public RuleFlow promoRuleFlow;

    [Header("情境題背景樂")]
    public AudioClip situationBGM;
    [Range(0f, 1f)] public float situationBGMVolume = 0.5f;

    [Header("遊戲成功 / 失敗音效")]
    public AudioClip gameSuccessSound;
    public AudioClip gameFailSound;
    [Range(0f, 1f)] public float gameSoundVolume = 1f;

    // true = 左 A，false = 右 D
    bool[] currentSequence;
    int currentQuestionIndex = 0;
    int currentIndex = 0;

    bool eventTriggered = false;
    bool promoGameActive = false;
    bool promoQuestionActive = false;
    bool isChoosing = false;
    bool eventFinished = false;

    Vector3 promoImageOriginalScale;
    Vector2 promoImageOriginalPos;

    Color rewardText2OriginalColor;
    bool hasSavedRewardText2Color = false;

    int currentQAIndex = 0;

    private AudioSource situationBGMSource;
    private AudioSource sfxSource;
    private bool situationBGMPlaying = false;

    // 第七步新增：避免宣傳人員 NPC 重複統計
    bool promoStatsReported = false;

    void Start()
    {
        Debug.Log("路邊宣傳事件被觸發，timeScale 設為 0");

        InitAudioSources();

        if (promoGamePanel != null)
            promoGamePanel.SetActive(false);

        if (promoQuestionPanel != null)
            promoQuestionPanel.SetActive(false);

        if (successText != null)
            successText.SetActive(false);

        if (promoImage != null)
        {
            promoImageOriginalScale = promoImage.rectTransform.localScale;
            promoImageOriginalPos = promoImage.rectTransform.anchoredPosition;
        }

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        if (rewardIcon2 != null)
            rewardIcon2.gameObject.SetActive(false);

        if (rewardText2 != null)
            rewardText2.gameObject.SetActive(false);

        StopOnlySituationBGM();
    }

    void Update()
    {
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        if (promoGameActive)
        {
            CheckCommandInput();
        }

        if (promoQuestionActive)
        {
            CheckQuestionInput();
        }
    }

    void InitAudioSources()
    {
        if (situationBGMSource == null)
        {
            situationBGMSource = gameObject.AddComponent<AudioSource>();
            situationBGMSource.loop = true;
            situationBGMSource.playOnAwake = false;
            situationBGMSource.spatialBlend = 0f;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
    }

    public void StartMiniGame()
    {
        Debug.Log("【promo】StartMiniGame 被呼叫");

        // 第七步新增：每次正式開始宣傳流程時，重置回報狀態
        promoStatsReported = false;

        Time.timeScale = 0f;

        promoGameActive = true;
        promoQuestionActive = false;
        isChoosing = false;
        eventFinished = false;

        currentQuestionIndex = 0;
        currentIndex = 0;

        if (promoGamePanel != null)
        {
            promoGamePanel.SetActive(true);
            promoGamePanel.transform.SetAsLastSibling();
        }

        if (promoQuestionPanel != null)
            promoQuestionPanel.SetActive(false);

        if (successText != null)
            successText.SetActive(false);

        if (promoImage != null)
        {
            promoImage.sprite = blockSprite;
            promoImage.rectTransform.localScale = promoImageOriginalScale;
            promoImage.rectTransform.anchoredPosition = promoImageOriginalPos;
        }

        GenerateRandomSequence();
        SetupCommandArrows();
    }

    public void ShowMiniGameScreen()
    {
        Debug.Log("【promo】先顯示路邊宣傳小遊戲畫面，但還不開始");

        // 第七步新增：預覽畫面時也先重置，避免上一次狀態殘留
        promoStatsReported = false;

        Time.timeScale = 0f;

        promoGameActive = false;
        promoQuestionActive = false;
        isChoosing = false;
        eventFinished = false;

        currentQuestionIndex = 0;
        currentIndex = 0;

        if (promoGamePanel != null)
        {
            promoGamePanel.SetActive(true);
            promoGamePanel.transform.SetAsLastSibling();
        }

        if (promoQuestionPanel != null)
            promoQuestionPanel.SetActive(false);

        if (successText != null)
            successText.SetActive(false);

        if (promoImage != null)
        {
            promoImage.sprite = blockSprite;
            promoImage.rectTransform.localScale = promoImageOriginalScale;
            promoImage.rectTransform.anchoredPosition = promoImageOriginalPos;
        }

        GenerateRandomSequence();
        SetupCommandArrows();
    }

    void CheckCommandInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
        {
            InputSimulator.leftDown = false;
            CheckOneCommand(true);
        }
        else if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
        {
            InputSimulator.rightDown = false;
            CheckOneCommand(false);
        }
    }

    void CheckOneCommand(bool inputLeft)
    {
        if (currentSequence == null) return;
        if (currentIndex >= currentSequence.Length) return;

        bool correctAnswer = currentSequence[currentIndex];

        if (inputLeft == correctAnswer)
        {
            if (currentIndex < arrowImages.Length && arrowImages[currentIndex] != null)
                arrowImages[currentIndex].color = correctColor;

            currentIndex++;

            if (currentIndex >= currentSequence.Length)
            {
                PlayGameSuccessSound();

                currentQuestionIndex++;

                if (currentQuestionIndex >= totalQuestionCount)
                {
                    promoGameActive = false;
                    StartCoroutine(PlayFinalSuccessEffect());
                }
                else
                {
                    StartCoroutine(ShowOpenThenNextQuestion());
                }
            }
        }
        else
        {
            PlayGameFailSound();

            if (currentIndex < arrowImages.Length && arrowImages[currentIndex] != null)
                arrowImages[currentIndex].color = wrongColor;

            StartCoroutine(ResetCommandAfterWrong());
        }
    }

    IEnumerator ShowOpenThenNextQuestion()
    {
        if (promoImage != null && openSprite != null)
            promoImage.sprite = openSprite;

        yield return new WaitForSecondsRealtime(normalOpenShowTime);

        if (promoImage != null && blockSprite != null)
            promoImage.sprite = blockSprite;

        currentIndex = 0;

        GenerateRandomSequence();
        SetupCommandArrows();
    }

    IEnumerator ResetCommandAfterWrong()
    {
        yield return new WaitForSecondsRealtime(0.4f);

        currentIndex = 0;
        SetupCommandArrows();
    }

    IEnumerator PlayFinalSuccessEffect()
    {
        if (promoImage != null && openSprite != null)
            promoImage.sprite = openSprite;

        PlaySoundForSeconds(footstepSound, 1f);

        if (successText != null)
            successText.SetActive(true);

        if (promoImage != null)
        {
            RectTransform rt = promoImage.rectTransform;

            float duration = 0.9f;
            float t = 0f;

            Vector3 startScale = promoImageOriginalScale;
            Vector3 endScale = promoImageOriginalScale * 1.08f;

            Vector2 startPos = promoImageOriginalPos;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float p = t / duration;

                rt.localScale = Vector3.Lerp(startScale, endScale, p);

                float shakeY = Mathf.Sin(p * Mathf.PI * 6f) * 10f;
                rt.anchoredPosition = startPos + new Vector2(0, shakeY);

                yield return null;
            }

            rt.localScale = endScale;
            rt.anchoredPosition = startPos;
        }

        yield return new WaitForSecondsRealtime(finalOpenShowTime);

        FinishPromoGame();
    }

    void FinishPromoGame()
    {
        if (promoRuleFlow != null)
        {
            promoRuleFlow.PauseSpecialTimerAndHideUI();
        }

        if (promoGamePanel != null)
            promoGamePanel.SetActive(false);

        if (promoQuestionPanel != null)
        {
            promoQuestionPanel.SetActive(true);
            promoQuestionPanel.transform.SetAsLastSibling();
        }

        promoQuestionActive = true;
        isChoosing = false;

        ResetOptionColor();

       

        InputSimulator.leftDown = false;
        InputSimulator.rightDown = false;
        InputSimulator.blockUntilRelease = true;
    }

   void CheckQuestionInput()
{
    if (isChoosing) return;

    if (InputSimulator.blockUntilRelease)
    {
        if (!InputSimulator.leftPressed && !InputSimulator.rightPressed)
            InputSimulator.blockUntilRelease = false;
        else
            return;
    }

    // A / 左鍵：直接選左邊
    if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
    {
        InputSimulator.leftDown = false;

        currentQAIndex = 0;
        UpdateQASelection();

        StartCoroutine(ChooseWithColor(true));
    }

    // D / 右鍵：直接選右邊
    if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
    {
        InputSimulator.rightDown = false;

        currentQAIndex = 1;
        UpdateQASelection();

        StartCoroutine(ChooseWithColor(false));
    }
}

    IEnumerator ChooseWithColor(bool chooseLeft)
    {
        isChoosing = true;
        promoQuestionActive = false;

        ResetOptionColor();
        PlaySelectSound();

        if (chooseLeft)
        {
            if (leftOptionImage != null)
                leftOptionImage.color = optionSelectedColor;
        }
        else
        {
            if (rightOptionImage != null)
                rightOptionImage.color = optionSelectedColor;
        }

        yield return new WaitForSecondsRealtime(0.5f);

        if (chooseLeft)
            ChooseLeft();
        else
            ChooseRight();
    }

    void UpdateQASelection()
    {
        if (leftOptionImage != null)
            leftOptionImage.color = (currentQAIndex == 0) ? optionSelectedColor : optionNormalColor;

        if (rightOptionImage != null)
            rightOptionImage.color = (currentQAIndex == 1) ? optionSelectedColor : optionNormalColor;
    }

    public void ChooseLeft()
    {
        // A 左邊：停下來聽，菁英值 +100
        if (GameManager2.instance != null && GameManager2.instance.eliteSystem != null)
        {
            GameManager2.instance.eliteSystem.AddElite(100);
        }

        StartCoroutine(ShowRewardThenResume(" +100", eliteSprite));
    }

    public void ChooseRight()
    {
        Debug.Log("【promo】ChooseRight 被呼叫：準備顯示剩餘時間 + 獎勵時間");

        float rewardTime = 60f;
        float currentGameTime = 0f;

        if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
        {
            currentGameTime = GameManager2.instance.timerSystem.currentTime;
            Debug.Log("【promo】目前遊戲剩餘時間 = " + currentGameTime);
        }
        else
        {
            Debug.LogError("【promo】GameManager2 或 timerSystem 沒抓到");
        }

        StartCoroutine(ShowTimeRewardThenResume(currentGameTime, rewardTime));
    }

    IEnumerator ShowRewardThenResume(string rewardMessage, Sprite icon)
    {
        Debug.Log("【promo】ShowRewardThenResume：一般獎勵顯示");

        promoQuestionActive = false;

        if (promoQuestionPanel != null)
            promoQuestionPanel.SetActive(false);

        StopSituationBGMOnly();

        if (rewardIcon2 != null)
        {
            rewardIcon2.enabled = true;
            rewardIcon2.gameObject.SetActive(false);
        }

        if (rewardText2 != null)
            rewardText2.gameObject.SetActive(false);

        if (rewardPopup != null)
        {
            rewardPopup.SetActive(true);
            rewardPopup.transform.SetAsLastSibling();
        }

        if (rewardIcon != null)
        {
            rewardIcon.gameObject.SetActive(true);
            rewardIcon.enabled = true;
            rewardIcon.sprite = icon;
        }

        if (rewardText != null)
        {
            rewardText.gameObject.SetActive(true);
            rewardText.text = rewardMessage;
        }

        yield return new WaitForSecondsRealtime(popupShowTime);

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        ResumeMainBGMOnly();

        // 第七步新增：
        // 宣傳人員 NPC 整個流程完成後，回報 Level2StatsManager
        ReportPromoClearedToStats();

        if (NPCUnlockUI.instance != null)
        {
            NPCUnlockUI.instance.UnlockPromo();
        }

        if (promoRuleFlow != null)
        {
            promoRuleFlow.FinishSpecialFlow();
        }
        else
        {
            Time.timeScale = 1f;

            if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
                GameManager2.instance.timerSystem.ResumeTimer();
        }

        isChoosing = false;
        eventFinished = true;
    }

    IEnumerator ShowTimeRewardThenResume(float currentGameTime, float rewardTime)
    {
        promoQuestionActive = false;

        if (promoQuestionPanel != null)
            promoQuestionPanel.SetActive(false);

        StopSituationBGMOnly();

        if (rewardPopup != null)
        {
            rewardPopup.SetActive(true);
            rewardPopup.transform.SetAsLastSibling();
        }

        if (rewardIcon != null)
        {
            rewardIcon.gameObject.SetActive(true);
            rewardIcon.enabled = true;
            rewardIcon.sprite = eliteSprite;
        }

        if (rewardText != null)
        {
            rewardText.gameObject.SetActive(true);
            rewardText.text = "--";
            rewardText.color = Color.gray;
        }

        if (rewardIcon2 != null)
        {
            rewardIcon2.gameObject.SetActive(true);
            rewardIcon2.enabled = true;
            rewardIcon2.sprite = timeSprite;
        }

        if (rewardText2 != null)
        {
            rewardText2.gameObject.SetActive(true);
            rewardText2.text = "+" + Mathf.CeilToInt(rewardTime);

            if (!hasSavedRewardText2Color)
            {
                rewardText2OriginalColor = rewardText2.color;
                hasSavedRewardText2Color = true;
            }

            rewardText2.color = rewardText2OriginalColor;
        }

        yield return new WaitForSecondsRealtime(popupShowTime);

        if (promoRuleFlow != null)
            promoRuleFlow.AddSpecialTime(rewardTime);

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        if (rewardText2 != null && hasSavedRewardText2Color)
            rewardText2.color = rewardText2OriginalColor;

        ResumeMainBGMOnly();

        // 第七步新增：
        // 宣傳人員 NPC 整個流程完成後，回報 Level2StatsManager
        ReportPromoClearedToStats();

        if (NPCUnlockUI.instance != null)
        {
            NPCUnlockUI.instance.UnlockPromo();
        }

        if (promoRuleFlow != null)
        {
            promoRuleFlow.FinishSpecialFlow();
        }
        else
        {
            if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
            {
                GameManager2.instance.timerSystem.AddTime(rewardTime);
                GameManager2.instance.timerSystem.ResumeTimer();
            }

            Time.timeScale = 1f;
        }

        isChoosing = false;
        eventFinished = true;
    }

    // 第七步新增：宣傳人員 NPC 通關統計
    void ReportPromoClearedToStats()
    {
        if (promoStatsReported) return;

        promoStatsReported = true;

        if (Level2StatsManager.instance != null)
        {
            Level2StatsManager.instance.SetNPCCleared("promo");
            Debug.Log("【Promo】已回報第二關統計：宣傳人員 NPC 通關");
        }
        else
        {
            Debug.LogWarning("【Promo】找不到 Level2StatsManager，無法回報宣傳人員 NPC 通關");
        }
    }

    void CloseQuestionPanel()
    {
        Debug.Log("傳單事件結束，恢復遊戲");

        promoGameActive = false;
        promoQuestionActive = false;
        isChoosing = false;
        eventFinished = true;

        if (promoGamePanel != null)
            promoGamePanel.SetActive(false);

        if (promoQuestionPanel != null)
            promoQuestionPanel.SetActive(false);

        StopSituationBGMAndResumeMainBGM();

        Debug.Log("【Promo】把 timeScale 恢復成 1");
        Time.timeScale = 1f;

        Debug.Log("現在 Time.timeScale = " + Time.timeScale);
    }

    void ResetOptionColor()
    {
        if (leftOptionImage != null)
            leftOptionImage.color = optionNormalColor;

        if (rightOptionImage != null)
            rightOptionImage.color = optionNormalColor;
    }

    void UpdateProgressText()
    {
        if (progressText != null)
        {
            progressText.text = (currentQuestionIndex + 1) + " / " + totalQuestionCount;
        }
    }

    void GenerateRandomSequence()
    {
        currentSequence = new bool[commandCountPerQuestion];

        for (int i = 0; i < currentSequence.Length; i++)
        {
            currentSequence[i] = Random.value < 0.5f;
        }
    }

    void SetupCommandArrows()
    {
        if (currentSequence == null) return;

        for (int i = 0; i < arrowImages.Length; i++)
        {
            if (arrowImages[i] == null) continue;

            arrowImages[i].color = normalColor;

            if (i < currentSequence.Length)
            {
                arrowImages[i].sprite = currentSequence[i] ? leftArrowSprite : rightArrowSprite;
                arrowImages[i].gameObject.SetActive(true);
            }
            else
            {
                arrowImages[i].gameObject.SetActive(false);
            }
        }

        UpdateProgressText();
    }

    IEnumerator NextRandomQuestion()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        currentIndex = 0;
        GenerateRandomSequence();
        SetupCommandArrows();
    }

    void PlaySoundForSeconds(AudioClip clip, float seconds)
    {
        if (clip == null) return;

        if (clip == situationBGM)
        {
            Debug.LogWarning("【Promo Audio】短音效不可以拖到 Situation BGM，已阻止播放，避免背景音樂被重播");
            return;
        }

        GameObject temp = new GameObject("Promo_TempSound");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.clip = clip;
        audio.volume = 0.8f;
        audio.spatialBlend = 0f;
        audio.loop = false;
        audio.Play();

        StartCoroutine(StopAndDestroySound(audio, temp, seconds));
    }

    IEnumerator StopAndDestroySound(AudioSource audio, GameObject obj, float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);

        if (audio != null)
            audio.Stop();

        if (obj != null)
            Destroy(obj);
    }

    void PlaySelectSound()
    {
        if (selectSound == null) return;

        InitAudioSources();

        if (selectSound == situationBGM)
        {
            Debug.LogWarning("【Promo Audio】Select Sound 不可以拖到 Situation BGM，已阻止播放，避免背景音樂被按鍵重播");
            return;
        }

        sfxSource.Stop();
        sfxSource.clip = selectSound;
        sfxSource.volume = selectSoundVolume;
        sfxSource.loop = false;
        sfxSource.Play();
    }

    void PlayGameSuccessSound()
    {
        PlayOneShotSound(gameSuccessSound, "Promo_GameSuccessSound");
    }

    void PlayGameFailSound()
    {
        PlayOneShotSound(gameFailSound, "Promo_GameFailSound");
    }

    void PlayOneShotSound(AudioClip clip, string objectName)
    {
        if (clip == null) return;

        InitAudioSources();

        if (clip == situationBGM)
        {
            Debug.LogWarning("【Promo Audio】" + objectName + " 不可以拖到 Situation BGM，已阻止播放，避免背景音樂被重播");
            return;
        }

        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.volume = gameSoundVolume;
        sfxSource.loop = false;
        sfxSource.Play();
    }

    public void PlaySituationBGM()
    {
        if (situationBGM == null)
        {
            Debug.LogWarning("【Promo BGM】situationBGM 沒有拖");
            return;
        }

        InitAudioSources();

        if (situationBGMPlaying &&
            situationBGMSource.isPlaying &&
            situationBGMSource.clip == situationBGM)
        {
            Debug.Log("【Promo BGM】情境音樂已經在播放，不重播");
            return;
        }

        if (Level2BGMManager.instance != null)
        {
            Level2BGMManager.instance.PauseMainBGM();
        }

        situationBGMPlaying = true;

        situationBGMSource.Stop();
        situationBGMSource.clip = situationBGM;
        situationBGMSource.volume = situationBGMVolume;
        situationBGMSource.loop = true;
        situationBGMSource.playOnAwake = false;
        situationBGMSource.spatialBlend = 0f;
        situationBGMSource.Play();

        Debug.Log("【Promo BGM】開始播放情境音樂，來源：" + gameObject.name);
    }

    public void StopSituationBGMOnly()
    {
        situationBGMPlaying = false;

        if (situationBGMSource != null)
        {
            situationBGMSource.Stop();
            situationBGMSource.clip = null;
        }

        Debug.Log("【Promo BGM】停止情境音樂，但暫不恢復主背景樂");
    }

    void StopOnlySituationBGM()
    {
        situationBGMPlaying = false;

        if (situationBGMSource != null)
        {
            situationBGMSource.Stop();
            situationBGMSource.clip = null;
        }
    }

    public void ResumeMainBGMOnly()
    {
        if (Level2BGMManager.instance != null)
        {
            Level2BGMManager.instance.ResumeMainBGM();
        }
    }

    public void StopSituationBGMAndResumeMainBGM()
    {
        StopSituationBGMOnly();
        ResumeMainBGMOnly();
    }
}