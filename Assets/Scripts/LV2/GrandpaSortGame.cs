using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.Video;

public class GrandpaSortGame : MonoBehaviour, ISpecialMiniGame, ISpecialMiniGamePreview
{
    public enum ItemType
    {
        BagItem,   // 我的書包物品
        Fruit      // 阿公水果
    }

    [System.Serializable]
    public class SortItem
    {
        public string itemName;
        public Sprite itemSprite;
        public ItemType type;
    }

    [Header("特殊關卡規則流程")]
    public RuleFlow event3RuleFlow;

    [Header("Panel")]
    public GameObject grandpaGamePanel;
    public GameObject storyPanel;
    public GameObject gamePanel;
    public GameObject resultPanel;
    public GameObject grandpaQuestionPanel;

    [Header("UI - 遊戲中")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI questionText;
    public Image itemImage;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI doneCountText;

    [Header("UI - 結算")]
    public TextMeshProUGUI totalText;
    public TextMeshProUGUI correctText;
    public TextMeshProUGUI wrongText;
    public TextMeshProUGUI eliteRewardText;

    [Header("題目資料")]
    public SortItem[] items;

    [Header("遊戲設定")]
    public float gameTime = 20f;
    public float storyShowTime = 2f;
    public float wrongDelay = 0.4f;

    [Header("分數設定")]
    public int scorePerCorrect = 5;
    public int wrongPenalty = 2;

    [Header("特效")]
    public GameObject correctEffect;
    public GameObject wrongEffect;

    private SortItem currentItem;

    private float timer;
    private bool isPlaying = false;
    private bool canAnswer = false;

    private int totalCount = 0;
    private int correctCount = 0;
    private int wrongCount = 0;

    private int gameEliteReward = 0;
    private int qaEliteReward = 0;
    private float qaTimeReward = 0f;

    Coroutine storyCoroutine;

    [Header("獎勵提示 UI")]
    public GameObject rewardPopup;
    public Image rewardIcon;
    public TextMeshProUGUI rewardText;

    [Header("獎勵圖示")]
    public Sprite eliteSprite;
    public Sprite timeSprite;

    [Header("獎勵提示時間")]
    public float popupShowTime = 1.2f;

    [Header("結算顯示時間")]
    public float resultShowTime = 4f;

    [Header("分類題滑出效果")]
    public SituationChoiceAnim sortChoiceAnim;

    [Header("QA 選項變色")]
public Image leftOptionImage;
public Image rightOptionImage;

public Color normalColor = Color.white;
public Color selectedColor = Color.yellow;

    private bool answerEffectRunning = false;

    public GameObject eliteRow;
    public Image eliteIcon;
    public TextMeshProUGUI eliteValueText;
    public GameObject timeRow;
    public Image timeIcon;
    public TextMeshProUGUI timeValueText;

   

    public Color normalOptionColor = Color.white;
    public Color selectedOptionColor = new Color(1f, 0.85f, 0.3f);
    public Color wrongOptionColor = new Color(1f, 0.4f, 0.4f);

    [Header("QA 選項音效")]
    public AudioClip selectSound;
    [Range(0f, 1f)] public float selectSoundVolume = 1f;
    public float optionEffectTime = 0.4f;

    [Header("Reward Popup 第二排")]
    public Image rewardIcon2;
    public TextMeshProUGUI rewardText2;

    [Header("分類題音效")]
    public AudioClip correctSound;
    public AudioClip wrongSound;
    [Range(0f, 1f)] public float sortSoundVolume = 1f;

    [Header("Ready / Go Panel")]
    public GameObject startPanel;
    public Image startImage;
    public TextMeshProUGUI startText;

    [Header("Ready / Go 圖片")]
    public Sprite readySprite;
    public Sprite goSprite;

    [Header("Ready / Go 圖片大小")]
    public Vector2 readyGoImageSize = new Vector2(500f, 250f);

    public float readyTime = 1f;
    public float goTime = 0.6f;

    [Header("Story Video")]
    public VideoPlayer storyVideoPlayer;
    public bool waitStoryVideoEnd = true;

    [Header("情境音樂控制器")]
    public SituationBGMController situationBGMController;

    [Header("舊欄位保留：只用來防止短音效拖錯，不負責播放 BGM")]
    public AudioClip situationBGM;

    private bool grandpaQuestionActive = false;
    private bool isChoosing = false;
    private int currentQAIndex = 0;

    Color rewardTextOriginalColor;
    Color rewardText2OriginalColor;

    bool hasSavedRewardTextColor = false;
    bool hasSavedRewardText2Color = false;

    private AudioSource sfxSource;

    // 第七步新增：避免阿公 NPC 重複統計
    bool grandpaStatsReported = false;

    void Start()
    {
        InitSFXSource();

        if (grandpaGamePanel != null)
            grandpaGamePanel.SetActive(false);

        if (storyPanel != null)
            storyPanel.SetActive(false);

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (grandpaQuestionPanel != null)
            grandpaQuestionPanel.SetActive(false);

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        if (startPanel != null)
            startPanel.SetActive(false);

        if (startImage != null)
            startImage.gameObject.SetActive(false);

        if (startText != null)
            startText.gameObject.SetActive(false);

        if (eliteRow != null)
            eliteRow.SetActive(false);

        if (timeRow != null)
            timeRow.SetActive(false);

        if (rewardIcon2 != null)
            rewardIcon2.gameObject.SetActive(false);

        if (rewardText2 != null)
            rewardText2.gameObject.SetActive(false);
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
        if (grandpaQuestionActive)
        {
            CheckGrandpaQuestionInput();
            return;
        }

        if (!isPlaying) return;

        timer -= Time.unscaledDeltaTime;

        if (timer <= 0)
        {
            timer = 0;
            EndGame();
            return;
        }

        UpdateGameUI();

        if (answerEffectRunning) return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || InputSimulator.leftDown)
        {
            InputSimulator.leftDown = false;
            StartCoroutine(AnswerWithEffect(ItemType.BagItem, true));
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) || InputSimulator.rightDown)
        {
            InputSimulator.rightDown = false;
            StartCoroutine(AnswerWithEffect(ItemType.Fruit, false));
        }
    }

    IEnumerator AnswerWithEffect(ItemType answerType, bool chooseLeft)
    {
        if (!canAnswer) yield break;
        if (answerEffectRunning) yield break;

        answerEffectRunning = true;
        canAnswer = false;

        bool isCorrect = currentItem != null && answerType == currentItem.type;

        if (sortChoiceAnim != null)
        {
            if (chooseLeft)
                yield return StartCoroutine(sortChoiceAnim.PlayLeftAndWait());
            else
                yield return StartCoroutine(sortChoiceAnim.PlayRightAndWait());
        }

        canAnswer = true;
        Answer(answerType);

        if (isCorrect)
        {
            if (sortChoiceAnim != null)
                sortChoiceAnim.ResetEffect();

            answerEffectRunning = false;
        }
    }

    public void ShowMiniGameScreen()
    {
        Debug.Log("【Grandpa】顯示 Story 畫面");

        // 第七步新增：預覽畫面時先重置統計回報狀態
        grandpaStatsReported = false;

        if (grandpaGamePanel != null)
        {
            grandpaGamePanel.SetActive(true);
            grandpaGamePanel.transform.SetAsLastSibling();
        }

        if (storyPanel != null)
        {
            storyPanel.SetActive(true);
            storyPanel.transform.SetAsLastSibling();
        }

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (grandpaQuestionPanel != null)
            grandpaQuestionPanel.SetActive(false);

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        if (startPanel != null)
            startPanel.SetActive(false);

        isPlaying = false;
        canAnswer = false;

        if (storyCoroutine != null)
            StopCoroutine(storyCoroutine);

        storyCoroutine = StartCoroutine(ShowStoryThenReadyGoThenStart());
    }

    public void OpenGrandpaRules()
    {
        if (event3RuleFlow != null)
        {
            Debug.Log("【Grandpa】阿公 NPC 登場完成，呼叫 RuleFlow 規則流程");
            event3RuleFlow.OpenRules();
        }
        else
        {
            Debug.LogError("【Grandpa】event3RuleFlow 沒有拖！");
        }
    }

    public void StartMiniGame()
    {
        Debug.Log("【Grandpa】START 後正式開始阿公分類小遊戲");

        // 第七步新增：每次正式開始阿公流程時，重置回報狀態
        grandpaStatsReported = false;

        if (startPanel != null)
            startPanel.SetActive(false);

        Time.timeScale = 0f;

        grandpaQuestionActive = false;
        isChoosing = false;

        if (grandpaGamePanel != null)
            grandpaGamePanel.SetActive(true);

        if (storyPanel != null)
            storyPanel.SetActive(false);

        if (gamePanel != null)
        {
            gamePanel.SetActive(true);
            gamePanel.transform.SetAsLastSibling();
        }

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (grandpaQuestionPanel != null)
            grandpaQuestionPanel.SetActive(false);

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        timer = gameTime;
        totalCount = 0;
        correctCount = 0;
        wrongCount = 0;

        gameEliteReward = 0;
        qaEliteReward = 0;
        qaTimeReward = 0f;

        isPlaying = true;
        canAnswer = true;

        ShowNextItem();

        if (sortChoiceAnim != null)
            sortChoiceAnim.ResetEffect();

        UpdateGameUI();
    }

    IEnumerator ShowStoryThenReadyGoThenStart()
    {
        if (storyVideoPlayer != null)
        {
            storyVideoPlayer.Stop();
            storyVideoPlayer.time = 0;
            storyVideoPlayer.Play();
        }

        if (waitStoryVideoEnd && storyVideoPlayer != null)
        {
            while (!storyVideoPlayer.isPrepared)
                yield return null;

            while (storyVideoPlayer.isPlaying)
                yield return null;
        }
        else
        {
            yield return new WaitForSecondsRealtime(storyShowTime);
        }

        if (storyPanel != null)
            storyPanel.SetActive(false);

        if (gamePanel != null)
        {
            gamePanel.SetActive(true);
            gamePanel.transform.SetAsLastSibling();
        }

        isPlaying = false;
        canAnswer = false;

        if (startPanel != null)
        {
            startPanel.SetActive(true);
            startPanel.transform.SetAsLastSibling();
            startPanel.transform.localScale = Vector3.one;
        }

        if (startImage != null)
        {
            startImage.gameObject.SetActive(true);
            startImage.enabled = true;
            startImage.sprite = readySprite;
            startImage.color = Color.white;

            RectTransform imgRt = startImage.GetComponent<RectTransform>();
            if (imgRt != null)
                imgRt.sizeDelta = readyGoImageSize;
        }

        if (startText != null)
            startText.gameObject.SetActive(false);

        yield return new WaitForSecondsRealtime(readyTime);

        if (startImage != null)
        {
            startImage.gameObject.SetActive(true);
            startImage.enabled = true;
            startImage.sprite = goSprite;
            startImage.color = Color.white;

            RectTransform imgRt = startImage.GetComponent<RectTransform>();
            if (imgRt != null)
                imgRt.sizeDelta = readyGoImageSize;
        }

        yield return new WaitForSecondsRealtime(goTime);

        if (startPanel != null)
        {
            yield return StartCoroutine(PopStartPanel());
            startPanel.SetActive(false);
        }

        StartMiniGame();
    }

    void ShowNextItem()
    {
        if (items == null || items.Length == 0)
        {
            Debug.LogWarning("GrandpaSortGame：items 沒有設定題目！");
            return;
        }

        int index = Random.Range(0, items.Length);
        currentItem = items[index];

        if (itemImage != null)
            itemImage.sprite = currentItem.itemSprite;

        if (itemNameText != null)
            itemNameText.text = currentItem.itemName;

        if (questionText != null)
            questionText.text = "這是誰的東西？";
    }

    void Answer(ItemType answerType)
    {
        if (!canAnswer) return;

        totalCount++;

        if (answerType == currentItem.type)
        {
            correctCount++;

            PlaySortSound(correctSound);

            if (correctEffect != null)
                correctEffect.SetActive(true);

            ShowNextItem();
        }
        else
        {
            wrongCount++;

            PlaySortSound(wrongSound);

            if (wrongEffect != null)
                wrongEffect.SetActive(true);

            StartCoroutine(WrongAnswerDelay());
        }

        UpdateGameUI();
    }

    void PlaySortSound(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("【GrandpaSortGame】分類音效 clip 沒有拖");
            return;
        }

        InitSFXSource();

        if (IsSameAsSituationBGM(clip))
        {
            Debug.LogWarning("【Grandpa Audio】分類音效不可以拖到情境 BGM，已阻止播放，避免背景音樂被分類按鍵重播");
            return;
        }

        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.volume = sortSoundVolume;
        sfxSource.loop = false;
        sfxSource.Play();

        Debug.Log("【GrandpaSortGame】播放分類音效：" + clip.name);
    }

    IEnumerator WrongAnswerDelay()
    {
        canAnswer = false;

        yield return new WaitForSecondsRealtime(wrongDelay);

        if (wrongEffect != null)
            wrongEffect.SetActive(false);

        ShowNextItem();

        if (sortChoiceAnim != null)
            sortChoiceAnim.ResetEffect();

        canAnswer = true;
        answerEffectRunning = false;
    }

    void UpdateGameUI()
    {
        if (timerText != null)
            timerText.text = "倒數: " + Mathf.CeilToInt(timer).ToString();

        if (doneCountText != null)
            doneCountText.text = "已作答: " + totalCount.ToString() + " 題";
    }

    void EndGame()
    {
        isPlaying = false;
        canAnswer = false;

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (grandpaQuestionPanel != null)
            grandpaQuestionPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        int correctScore = correctCount * scorePerCorrect;
        int wrongMinusScore = wrongCount * wrongPenalty;

        int finalScore = correctScore - wrongMinusScore;

        if (finalScore < 0)
            finalScore = 0;

        gameEliteReward = finalScore;

        if (totalText != null)
            totalText.text = "答題數: " + totalCount;

        if (correctText != null)
            correctText.text = "正確題數: " + correctCount;

        if (wrongText != null)
            wrongText.text = "錯誤題數: " + wrongCount + "(-" + (wrongCount * wrongPenalty).ToString() + ")";

        if (eliteRewardText != null)
            eliteRewardText.text = "獲得菁英值: +" + gameEliteReward;

        StartCoroutine(HideResultAndShowQuestion());
    }

    IEnumerator HideResultAndShowQuestion()
    {
        yield return new WaitForSecondsRealtime(resultShowTime);

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (grandpaQuestionPanel != null)
        {
            grandpaQuestionPanel.SetActive(true);
            grandpaQuestionPanel.transform.SetAsLastSibling();
        }

        ResetQAOptionColor();

        grandpaQuestionActive = true;
        isChoosing = false;

       
        InputSimulator.leftDown = false;
        InputSimulator.rightDown = false;
        InputSimulator.blockUntilRelease = true;
    }

    public void CloseGrandpaGame()
    {
        grandpaQuestionActive = false;
        isChoosing = false;
        isPlaying = false;
        canAnswer = false;

        if (grandpaGamePanel != null)
            grandpaGamePanel.SetActive(false);

        if (storyPanel != null)
            storyPanel.SetActive(false);

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (grandpaQuestionPanel != null)
            grandpaQuestionPanel.SetActive(false);

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        if (rewardIcon2 != null)
            rewardIcon2.gameObject.SetActive(false);

        if (rewardText2 != null)
            rewardText2.gameObject.SetActive(false);

        if (event3RuleFlow != null)
        {
            event3RuleFlow.CloseSpecialUIOnly();
        }

        Time.timeScale = 1f;

        if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
        {
            GameManager2.instance.timerSystem.ResumeTimer();
        }
    }

   void CheckGrandpaQuestionInput()
{
    if (isChoosing) return;

    if (InputSimulator.blockUntilRelease)
    {
        if (!InputSimulator.leftPressed && !InputSimulator.rightPressed)
            InputSimulator.blockUntilRelease = false;
        else
            return;
    }

    // 左鍵 / A / 左方向鍵：直接選左邊
    if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || InputSimulator.leftDown)
    {
        InputSimulator.leftDown = false;
        StartCoroutine(ChooseGrandpaWithColor(true));
    }

    // 右鍵 / D / 右方向鍵：直接選右邊
    if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) || InputSimulator.rightDown)
    {
        InputSimulator.rightDown = false;
        StartCoroutine(ChooseGrandpaWithColor(false));
    }
}

IEnumerator ChooseGrandpaWithColor(bool chooseLeft)
{
    isChoosing = true;
    grandpaQuestionActive = false;

    ResetQAOptionColor();

    if (chooseLeft)
    {
        currentQAIndex = 0;

        if (leftOptionImage != null)
            leftOptionImage.color = selectedOptionColor;

        qaEliteReward = 150;
        qaTimeReward = 0f;
    }
    else
    {
        currentQAIndex = 1;

        if (rightOptionImage != null)
            rightOptionImage.color = selectedOptionColor;

        qaEliteReward = 0;
        qaTimeReward = 100f;
    }

    PlaySelectSound();

    yield return new WaitForSecondsRealtime(optionEffectTime);

    StartCoroutine(ApplyTotalRewardThenResume());
}

    void UpdateQASelection()
    {
        if (leftOptionImage != null)
            leftOptionImage.color = (currentQAIndex == 0) ? selectedOptionColor : normalOptionColor;

        if (rightOptionImage != null)
            rightOptionImage.color = (currentQAIndex == 1) ? selectedOptionColor : normalOptionColor;
    }

    public void ChooseLeft()
    {
        if (isChoosing) return;
        isChoosing = true;

        qaEliteReward = 150;
        qaTimeReward = 0f;

        StartCoroutine(ChooseEffectThenReward(true));
    }

    public void ChooseRight()
    {
        if (isChoosing) return;
        isChoosing = true;

        qaEliteReward = 0;
        qaTimeReward = 100f;

        StartCoroutine(ChooseEffectThenReward(false));
    }

    void ResetQAOptionColor()
    {
        if (leftOptionImage != null)
            leftOptionImage.color = normalOptionColor;

        if (rightOptionImage != null)
            rightOptionImage.color = normalOptionColor;
    }

    IEnumerator ChooseEffectThenReward(bool chooseLeft)
    {
        ResetQAOptionColor();

        if (chooseLeft)
        {
            if (leftOptionImage != null)
                leftOptionImage.color = selectedOptionColor;
        }
        else
        {
            if (rightOptionImage != null)
                rightOptionImage.color = selectedOptionColor;
        }

        PlaySelectSound();

        yield return new WaitForSecondsRealtime(optionEffectTime);

        StartCoroutine(ApplyTotalRewardThenResume());
    }

    void PlaySelectSound()
    {
        if (selectSound == null) return;

        InitSFXSource();

        if (IsSameAsSituationBGM(selectSound))
        {
            Debug.LogWarning("【Grandpa Audio】Select Sound 不可以拖到情境 BGM，已阻止播放，避免背景音樂被 QA 按鍵重播");
            return;
        }

        sfxSource.Stop();
        sfxSource.clip = selectSound;
        sfxSource.volume = selectSoundVolume;
        sfxSource.loop = false;
        sfxSource.Play();
    }

    IEnumerator ApplyTotalRewardThenResume()
    {
        grandpaQuestionActive = false;

        if (grandpaQuestionPanel != null)
            grandpaQuestionPanel.SetActive(false);

        StopSituationBGMOnly();

        int totalEliteReward = gameEliteReward + qaEliteReward;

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

            if (!hasSavedRewardTextColor)
            {
                rewardTextOriginalColor = rewardText.color;
                hasSavedRewardTextColor = true;
            }

            if (totalEliteReward > 0)
            {
                rewardText.text = "+" + totalEliteReward;
                rewardText.color = rewardTextOriginalColor;
            }
            else
            {
                rewardText.text = "--";
                rewardText.color = Color.gray;
            }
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

            if (!hasSavedRewardText2Color)
            {
                rewardText2OriginalColor = rewardText2.color;
                hasSavedRewardText2Color = true;
            }

            if (qaTimeReward > 0)
            {
                rewardText2.text = "+" + Mathf.CeilToInt(qaTimeReward);
                rewardText2.color = rewardText2OriginalColor;
            }
            else
            {
                rewardText2.text = "--";
                rewardText2.color = Color.gray;
            }
        }

        yield return new WaitForSecondsRealtime(popupShowTime);

        if (totalEliteReward > 0 &&
            GameManager2.instance != null &&
            GameManager2.instance.eliteSystem != null)
        {
            GameManager2.instance.eliteSystem.AddElite(totalEliteReward);
        }

        if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
        {
            GameManager2.instance.timerSystem.AddTime(-gameTime);

            if (qaTimeReward > 0)
                GameManager2.instance.timerSystem.AddTime(qaTimeReward);
        }

        if (rewardPopup != null)
            rewardPopup.SetActive(false);

        ResumeMainBGMOnly();

        // 第七步新增：
        // 阿公 NPC 整個流程完成後，回報 Level2StatsManager
        ReportGrandpaClearedToStats();

        if (NPCUnlockUI.instance != null)
        {
            NPCUnlockUI.instance.UnlockGrandpa();
        }

        CloseGrandpaGame();

        if (GameManager2.instance != null &&
            GameManager2.instance.timerSystem != null &&
            GameManager2.instance.timerSystem.currentTime <= 0f)
        {
            Debug.Log("【Grandpa】加完獎勵後倒數仍然歸零，結束整個遊戲");
            GameManager2.instance.TimeUpCheckResult();
        }
    }

    // 第七步新增：阿公 NPC 通關統計
    void ReportGrandpaClearedToStats()
    {
        if (grandpaStatsReported) return;

        grandpaStatsReported = true;

        if (Level2StatsManager.instance != null)
        {
            Level2StatsManager.instance.SetNPCCleared("grandpa");
            Debug.Log("【Grandpa】已回報第二關統計：阿公 NPC 通關");
        }
        else
        {
            Debug.LogWarning("【Grandpa】找不到 Level2StatsManager，無法回報阿公 NPC 通關");
        }
    }

    IEnumerator PopStartPanel()
    {
        if (startPanel == null)
            yield break;

        RectTransform rt = startPanel.GetComponent<RectTransform>();

        if (rt == null)
            yield break;

        float duration = 0.2f;
        float timer = 0f;

        Vector3 startScale = Vector3.one;
        Vector3 popScale = Vector3.one * 1.15f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float t = timer / duration;

            rt.localScale = Vector3.Lerp(startScale, popScale, t);

            yield return null;
        }

        timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float t = timer / duration;

            rt.localScale = Vector3.Lerp(popScale, Vector3.zero, t);

            yield return null;
        }

        rt.localScale = Vector3.one;
    }

    public void PlaySituationBGM()
    {
        if (situationBGMController != null)
        {
            situationBGMController.Play();
        }
        else
        {
            Debug.LogWarning("【Grandpa BGM】situationBGMController 沒有拖，請把 GrandpaSituationBGM 拖進來");
        }
    }

    public void StopSituationBGMOnly()
    {
        if (situationBGMController != null)
        {
            situationBGMController.StopOnly();
        }
        else
        {
            Debug.LogWarning("【Grandpa BGM】situationBGMController 沒有拖，無法停止情境三音樂");
        }
    }

    public void ResumeMainBGMOnly()
    {
        if (Level2BGMManager.instance != null)
        {
            Level2BGMManager.instance.ResumeMainBGM();
            Debug.Log("【Grandpa BGM】Reward 結束，恢復第二關原背景樂");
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
            Debug.LogWarning("【Grandpa BGM】situationBGMController 沒有拖，無法停止情境三音樂並恢復主背景樂");
        }
    }
}