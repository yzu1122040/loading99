using UnityEngine;
using TMPro;

public class TimerSystem : MonoBehaviour
{
    [Header("時間設定")]
    public float totalTime = 120f;
    public float currentTime;
    public float elapsedTime = 0f;

    [Header("UI")]
    public TextMeshProUGUI timerText;

    public bool timeIsRunning = true;

    void Start()
    {
        if (totalTime <= 0f)
        {
            totalTime = 120f;
        }

        currentTime = totalTime;
        elapsedTime = 0f;
        timeIsRunning = true;

        UpdateTimerUI();
    }

    void Update()
    {
        if (!timeIsRunning) return;
        if (GameManager.instance != null && GameManager.instance.gameEnded) return;

       currentTime -= Time.unscaledDeltaTime;
       elapsedTime += Time.unscaledDeltaTime;
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerUI();

            timeIsRunning = false;

            if (GameManager.instance != null)
            {
                GameManager.instance.TimeUpCheckResult();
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