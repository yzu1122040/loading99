using UnityEngine;

public class ItemMove_Level2 : MonoBehaviour
{
    public float destroyZ = -10f;

    void Update()
    {
        
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;
        if (PlayerStatus.stopItemMove) return;

        // 基礎速度
        float speed = GameManager2.instance.globalMoveSpeed;

        // 套用泥土減速倍率
        speed *= PlayerStatus.itemMoveSpeedMultiplier;

        // 移動
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        // 超出範圍刪除
        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }

   

        // 有錢家庭技能：道具往玩家吸過去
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


        // 菁英家庭技能：加速衝刺
        if (FamilySkillManager.eliteSprintActive)
        {
            speed *= FamilySkillManager.eliteSpeedMultiplier;
        }

        // 套用泥土減速倍率
        speed *= PlayerStatus.itemMoveSpeedMultiplier;

        // 移動
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        // 超出範圍刪除
        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }

        bool CanBeMagneted()
    {
        return CompareTag("Item");
    }
    }

    
}