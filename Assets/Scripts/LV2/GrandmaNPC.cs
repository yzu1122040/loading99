using UnityEngine;

public class GrandmaNPC : MonoBehaviour
{
    [Header("X 軸橫穿速度")]
    public float crossSpeed = 1.5f;

    [Header("Z 軸往玩家方向速度")]
    public float forwardSpeed = 5f;

    [Header("走出畫面 X")]
    public float destroyX = 12f;

    [Header("走到玩家後方的 Z 就消失")]
    public float destroyZ = -10f;

    private GrandmaCrossRoadSpawner spawner;
    private bool triggered = false;

    private float fixedY;

    public void Init(GrandmaCrossRoadSpawner owner)
    {
        spawner = owner;
        fixedY = transform.position.y;

        Debug.Log("【奶奶Init】fixedY=" + fixedY);
    }

    void Start()
    {
        fixedY = transform.position.y;
    }

    void Update()
    {
        if (triggered) return;

        Vector3 pos = transform.position;
float npcSpeedMultiplier = FamilySkillManager.GetNPCSpeedMultiplier();

        // X：橫穿馬路，預設往右
        pos.x += crossSpeed * Time.deltaTime;

        // Z：慢慢往玩家方向過來，不吃全域速度
        pos.z -= forwardSpeed * Time.deltaTime;

        // Y：固定高度，不掉地板
        pos.y = fixedY;

        transform.position = pos;

        Debug.Log("【奶奶位置】X=" + pos.x + " / Y=" + pos.y + " / Z=" + pos.z);

        // X 走出右邊，或 Z 走到玩家後方，都算沒碰到
        if (pos.x >= destroyX || pos.z <= destroyZ)
        {
            Missed();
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

    public void HitPlayer()
    {
        if (triggered) return;

        triggered = true;

        if (spawner != null)
        {
            spawner.OnGrandmaHitPlayer();
        }

        Destroy(gameObject);
    }

    void Missed()
    {
        if (triggered) return;

        triggered = true;

        if (spawner != null)
        {
            spawner.OnGrandmaMissed();
        }

        Destroy(gameObject);
    }
}