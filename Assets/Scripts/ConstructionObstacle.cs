using UnityEngine;

public class ConstructionObstacle : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("施工區撞到：" + other.name);

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
        {
            status = other.GetComponentInParent<PlayerStatus>();
        }

        if (status == null)
        {
            Debug.Log("撞到的不是玩家，或玩家身上沒有 PlayerStatus");
            return;
        }

        Debug.Log("成功觸發施工區暈眩");
        status.HitConstruction();
    }
}