using UnityEngine;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("障礙物")]
    public GameObject constructionPrefab;
    public GameObject mudPrefab;

    [Header("生成位置")]
    public float spawnZ = 30f;
    public float spawnY = 0f;

    [Header("跑道 X 位置")]
    public float[] laneX = { -3f, 0f, 3f };

    [Header("前期 0~30 秒")]
    public float earlyInterval = 3.2f;
    public float earlySpawnChance = 0.9f;

    [Header("中期 30~60 秒")]
    public float middleInterval = 2.3f;
    public float middleSpawnChance = 1f;

    [Header("後期 60 秒後")]
    public float lateInterval = 1.6f;
    public float lateSpawnChance = 1f;

    [Header("施工區機率 0~1，0.5 = 一半機率施工，一半機率泥巴")]
    [Range(0f, 1f)]
    public float constructionChance = 0.5f;

    [Header("障礙物生成後，鎖住其他 NPC / 障礙物幾秒")]
    public float obstacleScreenLockTime = 2.7f;

    [Header("如果目前有其他 NPC / 障礙物，幾秒後再檢查一次")]
    public float retrySpawnCheckDelay = 0.7f;

    private float timer = 0f;
    private float startTime = 0f;
    private bool obstacleMarked = false;
    private Coroutine releaseCoroutine;

    void Start()
    {
        startTime = Time.time;
        timer = 0f;
    }

    void Update()
    {
        if (FamilySkillManager.obstacleSpawnPaused) return;
        if (GameManager2.instance != null && GameManager2.instance.gameEnded) return;
        if (PlayerStatus.stopItemMove) return;

        timer += Time.deltaTime;

        if (timer >= GetCurrentInterval())
        {
            TrySpawnObstacle();
        }
    }

    float GetCurrentInterval()
    {
        float playTime = Time.time - startTime;

        if (playTime < 30f) return earlyInterval;
        if (playTime < 60f) return middleInterval;
        return lateInterval;
    }

    float GetCurrentSpawnChance()
    {
        float playTime = Time.time - startTime;

        if (playTime < 30f) return earlySpawnChance;
        if (playTime < 60f) return middleSpawnChance;
        return lateSpawnChance;
    }

    void TrySpawnObstacle()
    {
        // 施工 / 泥巴屬於障礙物組
        // 如果現在有奶奶、宣傳人員、阿公、狗、其他障礙物在畫面上，就先不要生成
        if (Level2SpawnBlockManager.instance != null &&
            !Level2SpawnBlockManager.instance.CanSpawnObstacle())
        {
            Debug.Log("【障礙物生成】目前有其他 NPC 或障礙物在畫面上，施工 / 泥巴暫時不生成");
            timer = Mathf.Max(0f, GetCurrentInterval() - retrySpawnCheckDelay);
            return;
        }

        // 保留你原本的舊冷卻管理
        if (Level2ObstacleTimingManager.instance != null &&
            !Level2ObstacleTimingManager.instance.CanTriggerObstacle())
        {
            Debug.Log("【障礙物生成】Level2ObstacleTimingManager 判定冷卻中，施工 / 泥巴暫時不生成");
            timer = Mathf.Max(0f, GetCurrentInterval() - retrySpawnCheckDelay);
            return;
        }

        bool spawned = SpawnObstacle();

        if (spawned)
        {
            timer = 0f;
        }
        else
        {
            timer = 0f;
        }
    }

    bool SpawnObstacle()
    {
        if (Random.Range(0f, 1f) > GetCurrentSpawnChance())
        {
            Debug.Log("【障礙物生成】這次機率沒中，不生成施工 / 泥巴");
            return false;
        }

        if (laneX == null || laneX.Length == 0)
        {
            Debug.LogWarning("【ObstacleSpawner】laneX 沒有設定跑道位置");
            return false;
        }

        int randomLane = Random.Range(0, laneX.Length);
        Vector3 spawnPos = new Vector3(laneX[randomLane], spawnY, spawnZ);

        GameObject spawnedObstacle = null;

        if (Random.Range(0f, 1f) < constructionChance)
        {
            if (constructionPrefab != null)
            {
                spawnedObstacle = Instantiate(constructionPrefab, spawnPos, Quaternion.identity);
                Debug.Log("【障礙物生成】生成施工障礙物");
            }
            else
            {
                Debug.LogWarning("【ObstacleSpawner】constructionPrefab 沒有拖");
            }
        }
        else
        {
            if (mudPrefab != null)
            {
                spawnedObstacle = Instantiate(mudPrefab, spawnPos, Quaternion.identity);
                Debug.Log("【障礙物生成】生成泥巴障礙物");
            }
            else
            {
                Debug.LogWarning("【ObstacleSpawner】mudPrefab 沒有拖");
            }
        }

        if (spawnedObstacle == null)
        {
            return false;
        }

        // 施工 / 泥巴真的生成後，登記障礙物已經在畫面上
        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkObstacleSpawned();
            obstacleMarked = true;
        }

        // 保留你原本的舊障礙物管理
        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockOtherObstacles();
        }

        // 生成後鎖一段時間，避免它還在畫面上時，NPC 或狗又生成
        if (releaseCoroutine != null)
        {
            StopCoroutine(releaseCoroutine);
        }

        releaseCoroutine = StartCoroutine(ReleaseObstacleAfterDelay());

        return true;
    }

    IEnumerator ReleaseObstacleAfterDelay()
    {
        yield return new WaitForSeconds(obstacleScreenLockTime);

        ReleaseObstacleBlock();
    }

    void ReleaseObstacleBlock()
    {
        if (!obstacleMarked) return;

        obstacleMarked = false;

        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkObstacleGone();
        }

        Debug.Log("【障礙物生成】施工 / 泥巴鎖定結束，其他 NPC / 障礙物可以排隊出現");
    }

    public void ClearObstacleSpawnState()
    {
        if (releaseCoroutine != null)
        {
            StopCoroutine(releaseCoroutine);
            releaseCoroutine = null;
        }

        ReleaseObstacleBlock();

        timer = 0f;

        Debug.Log("【障礙物生成】清除施工 / 泥巴生成狀態");
    }
}