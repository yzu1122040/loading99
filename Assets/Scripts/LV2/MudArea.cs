using UnityEngine;

public class MudArea : MonoBehaviour
{
    [Header("泥土路速度倍率")]
    public float mudSpeedMultiplier = 0.6f;

    bool hasPlayedSound = false;

    void OnEnable()
    {
        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockOtherObstacles();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("碰到泥土 Trigger：" + other.name);

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
        {
            status = other.GetComponentInParent<PlayerStatus>();
        }

        if (status == null)
        {
            Debug.Log("碰到泥土，但不是玩家");
            return;
        }

        if (FamilySkillManager.ignoreObstacle)
        {
            Debug.Log("菁英家庭技能中：無視泥土路減速");
            return;
        }

        if (status.isInvincible)
        {
            Debug.Log("玩家無敵中：不受泥土影響");
            return;
        }

        PlayerStatus.mudCount++;
        PlayerStatus.itemMoveSpeedMultiplier = mudSpeedMultiplier;

        if (!hasPlayedSound)
        {
            hasPlayedSound = true;

            if (GameSoundManager.instance != null)
                GameSoundManager.instance.PlayMudSound();
        }

        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockOtherObstacles();
        }

        Debug.Log("進入泥土路，速度倍率變成：" + PlayerStatus.itemMoveSpeedMultiplier);
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
        {
            status = other.GetComponentInParent<PlayerStatus>();
        }

        if (status == null) return;

        if (FamilySkillManager.ignoreObstacle) return;

        PlayerStatus.mudCount--;

        if (PlayerStatus.mudCount <= 0)
        {
            PlayerStatus.mudCount = 0;
            PlayerStatus.itemMoveSpeedMultiplier = 1f;

            Debug.Log("離開泥土路，速度恢復：" + PlayerStatus.itemMoveSpeedMultiplier);
        }

        hasPlayedSound = false;
    }
}