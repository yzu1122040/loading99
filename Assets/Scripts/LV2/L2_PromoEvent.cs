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
    public float normalOpenShowTime = 0.4f; // 前三題退開圖停多久
    public float finalOpenShowTime = 1.2f;  // 最後一題退開圖停多久

    public Color normalColor = Color.white;
    public Color correctColor = Color.yellow;
    public Color wrongColor = Color.red;

    [Header("成功效果")]
    public GameObject successText;
    public AudioClip footstepSound;

    [Header("觸發設定")]
    public int triggerEliteValue = 800;

    [Header("QA 選項")]
    public Image leftOptionImage;
    public Image rightOptionImage;
    public Color optionNormalColor = Color.white;
    public Color optionSelectedColor = Color.yellow;
    public AudioClip selectSound;

    [Header("指令題目設定")]
public int totalQuestionCount = 4;     // 總共 4 題
public int commandCountPerQuestion = 6; // 每題 6 個方向

[Header("題數顯示")]
public TextMeshProUGUI progressText;



bool[] currentSequence;
int currentQuestionIndex = 0;
int currentIndex = 0;
bool eventTriggered = false;
bool promoGameActive = false;
bool promoQuestionActive = false;
bool isChoosing = false;
bool eventFinished = false;

    [Header("獎勵提示 UI")]
public GameObject rewardPopup;
public Image rewardIcon;
public TextMeshProUGUI rewardText;

[Header("獎勵圖示")]
public Sprite eliteSprite;
public Sprite timeSprite;

[Header("獎勵提示時間")]
public float popupShowTime = 1.2f;

[Header("特殊關卡規則流程")]
public RuleFlow promoRuleFlow;

    [Header("Reward Popup 第二排")]
    public Image rewardIcon2;
    public TextMeshProUGUI rewardText2;


   

    // true = 左 A，false = 右 D
   
    Vector3 promoImageOriginalScale;
    Vector2 promoImageOriginalPos;
    Color rewardText2OriginalColor;
    bool hasSavedRewardText2Color = false;
    int currentQAIndex = 0; // 0 = 左邊，1 = 右邊

    void Start()
    {
        Debug.Log("路邊宣傳事件被觸發，timeScale 設為 0");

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

        if (rewardIcon2 != null)
        {
            rewardIcon2.gameObject.SetActive(false);
        }

        if (rewardText2 != null)
        {
            rewardText2.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        CheckTriggerPromoEvent();

        if (promoGameActive)
        {
            CheckCommandInput();
        }

        if (promoQuestionActive)
        {
            CheckQuestionInput();
        }
    }

  void CheckTriggerPromoEvent()
{
    if (eventTriggered) return;
    if (eventFinished) return;
    if (promoGameActive) return;
    if (promoQuestionActive) return;
    if (GameManager2.instance == null) return;
    if (GameManager2.instance.eliteSystem == null) return;

    if (GameManager2.instance.eliteSystem.eliteValue >= triggerEliteValue)
    {
        Debug.Log("【promo】菁英值達標，呼叫 RuleFlow 規則流程");

        eventTriggered = true;

        if (promoRuleFlow != null)
        {
            promoRuleFlow.OpenRules();
        }
        else
        {
            Debug.LogError("【promo】promoRuleFlow 沒有拖！");
        }
    }
}

   public void StartMiniGame()
{
    Debug.Log("【promo】StartMiniGame 被呼叫");

    Time.timeScale = 0f;

    promoGameActive = true;
    promoQuestionActive = false;
    isChoosing = false;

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

    void UpdateProgressText()
{
    if (progressText != null)
    {
        progressText.text = (currentQuestionIndex + 1) + " / " + totalQuestionCount;
    }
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

        // 這一題完成
        if (currentIndex >= currentSequence.Length)
        {
            currentQuestionIndex++;

            // 四題都完成
            if (currentQuestionIndex >= totalQuestionCount)
            {
                promoGameActive = false;
                StartCoroutine(PlayFinalSuccessEffect());
            }
            else
            {
                // 前三題完成：先顯示人群退開，再換下一題
                StartCoroutine(ShowOpenThenNextQuestion());
            }
        }
    }
    else
    {
        if (currentIndex < arrowImages.Length && arrowImages[currentIndex] != null)
            arrowImages[currentIndex].color = wrongColor;

        StartCoroutine(ResetCommandAfterWrong());
    }
}
IEnumerator ShowOpenThenNextQuestion()
{
    // 答對一題後，先換成人群退開圖
    if (promoImage != null && openSprite != null)
        promoImage.sprite = openSprite;

    yield return new WaitForSecondsRealtime(normalOpenShowTime);

    // 回到人群擋住圖，準備下一題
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
    // 最後一題完成：換成人群退開圖
    if (promoImage != null && openSprite != null)
        promoImage.sprite = openSprite;

    PlaySoundForSeconds(footstepSound, 1f);

    if (successText != null)
        successText.SetActive(true);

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

    // 最後一張人群退開圖停久一點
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

    currentQAIndex = 0;
    UpdateQASelection();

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

    // A：切換選項
    if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
    {
        InputSimulator.leftDown = false;

        currentQAIndex++;

        if (currentQAIndex > 1)
            currentQAIndex = 0;

        UpdateQASelection();
        PlaySoundForSeconds(selectSound, 0.2f);
    }

    // D：確認選項
    if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
    {
        InputSimulator.rightDown = false;

        if (currentQAIndex == 0)
            StartCoroutine(ChooseWithColor(true));
        else
            StartCoroutine(ChooseWithColor(false));
    }
}


    IEnumerator ChooseWithColor(bool chooseLeft)
    {
        isChoosing = true;
        promoQuestionActive = false;

        ResetOptionColor();
        PlaySoundForSeconds(selectSound, 0.5f);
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
        if (GameManager2.instance.eliteSystem != null)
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

    void PlaySoundForSeconds(AudioClip clip, float seconds)
{
    if (clip == null) return;

    GameObject temp = new GameObject("TempSound");
    AudioSource audio = temp.AddComponent<AudioSource>();

    audio.clip = clip;
    audio.volume = 0.8f;
    audio.spatialBlend = 0f; // 2D音效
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

void GenerateRandomSequence()
{
    currentSequence = new bool[commandCountPerQuestion];

    for (int i = 0; i < currentSequence.Length; i++)
    {
        // true = 左 A
        // false = 右 D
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


IEnumerator ShowRewardThenResume(string rewardMessage, Sprite icon)
{
    Debug.Log("【promo】ShowRewardThenResume：一般獎勵顯示");

    promoQuestionActive = false;

    if (promoQuestionPanel != null)
        promoQuestionPanel.SetActive(false);

    // 一般獎勵只顯示第一排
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

    if (rewardPopup != null)
    {
        rewardPopup.SetActive(true);
        rewardPopup.transform.SetAsLastSibling();
    }

    // 第一排：改成顯示「時間圖片 + 目前剩餘遊戲時間」
    if (rewardIcon != null)
    {
        rewardIcon.gameObject.SetActive(true);
        rewardIcon.enabled = true;
        rewardIcon.sprite = timeSprite;
    }

    if (rewardText != null)
    {
        rewardText.gameObject.SetActive(true);
        rewardText.text =  Mathf.CeilToInt(currentGameTime) .ToString();
    }

    // 第二排：不顯示圖片，只顯示「+獎勵時間」
    if (rewardIcon2 != null)
    {
        rewardIcon2.gameObject.SetActive(true);
        rewardIcon2.enabled = false;
    }

    if (rewardText2 != null)
    {
    // 先記住原本顏色
    if (!hasSavedRewardText2Color)
    {
        rewardText2OriginalColor = rewardText2.color;
        hasSavedRewardText2Color = true;
    }

    rewardText2.gameObject.SetActive(true);
    rewardText2.text = "+ " + Mathf.CeilToInt(rewardTime).ToString();

    // 額外獎勵數值變金色 #FFD50D
    rewardText2.color = new Color32(255, 202, 0, 255);
    }

    yield return new WaitForSecondsRealtime(popupShowTime);

    if (rewardPopup != null)
    rewardPopup.SetActive(false);

if (promoRuleFlow != null)
{
    promoRuleFlow.AddSpecialTime(rewardTime);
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

if (rewardIcon2 != null)
    rewardIcon2.enabled = true;

if (rewardText2 != null)
    rewardText2.gameObject.SetActive(false);

isChoosing = false;
eventFinished = true;
}

public void ShowMiniGameScreen()
{
    Debug.Log("【promo】先顯示路邊宣傳小遊戲畫面，但還不開始");

    Time.timeScale = 0f;

    // START 前先不要讓玩家操作
    promoGameActive = false;
    promoQuestionActive = false;
    isChoosing = false;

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







}