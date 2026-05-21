using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner_Level2 : MonoBehaviour
{
    public GameObject timePrefab;   // 時間道具
    public GameObject elitePrefab;  // 菁英值道具

    [Header("是否由這條跑道負責自動開任務卡")]
    public bool canOpenQuestion = false;

    public float firstSpawnDelay = 0.8f;
    public float spawnInterval = 0.9f;
    public float maxEmptyTime = 1.5f;
    public int laneIndex;

    public AudioClip emptySound;
    public float emptySoundCooldown = 4f;

    float timer = 0f;
    float emptyTimer = 0f;
    bool firstSpawnDone = false;
    float emptySoundTimer = 0f;

    void Update()
    {
        if (FamilySkillManager.itemSpawnPaused) return;
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        CheckAutoOpenQuestion();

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
    int count = Random.Range(2, 6); // 一串最多 2~5 格
    float spacing = 3f;

    float emptyChance = 0.3f; // 30% 空格
    float timeChance = 0.2f;  // 20% 機率這串會有時間道具

    bool spawnTime = Random.value < timeChance;

    // 情況一：時間道具單獨出現
    if (spawnTime && Random.value < 0.5f)
    {
        Vector3 pos = transform.position;
        Instantiate(timePrefab, pos, Quaternion.identity);
        return;
    }

    // 情況二：一串菁英值，時間道具只能在最後
    bool hasEliteSpawned = false;

    for (int i = 0; i < count; i++)
    {
        GameObject itemToSpawn = null;

        // 最後一格，如果這串有時間道具，就生時間
        if (spawnTime && i == count - 1)
        {
            itemToSpawn = timePrefab;
        }
        else
        {
            // 中間可以有空格
            if (Random.value < emptyChance)
            {
                continue;
            }

            itemToSpawn = elitePrefab;
            hasEliteSpawned = true;
        }

        if (itemToSpawn == null) continue;

        Vector3 pos = transform.position;
        pos.z += i * spacing;

        Instantiate(itemToSpawn, pos, Quaternion.identity);
    }

    // 如果這串沒有時間，也剛好全部空掉，就強制生一個菁英值
    if (!spawnTime && !hasEliteSpawned)
    {
        Vector3 pos = transform.position;
        Instantiate(elitePrefab, pos, Quaternion.identity);
    }

    // 如果有時間在最後，但前面都空掉，強制在第一格補一個菁英值
    // 這樣時間才真的像是在「隊伍最後」
    if (spawnTime && !hasEliteSpawned)
    {
        Vector3 pos = transform.position;
        Instantiate(elitePrefab, pos, Quaternion.identity);
    }
}

    void CheckAutoOpenQuestion()
    {
        if (!canOpenQuestion) return;
        if (GameManager.instance == null) return;

        if (GameManager.instance.answeredQuestionCount >= GameManager.instance.needQuestionCount)
            return;

        if (GameManager.instance.timerSystem == null) return;
        if (GameManager.instance.questionSystem == null) return;

        float elapsed = GameManager.instance.timerSystem.elapsedTime;

        // 20秒前不出任務卡
        if (elapsed < 20f) return;

        // 題目正在開，就不要再開
        if (GameManager.instance.questionSystem.questionIsOpen) return;

        // 第一張直接出，後面間隔10秒
        if (!GameManager.instance.firstChanceQSpawned)
        {
            GameManager.instance.firstChanceQSpawned = true;
        }
        else
        {
            if (Time.time - GameManager.instance.lastChanceQEndTime < 10f)
                return;
        }

        // 第二關：直接開任務卡
        GameManager.instance.questionSystem.OpenQuestion();
    }

    int GetRandomItemType()
{
    // 0 = 時間
    // 1 = 菁英值
    return Random.value < 0.8f ? 1 : 0;
}

    GameObject GetItemPrefab(int type)
    {
        if (type == 0)
            return timePrefab;
        else
            return elitePrefab;
            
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