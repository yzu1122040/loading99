using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class RuleFlow : MonoBehaviour
{
    [Header("規則總面板")]
    public GameObject rulePanel;

    [Header("情境背景 Panel")]
    public GameObject backgroundPanel;

    [Header("規則頁面，可依關卡數量調整")]
    public GameObject[] pages;

    [Header("左右按鈕")]
    public GameObject leftHint;
    public GameObject rightHint;

    [Header("中間剩餘時間提示")]
    public GameObject centerRemainingPanel;
    public TextMeshProUGUI centerRemainingSecondsText;
[Header("Start Panel")]
public GameObject startPanel;
public Image startImage;
public TextMeshProUGUI startText;

[Header("Ready / Go 圖片")]
public Sprite readySprite;
public Sprite goSprite;

public float readyTime = 1f;
public float goTime = 0.6f;

    [Header("左上角剩餘時間提示")]
    public GameObject topLeftRemainingPanel;
    public TextMeshProUGUI topLeftSecondsText;

    [Header("時間系統")]
    public TimerSystem2 timerSystem;


    [Header("提示停留時間")]
    public float remainingNoticeTime = 1.5f;
    public float startNoticeTime = 1f;

    [Header("要啟動的小遊戲物件")]
    public MonoBehaviour miniGameBehaviour;

    [Header("自動頁設定")]
    public int manualStartPageIndex = 1; // 第三頁開始手動，因為 index 從 0 開始
    public float firstPageTime = 3f;
    // public float secondPageTime = 3f;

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

    [Header("規則翻頁音效")]
public AudioClip pageSound;
public float pageSoundVolume = 1f;



    [Header("規則後是否先播動畫")]
public bool playPreviewBeforeStart = false;

[Header("動畫停留時間")]
public float previewAnimationTime = 2f;

[Header("START 前要關掉的動畫畫面")]
public GameObject previewPanelToHideBeforeStart;

[Header("START 前要先顯示的遊戲畫面")]
public GameObject gamePanelToShowBeforeStart;

[Header("GO 後縮放效果")]
public float startPanelPopTime = 0.25f;
public float startPanelPopScale = 1.25f;

[Header("特殊：小遊戲自己處理 Story / Ready / Go / Start")]
public bool miniGameHandlesStartFlow = false;

[Header("Ready / Go 圖片大小")]
public Vector2 readyGoImageSize = new Vector2(40f, 30f);
    

    bool autoPlaying = false;

    int currentPage = 0;
bool isTransitioning = false;

float pageInputBlockUntil = 0f;
public float pageInputBlockTime = 0.35f;
    

    void Start()
    {
        if (rulePanel != null)
            rulePanel.SetActive(false);

        if (backgroundPanel != null)
            backgroundPanel.SetActive(false);

        if (centerRemainingPanel != null)
        centerRemainingPanel.SetActive(false);

         if (startPanel != null)
    startPanel.SetActive(false);

if (startImage != null)
    startImage.gameObject.SetActive(false);

if (startText != null)
    startText.gameObject.SetActive(false);

        if (topLeftRemainingPanel != null)
        topLeftRemainingPanel.SetActive(false);

    }

    void UpdateSpecialTimeUI()
{
    int seconds = Mathf.CeilToInt(specialRemainingTime);

    if (centerRemainingSecondsText != null)
        centerRemainingSecondsText.text = seconds .ToString() ;

    if (topLeftSecondsText != null)
        topLeftSecondsText.text = seconds .ToString() ;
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

            if (GameManager2.instance != null)
                GameManager2.instance.TimeUpCheckResult();
        }
    }

    // 規則翻頁控制
    if (rulePanel == null) return;
    if (!rulePanel.activeSelf) return;
    if (isTransitioning) return;
    if (autoPlaying) return;

    if (currentPage < manualStartPageIndex) return;

    if (currentPage < manualStartPageIndex) return;

// 剛切到手動頁時，短暫不要吃 Arduino / 鍵盤殘留輸入
if (Time.unscaledTime < pageInputBlockUntil)
{
    InputSimulator.leftDown = false;
    InputSimulator.rightDown = false;
    return;
}

if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
{
    InputSimulator.leftDown = false;

    PlayArrowEffect(leftHint, ref leftArrowCoroutine);
    PrevPage();

    // 翻頁後也短暫鎖一下，避免 Arduino 一次訊號連跳
    pageInputBlockUntil = Time.unscaledTime + pageInputBlockTime;
}

if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
{
    InputSimulator.rightDown = false;

    PlayArrowEffect(rightHint, ref rightArrowCoroutine);
    NextPage();

    // 翻頁後也短暫鎖一下，避免 Arduino 一次訊號連跳
    pageInputBlockUntil = Time.unscaledTime + pageInputBlockTime;
}

}

    public void OpenRules()
{
    Debug.Log("【RuleFlow】OpenRules 被呼叫");

    if (eventRoot != null)
        eventRoot.SetActive(true);

    L2GrandmaEvent grandmaEvent = FindObjectOfType<L2GrandmaEvent>();
    if (grandmaEvent != null)
    {
        grandmaEvent.PlaySituationBGM();
    }

    currentPage = 0;
    isTransitioning = false;
    autoPlaying = true;
    // 強制第二頁開始手動，避免 Inspector 還殘留 2
    manualStartPageIndex = 1;

    // 情境開始時打開背景 Panel
    if (backgroundPanel != null)
    {
        backgroundPanel.SetActive(true);
    }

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

    Time.timeScale = 0f;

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
    PlayPageSound();
}

   void NextPage()
{
    if (isTransitioning) return;
    if (autoPlaying) return;

    if (currentPage < pages.Length - 1)
    {
        currentPage++;
        ShowPage();
        PlayPageSound();
    }
    else
    {
        PlayPageSound();
        StartCoroutine(ShowStartNoticeThenStartMiniGame());
    }
}



IEnumerator ShowStartNoticeThenStartMiniGame()
{
    isTransitioning = true;

    // 關掉規則面板
    if (rulePanel != null)
        rulePanel.SetActive(false);

    // 先記錄目前主遊戲剩餘時間
    if (timerSystem != null)
        specialRemainingTime = timerSystem.GetCurrentTimeInt();

    UpdateSpecialTimeUI();

    // 先顯示小遊戲預覽 / 小遊戲畫面，但還不開始
    ISpecialMiniGamePreview preview = miniGameBehaviour as ISpecialMiniGamePreview;

    if (preview != null)
{
    preview.ShowMiniGameScreen();
}
else
{
    Debug.LogWarning("miniGameBehaviour 沒有實作 ISpecialMiniGamePreview");
}

if (miniGameHandlesStartFlow)
{
    Debug.Log("【RuleFlow】這關由小遊戲自己處理 Story / Ready / Go / Start");

    isTransitioning = false;
    yield break;
}
    // 如果這關有預覽動畫，先等動畫
    if (playPreviewBeforeStart)
    {
        Debug.Log("【RuleFlow】等待動畫播放 " + previewAnimationTime);
        yield return new WaitForSecondsRealtime(previewAnimationTime);
    }

    // 動畫播完後，先關掉動畫畫面
    if (previewPanelToHideBeforeStart != null)
    {
        previewPanelToHideBeforeStart.SetActive(false);
    }

    // 顯示小遊戲畫面
    if (gamePanelToShowBeforeStart != null)
    {
        gamePanelToShowBeforeStart.SetActive(true);
        gamePanelToShowBeforeStart.transform.SetAsLastSibling();
    }

    // 打開 Ready / Go Panel
if (startPanel != null)
{
    startPanel.SetActive(true);
    startPanel.transform.SetAsLastSibling();
    startPanel.transform.localScale = Vector3.one;
}

// READY 圖
if (startImage != null)
{
    startImage.gameObject.SetActive(true);
    startImage.sprite = readySprite;

    RectTransform imgRt = startImage.GetComponent<RectTransform>();
    if (imgRt != null)
        imgRt.sizeDelta = readyGoImageSize;
}

if (startText != null)
    startText.gameObject.SetActive(false);

yield return new WaitForSecondsRealtime(readyTime);

// GO 圖
if (startImage != null)
{
    startImage.sprite = goSprite;

    RectTransform imgRt = startImage.GetComponent<RectTransform>();
    if (imgRt != null)
        imgRt.sizeDelta = readyGoImageSize;
}

yield return new WaitForSecondsRealtime(goTime);

// GO 完後縮放一下
if (startPanel != null)
{
    yield return StartCoroutine(PopStartPanel());
    startPanel.SetActive(false);
}

if (startImage != null)
    startImage.gameObject.SetActive(false);

if (startText != null)
    startText.gameObject.SetActive(false);

    // 顯示左上角特殊倒數
    if (topLeftRemainingPanel != null)
    {
        topLeftRemainingPanel.SetActive(true);
        topLeftRemainingPanel.transform.SetAsLastSibling();
    }

    UpdateSpecialTimeUI();

    // GO 結束後才開始特殊關卡倒數
    specialTimerRunning = true;

    // GO 結束後才正式開始小遊戲
    ISpecialMiniGame miniGame = miniGameBehaviour as ISpecialMiniGame;

    if (miniGame != null)
    {
        miniGame.StartMiniGame();
    }
    else
    {
        Debug.LogWarning("miniGameBehaviour 沒有實作 ISpecialMiniGame");
    }

    isTransitioning = false;
}

IEnumerator PopStartPanel()
{
    if (startPanel == null) yield break;

    RectTransform rect = startPanel.GetComponent<RectTransform>();

    if (rect == null) yield break;

    Vector3 originalScale = Vector3.one;
    Vector3 targetScale = Vector3.one * startPanelPopScale;

    float timer = 0f;
    float halfTime = startPanelPopTime / 2f;

    // 放大
    while (timer < halfTime)
    {
        timer += Time.unscaledDeltaTime;
        float t = timer / halfTime;

        rect.localScale = Vector3.Lerp(originalScale, targetScale, t);

        yield return null;
    }

    // 縮回原本大小
    timer = 0f;

    while (timer < halfTime)
    {
        timer += Time.unscaledDeltaTime;
        float t = timer / halfTime;

        rect.localScale = Vector3.Lerp(targetScale, originalScale, t);

        yield return null;
    }

    rect.localScale = originalScale;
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
    // 第 1 頁停 3 秒
    currentPage = 0;
    ShowPage();

    yield return new WaitForSecondsRealtime(firstPageTime);

    // 跳到第 2 頁，開始手動
if (pages.Length > manualStartPageIndex)
{
    currentPage = manualStartPageIndex;
    ShowPage();
}

// Panel2 剛出現時，先擋掉殘留輸入
InputSimulator.leftDown = false;
InputSimulator.rightDown = false;
pageInputBlockUntil = Time.unscaledTime + pageInputBlockTime;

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

    if (topLeftRemainingPanel != null)
        topLeftRemainingPanel.SetActive(false);

    if (backgroundPanel != null)
        backgroundPanel.SetActive(false);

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

public float GetSpecialTime()
{
    return specialRemainingTime;
}

public void CloseSpecialUIOnly()
{
    if (topLeftRemainingPanel != null)
        topLeftRemainingPanel.SetActive(false);

    if (backgroundPanel != null)
        backgroundPanel.SetActive(false);
}

void PlayPageSound()
{
    if (pageSound == null) return;

    GameObject temp = new GameObject("Rule_PageSound");
    AudioSource audio = temp.AddComponent<AudioSource>();

    audio.clip = pageSound;
    audio.volume = pageSoundVolume;
    audio.spatialBlend = 0f; // 2D 音效
    audio.Play();

    Destroy(temp, pageSound.length);
}


}