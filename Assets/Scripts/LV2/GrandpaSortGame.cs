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
    public int rewardPerFiveCorrect = 10;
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

    private int gameEliteReward = 0;   // 分類遊戲結算得到的菁英值
    private int qaEliteReward = 0;     // QA 選項得到的菁英值
    private float qaTimeReward = 0f;   // QA 選項得到的時間
    Coroutine storyCoroutine;

    [Header("自動觸發設定")]
    public bool autoTriggerByElite = true;
    public int triggerEliteValue = 600;
    private bool missionTriggered = false;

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

    [Header("Reward Popup")]

    [Header("分類題滑出效果")]
public SituationChoiceAnim sortChoiceAnim;

private bool answerEffectRunning = false;

    public GameObject eliteRow;
    public Image eliteIcon;
    public TextMeshProUGUI eliteValueText;
    public GameObject timeRow;
    public Image timeIcon;
    public TextMeshProUGUI timeValueText;

    [Header("QA 選項效果")]
    public Image leftOptionImage;
    public Image rightOptionImage;

    public Color normalOptionColor = Color.white;
    public Color selectedOptionColor = new Color(1f, 0.85f, 0.3f); // 黃色
    public Color wrongOptionColor = new Color(1f, 0.4f, 0.4f); // 如果你之後要用紅色

    public AudioClip selectSound;
    public float optionEffectTime = 0.4f;

    [Header("Reward Popup 第二排")]
    public Image rewardIcon2;
    public TextMeshProUGUI rewardText2;

    [Header("分類題音效")]
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public float sortSoundVolume = 1f;

    [Header("Start Ready Go UI")]
public GameObject startReadyGroup;   // 整組 Start 圖片 + ReadyGo 文字
public TMP_Text readyGoText;         // READY / GO 文字

[Header("Ready Go 時間")]
public float readyTime = 1f;
public float goTime = 0.8f;

[Header("Story Video")]
public VideoPlayer storyVideoPlayer;
public bool waitStoryVideoEnd = true;

    


    private bool grandpaQuestionActive = false;
    private bool isChoosing = false;
    private int currentQAIndex = 0; // 0 = 左邊，1 = 右邊

    void Start()
    {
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

    if (startReadyGroup != null)
    startReadyGroup.SetActive(false);

    if (eliteRow != null)
        eliteRow.SetActive(false);

    if (timeRow != null)
        timeRow.SetActive(false);

    if (rewardIcon2 != null)
    rewardIcon2.gameObject.SetActive(false);

    if (rewardText2 != null)
    rewardText2.gameObject.SetActive(false);
    }

   

  void Update()
{
    CheckEliteTrigger();

    // 最後 QA 題目階段：用 A / D 選
    if (grandpaQuestionActive)
    {
        CheckGrandpaQuestionInput();
        return;
    }

    // 分類遊戲沒在玩，就不跑分類邏輯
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

    // 動畫播完後，暫時打開 canAnswer，讓 Answer() 可以執行
    canAnswer = true;
    Answer(answerType);

    if (isCorrect)
    {
        if (sortChoiceAnim != null)
            sortChoiceAnim.ResetEffect();

        answerEffectRunning = false;
    }

    // 答錯的話，WrongAnswerDelay() 會處理：
    // ShowNextItem()
    // ResetEffect()
    // canAnswer = true
    // answerEffectRunning = false
}

public void ShowMiniGameScreen()
{
    Debug.Log("【Grandpa】顯示 Story 畫面");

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

    if (startReadyGroup != null)
        startReadyGroup.SetActive(false);

    isPlaying = false;
    canAnswer = false;

    if (storyCoroutine != null)
        StopCoroutine(storyCoroutine);

    storyCoroutine = StartCoroutine(ShowStoryThenReadyGoThenStart());
}
  public void StartMiniGame()
{
    Debug.Log("【Grandpa】START 後正式開始阿公分類小遊戲");
     if (startReadyGroup != null)
        startReadyGroup.SetActive(false);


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

    isPlaying = true;
    canAnswer = true;

    ShowNextItem();

if (sortChoiceAnim != null)
    sortChoiceAnim.ResetEffect();

UpdateGameUI();
}

IEnumerator ShowStoryThenReadyGoThenStart()
{
    // 如果有影片，就從頭播放
    if (storyVideoPlayer != null)
    {
        storyVideoPlayer.Stop();
        storyVideoPlayer.time = 0;
        storyVideoPlayer.Play();
    }

    // 等影片播完，或改用 storyShowTime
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

    // 關 story
    if (storyPanel != null)
        storyPanel.SetActive(false);

    // 打開遊戲畫面，但還不能玩
    if (gamePanel != null)
    {
        gamePanel.SetActive(true);
        gamePanel.transform.SetAsLastSibling();
    }

    isPlaying = false;
    canAnswer = false;

    if (startReadyGroup != null)
    {
        startReadyGroup.SetActive(true);
        startReadyGroup.transform.SetAsLastSibling();
    }

    if (readyGoText != null)
        readyGoText.text = "READY";

    yield return new WaitForSecondsRealtime(readyTime);

    if (readyGoText != null)
        readyGoText.text = "GO";

    yield return new WaitForSecondsRealtime(goTime);

    if (startReadyGroup != null)
        startReadyGroup.SetActive(false);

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
    if (clip == null) return;

    if (Camera.main != null)
    {
        AudioSource.PlayClipAtPoint(
            clip,
            Camera.main.transform.position,
            sortSoundVolume
        );
    }
    else
    {
        Debug.LogWarning("【GrandpaSortGame】找不到 Camera.main，音效無法播放");
    }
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

    int finalScore = correctCount - (wrongCount * wrongPenalty);

if (finalScore < 0)
    finalScore = 0;

gameEliteReward = (finalScore / 5) * rewardPerFiveCorrect;

    if (totalText != null)
        totalText.text = "答題數: " + totalCount;

    if (correctText != null)
        correctText.text = "正確題數: " + correctCount;

   if (wrongText != null)
    wrongText.text = "錯誤題數: " + wrongCount + "(-" + (wrongCount * wrongPenalty).ToString() + ")";

if (eliteRewardText != null)
    eliteRewardText.text = "獲得菁英值: +" + gameEliteReward;


        
    // // 結算時才加菁英值
    // if (GameManager2.instance != null && GameManager2.instance.eliteSystem != null)
    // {
    //     GameManager2.instance.eliteSystem.AddElite(eliteReward);
    // }

    // 顯示結算 4 秒後自動關閉，繼續遊戲
    StartCoroutine(HideResultAndShowQuestion());
    }

    

   IEnumerator HideResultAndShowQuestion()
{
 yield return new WaitForSecondsRealtime(resultShowTime);

    // 關掉第三關分類遊戲畫面
    if (gamePanel != null)
        gamePanel.SetActive(false);

    // 關掉結算畫面
    if (resultPanel != null)
        resultPanel.SetActive(false);

    // 開啟最後 QA
    if (grandpaQuestionPanel != null)
    {
        grandpaQuestionPanel.SetActive(true);
        grandpaQuestionPanel.transform.SetAsLastSibling();
    }

    ResetQAOptionColor();

    // 重點：進入最後 QA 狀態
    grandpaQuestionActive = true;
    isChoosing = false;

    currentQAIndex = 0;
UpdateQASelection();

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

    // A：切換選項
    if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || InputSimulator.leftDown)
    {
        InputSimulator.leftDown = false;

        currentQAIndex++;

        if (currentQAIndex > 1)
            currentQAIndex = 0;

        UpdateQASelection();
    }

    // D：確認選項
    if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) || InputSimulator.rightDown)
    {
        InputSimulator.rightDown = false;

        if (currentQAIndex == 0)
            ChooseLeft();
        else
            ChooseRight();
    }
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

    if (selectSound != null && Camera.main != null)
    {
        AudioSource.PlayClipAtPoint(selectSound, Camera.main.transform.position);
    }

    yield return new WaitForSecondsRealtime(optionEffectTime);

    StartCoroutine(ApplyTotalRewardThenResume());
}

   void CheckEliteTrigger()
{
    if (!autoTriggerByElite) return;
    if (missionTriggered) return;
    if (isPlaying) return;

    if (GameManager2.instance == null) return;
    if (GameManager2.instance.eliteSystem == null) return;

  if (GameManager2.instance.eliteSystem.eliteValue >= triggerEliteValue)
{
    missionTriggered = true;

    if (event3RuleFlow != null)
    {
        Debug.Log("【Grandpa】菁英值達標，呼叫 RuleFlow 規則流程");
        event3RuleFlow.OpenRules();
    }
    else
    {
        Debug.LogError("【Grandpa】event3RuleFlow 沒有拖！");
    }
}
}

IEnumerator ApplyTotalRewardThenResume()
{
    grandpaQuestionActive = false;

    if (grandpaQuestionPanel != null)
        grandpaQuestionPanel.SetActive(false);

    int totalEliteReward = gameEliteReward + qaEliteReward;

    // 先抓「加獎勵前」的遊戲倒數時間
    float currentGameTime = 0f;

    if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
    {
        currentGameTime = GameManager2.instance.timerSystem.currentTime;
    }

    // 顯示 RewardPopup 外殼
    if (rewardPopup != null)
    {
        rewardPopup.SetActive(true);
        rewardPopup.transform.SetAsLastSibling();
    }

    // 先全部隱藏，避免殘留
    if (eliteRow != null)
        eliteRow.SetActive(false);

    if (timeRow != null)
        timeRow.SetActive(false);

    if (eliteIcon != null)
        eliteIcon.gameObject.SetActive(false);

    if (eliteValueText != null)
        eliteValueText.gameObject.SetActive(false);

    if (timeIcon != null)
        timeIcon.gameObject.SetActive(false);

    if (timeValueText != null)
        timeValueText.gameObject.SetActive(false);

    // 顯示菁英值列
    if (totalEliteReward > 0)
    {
        if (eliteRow != null)
            eliteRow.SetActive(true);

        if (eliteIcon != null)
        {
            eliteIcon.gameObject.SetActive(true);
            eliteIcon.sprite = eliteSprite;
        }

        if (eliteValueText != null)
        {
            eliteValueText.gameObject.SetActive(true);
            eliteValueText.text = "+" + totalEliteReward;
        }
    }

    // 顯示時間列：同一排顯示「剩餘倒數時間 + 獎勵時間」
    if (qaTimeReward > 0)
    {
        if (timeRow != null)
            timeRow.SetActive(true);

        if (timeIcon != null)
        {
            timeIcon.gameObject.SetActive(true);
            timeIcon.sprite = timeSprite;
        }

        if (timeValueText != null)
        {
            timeValueText.gameObject.SetActive(true);

            int currentSeconds = Mathf.CeilToInt(currentGameTime);
            int rewardSeconds = Mathf.CeilToInt(qaTimeReward);

            // +獎勵時間用金色 #FFD50D
            timeValueText.text = currentSeconds +
                                 "<color=#FFD50D>+" + rewardSeconds + " 秒</color>";
        }
    }

   yield return new WaitForSecondsRealtime(popupShowTime);

// 顯示完結算卡後，才真正加菁英值
// 顯示完結算卡後，才真正加菁英值
if (totalEliteReward > 0 &&
    GameManager2.instance != null &&
    GameManager2.instance.eliteSystem != null)
{
    GameManager2.instance.eliteSystem.AddElite(totalEliteReward);
}

// 第三關結束後，才處理主遊戲倒數
if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
{
    // 第三關本身花掉的時間，例如 20 秒
    GameManager2.instance.timerSystem.AddTime(-gameTime);

    // QA 如果有時間獎勵，再加回去
    if (qaTimeReward > 0)
    {
        GameManager2.instance.timerSystem.AddTime(qaTimeReward);
    }
}

if (rewardPopup != null)
    rewardPopup.SetActive(false);

CloseGrandpaGame();

// 加完獎勵後，最後才判斷是否時間歸零
if (GameManager2.instance != null &&
    GameManager2.instance.timerSystem != null &&
    GameManager2.instance.timerSystem.currentTime <= 0f)
{
    Debug.Log("【Grandpa】加完獎勵後倒數仍然歸零，結束整個遊戲");
    GameManager2.instance.TimeUpCheckResult();
}
}
}