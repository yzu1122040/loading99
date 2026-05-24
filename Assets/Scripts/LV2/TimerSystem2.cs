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
public float bounceScale = 1.25f;
public float bounceTime = 1f;

Vector3 originalTimeScale;
Coroutine timeBounceCoroutine;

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

        UpdateTimerUI();
    }

    void Update()
    {
        if (!timeIsRunning) return;
        if (GameManager2.instance != null && GameManager2.instance.gameEnded) return;

       currentTime -= Time.unscaledDeltaTime;
       elapsedTime += Time.unscaledDeltaTime;
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerUI();

            timeIsRunning = false;

            if (GameManager2.instance != null)
            {
                GameManager2.instance.TimeUpCheckResult();
            }

            return;
        }

        UpdateTimerUI();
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
    if (currentTime > 0f)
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

    UpdateTimerUI();
}
}