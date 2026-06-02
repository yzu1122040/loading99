using UnityEngine;

public class Level2StatsManager : MonoBehaviour
{
    public static Level2StatsManager instance;

    [Header("第二關時間統計")]
    public float levelStartTime;
    public float levelEndTime;
    public float totalUsedTime;

    [Header("經歷值 / 菁英值統計")]
    public int startEliteValue;
    public int endEliteValue;
    public int totalEliteGained;
    public int totalEliteLost;
    public int netEliteChange;

    [Header("NPC 通關統計")]
    public bool grandmaCleared;
    public bool promoCleared;
    public bool grandpaCleared;

    public int npcClearCount;

    private bool isTracking = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;

            // 如果偶像結局是換場景，這行可以保留
            // 如果偶像結局是同場景 Panel，這行也不會影響
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartLevel2Stats()
    {
        isTracking = true;

        levelStartTime = Time.time;
        levelEndTime = 0f;
        totalUsedTime = 0f;

        totalEliteGained = 0;
        totalEliteLost = 0;
        netEliteChange = 0;

        grandmaCleared = false;
        promoCleared = false;
        grandpaCleared = false;
        npcClearCount = 0;

        startEliteValue = GetCurrentEliteValue();
        endEliteValue = startEliteValue;

        Debug.Log("【第二關統計】開始統計，開始菁英值：" + startEliteValue);
    }

    public void EndLevel2Stats()
    {
        if (!isTracking) return;

        isTracking = false;

        levelEndTime = Time.time;
        totalUsedTime = levelEndTime - levelStartTime;

        endEliteValue = GetCurrentEliteValue();
        netEliteChange = endEliteValue - startEliteValue;

        RefreshNPCClearCount();

        Debug.Log("========== 第二關統計結果 ==========");
        Debug.Log("花費時間：" + totalUsedTime.ToString("F1") + " 秒");
        Debug.Log("開始菁英值：" + startEliteValue);
        Debug.Log("結束菁英值：" + endEliteValue);
        Debug.Log("總增加菁英值：" + totalEliteGained);
        Debug.Log("總扣除菁英值：" + totalEliteLost);
        Debug.Log("淨變化：" + netEliteChange);
        Debug.Log("NPC 成功關數：" + npcClearCount + " / 3");
    }

    int GetCurrentEliteValue()
    {
        if (GameManager2.instance != null &&
            GameManager2.instance.eliteSystem != null)
        {
            return GameManager2.instance.eliteSystem.eliteValue;
        }

        Debug.LogWarning("【第二關統計】找不到 GameManager2 或 eliteSystem，菁英值暫時回傳 0");
        return 0;
    }

    public void AddElite(int amount)
    {
        if (amount <= 0) return;

        totalEliteGained += amount;
        Debug.Log("【第二關統計】增加菁英值：" + amount);
    }

    public void LoseElite(int amount)
    {
        if (amount <= 0) return;

        totalEliteLost += amount;
        Debug.Log("【第二關統計】扣除菁英值：" + amount);
    }

    public void SetNPCCleared(string npcName)
    {
        switch (npcName)
        {
            case "grandma":
                grandmaCleared = true;
                break;

            case "promo":
                promoCleared = true;
                break;

            case "grandpa":
                grandpaCleared = true;
                break;

            default:
                Debug.LogWarning("【第二關統計】未知 NPC 名稱：" + npcName);
                break;
        }

        RefreshNPCClearCount();

        Debug.Log("【第二關統計】NPC 通關：" + npcName + "，目前成功 " + npcClearCount + " / 3");
    }

    void RefreshNPCClearCount()
    {
        npcClearCount = 0;

        if (grandmaCleared) npcClearCount++;
        if (promoCleared) npcClearCount++;
        if (grandpaCleared) npcClearCount++;
    }

    public string GetUsedTimeText()
    {
        int minutes = Mathf.FloorToInt(totalUsedTime / 60f);
        int seconds = Mathf.FloorToInt(totalUsedTime % 60f);

        return minutes + "分" + seconds + "秒";
    }
}