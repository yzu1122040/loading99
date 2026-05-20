using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class RuleFlow : MonoBehaviour
{
    [Header("規則總面板")]
    public GameObject rulePanel;

    [Header("規則頁面，可依關卡數量調整")]
    public GameObject[] pages;

    [Header("左右按鈕")]
    public GameObject leftHint;
    public GameObject rightHint;

    [Header("中間剩餘時間提示")]
    public GameObject centerRemainingPanel;
    public TextMeshProUGUI centerRemainingSecondsText;

    [Header("中間 START 提示")]
    public GameObject startPanel;
    public TextMeshProUGUI startTitleText;

    [Header("左上角剩餘時間提示")]
    public GameObject topLeftRemainingPanel;
    public TextMeshProUGUI topLeftSecondsText;

    [Header("時間系統")]
    public TimerSystem timerSystem;

    [Header("這一關的開始文字")]
    public string startTitle = "遊戲開始";

    [Header("提示停留時間")]
    public float remainingNoticeTime = 1.5f;
    public float startNoticeTime = 1f;

    [Header("要啟動的小遊戲物件")]
    public MonoBehaviour miniGameBehaviour;

    [Header("自動頁設定")]
    public int manualStartPageIndex = 2; // 第三頁開始手動，因為 index 從 0 開始
    public float firstPageTime = 2f;
    public float secondPageTime = 3f;

    [Header("特殊關卡總物件")]
    public GameObject eventRoot;

    [Header("特殊關卡內部時間")]
    public bool specialTimerRunning = false;
    public float specialRemainingTime = 0f;

    [Header("左上角剩餘時間文字")]
    public TextMeshProUGUI LeftTimeText;

    [Header("箭頭按下縮放效果")]
    public float arrowPressedScale = 0.8f;
    public float arrowAnimTime = 0.08f;

    Coroutine leftArrowCoroutine;
    Coroutine rightArrowCoroutine;

    

    bool autoPlaying = false;

    int currentPage = 0;
    bool isTransitioning = false;

    void Start()
    {
        if (rulePanel != null)
            rulePanel.SetActive(false);

        if (centerRemainingPanel != null)
        centerRemainingPanel.SetActive(false);

         if (startPanel != null)
        startPanel.SetActive(false);

        if (topLeftRemainingPanel != null)
        topLeftRemainingPanel.SetActive(false);

    }

    void UpdateSpecialTimeUI()
{
    int seconds = Mathf.CeilToInt(specialRemainingTime);

    if (centerRemainingSecondsText != null)
        centerRemainingSecondsText.text = seconds + " 秒";

    if (topLeftSecondsText != null)
        topLeftSecondsText.text = seconds + " 秒";
}

    void Update()
{
    // 小遊戲開始後，內部時間才開始扣
    if (specialTimerRunning)
    {
        specialRemainingTime -= Time.unscaledDeltaTime;

        if (specialRemainingTime < 0f)
            specialRemainingTime = 0f;

        UpdateSpecialTimeUI();

        if (specialRemainingTime <= 0f)
        {
            specialTimerRunning = false;

            if (timerSystem != null)
                timerSystem.SetTime(0f);

            if (GameManager.instance != null)
                GameManager.instance.TimeUpCheckResult();
        }
    }

    // 規則翻頁控制
    if (rulePanel == null) return;
    if (!rulePanel.activeSelf) return;
    if (isTransitioning) return;
    if (autoPlaying) return;

    if (currentPage < manualStartPageIndex) return;

    if (Input.GetKeyDown(KeyCode.A))
{
    PlayArrowEffect(leftHint, ref leftArrowCoroutine);
    PrevPage();
}

if (Input.GetKeyDown(KeyCode.D))
{
    PlayArrowEffect(rightHint, ref rightArrowCoroutine);
    NextPage();
}
}

    public void OpenRules()
{
    Debug.Log("【RuleFlow】OpenRules 被呼叫");

    if (eventRoot != null)
        eventRoot.SetActive(true);

    currentPage = 0;
    isTransitioning = false;
    autoPlaying = true;

    if (rulePanel != null)
    {
        rulePanel.SetActive(true);
        rulePanel.transform.SetAsLastSibling();
    }
    else
    {
        Debug.LogWarning("【RuleFlow】rulePanel 沒有拖");
        return;
    }

    ShowPage();

    // 背景跑酷暫停
    Time.timeScale = 0f;

    // 正式倒數也暫停，因為規則期間不扣時間
    if (timerSystem != null)
        timerSystem.StopTimer();

    StartCoroutine(AutoPlayFirstPages());
}

   void ShowPage()
{
    Debug.Log("【RuleFlow】顯示第 " + currentPage + " 頁，共 " + pages.Length + " 頁");

    for (int i = 0; i < pages.Length; i++)
    {
        if (pages[i] != null)
        {
            pages[i].SetActive(i == currentPage);
        }
    }

    // 前兩頁自動播放，不顯示左右提示
    if (currentPage < manualStartPageIndex)
    {
        if (leftHint != null)
            leftHint.SetActive(false);

        if (rightHint != null)
            rightHint.SetActive(false);

        return;
    }

    // 第三頁開始顯示右鍵提示
    if (rightHint != null)
        rightHint.SetActive(true);

    // 如果你不想讓玩家回到前兩頁，左鍵從第四頁才出現
    if (leftHint != null)
        leftHint.SetActive(currentPage > manualStartPageIndex);
}
    void PrevPage()
{
    if (isTransitioning) return;
    if (autoPlaying) return;

    // 不讓玩家回到第 1、2 頁
    if (currentPage <= manualStartPageIndex) return;

    currentPage--;
    ShowPage();
}

    void NextPage()
{
    if (isTransitioning) return;
    if (autoPlaying) return;

    if (currentPage < pages.Length - 1)
    {
        currentPage++;
        ShowPage();
    }
    else
    {
        StartCoroutine(ShowStartNoticeThenStartMiniGame());
    }
}

   IEnumerator ShowStartNoticeThenStartMiniGame()
{
    isTransitioning = true;

    // 關掉規則
    if (rulePanel != null)
        rulePanel.SetActive(false);

    // 先取得正式剩餘時間，但還不開始扣
    if (timerSystem != null)
        specialRemainingTime = timerSystem.GetCurrentTimeInt();

    // 第一段：中間顯示「剩餘時間：圖片 + 秒數」
    if (centerRemainingPanel != null)
    {
        centerRemainingPanel.SetActive(true);
        centerRemainingPanel.transform.SetAsLastSibling();
    }

    UpdateSpecialTimeUI();

    yield return new WaitForSecondsRealtime(remainingNoticeTime);

    // 中間剩餘時間消失
    if (centerRemainingPanel != null)
        centerRemainingPanel.SetActive(false);

    // 先顯示奶奶遊戲畫面，但不開始
    ISpecialMiniGamePreview preview = miniGameBehaviour as ISpecialMiniGamePreview;

    if (preview != null)
    {
        preview.ShowMiniGameScreen();
    }
    else
    {
        Debug.LogWarning("miniGameBehaviour 沒有實作 ISpecialMiniGamePreview");
    }

    // 左上角顯示「圖片 + 秒數」
    if (topLeftRemainingPanel != null)
    {
        topLeftRemainingPanel.SetActive(true);
        topLeftRemainingPanel.transform.SetAsLastSibling();
    }

    UpdateSpecialTimeUI();

    // 中間顯示 START
    if (startPanel != null)
    {
        startPanel.SetActive(true);
        startPanel.transform.SetAsLastSibling();
    }

    if (startTitleText != null)
        startTitleText.text = startTitle;

    // START 顯示 2 秒，這段不倒數、不動指針
    yield return new WaitForSecondsRealtime(startNoticeTime);

    // START 消失
    if (startPanel != null)
        startPanel.SetActive(false);

    // START 結束後，才開始內部倒數
    specialTimerRunning = true;

    // START 結束後，才正式開始小遊戲
    ISpecialMiniGame miniGame = miniGameBehaviour as ISpecialMiniGame;

    if (miniGame != null)
    {
        miniGame.StartMiniGame();
    }
    else
    {
        Debug.LogWarning("miniGameBehaviour 沒有實作 ISpecialMiniGame");
    }

    
}

public void PauseSpecialTimer()
{
    specialTimerRunning = false;
    UpdateSpecialTimeUI();
}

public void AddSpecialTime(float amount)
{
    specialRemainingTime += amount;

    if (specialRemainingTime < 0f)
        specialRemainingTime = 0f;

    UpdateSpecialTimeUI();
}

public void PauseSpecialTimerAndHideUI()
{
    // 停止特殊關卡內部倒數
    specialTimerRunning = false;

    // 更新最後停住的秒數
    UpdateSpecialTimeUI();

    // 隱藏左上角小遊戲計時器
    if (topLeftRemainingPanel != null)
        topLeftRemainingPanel.SetActive(false);
}

    IEnumerator AutoPlayFirstPages()
{
    // 第 1 頁停 2 秒
    currentPage = 0;
    ShowPage();
    yield return new WaitForSecondsRealtime(firstPageTime);

    // 第 2 頁停 3 秒
    if (pages.Length > 1)
    {
        currentPage = 1;
        ShowPage();
        yield return new WaitForSecondsRealtime(secondPageTime);
    }

    // 跳到第 3 頁，開始手動
    if (pages.Length > manualStartPageIndex)
    {
        currentPage = manualStartPageIndex;
        ShowPage();
    }

    autoPlaying = false;
}

public void FinishSpecialFlow()
{
    specialTimerRunning = false;

    if (timerSystem != null)
    {
        timerSystem.SetTime(specialRemainingTime);
        timerSystem.ResumeTimer();
    }

    UpdateSpecialTimeUI();

    Time.timeScale = 1f;
}

void PlayArrowEffect(GameObject arrowObj, ref Coroutine runningCoroutine)
{
    if (arrowObj == null) return;
    if (!arrowObj.activeInHierarchy) return;

    if (runningCoroutine != null)
        StopCoroutine(runningCoroutine);

    runningCoroutine = StartCoroutine(ArrowScaleEffect(arrowObj.transform));
}

IEnumerator ArrowScaleEffect(Transform arrow)
{
    Vector3 originalScale = arrow.localScale;
    Vector3 pressedScale = originalScale * arrowPressedScale;

    float timer = 0f;

    while (timer < arrowAnimTime)
    {
        timer += Time.unscaledDeltaTime;
        float t = timer / arrowAnimTime;
        arrow.localScale = Vector3.Lerp(originalScale, pressedScale, t);
        yield return null;
    }

    arrow.localScale = pressedScale;

    timer = 0f;

    while (timer < arrowAnimTime)
    {
        timer += Time.unscaledDeltaTime;
        float t = timer / arrowAnimTime;
        arrow.localScale = Vector3.Lerp(pressedScale, originalScale, t);
        yield return null;
    }

    arrow.localScale = originalScale;
}
}