using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    public GameObject treePrefab;

    public float spawnInterval = 2f;

    [Header("隨機偏移")]
    public float randomZRange = 1f;

    float timer = 0f;

    void Start()
    {
        SpawnTree();
    }

    void Update()
    {
        if (GameManager.instance != null &&
            GameManager.instance.gameEnded)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnTree();
            timer = 0f;
        }
    }

    void SpawnTree()
    {
        if (treePrefab == null) return;

        float randomZOffset = Random.Range(-randomZRange, randomZRange);

        Vector3 pos = transform.position;
        pos.z += randomZOffset;

        Instantiate(treePrefab, pos, Quaternion.identity);
    }
}