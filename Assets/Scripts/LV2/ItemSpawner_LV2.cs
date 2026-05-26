using UnityEngine;

public class ItemSpawner_Level2 : MonoBehaviour
{
    public GameObject timePrefab;
    public GameObject elitePrefab;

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
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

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

            if (emptyTimer >= maxEmptyTime || Random.value < 0.8f)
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

        float emptyChance = 0.3f;
        float timeChance = 0.2f;

        bool spawnTime = Random.value < timeChance;

        if (spawnTime && Random.value < 0.5f)
        {
            SpawnOne(timePrefab, transform.position);
            return;
        }

        bool hasEliteSpawned = false;

        for (int i = 0; i < count; i++)
        {
            GameObject itemToSpawn = null;

            if (spawnTime && i == count - 1)
            {
                itemToSpawn = timePrefab;
            }
            else
            {
                if (Random.value < emptyChance)
                    continue;

                itemToSpawn = elitePrefab;
                hasEliteSpawned = true;
            }

            if (itemToSpawn == null) continue;

            Vector3 pos = transform.position;
            pos.z += i * spacing;

            SpawnOne(itemToSpawn, pos);
        }

        if (!spawnTime && !hasEliteSpawned)
        {
            SpawnOne(elitePrefab, transform.position);
        }

        if (spawnTime && !hasEliteSpawned)
        {
            SpawnOne(elitePrefab, transform.position);
        }
    }

    void SpawnOne(GameObject prefab, Vector3 pos)
    {
        if (prefab == null) return;

        GameObject item = Instantiate(prefab, pos, Quaternion.identity);
        item.tag = "Item";

        Debug.Log("生成道具：" + item.name + " 位置：" + pos);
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