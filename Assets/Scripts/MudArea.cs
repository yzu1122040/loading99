using UnityEngine;

public class MudArea : MonoBehaviour
{
    [Header("泥土路速度倍率")]
    public float mudSpeedMultiplier = 0.25f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStatus status = other.GetComponent<PlayerStatus>();
        if (status == null)
        {
            status = other.GetComponentInParent<PlayerStatus>();
        }

        // 如果玩家正在無敵閃爍，就不受泥土影響
        if (status != null && status.isInvincible)
        {
            return;
        }

        PlayerStatus.mudCount++;

        PlayerStatus.itemMoveSpeedMultiplier = mudSpeedMultiplier;

        Debug.Log("進入泥土路，ItemMove 變慢");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStatus.mudCount--;

        if (PlayerStatus.mudCount <= 0)
        {
            PlayerStatus.mudCount = 0;
            PlayerStatus.itemMoveSpeedMultiplier = 1f;

            Debug.Log("離開泥土路，ItemMove 恢復");
        }
    }
}