using UnityEngine;

public class ItemMove : MonoBehaviour
{
    public float destroyZ = -10f;

    void Update()
    {
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        // 暈眩時，所有 ItemMove 停止
        if (PlayerStatus.stopItemMove)
        {
            return;
        }

        // 原本全域速度
        float speed = GameManager.instance.globalMoveSpeed;

        // 泥土路速度倍率
        float finalSpeed = speed * PlayerStatus.itemMoveSpeedMultiplier;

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
}