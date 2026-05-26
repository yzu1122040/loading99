using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    public static GameManager2 instance;

    [Header("系統")]
    public EliteSystem2 eliteSystem;
    public StressSystem2 stressSystem;
    public TimerSystem2 timerSystem;
    public QuestionSystem2 questionSystem;

    [Header("遊戲控制")]
    public float globalMoveSpeed = 9f;
    public bool gameEnded = false;

    void Awake()
    {
        Time.timeScale = 1f;

        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 1f;
        gameEnded = false;
    }

    public void TimeUpCheckResult()
    {
        if (gameEnded) return;

        FinalResult();
    }

    public void FinalResult()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
            timerSystem.StopTimer();

        Time.timeScale = 0f;
    }

    public void FailGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
            timerSystem.StopTimer();

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        gameEnded = false;
        Time.timeScale = 1f;
    }
}