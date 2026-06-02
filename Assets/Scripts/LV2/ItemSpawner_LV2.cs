using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner_Level2 : MonoBehaviour
{
    [Header("道具 Prefab")]
    public GameObject timePrefab;
    public GameObject elitePrefab;

    [Header("是否由這個生成器負責自動開任務卡")]
    public bool canOpenQuestion = false;

    [Header("跑道 X 位置")]
    public float[] laneX = { -6f, -2f, 2f, 6f };

    [Header("生成設定")]
    public float firstSpawnDelay = 0.5f;
    public float spawnInterval = 0.75f;
    public float maxEmptyTime = 1.5f;

    [Header("生成位置")]
    public float spawnY = 1f;
    public float spawnZ = 30f;

    [Header("狗狗撞倒後暫停生成時間")]
    public float pauseAfterDogHit = 3f;

    [Header("每批生成格數")]
    public int minCount = 6;
    public int maxCount = 10;
    public float spacing = 2.4f;

    [Header("時間道具機率")]
    [Range(0f, 1f)]
    public float timeChance = 0.18f;

    [Header("時間道具旁邊空幾格")]
    [Tooltip("時間道具前後幾格不生成菁英值，例如 2 = 前兩格、後兩格都空")]
    public int emptySlotsAroundTime = 2;

    [Header("跨道生成規則")]
    [Tooltip("一次最多可以使用幾條跑道")]
    public int maxUsedLaneCount = 4;

    [Tooltip("最多幾條跑道可以有超過 1 顆以上的菁英值")]
    public int maxMultiItemLaneCount = 2;

    [Tooltip("斜線生成機率，越高越常跨道")]
    [Range(0f, 1f)]
    public float diagonalChance = 0.75f;

    [Tooltip("單顆連接點出現機率，越高越容易出現中間一顆連接")]
    [Range(0f, 1f)]
    public float connectorChance = 0.45f;

    [Header("避免連續同起點跑道")]
    public bool avoidSameStartLane = true;

    [Header("空道具音效")]
    public AudioClip emptySound;
    public float emptySoundCooldown = 4f;

    float timer = 0f;
    bool firstSpawnDone = false;

    float pauseTimer = 0f;
    bool wasStoppedByHit = false;

    int lastStartLaneIndex = -1;

    void Update()
    {
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        if (FamilySkillManager.itemSpawnPaused)
        {
            timer = 0f;
            return;
        }

        if (PlayerStatus.stopItemMove)
        {
            wasStoppedByHit = true;
            pauseTimer = pauseAfterDogHit;
            timer = 0f;
            return;
        }

        if (wasStoppedByHit)
        {
            pauseTimer -= Time.deltaTime;

            if (pauseTimer > 0f)
            {
                timer = 0f;
                return;
            }

            wasStoppedByHit = false;
        }

        timer += Time.deltaTime;

        float currentInterval = firstSpawnDone ? spawnInterval : firstSpawnDelay;

        if (timer >= currentInterval)
        {
            SpawnItemPattern();

            timer = 0f;
            firstSpawnDone = true;
        }
    }

    void SpawnItemPattern()
    {
        if (laneX == null || laneX.Length == 0)
        {
            Debug.LogWarning("【ItemSpawner_Level2】laneX 沒有設定跑道位置");
            return;
        }

        int count = Random.Range(minCount, maxCount + 1);

        bool thisBatchHasTime = timePrefab != null && Random.value < timeChance;

        int timeSlotIndex = -1;

        if (thisBatchHasTime)
        {
            int minTimeIndex = Mathf.Clamp(emptySlotsAroundTime, 0, count - 1);
            int maxTimeIndex = Mathf.Clamp(count - 1 - emptySlotsAroundTime, 0, count - 1);

            if (minTimeIndex <= maxTimeIndex)
            {
                timeSlotIndex = Random.Range(minTimeIndex, maxTimeIndex + 1);
            }
            else
            {
                timeSlotIndex = Random.Range(0, count);
            }
        }

        int[] laneForSlot = BuildLanePattern(count);

        for (int i = 0; i < count; i++)
        {
            int laneIndex = laneForSlot[i];

            if (laneIndex < 0 || laneIndex >= laneX.Length) continue;

            Vector3 pos = new Vector3(laneX[laneIndex], spawnY, spawnZ);
            pos.z += i * spacing;

            if (thisBatchHasTime && i == timeSlotIndex)
            {
                SpawnOne(timePrefab, pos);
                continue;
            }

            if (thisBatchHasTime && Mathf.Abs(i - timeSlotIndex) <= emptySlotsAroundTime)
            {
                continue;
            }

            if (elitePrefab != null)
            {
                SpawnOne(elitePrefab, pos);
            }
        }
    }

    int[] BuildLanePattern(int count)
    {
        int[] result = new int[count];

        int laneCount = laneX.Length;

        int usableLaneCount = Mathf.Clamp(maxUsedLaneCount, 1, laneCount);
        int multiLaneLimit = Mathf.Clamp(maxMultiItemLaneCount, 1, usableLaneCount);

        bool useDiagonal = Random.value < diagonalChance;

        int startLane = GetRandomStartLaneIndex();

        int direction = 0;

        if (useDiagonal)
        {
            direction = Random.value < 0.5f ? -1 : 1;

            if (startLane <= 0) direction = 1;
            if (startLane >= laneCount - 1) direction = -1;
        }

        List<int> usedLanes = new List<int>();
        List<int> multiLanes = new List<int>();

        int currentLane = startLane;

        for (int i = 0; i < count; i++)
        {
            // 預設先用目前跑道
            int targetLane = currentLane;

            // 如果啟用斜線，偶爾跨到下一道
            if (useDiagonal && i > 0)
            {
                bool shouldMoveLane = Random.value < connectorChance;

                if (shouldMoveLane)
                {
                    int nextLane = currentLane + direction;

                    if (nextLane < 0 || nextLane >= laneCount)
                    {
                        direction *= -1;
                        nextLane = currentLane + direction;
                    }

                    nextLane = Mathf.Clamp(nextLane, 0, laneCount - 1);

                    // 如果這次跨道會讓使用跑道數超過限制，就不要跨
                    if (usedLanes.Contains(nextLane) || usedLanes.Count < usableLaneCount)
                    {
                        targetLane = nextLane;
                    }
                }
            }

            // 檢查這條跑道目前已經用了幾顆
            int targetLaneUsedCount = CountLaneUsed(result, i, targetLane);

            // 如果這條跑道已經有 1 顆，再放就會變成「超過一顆的跑道」
            bool willBecomeMultiLane = targetLaneUsedCount == 1 && !multiLanes.Contains(targetLane);

            // 如果超過 1 顆的跑道數已經滿了，就不能再讓新的跑道變成多顆
            if (willBecomeMultiLane && multiLanes.Count >= multiLaneLimit)
            {
                int alternativeLane = FindAllowedLane(result, i, usedLanes, multiLanes, usableLaneCount, multiLaneLimit);

                if (alternativeLane != -1)
                {
                    targetLane = alternativeLane;
                }
            }

            // 記錄使用跑道
            if (!usedLanes.Contains(targetLane))
            {
                usedLanes.Add(targetLane);
            }

            int finalUsedCount = CountLaneUsed(result, i, targetLane);

            if (finalUsedCount >= 1 && !multiLanes.Contains(targetLane))
            {
                multiLanes.Add(targetLane);
            }

            result[i] = targetLane;
            currentLane = targetLane;
        }

        return result;
    }

    int CountLaneUsed(int[] array, int untilIndex, int lane)
    {
        int count = 0;

        for (int i = 0; i < untilIndex; i++)
        {
            if (array[i] == lane)
            {
                count++;
            }
        }

        return count;
    }

    int FindAllowedLane(
        int[] currentPattern,
        int untilIndex,
        List<int> usedLanes,
        List<int> multiLanes,
        int usableLaneCount,
        int multiLaneLimit
    )
    {
        List<int> candidates = new List<int>();

        for (int lane = 0; lane < laneX.Length; lane++)
        {
            int usedCount = CountLaneUsed(currentPattern, untilIndex, lane);

            // 完全沒用過的跑道可以放一顆，但不能超過總跑道使用數
            if (usedCount == 0)
            {
                if (usedLanes.Contains(lane) || usedLanes.Count < usableLaneCount)
                {
                    candidates.Add(lane);
                }
            }
            // 已經是多顆跑道的，可以繼續放
            else if (multiLanes.Contains(lane))
            {
                candidates.Add(lane);
            }
            // 只有一顆的跑道，如果 multiLane 還沒滿，也可以放
            else if (usedCount == 1 && multiLanes.Count < multiLaneLimit)
            {
                candidates.Add(lane);
            }
        }

        if (candidates.Count == 0)
        {
            return -1;
        }

        return candidates[Random.Range(0, candidates.Count)];
    }

    int GetRandomStartLaneIndex()
    {
        if (laneX.Length == 1)
        {
            lastStartLaneIndex = 0;
            return 0;
        }

        int newLaneIndex = Random.Range(0, laneX.Length);

        if (avoidSameStartLane && lastStartLaneIndex != -1)
        {
            int safety = 0;

            while (newLaneIndex == lastStartLaneIndex && safety < 10)
            {
                newLaneIndex = Random.Range(0, laneX.Length);
                safety++;
            }
        }

        lastStartLaneIndex = newLaneIndex;
        return newLaneIndex;
    }

    void SpawnOne(GameObject prefab, Vector3 pos)
    {
        if (prefab == null) return;

        GameObject item = Instantiate(prefab, pos, Quaternion.identity);
        item.tag = "Item";
    }
}