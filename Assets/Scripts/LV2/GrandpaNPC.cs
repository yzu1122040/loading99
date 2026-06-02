using UnityEngine;

public class GrandpaNPC : MonoBehaviour
{
   [Header("移動設定")]
public float zMoveSpeed = 5f;
public float xMoveSpeed = 4f;

[Header("Z 軸速度隨機範圍")]
public bool randomizeZSpeed = true;
public float minZSpeed = 4f;
public float maxZSpeed = 6f;

    [Header("左右移動範圍")]
    public float minX = -6f;
    public float maxX = 9f;

    [Header("走到這個 Z 視為錯過")]
    public float arriveZ = -8f;

    [Header("碰撞保險設定")]
    public bool useDistanceCheck = true;

    [Tooltip("玩家靠近阿公多少距離內，就直接算碰到")]
    public float hitDistance = 3.5f;

    [Header("是否旋轉面向移動方向")]
    public bool rotateToMoveDirection = false;

    [Header("圖片翻轉設定")]
public Transform visualRoot;   // 拖阿公圖片/模型本體進來
public bool flipWhenMoveLeft = true;

    private GrandpaNPCSpawner spawner;
    private Transform player;

    private bool triggered = false;
    private int xDirection = 1;

    public void Init(GrandpaNPCSpawner owner)
    {
        spawner = owner;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("【阿公】找不到 Tag = Player 的玩家");
        }
    }

   void Start()
{
    // 保險：阿公自己的 Tag 設成 NPC
    gameObject.tag = "NPC";

    if (randomizeZSpeed)
    {
        zMoveSpeed = Random.Range(minZSpeed, maxZSpeed);
        Debug.Log("【阿公】本次 Z 速度：" + zMoveSpeed);
    }

    Rigidbody rb = GetComponent<Rigidbody>();

    if (rb != null)
    {
        rb.useGravity = false;
        rb.isKinematic = true;
    }
}

    void Update()
    {
        if (triggered) return;

        MoveGrandpa();

        // 保險距離判定：避免某些角度 Trigger 沒撞到
        if (useDistanceCheck)
        {
            CheckDistanceHit();
        }

        if (transform.position.z <= arriveZ)
        {
            triggered = true;

            if (spawner != null)
            {
                spawner.OnGrandpaArrived();
            }
        }
    }

    void MoveGrandpa()
{
    Vector3 pos = transform.position;

    pos.z -= zMoveSpeed * Time.deltaTime;
    pos.x += xDirection * xMoveSpeed * Time.deltaTime;

    if (pos.x >= maxX)
    {
        pos.x = maxX;
        xDirection = -1;
    }
    else if (pos.x <= minX)
    {
        pos.x = minX;
        xDirection = 1;
    }

    transform.position = pos;

    UpdateFlip();

    if (rotateToMoveDirection)
    {
        RotateGrandpa();
    }
}

    void RotateGrandpa()
    {
        Vector3 dir = new Vector3(xDirection, 0f, -1f);

        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * 8f);
        }
    }

    void CheckDistanceHit()
    {
        if (triggered) return;
        if (player == null) return;

        Vector3 grandpaPos = transform.position;
        Vector3 playerPos = player.position;

        // 只看 XZ 平面，不看 Y
        grandpaPos.y = 0f;
        playerPos.y = 0f;

        float distance = Vector3.Distance(grandpaPos, playerPos);

        if (distance <= hitDistance)
        {
            HitPlayer();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            HitPlayer();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (triggered) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            HitPlayer();
        }
    }

    void HitPlayer()
    {
        if (triggered) return;

        triggered = true;

        Debug.Log("【阿公】成功觸發玩家，開啟第三關");

        if (spawner != null)
        {
            spawner.OnGrandpaHitPlayer();
        }
        else
        {
            Debug.LogWarning("【阿公】spawner 是 null，無法開啟第三關");
        }
    }

    void UpdateFlip()
{
    if (!flipWhenMoveLeft) return;

    Transform target = visualRoot != null ? visualRoot : transform;

    Vector3 scale = target.localScale;

    if (xDirection < 0)
    {
        // 往 X 負方向，翻轉
        scale.x = -Mathf.Abs(scale.x);
    }
    else
    {
        // 往 X 正方向，恢復
        scale.x = Mathf.Abs(scale.x);
    }

    target.localScale = scale;
}
}