using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class L2GrandmaEvent : MonoBehaviour, ISpecialMiniGame, ISpecialMiniGamePreview
{
    [Header("UI 面板")]
    public GameObject grandmaGamePanel;
    public GameObject grandmaQuestionPanel;

    [Header("指針遊戲")]
    public RectTransform pointer;
    public RectTransform pointerBar;
    public RectTransform redZone;

    [Header("主角表情")]
    public Image playerFaceImage;
    public Sprite playerNormalSprite;
    public Sprite playerSmileSprite;

    [Header("成功畫面")]
    public TextMeshProUGUI smileCountText;
    public TextMeshProUGUI hintText;

    [Header("事件設定")]
    public int triggerEliteValue = 500;
    public int needSmileCount = 3;

    [Header("特殊關卡規則流程")]
    public RuleFlow grandmaRuleFlow;

    [Header("指針速度")]
    public float speedRound1 = 350f;
    public float speedRound2 = 500f;
    public float speedRound3 = 700f;

    float currentPointerSpeed;

    [Header("QA 選項變色")]
    public Image leftOptionImage;
    public Image rightOptionImage;

    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    [Header("QA 預設選項")]
    [Tooltip("0 = 預設左邊，1 = 預設右邊")]
    public int defaultQAIndex = 0;

    [Header("QA 選項音效")]
    public AudioClip selectSound;
    [Range(0f, 1f)] public float selectSoundVolume = 1f;

    [Header("情境音樂控制器")]
    public SituationBGMController situationBGMController;

    [Header("舊欄位保留：只用來防止短音效拖錯，不負責播放 BGM")]
    public AudioClip situationBGM;

    [Header("獎勵提示 UI")]
    public GameObject rewardPopup;
    public Image rewardIcon;
    public TextMeshProUGUI rewardText;

    [Header("獎勵圖示")]
    public Sprite eliteSprite;
    public Sprite timeSprite;

    [Header("顯示時間")]
    public float popupShowTime = 1.2f;

    [Header("Reward Popup 第二排")]
    public Image rewardIcon2;
    public TextMeshProUGUI rewardText2;

    [Header("成功微笑花花特效")]
    public GameObject flowerEffect;
    public float flowerShowTime = 2f;

    [Header("成功微笑音效")]
    public AudioClip successSmileSound;
    [Range(0f, 1f)] public float successSmileVolume = 1f;

    private AudioSource sfxSource;

    bool isChoosing = false;

    bool eventTriggered = false;
    bool grandmaGameActive = false;
    bool canPress = true;

    int currentSmileCount = 0;
    float pointerDir = 1f;
    bool pointerPaused = false;
    bool grandmaQuestionActive = false;
    Color rewardText2OriginalColor;
    bool hasSavedRewardText2Color = false;
    Coroutine successVisualCoroutine;
    Coroutine resetPressCoroutine;
    bool finishingGrandmaGame = false;

    int currentQAIndex = 0; // 0 = 左邊，1 = 右邊

    // 第七步新增：避免奶奶 NPC 重複統計
    bool grandmaStatsReported = false;

    void Start()
    {
        InitSFXSource();

        if (grandmaGamePanel != null)
            grandmaGamePanel.SetActive(false);

        if (grandmaQuestionPanel != null)
            grandmaQuestionPanel.SetActive(false);

        if (flowerEffect != null)
            flowerEffect.SetActive(false);

        if (playerFaceImage != null && playerNormalSprite != null)
            playerFaceImage.sprite = playerNormalSprite;

        UpdateSmileText();

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        if (rewardIcon2 != null)
            rewardIcon2.gameObject.SetActive(false);

        if (rewardText2 != null)
            rewardText2.gameObject.SetActive(false);

        ResetOptionColor();
    }

    void InitSFXSource()
    {
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
    }

    AudioClip GetSituationBGMClip()
    {
        if (situationBGMController != null && situationBGMController.situationBGM != null)
            return situationBGMController.situationBGM;

        return situationBGM;
    }

    bool IsSameAsSituationBGM(AudioClip clip)
    {
        if (clip == null) return false;

        AudioClip bgmClip = GetSituationBGMClip();

        return bgmClip != null && clip == bgmClip;
    }

    void Update()
    {
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        CheckTriggerGrandmaEvent();

        // 只要已經完成任務，每幀都強制停止
        if (currentSmileCount >= needSmileCount || finishingGrandmaGame)
        {
            pointerPaused = true;
            canPress = false;
            grandmaGameActive = false;
            currentPointerSpeed = 0f;
        }

        if (grandmaGameActive)
        {
            MovePointer();
            CheckADInput();
        }

        if (grandmaQuestionActive)
        {
            CheckQuestionInput();
        }
    }

    void CheckTriggerGrandmaEvent()
    {
        if (eventTriggered) return;

        if (GameManager2.instance == null)
        {
            Debug.LogWarning("【Grandma】GameManager2.instance 是 null");
            return;
        }

        if (GameManager2.instance.eliteSystem == null)
        {
            Debug.LogWarning("【Grandma】eliteSystem 是 null");
            return;
        }

        Debug.Log("【Grandma檢查】目前菁英值："
            + GameManager2.instance.eliteSystem.eliteValue
            + " / 觸發門檻："
            + triggerEliteValue);

        if (GameManager2.instance.eliteSystem.eliteValue >= triggerEliteValue)
        {
            Debug.Log("【Grandma】菁英值達標，生成奶奶 NPC");

            eventTriggered = true;

            GrandmaCrossRoadSpawner spawner = FindObjectOfType<GrandmaCrossRoadSpawner>();

            if (spawner != null)
            {
                spawner.StartGrandmaNPCEvent(this);
            }
            else
            {
                Debug.LogWarning("【Grandma】場上找不到 GrandmaCrossRoadSpawner");
            }
        }
    }

    public void StartMiniGame()
    {
        Debug.Log("【Grandma】奶奶小遊戲開始");

        // 第七步新增：每次正式開始奶奶流程時，重置回報狀態
        grandmaStatsReported = false;

        PlaySituationBGM();

        Time.timeScale = 0f;

        if (flowerEffect != null)
            flowerEffect.SetActive(false);

        if (successVisualCoroutine != null)
        {
            StopCoroutine(successVisualCoroutine);
            successVisualCoroutine = null;
        }

        grandmaGameActive = true;
        grandmaQuestionActive = false;
        currentSmileCount = 0;
        canPress = true;
        pointerPaused = false;
        pointerDir = 1f;
        isChoosing = false;
        finishingGrandmaGame = false;

        if (resetPressCoroutine != null)
        {
            StopCoroutine(resetPressCoroutine);
            resetPressCoroutine = null;
        }

        currentPointerSpeed = speedRound1;

        if (grandmaGamePanel != null)
        {
            grandmaGamePanel.SetActive(true);
            grandmaGamePanel.transform.SetAsLastSibling();
        }

        if (grandmaQuestionPanel != null)
            grandmaQuestionPanel.SetActive(false);

        if (playerFaceImage != null)
            playerFaceImage.gameObject.SetActive(true);

        if (playerFaceImage != null && playerNormalSprite != null)
            playerFaceImage.sprite = playerNormalSprite;

        if (pointer != null)
        {
            Vector2 pos = pointer.anchoredPosition;
            pos.x = 0f;
            pointer.anchoredPosition = pos;
        }

        if (hintText != null)
            hintText.text = "讓指針停在紅色區域，同時按下 A + D";

        UpdateSmileText();
        ResetOptionColor();
    }

    void MovePointer()
    {
        if (finishingGrandmaGame) return;
        if (currentSmileCount >= needSmileCount) return;
        if (currentPointerSpeed <= 0f) return;

        if (pointerPaused) return;
        if (pointer == null || pointerBar == null) return;

        float halfWidth = pointerBar.rect.width / 2f - 1f;

        Vector2 pos = pointer.anchoredPosition;
        pos.x += pointerDir * currentPointerSpeed * Time.unscaledDeltaTime;

        if (pos.x >= halfWidth)
        {
            pos.x = halfWidth;
            pointerDir = -1f;
        }
        else if (pos.x <= -halfWidth)
        {
            pos.x = -halfWidth;
            pointerDir = 1f;
        }

        pointer.anchoredPosition = pos;
    }

    void CheckADInput()
    {
        if (!canPress) return;
        if (finishingGrandmaGame) return;
        if (currentSmileCount >= needSmileCount) return;

        bool pressA = Input.GetKey(KeyCode.A) || InputSimulator.leftPressed;
        bool pressD = Input.GetKey(KeyCode.D) || InputSimulator.rightPressed;

        if (pressA && pressD)
        {
            canPress = false;
            pointerPaused = true;

            if (IsPointerInRedZone())
            {
                SuccessSmile();
            }
            else
            {
                FailPress();

                if (resetPressCoroutine != null)
                {
                    StopCoroutine(resetPressCoroutine);
                    resetPressCoroutine = null;
                }

                resetPressCoroutine = StartCoroutine(ResetPressDelay());
            }
        }
    }

    bool IsPointerInRedZone()
    {
        if (pointer == null || redZone == null) return false;

        float pointerX = pointer.anchoredPosition.x;

        float redCenterX = redZone.anchoredPosition.x;
        float redHalfWidth = redZone.rect.width / 2f;

        float redMin = redCenterX - redHalfWidth;
        float redMax = redCenterX + redHalfWidth;

        return pointerX >= redMin && pointerX <= redMax;
    }

    void SuccessSmile()
    {
        currentSmileCount++;
        PlaySuccessSmileSound();
        UpdateSmileText();

        if (hintText != null)
            hintText.text = "成功微笑！";

        ShowSuccessVisualEffect();

        if (currentSmileCount >= needSmileCount)
        {
            ForceStopPointer();
            StartCoroutine(FinishAfterSmile());
        }
        else
        {
            UpdatePointerSpeed();

            if (resetPressCoroutine != null)
            {
                StopCoroutine(resetPressCoroutine);
                resetPressCoroutine = null;
            }

            resetPressCoroutine = StartCoroutine(ResetPressDelay());
        }
    }

    IEnumerator ChangePlayerFaceToSmile()
    {
        if (playerFaceImage != null && playerSmileSprite != null)
        {
            playerFaceImage.sprite = playerSmileSprite;
        }

        yield return new WaitForSecondsRealtime(0.5f);

        if (playerFaceImage != null && playerNormalSprite != null)
        {
            playerFaceImage.sprite = playerNormalSprite;
        }
    }

    void FailPress()
    {
        if (hintText != null)
            hintText.text = "太早或太晚了！等指針進入紅色區間再按 A + D";
    }

    IEnumerator ResetPressDelay()
    {
        yield return new WaitForSecondsRealtime(1.5f);

        if (finishingGrandmaGame || currentSmileCount >= needSmileCount)
        {
            resetPressCoroutine = null;
            yield break;
        }

        pointerPaused = false;
        canPress = true;

        resetPressCoroutine = null;
    }

    void FinishGrandmaGame()
    {
        grandmaGameActive = false;
        grandmaQuestionActive = true;
        isChoosing = false;

        InputSimulator.leftDown = false;
        InputSimulator.rightDown = false;
        InputSimulator.blockUntilRelease = true;

        if (grandmaRuleFlow != null)
        {
            grandmaRuleFlow.PauseSpecialTimerAndHideUI();
        }

        if (grandmaGamePanel != null)
            grandmaGamePanel.SetActive(false);

        if (grandmaQuestionPanel != null)
        {
            grandmaQuestionPanel.SetActive(true);
            grandmaQuestionPanel.transform.SetAsLastSibling();
        }

       
    }

   

    void UpdateSmileText()
    {
        if (smileCountText != null)
        {
            smileCountText.text = "<" + currentSmileCount + " / " + needSmileCount + ">";
        }
    }

    IEnumerator FinishAfterSmile()
    {
        yield return new WaitForSecondsRealtime(2f);

        if (flowerEffect != null)
            flowerEffect.SetActive(false);

        FinishGrandmaGame();
    }

    public void ChooseYes()
    {
        // 會：菁英值 +80，時間沒有
        if (GameManager2.instance.eliteSystem != null)
        {
            GameManager2.instance.eliteSystem.AddElite(80);
        }

        StartCoroutine(ShowRewardPopupThenResume("+80", "--", 0f));
    }

    public void ChooseNo()
    {
        // 不會：菁英值沒有，時間 +40
        float rewardTime = 40f;

        StartCoroutine(ShowRewardPopupThenResume("--", "+40", rewardTime));
    }

    void CloseQuestionPanel()
    {
        grandmaQuestionActive = false;

        if (grandmaQuestionPanel != null)
            grandmaQuestionPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    IEnumerator ShowRewardPopupThenResume(string eliteRewardText, string timeRewardText, float addTimeValue)
    {
        grandmaQuestionActive = false;

        if (grandmaQuestionPanel != null)
            grandmaQuestionPanel.SetActive(false);

        StopSituationBGMAndResumeMainBGM();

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
            rewardText.text = eliteRewardText;
        }

        if (rewardIcon2 != null)
        {
            rewardIcon2.gameObject.SetActive(true);
            rewardIcon2.enabled = true;
            rewardIcon2.sprite = timeSprite;
        }

        if (rewardText2 != null)
        {
            if (!hasSavedRewardText2Color)
            {
                rewardText2OriginalColor = rewardText2.color;
                hasSavedRewardText2Color = true;
            }

            rewardText2.gameObject.SetActive(true);
            rewardText2.text = timeRewardText;

            if (timeRewardText == "--")
            {
                rewardText2.color = Color.gray;
            }
            else
            {
                rewardText2.color = new Color32(0, 173, 255, 255);
            }
        }

        yield return new WaitForSecondsRealtime(popupShowTime);

        if (addTimeValue > 0f && grandmaRuleFlow != null)
        {
            grandmaRuleFlow.AddSpecialTime(addTimeValue);
        }

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        if (rewardText2 != null && hasSavedRewardText2Color)
        {
            rewardText2.color = rewardText2OriginalColor;
        }

        // 第七步新增：
        // 奶奶 NPC 整個流程完成後，回報 Level2StatsManager
        ReportGrandmaClearedToStats();

        if (NPCUnlockUI.instance != null)
        {
            NPCUnlockUI.instance.UnlockGrandma();
        }

        if (grandmaRuleFlow != null)
        {
            grandmaRuleFlow.FinishSpecialFlow();
        }
    }

    // 第七步新增：奶奶 NPC 通關統計
    void ReportGrandmaClearedToStats()
    {
        if (grandmaStatsReported) return;

        grandmaStatsReported = true;

        if (Level2StatsManager.instance != null)
        {
            Level2StatsManager.instance.SetNPCCleared("grandma");
            Debug.Log("【Grandma】已回報第二關統計：奶奶 NPC 通關");
        }
        else
        {
            Debug.LogWarning("【Grandma】找不到 Level2StatsManager，無法回報奶奶 NPC 通關");
        }
    }

    public void ShowMiniGameScreen()
    {
        Debug.Log("【Grandma】先顯示奶奶小遊戲畫面，但還不開始");

        // 第七步新增：預覽畫面時也先重置，避免上一次狀態殘留
        grandmaStatsReported = false;

        PlaySituationBGM();

        Time.timeScale = 0f;

        grandmaGameActive = false;
        grandmaQuestionActive = false;
        currentSmileCount = 0;
        canPress = false;
        pointerPaused = true;
        pointerDir = 1f;
        isChoosing = false;

        currentPointerSpeed = speedRound1;

        if (grandmaGamePanel != null)
        {
            grandmaGamePanel.SetActive(true);
            grandmaGamePanel.transform.SetAsLastSibling();
        }

        if (grandmaQuestionPanel != null)
            grandmaQuestionPanel.SetActive(false);

        if (playerFaceImage != null)
            playerFaceImage.gameObject.SetActive(true);

        if (playerFaceImage != null && playerNormalSprite != null)
            playerFaceImage.sprite = playerNormalSprite;

        if (pointer != null)
        {
            Vector2 pos = pointer.anchoredPosition;
            pos.x = 0f;
            pointer.anchoredPosition = pos;
        }

        if (hintText != null)
            hintText.text = "準備開始";

        UpdateSmileText();
        ResetOptionColor();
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

    // A / 左鍵：直接選左邊選項
    if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
    {
        InputSimulator.leftDown = false;

        currentQAIndex = 0;
        UpdateQASelection();
        StartCoroutine(ChooseWithEffect(true));
    }

    // D / 右鍵：直接選右邊選項
    if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
    {
        InputSimulator.rightDown = false;

        currentQAIndex = 1;
        UpdateQASelection();
        StartCoroutine(ChooseWithEffect(false));
    }
}

    void UpdateQASelection()
    {
        if (leftOptionImage != null)
            leftOptionImage.color = (currentQAIndex == 0) ? selectedColor : normalColor;

        if (rightOptionImage != null)
            rightOptionImage.color = (currentQAIndex == 1) ? selectedColor : normalColor;
    }

    IEnumerator ChooseWithEffect(bool chooseLeft)
    {
        isChoosing = true;
        grandmaQuestionActive = false;

        ResetOptionColor();

        PlaySelectSound();

        if (chooseLeft)
        {
            if (leftOptionImage != null)
                leftOptionImage.color = selectedColor;
        }
        else
        {
            if (rightOptionImage != null)
                rightOptionImage.color = selectedColor;
        }

        yield return new WaitForSecondsRealtime(0.5f);

        if (chooseLeft)
            ChooseYes();
        else
            ChooseNo();
    }

    void PlaySelectSound()
    {
        if (selectSound == null) return;

        InitSFXSource();

        if (IsSameAsSituationBGM(selectSound))
        {
            Debug.LogWarning("【Grandma Audio】Select Sound 不可以拖到情境 BGM，已阻止播放，避免背景音樂被按鍵重播");
            return;
        }

        sfxSource.Stop();
        sfxSource.clip = selectSound;
        sfxSource.volume = selectSoundVolume;
        sfxSource.loop = false;
        sfxSource.Play();
    }

    void ResetOptionColor()
    {
        if (leftOptionImage != null)
            leftOptionImage.color = normalColor;

        if (rightOptionImage != null)
            rightOptionImage.color = normalColor;
    }

    void UpdatePointerSpeed()
    {
        if (currentSmileCount <= 0)
        {
            currentPointerSpeed = speedRound1;
        }
        else if (currentSmileCount == 1)
        {
            currentPointerSpeed = speedRound2;
        }
        else
        {
            currentPointerSpeed = speedRound3;
        }
    }

    void ShowSuccessVisualEffect()
    {
        if (successVisualCoroutine != null)
        {
            StopCoroutine(successVisualCoroutine);
            successVisualCoroutine = null;
        }

        successVisualCoroutine = StartCoroutine(SuccessVisualRoutine());
    }

    IEnumerator SuccessVisualRoutine()
    {
        if (playerFaceImage != null && playerSmileSprite != null)
            playerFaceImage.sprite = playerSmileSprite;

        if (flowerEffect != null)
            flowerEffect.SetActive(true);

        yield return new WaitForSecondsRealtime(2f);

        if (playerFaceImage != null && playerNormalSprite != null)
            playerFaceImage.sprite = playerNormalSprite;

        if (flowerEffect != null)
            flowerEffect.SetActive(false);

        successVisualCoroutine = null;
    }

    void ForceStopPointer()
    {
        finishingGrandmaGame = true;
        grandmaGameActive = false;
        canPress = false;
        pointerPaused = true;
        currentPointerSpeed = 0f;

        if (resetPressCoroutine != null)
        {
            StopCoroutine(resetPressCoroutine);
            resetPressCoroutine = null;
        }

        Debug.Log("【Grandma】任務完成，指針已強制停止");
    }

    void PlaySuccessSmileSound()
    {
        if (successSmileSound == null) return;

        InitSFXSource();

        if (IsSameAsSituationBGM(successSmileSound))
        {
            Debug.LogWarning("【Grandma Audio】Success Smile Sound 不可以拖到情境 BGM，已阻止播放，避免背景音樂被成功音效重播");
            return;
        }

        sfxSource.Stop();
        sfxSource.clip = successSmileSound;
        sfxSource.volume = successSmileVolume;
        sfxSource.loop = false;
        sfxSource.Play();
    }

    public void PlaySituationBGM()
    {
        if (situationBGMController != null)
        {
            situationBGMController.Play();
        }
        else
        {
            Debug.LogWarning("【Grandma BGM】situationBGMController 沒有拖，請把 GrandmaSituationBGM 拖進來");
        }
    }

    public void StopSituationBGMAndResumeMainBGM()
    {
        if (situationBGMController != null)
        {
            situationBGMController.StopAndResumeMainBGM();
        }
        else
        {
            Debug.LogWarning("【Grandma BGM】situationBGMController 沒有拖，無法停止情境音樂並恢復主背景樂");
        }
    }
}