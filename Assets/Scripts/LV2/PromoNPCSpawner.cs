using UnityEngine;
using System.Collections;

public class PromoNPCSpawner : MonoBehaviour
{
    [Header("宣傳人員 Prefab")]
    public GameObject promoNPCPrefab;

    [Header("生成位置")]
    public Vector3 leftSpawnPos = new Vector3(-12f, 1f, 10f);
    public Vector3 rightSpawnPos = new Vector3(12f, 1f, 10f);

    [Header("觸發設定")]
    public int triggerEliteValue = 500;

    [Header("沒撞到玩家後，幾秒判定錯過（保底時間）")]
    public float respawnDelay = 5.5f;

    [Header("錯過 NPC 後，回原背景樂幾秒再重新出場")]
    public float respawnAfterMissBGMDelay = 1f;

    [Header("宣傳人員出現前，提前幾秒清場")]
    public float clearBeforeSpawnDelay = 0.8f;

    [Header("宣傳人員出現前要清掉的 Tag")]
    public string[] clearTags = { "Item" };

    [Header("如果目前有其他 NPC / 障礙物，幾秒後再檢查一次")]
    public float retrySpawnCheckDelay = 0.8f;

    [Header("宣傳小遊戲")]
    public L2_PromoEvent promoEvent;

    private bool triggered = false;
    private bool eventStarted = false;
    private bool npcOnField = false;
    private bool preparingSpawn = false;
    private bool retryingSpawn = false;
    private bool npcMarked = false;
    private bool missHandled = false;

    private GameObject currentLeftNPC;
    private GameObject currentRightNPC;

    private Coroutine prepareCoroutine;
    private Coroutine retryCoroutine;
    private Coroutine missCoroutine;

    void Update()
    {
        if (triggered) return;
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;
        if (GameManager2.instance.eliteSystem == null) return;

        if (GameManager2.instance.eliteSystem.eliteValue >= triggerEliteValue)
        {
            Debug.Log("【宣傳人員】菁英值達標，準備 NPC 出場");

            triggered = true;

            if (prepareCoroutine != null)
            {
                StopCoroutine(prepareCoroutine);
            }

            prepareCoroutine = StartCoroutine(PrepareThenSpawnPromoNPCs());
        }
    }

    IEnumerator PrepareThenSpawnPromoNPCs()
    {
        if (preparingSpawn) yield break;
        preparingSpawn = true;

        ClearTaggedObjects();

        // 宣傳人員出現前先清掉障礙物
        if (GameManager2.instance != null)
        {
            GameManager2.instance.ForceClearObstacles();
        }

        // 同步告訴總管理器：障礙物已經被清掉
        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkObstacleGone();
        }

        yield return new WaitForSeconds(clearBeforeSpawnDelay);

        preparingSpawn = false;
        TrySpawnPromoNPCs();
    }

    void ClearTaggedObjects()
    {
        foreach (string tag in clearTags)
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);

            foreach (GameObject obj in objs)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }
        }

        Debug.Log("【宣傳人員】已提前清除指定物件");
    }

    void TrySpawnPromoNPCs()
    {
        if (eventStarted) return;
        if (npcOnField) return;
        if (retryingSpawn) return;

        // 宣傳人員屬於 NPC 組
        // 如果現在有奶奶、阿公、狗、施工、泥巴、其他障礙物，就先不要生成
        if (Level2SpawnBlockManager.instance != null &&
            !Level2SpawnBlockManager.instance.CanSpawnNPC())
        {
            Debug.Log("【宣傳人員】目前有其他 NPC 或障礙物在畫面上，暫時不生成宣傳人員，稍後再檢查");

            retryCoroutine = StartCoroutine(RetrySpawnAfterBlocked());
            return;
        }

        // 保留舊版冷卻管理：如果舊管理器說 NPC 不能出，也先等
        if (Level2ObstacleTimingManager.instance != null &&
            !Level2ObstacleTimingManager.instance.CanTriggerNPC())
        {
            Debug.Log("【宣傳人員】Level2ObstacleTimingManager 判定 NPC 冷卻中，暫時不生成宣傳人員");

            retryCoroutine = StartCoroutine(RetrySpawnAfterBlocked());
            return;
        }

        SpawnPromoNPCs();
    }

    IEnumerator RetrySpawnAfterBlocked()
    {
        retryingSpawn = true;

        yield return new WaitForSeconds(retrySpawnCheckDelay);

        retryingSpawn = false;

        if (!eventStarted && !npcOnField)
        {
            TrySpawnPromoNPCs();
        }
    }

    void SpawnPromoNPCs()
    {
        if (eventStarted) return;
        if (npcOnField) return;

        if (promoNPCPrefab == null)
        {
            Debug.LogWarning("【宣傳人員】promoNPCPrefab 沒有拖");
            return;
        }

        npcOnField = true;
        npcMarked = false;
        missHandled = false;

        // 宣傳人員真的準備生成時，先登記 NPC 已在畫面上
        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkNPCSpawned();
            npcMarked = true;
        }

        // 保留舊版管理器：宣傳人員生成後，讓障礙物錯開一段時間
        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockObstacleBecauseNPC();
        }

        currentLeftNPC = Instantiate(promoNPCPrefab, leftSpawnPos, Quaternion.identity);
        currentRightNPC = Instantiate(promoNPCPrefab, rightSpawnPos, Quaternion.identity);

        if (promoEvent != null)
        {
            promoEvent.PlaySituationBGM();
        }
        else
        {
            Debug.LogWarning("【宣傳人員】promoEvent 沒有拖，無法播放情境音樂");
        }

        PromoNPC left = currentLeftNPC.GetComponent<PromoNPC>();
        PromoNPC right = currentRightNPC.GetComponent<PromoNPC>();

        if (left != null)
        {
            left.Init(this, 1);
        }
        else
        {
            Debug.LogWarning("【宣傳人員】左邊 NPC 沒有掛 PromoNPC");
        }

        if (right != null)
        {
            right.Init(this, -1);
        }
        else
        {
            Debug.LogWarning("【宣傳人員】右邊 NPC 沒有掛 PromoNPC");
        }

        // 右邊 NPC 翻面
        if (currentRightNPC != null)
        {
            currentRightNPC.transform.localScale = new Vector3(
                -Mathf.Abs(currentRightNPC.transform.localScale.x),
                currentRightNPC.transform.localScale.y,
                currentRightNPC.transform.localScale.z
            );
        }

        if (missCoroutine != null)
        {
            StopCoroutine(missCoroutine);
        }

        missCoroutine = StartCoroutine(CheckMissOrLeaveRoutine());

        Debug.Log("【宣傳人員】宣傳 NPC 已生成");
    }

    IEnumerator CheckMissOrLeaveRoutine()
    {
        float timer = 0f;

        while (!eventStarted && npcOnField && !missHandled)
        {
            timer += Time.unscaledDeltaTime;

            // 情況 1：左右宣傳人員都已經離場 / 被銷毀
            // 這時候立刻判定錯過，馬上停止情境音樂
            if (currentLeftNPC == null && currentRightNPC == null)
            {
                Debug.Log("【宣傳人員】NPC 已離場，立刻停止情境音樂");
                StartCoroutine(HandlePromoMissed());
                yield break;
            }

            // 情況 2：保底時間到了，即使 NPC 沒有自己銷毀，也判定錯過
            if (timer >= respawnDelay)
            {
                Debug.Log("【宣傳人員】保底錯過時間到，停止情境音樂");
                StartCoroutine(HandlePromoMissed());
                yield break;
            }

            yield return null;
        }
    }

    IEnumerator HandlePromoMissed()
    {
        if (missHandled) yield break;
        missHandled = true;

        Debug.Log("【宣傳人員】玩家沒有撞到 NPC，停止情境音樂，恢復原背景樂");

        ClearCurrentPromoNPCs();

        npcOnField = false;

        ReleaseNPCBlock();

        // 錯過宣傳人員：立刻停止情境音樂，恢復第二關背景樂
        if (promoEvent != null)
        {
            promoEvent.StopSituationBGMAndResumeMainBGM();
        }

        yield return new WaitForSecondsRealtime(respawnAfterMissBGMDelay);

        if (!eventStarted && !npcOnField)
        {
            TrySpawnPromoNPCs();
        }
    }

    public void OnPromoNPCHitPlayer()
    {
        if (eventStarted) return;

        eventStarted = true;
        npcOnField = false;

        Debug.Log("【宣傳人員】玩家撞到 NPC，開始宣傳規則");

        StopRetryCoroutines();

        ClearCurrentPromoNPCs();

        ReleaseNPCBlock();

        // 不要在這裡關情境音樂
        // 因為撞到後要讓情境音樂繼續播到規則、小遊戲、QA 結束
        StartPromoEvent();
    }

    void StartPromoEvent()
    {
        if (promoEvent != null && promoEvent.promoRuleFlow != null)
        {
            promoEvent.promoRuleFlow.OpenRules();
        }
        else
        {
            Debug.LogWarning("【宣傳人員】promoEvent 或 promoRuleFlow 沒有拖");
        }
    }

    void ClearCurrentPromoNPCs()
    {
        if (currentLeftNPC != null)
        {
            Destroy(currentLeftNPC);
        }

        if (currentRightNPC != null)
        {
            Destroy(currentRightNPC);
        }

        currentLeftNPC = null;
        currentRightNPC = null;
    }

    void ReleaseNPCBlock()
    {
        if (!npcMarked) return;

        npcMarked = false;

        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkNPCGone();
        }

        Debug.Log("【宣傳人員】宣傳 NPC 釋放，其他 NPC / 障礙物可以排隊出現");
    }

    void StopRetryCoroutines()
    {
        retryingSpawn = false;
        preparingSpawn = false;

        if (prepareCoroutine != null)
        {
            StopCoroutine(prepareCoroutine);
            prepareCoroutine = null;
        }

        if (retryCoroutine != null)
        {
            StopCoroutine(retryCoroutine);
            retryCoroutine = null;
        }

        if (missCoroutine != null)
        {
            StopCoroutine(missCoroutine);
            missCoroutine = null;
        }
    }

    public void ClearPromoNPCs()
    {
        StopAllCoroutines();

        ClearCurrentPromoNPCs();

        npcOnField = false;
        preparingSpawn = false;
        retryingSpawn = false;
        missHandled = false;

        prepareCoroutine = null;
        retryCoroutine = null;
        missCoroutine = null;

        ReleaseNPCBlock();

        // 如果是清場，而且還沒進事件，也順便停止情境音樂
        if (!eventStarted && promoEvent != null)
        {
            promoEvent.StopSituationBGMAndResumeMainBGM();
        }

        Debug.Log("【宣傳人員】清除宣傳 NPC 狀態");
    }
}