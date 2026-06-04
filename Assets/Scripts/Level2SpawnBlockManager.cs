using UnityEngine;

public class Level2SpawnBlockManager : MonoBehaviour
{
    public static Level2SpawnBlockManager instance;

    [Header("同一時間只允許一個 NPC 在畫面上")]
    public bool npcOnScreen = false;

    [Header("同一時間只允許一個障礙物事件在畫面上")]
    public bool obstacleOnScreen = false;

    [Header("NPC 彼此生成間隔")]
    public float npcGap = 5f;

    [Header("障礙物彼此生成間隔")]
    public float obstacleGap = 4f;

    [Header("NPC 和障礙物之間的間隔")]
    public float npcObstacleGap = 3f;

    [Header("太久沒出 NPC，就提高 NPC 優先權")]
    public float maxNpcGap = 20f;

    [Header("太久沒出障礙物，就提高障礙物優先權")]
    public float maxObstacleGap = 12f;

    [Header("NPC 最多連續出現次數")]
    public int maxNpcStreak = 2;

    [Header("障礙物最多連續出現次數")]
    public int maxObstacleStreak = 3;

    private float lastNpcTime = -999f;
    private float lastObstacleTime = -999f;

    private int npcStreak = 0;
    private int obstacleStreak = 0;

    void Awake()
    {
        instance = this;
    }

    // =========================
    // NPC 用：奶奶、宣傳、阿公
    // =========================
    public bool CanSpawnNPC()
    {
        if (npcOnScreen) return false;
        if (obstacleOnScreen) return false;

        if (Time.time - lastNpcTime < npcGap) return false;
        if (Time.time - lastObstacleTime < npcObstacleGap) return false;

        // 如果 NPC 已經連續出太多次，就先不要再出 NPC
        if (npcStreak >= maxNpcStreak)
        {
            // 除非 NPC 已經太久沒出，才允許再次出
            if (!NeedNPC())
                return false;
        }

        // 如果障礙物太久沒出，就暫時不要讓 NPC 搶走生成機會
        if (NeedObstacle() && !NeedNPC())
            return false;

        return true;
    }

    public void MarkNPCSpawned()
    {
        npcOnScreen = true;
        lastNpcTime = Time.time;

        npcStreak++;
        obstacleStreak = 0;
    }

    public void MarkNPCGone()
    {
        npcOnScreen = false;
        lastNpcTime = Time.time;
    }

    // =========================
    // 障礙物用：狗、施工、泥地、其他障礙物
    // =========================
    public bool CanSpawnObstacle()
    {
        if (obstacleOnScreen) return false;
        if (npcOnScreen) return false;

        if (Time.time - lastObstacleTime < obstacleGap) return false;
        if (Time.time - lastNpcTime < npcObstacleGap) return false;

        // 如果障礙物已經連續出太多次，就先不要再出障礙物
        if (obstacleStreak >= maxObstacleStreak)
        {
            // 除非障礙物已經太久沒出，才允許再次出
            if (!NeedObstacle())
                return false;
        }

        // 如果 NPC 太久沒出，就暫時不要讓障礙物搶走生成機會
        if (NeedNPC() && !NeedObstacle())
            return false;

        return true;
    }

    public void MarkObstacleSpawned()
    {
        obstacleOnScreen = true;
        lastObstacleTime = Time.time;

        obstacleStreak++;
        npcStreak = 0;
    }

    public void MarkObstacleGone()
    {
        obstacleOnScreen = false;
        lastObstacleTime = Time.time;
    }

    // =========================
    // 給其他 Spawner 查詢用
    // =========================
    public bool NeedNPC()
    {
        return Time.time - lastNpcTime >= maxNpcGap;
    }

    public bool NeedObstacle()
    {
        return Time.time - lastObstacleTime >= maxObstacleGap;
    }

    public string GetCurrentPriority()
    {
        if (NeedNPC() && !NeedObstacle())
            return "NPC";

        if (NeedObstacle() && !NeedNPC())
            return "Obstacle";

        if (NeedNPC() && NeedObstacle())
        {
            // 兩個都太久沒出時，優先補比較久沒出的那一個
            float npcMissingTime = Time.time - lastNpcTime;
            float obstacleMissingTime = Time.time - lastObstacleTime;

            if (npcMissingTime >= obstacleMissingTime)
                return "NPC";
            else
                return "Obstacle";
        }

        return "None";
    }

    public void ForceClearAll()
    {
        npcOnScreen = false;
        obstacleOnScreen = false;
    }

    public void ResetSpawnRecord()
    {
        npcOnScreen = false;
        obstacleOnScreen = false;

        lastNpcTime = -999f;
        lastObstacleTime = -999f;

        npcStreak = 0;
        obstacleStreak = 0;
    }
}