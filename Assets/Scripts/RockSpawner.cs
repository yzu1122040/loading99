using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    public GameObject rockPrefab;

    public float spawnInterval = 2f;

    public float minX = -5f;
    public float maxX = 5f;

    public float minZ = 30f;
    public float maxZ = 80f;

    public float spawnY = -2f;

    float timer = 0f;

    void Update()
    {
        timer += Time.unscaledDeltaTime; // ⭐ 不受暫停影響

        if (timer >= spawnInterval)
        {
            SpawnRock();
            timer = 0f;
        }
    }

    void SpawnRock()
    {
        if (rockPrefab == null)
        {
            Debug.LogWarning("❌ rockPrefab 沒拖");
            return;
        }

        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);

        Vector3 pos = new Vector3(randomX, spawnY, randomZ);

        Instantiate(rockPrefab, pos, Quaternion.identity);

        Debug.Log("🪨 石頭生成：" + pos + " timeScale=" + Time.timeScale);
    }
}