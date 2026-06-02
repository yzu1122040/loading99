using UnityEngine;

public class PromoNPC : MonoBehaviour
{
    [Header("X 軸往中間速度")]
    public float sideSpeed = 8f;

    [Header("Z 軸往玩家方向速度")]
    public float forwardSpeed = 8f;

    [Header("走到玩家後方的 Z 就消失")]
    public float destroyZ = -15f;

    private PromoNPCSpawner spawner;
    private bool triggered = false;

    private float fixedY;
    private int directionToCenter = 1;
    // 左邊 NPC = 1，往右
    // 右邊 NPC = -1，往左

    

    public void Init(PromoNPCSpawner owner, int direction)
    {
        spawner = owner;
        directionToCenter = direction;
        fixedY = transform.position.y;
        triggered = false;

        Debug.Log("【宣傳NPC Init】direction=" + directionToCenter);
    }

    void Start()
    {
        fixedY = transform.position.y;
    }

    void Update()
    {
        if (triggered) return;

        Vector3 pos = transform.position;

        // X：左右往中間靠近
        pos.x += directionToCenter * sideSpeed * Time.deltaTime;

        // Z：慢慢往玩家方向靠近
        pos.z -= forwardSpeed * FamilySkillManager.GetNPCSpeedMultiplier() * Time.deltaTime;

        // Y：固定高度
        pos.y = fixedY;

        transform.position = pos;

        Debug.Log("【宣傳NPC位置】X=" + pos.x + " / Y=" + pos.y + " / Z=" + pos.z);

        // 如果沒撞到玩家，走到玩家後方就消失
        if (pos.z <= destroyZ)
        {
            Missed();
        }
    }

   void OnTriggerEnter(Collider other)
{
    if (triggered) return;

    Debug.Log("【宣傳NPC】碰到物件：" + other.name + " / Tag=" + other.tag);

    if (other.CompareTag("Player"))
    {
        Debug.Log("【宣傳NPC】確認碰到 Player");
        HitPlayer();
    }
}

    void HitPlayer()
    {
        if (triggered) return;

        triggered = true;

        Debug.Log("【宣傳NPC】撞到玩家，觸發宣傳規則");

        if (spawner != null)
        {
            spawner.OnPromoNPCHitPlayer();
        }

        Destroy(gameObject);
    }

    void Missed()
    {
        if (triggered) return;

        triggered = true;

        Debug.Log("【宣傳NPC】沒撞到玩家，離開");

        Destroy(gameObject);
    }

   
}