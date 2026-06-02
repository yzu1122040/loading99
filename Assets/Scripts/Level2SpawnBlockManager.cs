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

    private float lastNpcTime = -999f;
    private float lastObstacleTime = -999f;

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

        return true;
    }

    public void MarkNPCSpawned()
    {
        npcOnScreen = true;
        lastNpcTime = Time.time;
    }

    public void MarkNPCGone()
    {
        npcOnScreen = false;
        lastNpcTime = Time.time;
    }

    // =========================
    // 障礙物用：狗、施工、其他障礙物
    // =========================
    public bool CanSpawnObstacle()
    {
        if (obstacleOnScreen) return false;
        if (npcOnScreen) return false;

        if (Time.time - lastObstacleTime < obstacleGap) return false;
        if (Time.time - lastNpcTime < npcObstacleGap) return false;

        return true;
    }

    public void MarkObstacleSpawned()
    {
        obstacleOnScreen = true;
        lastObstacleTime = Time.time;
    }

    public void MarkObstacleGone()
    {
        obstacleOnScreen = false;
        lastObstacleTime = Time.time;
    }

    public void ForceClearAll()
    {
        npcOnScreen = false;
        obstacleOnScreen = false;
    }
}