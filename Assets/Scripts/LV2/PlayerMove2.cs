using UnityEngine;

public class PlayerMove2 : MonoBehaviour
{
    public float moveSpeed = 5f;

    [Header("左右移動限制")]
    public float minX = -6f;
    public float maxX = 9f;

    PlayerStatus status;

    void Start()
    {
        status = GetComponent<PlayerStatus>();
    }

    void Update()
    {
        // 只有暈眩 2 秒不能左右動
        if (status != null && status.isStunned)
        {
            return;
        }

        float h = Input.GetAxis("Horizontal");

        transform.Translate(Vector3.right * h * moveSpeed * Time.deltaTime);

        // 限制玩家不要超出左右範圍
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }
}