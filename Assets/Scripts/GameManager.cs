using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("系統")]
    public EliteSystem eliteSystem;
    public StressSystem stressSystem;
    public TimerSystem timerSystem;
    public QuestionSystem questionSystem;

    [Header("結果UI")]
    public ResultUI resultUI;

    [Header("成功UI")]
    public GameObject successPanel;
    public float successShowTime = 2f;

    [Header("第二關UI")]
    public GameObject level2StartPanel;
    public float identityCardShowTime = 3f;

    [Header("失敗UI")]
    public GameObject failPanel;

    [Header("遊戲控制")]
    public float globalMoveSpeed = 20f;
    public bool gameEnded = false;

    [Header("通關條件")]
    public int needQuestionCount = 4;
    public int needEliteValue = 150;

    [Header("失敗條件")]
    public int maxStressToFail = 200;

    [Header("情境題控制")]
    public bool questionChanceOnField = false;
    public float lastChanceQEndTime = -999f;
    public bool firstChanceQSpawned = false;
    public int currentChanceQLane = -1;
    public float blockedZ = -999f;

    [Header("進度")]
    public int answeredQuestionCount = 0;

    [Header("姓名")]
    public string finalName;

    [Header("性別數值")]
    public int malePoint = 0;
    public int femalePoint = 0;
    public string finalGender;

    [Header("家庭背景數值")]
    public int loveFamilyPoint = 0;
    public int eliteFamilyPoint = 0;
    public int richFamilyPoint = 0;
    public string finalFamily;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (failPanel != null)
            failPanel.SetActive(false);

        if (successPanel != null)
            successPanel.SetActive(false);

        if (level2StartPanel != null)
            level2StartPanel.SetActive(false);
    }

    public bool CheckPassCondition()
    {
        bool questionEnough = answeredQuestionCount >= needQuestionCount;
        bool eliteEnough = eliteSystem != null && eliteSystem.eliteValue >= needEliteValue;

        return questionEnough && eliteEnough;
    }

    public void TryPassGame()
    {
        if (gameEnded) return;

        if (CheckPassCondition())
            FinalResult();
    }

    public void CheckStressFail(float currentStress)
    {
        if (gameEnded) return;

        if (currentStress >= maxStressToFail)
            FailGame();
    }

    public void TimeUpCheckResult()
    {
        if (gameEnded) return;

        if (CheckPassCondition())
            FinalResult();
        else
            FailGame();
    }

    public void FinalResult()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
            timerSystem.StopTimer();
        Debug.Log("【GameManager】把 timeScale 設成 0");
        Time.timeScale = 0f;

        StartCoroutine(ShowSuccessThenResult());
    }

    IEnumerator ShowSuccessThenResult()
    {
        if (successPanel != null)
            successPanel.SetActive(true);

        yield return new WaitForSecondsRealtime(successShowTime);

        if (successPanel != null)
            successPanel.SetActive(false);

        DecideName();
        DecideGender();
        DecideFamily();

        if (resultUI != null)
            resultUI.ShowResult();

        yield return new WaitForSecondsRealtime(identityCardShowTime);

        if (resultUI != null && resultUI.resultPanel != null)
            resultUI.resultPanel.SetActive(false);

        if (level2StartPanel != null)
            level2StartPanel.SetActive(true);
    }

    public void FailGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
            timerSystem.StopTimer();
        Debug.Log("【GameManager】把 timeScale 設成 0");
        Time.timeScale = 0f;

        if (failPanel != null)
            failPanel.SetActive(true);
    }

    public void ClearAllChanceQ()
    {
        Item[] allItems = FindObjectsOfType<Item>();

        foreach (Item item in allItems)
        {
            if (item != null && item.itemType == Item.ItemType.ChanceQ)
                Destroy(item.gameObject);
        }

        questionChanceOnField = false;
    }

    public void DecideName()
    {
        string[] names =
        {
            "陳星予", "許未白", "張向野", "黃知夏", "吳予安",
            "周一澄", "蔡青言", "何以川", "葉知野", "沈向晨",
            "高予行", "梁一禾", "蘇青予", "程未央"
        };

        finalName = names[Random.Range(0, names.Length)];
    }

    public void DecideGender()
    {
        finalGender = (malePoint > femalePoint) ? "男性" : "女性";
    }

    public void DecideFamily()
    {
        int maxPoint = Mathf.Max(loveFamilyPoint, eliteFamilyPoint, richFamilyPoint);

        if (richFamilyPoint == maxPoint)
            finalFamily = "資本導向型家庭";
        else if (eliteFamilyPoint == maxPoint)
            finalFamily = "成就驅動型家庭";
        else
            finalFamily = "情感支持型家庭";
    }
}