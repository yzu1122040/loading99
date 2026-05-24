using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject starPrefab;

    [Header("幾秒生成一顆")]
    public float spawnInterval = 3f;

    [Header("三條跑道 X 位置")]
    public float leftLaneX = -2.5f;
    public float middleLaneX = 0f;
    public float rightLaneX = 2.5f;

    [Header("生成位置")]
    public float spawnY = 1.2f;
    public float spawnZ = 25f;

    private float timer = 0f;
    private int lastLane = -1;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameEnded)
            return;

        // 答完 5 題才停止生成
        if (GameManager.instance != null &&
            GameManager.instance.answeredQuestionCount >= GameManager.instance.needQuestionCount)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnStar();
            timer = 0f;
        }
    }

    void SpawnStar()
    {
        if (starPrefab == null)
        {
            Debug.LogWarning("Star Prefab 沒有拖進 StarSpawner");
            return;
        }

        int randomLane = Random.Range(0, 3);

        if (randomLane == lastLane)
            randomLane = (randomLane + 1) % 3;

        lastLane = randomLane;

        float x = middleLaneX;

        if (randomLane == 0)
            x = leftLaneX;
        else if (randomLane == 2)
            x = rightLaneX;

        Vector3 pos = new Vector3(x, spawnY, spawnZ);

        GameObject star = Instantiate(starPrefab, pos, Quaternion.identity);
        star.SetActive(true);

        Debug.Log("生成星星，跑道：" + randomLane);
    }
}