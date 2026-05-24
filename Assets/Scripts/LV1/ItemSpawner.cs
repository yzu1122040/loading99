using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject pillarPrefab;
    public GameObject chanceQPrefab;

    [Header("生成設定")]
    public float spawnInterval = 2f;
    public float chanceQInterval = 10f;

    [Header("生成範圍")]
    public float leftX = -6f;
    public float rightX = 6f;
    public float spawnZ = 30f;

    float pillarTimer;
    float chanceQTimer;

    void Update()
    {
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        pillarTimer += Time.deltaTime;
        chanceQTimer += Time.deltaTime;

        // 天堂柱子生成
        if (pillarTimer >= spawnInterval)
        {
            SpawnPillars();
            pillarTimer = 0f;
        }

        // 星星生成
        if (chanceQTimer >= chanceQInterval)
        {
            SpawnChanceQ();
            chanceQTimer = 0f;
        }
    }

    void SpawnPillars()
    {
        Vector3 leftPos = new Vector3(leftX, 0f, spawnZ);
        Vector3 rightPos = new Vector3(rightX, 0f, spawnZ);

        Instantiate(pillarPrefab, leftPos, Quaternion.identity);
        Instantiate(pillarPrefab, rightPos, Quaternion.identity);
    }

    void SpawnChanceQ()
    {
        if (chanceQPrefab == null) return;

        Vector3 pos = new Vector3(0f, 0f, spawnZ);

        Instantiate(chanceQPrefab, pos, Quaternion.identity);

        GameManager.instance.questionChanceOnField = true;
    }
}