using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("遊戲控制")]
    public float globalMoveSpeed = 20f;
    public bool gameEnded = false;

    [Header("情境題控制")]
    public bool questionChanceOnField = false;
    public float lastChanceQEndTime = -999f;
    public bool firstChanceQSpawned = false;
    public int currentChanceQLane = -1;
    public float blockedZ = -999f;

    [Header("通關條件")]
    public int needQuestionCount = 5;

    [Header("已完成題數")]
    public int answeredQuestionCount = 0;

    [Header("性別分數")]
    public int malePoint = 0;
    public int femalePoint = 0;

    [Header("家庭分數")]
    public int moneyPoint = 0;
    public int elitePoint = 0;
    public int lovePoint = 0;

    [Header("身份卡結果")]
    public string finalName;
    public string finalGender;
    public string finalFamily;
    public int finalFamilyType;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
       ResetGameData();
    }

    public void ResetGameData()
    {
        Time.timeScale = 1f;

        gameEnded = false;

        answeredQuestionCount = 0;

        malePoint = 0;
        femalePoint = 0;

        moneyPoint = 0;
        elitePoint = 0;
        lovePoint = 0;

        finalName = "";
        finalGender = "";
        finalFamily = "";

        questionChanceOnField = false;
        firstChanceQSpawned = false;
        currentChanceQLane = -1;
        blockedZ = -999f;
    }

    public void TryPassGame()
    {
        // 保留避免其他腳本報錯
    }

    public void ClearAllChanceQ()
    {
        questionChanceOnField = false;
        currentChanceQLane = -1;
        blockedZ = -999f;
        lastChanceQEndTime = Time.time;
    }

    public void EndGame()
    {
        gameEnded = true;
        Time.timeScale = 0f;

        Debug.Log("遊戲結束");
    }

    public void ResumeGame()
    {
        gameEnded = false;
        Time.timeScale = 1f;

        Debug.Log("遊戲恢復");
    }

    public void SetFinalFamily(string family)
{
    finalFamily = family;

    if (family == "嚴格菁英家庭")
    {
        finalFamilyType = 1;
    }
    else if (family == "豪門世家")
    {
        finalFamilyType = 2;
    }
    else if (family == "愛的普通家庭")
    {
        finalFamilyType = 3;
    }
    else
    {
        Debug.LogWarning("未知家庭：" + family + "，預設為菁英家庭");
        finalFamilyType = 1;
    }

    Debug.Log("最終家庭：" + finalFamily + "，家庭類型數字：" + finalFamilyType);
}

    
}