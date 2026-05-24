using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("障礙物")]
    public GameObject constructionPrefab;
    public GameObject mudPrefab;


    [Header("生成設定")]
    public float spawnInterval = 4f;
    public float spawnZ = 30f;
    public float spawnY = 0f;

    [Header("跑道 X 位置")]
    public float[] laneX = { -3f, 0f, 3f };

     [Header("生成機率")]
    public float spawnChance = 0.6f;          // 有沒有生成障礙物
    public float constructionChance = 0.6f;   // 生成時，有多少機率是施工區

    float timer = 0f;

    void Update()
    {
        if (FamilySkillManager.obstacleSpawnPaused) return;
        if (GameManager2.instance != null && GameManager2.instance.gameEnded) return;
        if (PlayerStatus.stopItemMove) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        float chance = Random.Range(0f, 1f);

        // 40% 機率不生成，保留空路
        if (chance > spawnChance)
        {
            return;
        }

        int randomLane = Random.Range(0, laneX.Length);
        Vector3 spawnPos = new Vector3(laneX[randomLane], spawnY, spawnZ);

        // 決定這次要生施工區還是泥土路
        float obstacleChance = Random.Range(0f, 1f);

        if (obstacleChance < constructionChance)
        {
            if (constructionPrefab != null)
            {
                Instantiate(constructionPrefab, spawnPos, Quaternion.identity);
            }
        }
        else
        {
            if (mudPrefab != null)
            {
                Instantiate(mudPrefab, spawnPos, Quaternion.identity);
            }
        }
    }
}