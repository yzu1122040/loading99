using UnityEngine;
using TMPro;
using System.Collections;

public class TimerSystem2 : MonoBehaviour
{
    [Header("時間設定")]
    public float totalTime = 120f;
    public float currentTime;
    public float elapsedTime = 0f;

    [Header("UI")]
    public TextMeshProUGUI timerText;

    public bool timeIsRunning = true;

    [Header("加時間跳動效果")]
    public RectTransform timeUI;
    public float bounceScale = 2.5f;
    public float bounceTime = 1f;

    [Header("時間到失敗結局")]
    [Tooltip("拖 EndingController 物件進來；如果不拖，會自動找場上叫 EndingController 的物件")]
    public GameObject endingControllerObject;

    Vector3 originalTimeScale;
    Coroutine timeBounceCoroutine;

    private bool timeUpTriggered = false;

    void Start()
    {
        if (totalTime <= 0f)
        {
            totalTime = 120f;
        }

        if (timeUI != null)
        {
            originalTimeScale = timeUI.localScale;
        }

        currentTime = totalTime;
        elapsedTime = 0f;
        timeIsRunning = true;
        timeUpTriggered = false;

        UpdateTimerUI();
    }

    void Update()
    {
        if (!timeIsRunning) return;

        if (GameManager2.instance != null && GameManager2.instance.gameEnded)
        {
            return;
        }

        currentTime -= Time.unscaledDeltaTime;
        elapsedTime += Time.unscaledDeltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerUI();

            timeIsRunning = false;

            TriggerTimeUpFailEnding();

            return;
        }

        UpdateTimerUI();
    }

    void TriggerTimeUpFailEnding()
    {
        if (timeUpTriggered) return;

        timeUpTriggered = true;

        Debug.Log("【TimerSystem2】時間歸零，準備進入失敗結局");

        // 先通知 GameManager2，讓它結束統計、停止遊戲
        if (GameManager2.instance != null)
        {
            GameManager2.instance.TimeUpCheckResult();
        }
        else
        {
            Debug.LogWarning("【TimerSystem2】找不到 GameManager2.instance，改由 TimerSystem2 直接呼叫失敗結局");
        }

        // 保險：直接呼叫 EndingController 的 ShowFailEnding()
        // 不直接寫 EndingController.instance，是為了避免你前面遇到的 instance / class 錯誤
        CallFailEndingDirectly();
    }

    void CallFailEndingDirectly()
{
    GameObject target = endingControllerObject;

    if (target == null)
    {
        target = GameObject.Find("EndingController");
    }

    if (target == null)
    {
        Debug.LogWarning("【TimerSystem2】找不到名叫 EndingController 的物件，無法播放失敗影片");
        return;
    }

    EndingController controller = target.GetComponent<EndingController>();

    if (controller == null)
    {
        Debug.LogWarning("【TimerSystem2】找到 EndingController 物件，但上面沒有掛 EndingController.cs 腳本");
        return;
    }

    Debug.Log("【TimerSystem2】真的找到 EndingController 腳本，準備執行 ShowFailEnding()");

    controller.ShowFailEnding();
}

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(currentTime);
            timerText.text = seconds.ToString();
        }
    }

    public void AddTime(float amount)
    {
        currentTime += amount;

        if (currentTime < 0)
            currentTime = 0;

        UpdateTimerUI();

        // 只有加時間才跳動
        if (amount > 0)
        {
            PlayTimeBounce();
        }

        // 如果被加回時間，允許之後重新倒數
        if (currentTime > 0f && !timeUpTriggered)
        {
            timeIsRunning = true;
        }
    }

    void PlayTimeBounce()
    {
        if (timeUI == null) return;

        if (timeBounceCoroutine != null)
        {
            StopCoroutine(timeBounceCoroutine);
        }

        timeBounceCoroutine = StartCoroutine(TimeBounceRoutine());
    }

    IEnumerator TimeBounceRoutine()
    {
        timeUI.localScale = originalTimeScale * bounceScale;

        yield return new WaitForSecondsRealtime(bounceTime);

        timeUI.localScale = originalTimeScale;

        timeBounceCoroutine = null;
    }

    public void StopTimer()
    {
        timeIsRunning = false;
    }

    public void ResumeTimer()
    {
        if (currentTime > 0f && !timeUpTriggered)
        {
            timeIsRunning = true;
        }
    }

    public int GetCurrentTimeInt()
    {
        return Mathf.CeilToInt(currentTime);
    }

    public void SetTime(float value)
    {
        currentTime = value;

        if (currentTime < 0f)
            currentTime = 0f;

        if (currentTime > 0f)
        {
            timeUpTriggered = false;
        }

        UpdateTimerUI();
    }
}