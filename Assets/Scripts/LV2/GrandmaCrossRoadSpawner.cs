using UnityEngine;
using System.Collections;

public class GrandmaCrossRoadSpawner : MonoBehaviour
{
    [Header("奶奶 NPC Prefab")]
    public GameObject grandmaPrefab;

    [Header("生成位置")]
    public Vector3 spawnPosition = new Vector3(-30f, 1.5f, 50f);

    [Header("走出畫面 X")]
    public float destroyX = 50f;

    [Header("奶奶 X 軸橫穿速度")]
    public float grandmaCrossSpeed = 2f;

    [Header("奶奶 Z 軸往玩家方向速度")]
    public float grandmaForwardSpeed = 5f;

    [Header("沒撞到後幾秒再出現")]
    public float retryDelay = 2f;

    [Header("如果目前有其他 NPC / 障礙物，幾秒後再檢查一次")]
    public float retrySpawnCheckDelay = 0.8f;

    [Header("奶奶出現時暫停道具生成")]
    public bool pauseItemsWhenGrandmaAppears = true;

    [Header("奶奶出現後幾秒提前恢復道具生成")]
    public float resumeItemSpawnDelay = 2.2f;

    private bool grandmaOnField = false;
    private bool eventFinished = false;
    private bool itemSpawnResumedEarly = false;
    private bool retryingSpawn = false;
    private bool npcMarked = false;

    private L2GrandmaEvent grandmaEvent;
    private Coroutine retryCooldownCoroutine;
    private Coroutine retrySpawnCoroutine;
    private Coroutine resumeItemCoroutine;

    public void StartGrandmaNPCEvent(L2GrandmaEvent targetEvent)
    {
        if (eventFinished) return;
        if (grandmaOnField) return;
        if (retryingSpawn) return;

        grandmaEvent = targetEvent;

        TrySpawnGrandma();
    }

    void TrySpawnGrandma()
    {
        if (eventFinished) return;
        if (grandmaOnField) return;
        if (retryingSpawn) return;

        // 奶奶屬於 NPC 組
        // 如果現在有其他 NPC / 狗 / 施工 / 泥巴 / 其他障礙物，就先不要生成奶奶
        if (Level2SpawnBlockManager.instance != null &&
            !Level2SpawnBlockManager.instance.CanSpawnNPC())
        {
            Debug.Log("【奶奶生成】目前有其他 NPC 或障礙物在畫面上，奶奶暫時不生成，稍後再檢查");
            retryCooldownCoroutine = StartCoroutine(RetrySpawnAfterCooldown());
            return;
        }

        // 保留舊版冷卻管理：如果舊管理器說 NPC 不能出，也先等
        if (Level2ObstacleTimingManager.instance != null)
        {
            if (!Level2ObstacleTimingManager.instance.CanTriggerNPC())
            {
                Debug.Log("【奶奶生成】Level2ObstacleTimingManager 判定 NPC 冷卻中，奶奶暫時不生成");
                retryCooldownCoroutine = StartCoroutine(RetrySpawnAfterCooldown());
                return;
            }

            Level2ObstacleTimingManager.instance.BlockObstacleBecauseNPC();
        }

        SpawnGrandma();
    }

    IEnumerator RetrySpawnAfterCooldown()
    {
        retryingSpawn = true;

        yield return new WaitForSeconds(retrySpawnCheckDelay);

        retryingSpawn = false;

        if (!eventFinished && !grandmaOnField)
        {
            TrySpawnGrandma();
        }
    }

    void SpawnGrandma()
    {
        if (eventFinished) return;
        if (grandmaOnField) return;

        if (grandmaPrefab == null)
        {
            Debug.LogWarning("【GrandmaNPCSpawner】grandmaPrefab 沒有拖");
            return;
        }

        itemSpawnResumedEarly = false;
        npcMarked = false;

        if (pauseItemsWhenGrandmaAppears)
        {
            FamilySkillManager.itemSpawnPaused = true;
            Debug.Log("【GrandmaNPCSpawner】奶奶出現，暫停道具生成");
        }

        Debug.Log("【Spawner】生成奶奶 spawnX=" + spawnPosition.x + " destroyX=" + destroyX);

        // 奶奶真的準備生成時，先登記 NPC 已在畫面上
        // 這樣同一瞬間狗 / 施工 / 泥巴 / 阿公 / 宣傳人員都不能插進來
        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkNPCSpawned();
            npcMarked = true;
        }

        GameObject grandma = Instantiate(grandmaPrefab, spawnPosition, Quaternion.identity);

        // 奶奶一登場就播放目前情境題音樂
        if (grandmaEvent != null)
        {
            grandmaEvent.PlaySituationBGM();
        }

        GrandmaNPC npc = grandma.GetComponent<GrandmaNPC>();

        if (npc != null)
        {
            npc.crossSpeed = grandmaCrossSpeed;
            npc.forwardSpeed = grandmaForwardSpeed;
            npc.destroyX = destroyX;
            npc.Init(this);

            Debug.Log("【Spawner】有抓到 GrandmaNPC.cs，已設定奶奶獨立速度");
        }
        else
        {
            Debug.LogWarning("【Spawner】生成的奶奶身上沒有 GrandmaNPC.cs，所以不會移動");
        }

        grandmaOnField = true;

        if (pauseItemsWhenGrandmaAppears)
        {
            if (resumeItemCoroutine != null)
            {
                StopCoroutine(resumeItemCoroutine);
            }

            resumeItemCoroutine = StartCoroutine(ResumeItemSpawnAfterDelay());
        }

        Debug.Log("【GrandmaNPCSpawner】奶奶 NPC 已生成");
    }

    IEnumerator ResumeItemSpawnAfterDelay()
    {
        yield return new WaitForSeconds(resumeItemSpawnDelay);

        if (grandmaOnField && !eventFinished && !itemSpawnResumedEarly)
        {
            itemSpawnResumedEarly = true;
            ResumeItemSpawn();
            Debug.Log("【GrandmaNPCSpawner】奶奶快走過，提前恢復道具生成");
        }
    }

    public void OnGrandmaHitPlayer()
    {
        if (eventFinished) return;

        grandmaOnField = false;
        eventFinished = true;

        StopRetryCoroutines();

        // 奶奶被玩家碰到後，釋放 NPC 佔用
        ReleaseNPCBlock();

        ResumeItemSpawn();

        Debug.Log("【GrandmaNPCSpawner】玩家碰到奶奶，開啟情境一規則");

        if (grandmaEvent != null && grandmaEvent.grandmaRuleFlow != null)
        {
            grandmaEvent.grandmaRuleFlow.OpenRules();
        }
        else if (grandmaEvent != null)
        {
            Debug.LogWarning("【GrandmaNPCSpawner】grandmaRuleFlow 沒有拖，直接開始奶奶關");
            grandmaEvent.StartMiniGame();
        }
    }

    public void OnGrandmaMissed()
    {
        if (eventFinished) return;

        grandmaOnField = false;

        StopRetryCoroutines();

        // 奶奶錯過後，釋放 NPC 佔用
        ReleaseNPCBlock();

        ResumeItemSpawn();

        // 沒撞到奶奶，情境音樂停止，恢復原背景樂
        if (grandmaEvent != null)
        {
            grandmaEvent.StopSituationBGMAndResumeMainBGM();
        }

        Debug.Log("【GrandmaNPCSpawner】玩家沒碰到奶奶，等等再出現");

        retrySpawnCoroutine = StartCoroutine(RetrySpawn());
    }

    IEnumerator RetrySpawn()
    {
        yield return new WaitForSeconds(retryDelay);

        if (!eventFinished && !grandmaOnField)
        {
            TrySpawnGrandma();
        }
    }

    void ReleaseNPCBlock()
    {
        if (!npcMarked) return;

        npcMarked = false;

        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkNPCGone();
        }

        Debug.Log("【GrandmaNPCSpawner】奶奶 NPC 釋放，其他 NPC / 障礙物可以排隊出現");
    }

    void ResumeItemSpawn()
    {
        if (pauseItemsWhenGrandmaAppears)
        {
            FamilySkillManager.itemSpawnPaused = false;
            Debug.Log("【GrandmaNPCSpawner】恢復道具生成");
        }
    }

    void StopRetryCoroutines()
    {
        retryingSpawn = false;

        if (retryCooldownCoroutine != null)
        {
            StopCoroutine(retryCooldownCoroutine);
            retryCooldownCoroutine = null;
        }

        if (retrySpawnCoroutine != null)
        {
            StopCoroutine(retrySpawnCoroutine);
            retrySpawnCoroutine = null;
        }
    }

    public void ClearGrandmaNPC()
    {
        StopAllCoroutines();

        grandmaOnField = false;
        eventFinished = false;
        itemSpawnResumedEarly = false;
        retryingSpawn = false;

        retryCooldownCoroutine = null;
        retrySpawnCoroutine = null;
        resumeItemCoroutine = null;

        ReleaseNPCBlock();

        ResumeItemSpawn();

        Debug.Log("【GrandmaNPCSpawner】清除奶奶 NPC 狀態");
    }
}