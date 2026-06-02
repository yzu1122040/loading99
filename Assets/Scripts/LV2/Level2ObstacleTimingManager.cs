using UnityEngine;

public class Level2ObstacleTimingManager : MonoBehaviour
{
    public static Level2ObstacleTimingManager instance;

    [Header("遊戲開始時間")]
    public float startTime;

    [Header("前期 0~30 秒")]
    public float earlyCooldown = 8f;

    [Header("中期 30~60 秒")]
    public float middleCooldown = 6f;

    [Header("後期 60 秒後")]
    public float lateCooldown = 4f;

    [Header("NPC 與障礙物錯開秒數")]
    public float npcObstacleGap = 5f;

    private float nextObstacleAllowedTime = 0f;
    private float nextNpcAllowedTime = 0f;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        startTime = Time.time;
    }

    float GetCurrentCooldown()
    {
        float playTime = Time.time - startTime;

        if (playTime < 30f)
            return earlyCooldown;

        if (playTime < 60f)
            return middleCooldown;

        return lateCooldown;
    }

    public bool CanTriggerObstacle()
    {
        return Time.time >= nextObstacleAllowedTime;
    }

    public bool CanTriggerNPC()
    {
        return Time.time >= nextNpcAllowedTime;
    }

    public void BlockOtherObstacles()
    {
        float cooldown = GetCurrentCooldown();
        nextObstacleAllowedTime = Time.time + cooldown;
        nextNpcAllowedTime = Time.time + npcObstacleGap;
    }

    public void BlockObstacleBecauseNPC()
    {
        nextObstacleAllowedTime = Time.time + npcObstacleGap;
    }

    public void BlockNPCBecauseObstacle()
    {
        nextNpcAllowedTime = Time.time + npcObstacleGap;
    }
}