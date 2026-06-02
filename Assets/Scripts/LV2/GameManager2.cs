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

    [Header("第二關統計")]
    public bool startStatsOnStart = true;

    [Header("成功條件")]
    public bool autoCheckSuccess = true;

    [Tooltip("經驗值 / 菁英值達到多少才算成功")]
    public int successEliteValue = 300;

    [Tooltip("NPC 需要完成幾關才算成功，三個都要完成就填 3")]
    public int successNpcClearCount = 3;

    [Header("結局控制物件")]
    [Tooltip("把 Hierarchy 裡的 EndingController 物件拖進來")]
    public GameObject endingControllerObject;

    [Header("除錯")]
    public bool showSuccessCheckLog = true;

    private bool statsStarted = false;
    private bool statsEnded = false;
    private float logTimer = 0f;

    void Awake()
    {
        Time.timeScale = 1f;

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        gameEnded = false;

        if (startStatsOnStart)
        {
            StartLevel2Stats();
        }
    }

    void Update()
    {
        if (gameEnded) return;

        if (autoCheckSuccess)
        {
            CheckSuccessCondition();
        }
    }

    void CheckSuccessCondition()
    {
        if (eliteSystem == null)
        {
            Debug.LogWarning("【GameManager2】EliteSystem 沒有拖，所以無法判斷成功條件");
            return;
        }

        Level2StatsManager stats = GetStatsManager();

        if (stats == null)
        {
            Debug.LogWarning("【GameManager2】找不到 Level2StatsManager，所以無法判斷 NPC 通關數");
            return;
        }

        int currentElite = eliteSystem.eliteValue;
        int currentNpcClearCount = stats.npcClearCount;

        if (showSuccessCheckLog)
        {
            logTimer += Time.unscaledDeltaTime;

            if (logTimer >= 1f)
            {
                logTimer = 0f;

                Debug.Log("【成功條件檢查】經驗值 "
                    + currentElite + " / " + successEliteValue
                    + "，NPC "
                    + currentNpcClearCount + " / " + successNpcClearCount);
            }
        }

        if (currentElite >= successEliteValue &&
            currentNpcClearCount >= successNpcClearCount)
        {
            Debug.Log("【GameManager2】成功條件達成，準備進入成功 UI");

            FinalResult();
        }
    }

    Level2StatsManager GetStatsManager()
    {
        if (Level2StatsManager.instance != null)
        {
            return Level2StatsManager.instance;
        }

        Level2StatsManager stats = FindObjectOfType<Level2StatsManager>();

        if (stats != null)
        {
            Level2StatsManager.instance = stats;
        }

        return stats;
    }

    public void StartLevel2Stats()
    {
        if (statsStarted) return;

        statsStarted = true;
        statsEnded = false;

        Level2StatsManager stats = GetStatsManager();

        if (stats != null)
        {
            stats.StartLevel2Stats();
            Debug.Log("【GameManager2】已開始第二關統計");
        }
        else
        {
            Debug.LogWarning("【GameManager2】場景中找不到 Level2StatsManager，無法開始統計");
        }
    }

    public void EndLevel2Stats()
    {
        if (statsEnded) return;

        statsEnded = true;

        Level2StatsManager stats = GetStatsManager();

        if (stats != null)
        {
            stats.EndLevel2Stats();
            Debug.Log("【GameManager2】已結束第二關統計");
        }
        else
        {
            Debug.LogWarning("【GameManager2】場景中找不到 Level2StatsManager，無法結束統計");
        }
    }

    public void TimeUpCheckResult()
    {
        if (gameEnded) return;

        Debug.Log("【GameManager2】時間到，進入失敗流程");

        FailGame();
    }

    public void FinalResult()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
        {
            timerSystem.StopTimer();
        }

        EndLevel2Stats();

        Time.timeScale = 0f;

        Debug.Log("【GameManager2】成功：遊戲停止，顯示成功 UI");

        CallEndingController("ShowIdolEnding");
    }

    public void FailGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
        {
            timerSystem.StopTimer();
        }

        EndLevel2Stats();

        Time.timeScale = 0f;

        Debug.Log("【GameManager2】失敗：遊戲停止，直接播放失敗影片");

        CallEndingController("ShowFailEnding");
    }

   void CallEndingController(string methodName)
{
    GameObject target = endingControllerObject;

    if (target == null)
    {
        target = GameObject.Find("EndingController");
    }

    if (target == null)
    {
        Debug.LogWarning("【GameManager2】找不到 EndingController 物件，無法呼叫：" + methodName);
        return;
    }

    EndingController controller = target.GetComponent<EndingController>();

    if (controller == null)
    {
        Debug.LogWarning("【GameManager2】找到物件：" + target.name + "，但上面沒有 EndingController.cs 腳本");
        return;
    }

    Debug.Log("【GameManager2】真的找到 EndingController 腳本，準備呼叫：" + methodName);

    if (methodName == "ShowIdolEnding")
    {
        controller.ShowIdolEnding();
    }
    else if (methodName == "ShowFailEnding")
    {
        controller.ShowFailEnding();
    }
    else
    {
        Debug.LogWarning("【GameManager2】未知的 EndingController 方法：" + methodName);
    }
}

    public void ResumeGame()
    {
        gameEnded = false;
        Time.timeScale = 1f;
    }

    public void ForceClearObstacles()
    {
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

        foreach (GameObject obstacle in obstacles)
        {
            if (obstacle != null)
            {
                Destroy(obstacle);
            }
        }

        Debug.Log("【GameManager2】已強制清除所有 Obstacle");
    }
}