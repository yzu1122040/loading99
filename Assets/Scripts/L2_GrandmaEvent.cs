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
    public AudioClip selectSound;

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


    void Start()
    {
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

    // 小遊戲成功時：
    // 停止內部倒數，並隱藏左上角小遊戲計時器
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

    currentQAIndex = 0;
    UpdateQASelection();

    ResetOptionColor();
}

   

    void UpdateSmileText()
    {
        if (smileCountText != null)
        {
            smileCountText.text ="<" + currentSmileCount + " / " + needSmileCount + ">";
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

    // 顯示獎勵提示
    if (rewardPopup != null)
    {
        rewardPopup.SetActive(true);
        rewardPopup.transform.SetAsLastSibling();
    }

    // 第一排：菁英值圖片 + 文字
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

    // 第二排：時間圖片 + 文字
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

        // 有獎勵就金色，沒有就灰色
        if (timeRewardText == "--")
        {
            rewardText2.color = Color.gray;
        }
        else
        {
            rewardText2.color = new Color32(255, 202, 0, 255);
        }
    }

    yield return new WaitForSecondsRealtime(popupShowTime);

    // 顯示完才真的加特殊時間
    if (addTimeValue > 0f && grandmaRuleFlow != null)
    {
        grandmaRuleFlow.AddSpecialTime(addTimeValue);
    }

    if (rewardPopup != null)
        rewardPopup.SetActive(false);

    // 還原第二排顏色
    if (rewardText2 != null && hasSavedRewardText2Color)
    {
        rewardText2.color = rewardText2OriginalColor;
    }

    // 結束特殊流程，恢復背景遊戲
    if (grandmaRuleFlow != null)
    {
        grandmaRuleFlow.FinishSpecialFlow();
    }
    else
    {
        Time.timeScale = 1f;

        if (GameManager2.instance != null && GameManager2.instance.timerSystem != null)
            GameManager2.instance.timerSystem.ResumeTimer();
    }

    isChoosing = false;
}





public void ShowMiniGameScreen()
{
    Debug.Log("【Grandma】先顯示奶奶小遊戲畫面，但還不開始");

    Time.timeScale = 0f;

    grandmaGameActive = false;        // 重點：先不要讓指針動
    grandmaQuestionActive = false;
    currentSmileCount = 0;
    canPress = false;                 // 重點：START 前不能按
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

    // A：切換選項
    if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
    {
        InputSimulator.leftDown = false;

        currentQAIndex++;

        if (currentQAIndex > 1)
            currentQAIndex = 0;

        UpdateQASelection();
        PlaySelectSound();
    }

    // D：確認選項
    if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
    {
        InputSimulator.rightDown = false;

        if (currentQAIndex == 0)
            StartCoroutine(ChooseWithEffect(true));
        else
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

    GameObject temp = new GameObject("QA_SelectSound");
    AudioSource audio = temp.AddComponent<AudioSource>();

    audio.clip = selectSound;
    audio.volume = 6f;
    audio.spatialBlend = 0f; // 2D 音效
    audio.Play();

    Destroy(temp, selectSound.length);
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
    // 笑臉圖片打開
    if (playerFaceImage != null && playerSmileSprite != null)
        playerFaceImage.sprite = playerSmileSprite;

    // 花花打開
    if (flowerEffect != null)
        flowerEffect.SetActive(true);

    yield return new WaitForSecondsRealtime(2f);

    // 笑臉變回普通
    if (playerFaceImage != null && playerNormalSprite != null)
        playerFaceImage.sprite = playerNormalSprite;

    // 花花關閉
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



     



}