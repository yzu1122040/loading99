using UnityEngine;

public class ItemMove : MonoBehaviour
{
    public float destroyZ = -10f;
    public bool isChanceQ = false;

    void Update()
    {
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        // 暈眩 / 小遊戲 / 暫停時，道具停止
        if (PlayerStatus.stopItemMove) return;

        float speed = GameManager2.instance.globalMoveSpeed;

        // 泥巴變慢倍率
        speed *= PlayerStatus.itemMoveSpeedMultiplier;

        transform.Translate(Vector3.back * speed * Time.deltaTime);

       
    }
}