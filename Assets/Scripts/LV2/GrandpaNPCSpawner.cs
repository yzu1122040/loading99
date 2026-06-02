using UnityEngine;
using System.Collections;

public class GrandpaNPCSpawner : MonoBehaviour
{
    [Header("阿北 Prefab")]
    public GameObject grandpaPrefab;

    [Header("生成位置")]
    public Vector3 spawnPos = new Vector3(0f, 1f, 18f);

    [Header("觸發設定")]
    public int triggerEliteValue = 900;

    [Header("錯過阿公後，幾秒再出現")]
    public float respawnDelay = 4f;

    [Header("如果目前有狗 / 其他 NPC / 障礙物，幾秒後再檢查一次")]
    public float retrySpawnCheckDelay = 0.8f;

    [Header("阿公生成後，保底鎖住其他 NPC / 障礙物幾秒")]
    public float grandpaScreenLockMinTime = 4f;

    [Header("阿北規則流程")]
    public RuleFlow grandpaRuleFlow;

    [Header("阿北小遊戲")]
    public GrandpaSortGame grandpaSortGame;

    private bool triggered = false;
    private bool eventStarted = false;
    private bool npcOnField = false;
    private bool waitingToSpawn = false;
    private bool npcMarked = false;

    private GameObject currentGrandpa;

    private Coroutine retryCoroutine;
    private Coroutine respawnCoroutine;
    private Coroutine minLockCoroutine;

    void Update()
    {
        if (triggered) return;
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;
        if (GameManager2.instance.eliteSystem == null) return;

        if (GameManager2.instance.eliteSystem.eliteValue >= triggerEliteValue)
        {
            triggered = true;
            TrySpawnGrandpa();
        }
    }

    void TrySpawnGrandpa()
    {
        if (eventStarted) return;
        if (npcOnField) return;
        if (waitingToSpawn) return;

        // 阿公屬於 NPC 組
        // 如果狗正在警告、狗在畫面上、施工 / 泥巴在場上、其他 NPC 在場上，阿公先不要生成
        if (Level2SpawnBlockManager.instance != null &&
            !Level2SpawnBlockManager.instance.CanSpawnNPC())
        {
            Debug.Log("【阿北】目前有狗 / 其他 NPC / 障礙物在畫面上，阿公暫時不生成，稍後再檢查");

            retryCoroutine = StartCoroutine(RetrySpawnAfterBlocked());
            return;
        }

        // 保留舊版冷卻管理：如果舊管理器說 NPC 不能出，也先等
        if (Level2ObstacleTimingManager.instance != null &&
            !Level2ObstacleTimingManager.instance.CanTriggerNPC())
        {
            Debug.Log("【阿北】Level2ObstacleTimingManager 判定 NPC 冷卻中，阿公暫時不生成");

            retryCoroutine = StartCoroutine(RetrySpawnAfterBlocked());
            return;
        }

        SpawnGrandpa();
    }

    IEnumerator RetrySpawnAfterBlocked()
    {
        waitingToSpawn = true;

        yield return new WaitForSecondsRealtime(retrySpawnCheckDelay);

        waitingToSpawn = false;

        if (!eventStarted && !npcOnField)
        {
            TrySpawnGrandpa();
        }
    }

    void SpawnGrandpa()
    {
        if (eventStarted) return;
        if (npcOnField) return;

        if (grandpaPrefab == null)
        {
            Debug.LogWarning("【阿北】grandpaPrefab 沒有拖");
            return;
        }

        npcOnField = true;
        npcMarked = false;

        // 阿公真的準備生成時，先登記 NPC 已在畫面上
        // 這樣同一瞬間狗 / 施工 / 泥巴 / 奶奶 / 宣傳人員都不能插進來
        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkNPCSpawned();
            npcMarked = true;
        }

        // 保留舊版管理器：阿公生成後，讓障礙物也錯開一段時間
        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockObstacleBecauseNPC();
        }

        currentGrandpa = Instantiate(grandpaPrefab, spawnPos, Quaternion.identity);

        // 阿公一登場就播放情境三音樂，並暫停原本背景樂
        if (grandpaSortGame != null)
        {
            grandpaSortGame.PlaySituationBGM();
        }
        else
        {
            Debug.LogWarning("【阿北】grandpaSortGame 沒有拖，無法播放情境三音樂");
        }

        GrandpaNPC grandpa = currentGrandpa.GetComponent<GrandpaNPC>();

        if (grandpa != null)
        {
            grandpa.Init(this);
        }
        else
        {
            Debug.LogWarning("【阿北】Prefab 沒有掛 GrandpaNPC");
        }

        if (minLockCoroutine != null)
        {
            StopCoroutine(minLockCoroutine);
        }

        minLockCoroutine = StartCoroutine(GrandpaMinLockRoutine());

        Debug.Log("【阿北】阿公已生成，等待玩家碰撞");
    }

    IEnumerator GrandpaMinLockRoutine()
    {
        yield return new WaitForSecondsRealtime(grandpaScreenLockMinTime);

        // 不在這裡釋放 NPC
        // 因為阿公可能還在畫面上，真正釋放要等碰到或錯過
    }

    // 玩家真的碰到阿公時才開規則
    public void OnGrandpaHitPlayer()
    {
        if (eventStarted) return;

        eventStarted = true;
        npcOnField = false;

        Debug.Log("【阿北】玩家碰到阿公，開始第三關規則");

        StopAllSpawnCoroutines();

        if (currentGrandpa != null)
        {
            Destroy(currentGrandpa);
            currentGrandpa = null;
        }

        ReleaseNPCBlock();

        // 不要在這裡關情境音樂
        // 因為要讓情境三音樂繼續播到 RulePanel、小遊戲、QA 結束

        if (grandpaRuleFlow != null)
        {
            grandpaRuleFlow.OpenRules();
        }
        else
        {
            Debug.LogWarning("【阿北】grandpaRuleFlow 沒有拖");
        }
    }

    // 阿公走完路線但玩家沒碰到：視為錯過
    public void OnGrandpaArrived()
    {
        if (eventStarted) return;

        Debug.Log("【阿北】阿公走完但玩家沒碰到，先恢復原背景樂，等等重新出現");

        npcOnField = false;

        StopAllSpawnCoroutines();

        if (currentGrandpa != null)
        {
            Destroy(currentGrandpa);
            currentGrandpa = null;
        }

        ReleaseNPCBlock();

        // 錯過阿公：停止情境三音樂，恢復原背景樂
        if (grandpaSortGame != null)
        {
            grandpaSortGame.StopSituationBGMAndResumeMainBGM();
        }

        respawnCoroutine = StartCoroutine(RespawnGrandpaAfterDelay());
    }

    IEnumerator RespawnGrandpaAfterDelay()
    {
        yield return new WaitForSecondsRealtime(respawnDelay);

        if (!eventStarted && !npcOnField)
        {
            Debug.Log("【阿北】錯過後重新檢查是否可以生成阿公");
            TrySpawnGrandpa();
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

        Debug.Log("【阿北】阿公 NPC 釋放，其他 NPC / 障礙物可以排隊出現");
    }

    void StopAllSpawnCoroutines()
    {
        waitingToSpawn = false;

        if (retryCoroutine != null)
        {
            StopCoroutine(retryCoroutine);
            retryCoroutine = null;
        }

        if (minLockCoroutine != null)
        {
            StopCoroutine(minLockCoroutine);
            minLockCoroutine = null;
        }
    }

   int ClearObjectsByTag(string targetTag)
{
    int count = 0;

    GameObject[] objects;

    try
    {
        objects = GameObject.FindGameObjectsWithTag(targetTag);
    }
    catch
    {
        Debug.LogWarning("【阿公】Tag 尚未建立，略過清場：" + targetTag);
        return 0;
    }

    foreach (GameObject obj in objects)
    {
        if (obj == null) continue;

        if (obj == this.gameObject) continue;

        if (obj.CompareTag("Player")) continue;

        Destroy(obj);
        count++;
    }

    return count;
}
}