using UnityEngine;

public class ItemMove : MonoBehaviour
{
    public float destroyZ = -10f;

    void Update()
    {
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        if (PlayerStatus.stopItemMove)
        {
            return;
        }

        // 有錢家庭技能：道具往玩家吸過去
        // 有錢家庭技能：一定範圍內的道具往玩家吸過去
if (FamilySkillManager.magnetActive && CanBeMagneted())
{
    GameObject player = GameObject.FindGameObjectWithTag("Player");

    if (player != null)
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance <= FamilySkillManager.magnetRange)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.transform.position,
                FamilySkillManager.magnetSpeed * Time.deltaTime
            );

            return;
        }
    }
}

        // 原本全域速度
        float speed = GameManager.instance.globalMoveSpeed;

        // 泥土路速度倍率
        float finalSpeed = speed * PlayerStatus.itemMoveSpeedMultiplier;

        // 菁英家庭技能發動時，所有 ItemMove 加速
        if (FamilySkillManager.eliteSprintActive)
        {
            finalSpeed *= FamilySkillManager.eliteSpeedMultiplier;
        }

        transform.Translate(Vector3.back * finalSpeed * Time.deltaTime);

        if (transform.position.z < destroyZ)
        {
            Item item = GetComponent<Item>();

            if (item != null && item.itemType == Item.ItemType.ChanceQ)
            {
                GameManager.instance.questionChanceOnField = false;
                GameManager.instance.lastChanceQEndTime = Time.time;

                Debug.Log("Chance_Q 沒吃到，消失後開始等待");
            }

            Destroy(gameObject);
        }
    }

   bool CanBeMagneted()
{
    // 第二關道具系統
    Item_Level2 itemLevel2 = GetComponent<Item_Level2>();

    if (itemLevel2 != null)
    {
        // 只吸時間和菁英值，不吸障礙物
        if (itemLevel2.itemType == Item_Level2.ItemType.Obstacle)
        {
            return false;
        }

        return true;
    }

    // 如果物件 Tag 是 Obstacle，也不要吸
    if (CompareTag("Obstacle"))
    {
        return false;
    }

    return true;
}
}