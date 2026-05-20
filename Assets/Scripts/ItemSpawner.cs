using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner : MonoBehaviour
{
    public GameObject heartPrefab;
    public GameObject awardPrefab;
    public GameObject moneyPrefab;
    public GameObject chanceQPrefab;

    public bool canSpawnChanceQ = false;

    public float firstSpawnDelay = 0.8f;
    public float spawnInterval = 0.9f;
    public float maxEmptyTime = 1.5f;
    public int laneIndex;

    [Header("Chance Q 高度（負數往下）")]
    public float chanceQYOffset = -1.2f; // ⭐⭐ 改這裡！關鍵

    public AudioClip emptySound;
    public float emptySoundCooldown = 4f;

    float timer = 0f;
    float emptyTimer = 0f;
    bool firstSpawnDone = false;
    float emptySoundTimer = 0f;

    void Update()
    {
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        CheckSpawnChanceQ();

        timer += Time.deltaTime;

        if (!HasItemOnField())
        {
            emptyTimer += Time.deltaTime;
            emptySoundTimer += Time.deltaTime;

            if (emptyTimer > 1f && emptySoundTimer > emptySoundCooldown)
            {
                PlayEmptySound();
                emptySoundTimer = 0f;
            }
        }
        else
        {
            emptyTimer = 0f;
            emptySoundTimer = 0f;
        }

        float currentInterval = firstSpawnDone ? spawnInterval : firstSpawnDelay;

        if (timer >= currentInterval)
        {
            bool spawned = false;

            if (GameManager.instance.questionChanceOnField)
            {
                timer = 0f;
                return;
            }

            float chance = Random.value;

            if (emptyTimer >= maxEmptyTime)
            {
                SpawnRandomItem();
                spawned = true;
            }
            else if (chance < 0.8f)
            {
                SpawnRandomItem();
                spawned = true;
            }

            if (spawned)
                emptyTimer = 0f;
            else
                emptyTimer += currentInterval;

            timer = 0f;
            firstSpawnDone = true;
        }
    }

    void SpawnRandomItem()
    {
        int count = Random.Range(2, 6);
        float spacing = 3f;

        int mainType = Random.Range(0, 3);
        bool hasSecondType = Random.value < 0.7f;

        int secondType = mainType;

        if (hasSecondType)
        {
            do
            {
                secondType = Random.Range(0, 3);
            }
            while (secondType == mainType);
        }

        int switchIndex = Random.Range(1, count);

        List<int> itemTypes = new List<int>();

        for (int i = 0; i < count; i++)
        {
            int itemType = mainType;

            if (hasSecondType && i >= switchIndex)
                itemType = secondType;

            itemTypes.Add(itemType);
        }

        itemTypes.Sort((a, b) => GetHeightPriority(a).CompareTo(GetHeightPriority(b)));

        for (int i = 0; i < itemTypes.Count; i++)
        {
            int itemType = itemTypes[i];
            GameObject itemToSpawn = GetItemPrefab(itemType);

            if (itemToSpawn == null) continue;

            Vector3 pos = transform.position;
            pos.z += i * spacing;

            if (Mathf.Abs(pos.z - GameManager.instance.blockedZ) < 0.1f)
                continue;

            Instantiate(itemToSpawn, pos, Quaternion.identity);
        }
    }

    void CheckSpawnChanceQ()
    {
        if (!canSpawnChanceQ) return;
        if (chanceQPrefab == null) return;
        if (GameManager.instance == null) return;

        if (GameManager.instance.answeredQuestionCount >= GameManager.instance.needQuestionCount)
        {
            GameManager.instance.questionChanceOnField = false;
            return;
        }

        if (GameManager.instance.timerSystem == null) return;
        if (GameManager.instance.questionSystem == null) return;

        float elapsed = GameManager.instance.timerSystem.elapsedTime;

        if (elapsed < 20f) return;
        if (GameManager.instance.questionChanceOnField) return;
        if (GameManager.instance.questionSystem.questionIsOpen) return;

        if (!GameManager.instance.firstChanceQSpawned)
        {
            GameManager.instance.firstChanceQSpawned = true;
        }
        else
        {
            if (Time.time - GameManager.instance.lastChanceQEndTime < 10f) return;
        }

        int randomLane = Random.Range(0, 3);
        ItemSpawner[] spawners = FindObjectsOfType<ItemSpawner>();

        foreach (ItemSpawner spawner in spawners)
        {
            if (spawner.laneIndex == randomLane)
            {
                Vector3 pos = spawner.transform.position;

                // ⭐⭐ 核心修改：用「直接指定」避免累加錯誤
                pos.y = spawner.transform.position.y + chanceQYOffset;

                GameManager.instance.blockedZ = pos.z;
                Instantiate(chanceQPrefab, pos, Quaternion.identity);

                GameManager.instance.questionChanceOnField = true;
                break;
            }
        }
    }

    GameObject GetItemPrefab(int type)
    {
        if (type == 0)
            return heartPrefab;
        else if (type == 1)
            return awardPrefab;
        else
            return moneyPrefab;
    }

    int GetHeightPriority(int type)
    {
        if (type == 2)
            return 1;
        if (type == 0)
            return 2;
        return 3;
    }

    bool HasItemOnField()
    {
        return GameObject.FindGameObjectsWithTag("Item").Length > 0;
    }

    void PlayEmptySound()
    {
        if (emptySound == null) return;

        GameObject temp = new GameObject("EmptySound");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.clip = emptySound;
        audio.volume = 0.6f;
        audio.spatialBlend = 0f;
        audio.Play();

        Destroy(temp, emptySound.length);
    }
}