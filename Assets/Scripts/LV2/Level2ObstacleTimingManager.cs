using UnityEngine;

public class Level2ObstacleTimingManager : MonoBehaviour
{
    public static Level2ObstacleTimingManager instance;

    [Header("三種障礙共同冷卻秒數")]
    public float globalCooldown = 5f;

    float nextAllowedTime = 0f;

    void Awake()
    {
        instance = this;
    }

    public bool CanTriggerObstacle()
    {
        return Time.time >= nextAllowedTime;
    }

    public void BlockOtherObstacles()
    {
        nextAllowedTime = Time.time + globalCooldown;
    }
}