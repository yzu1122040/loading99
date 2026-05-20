using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    public GameObject treePrefab;
    public float spawnInterval = 2f;

    float timer = 0f;

    void Start()
    {
        SpawnTree(); // 一開始先生成一次
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnTree();
            timer = 0f;
        }
    }

    void SpawnTree()
    {
        float randomZOffset = Random.Range(-1f, 1f);

        Vector3 pos = transform.position;
        pos.z += randomZOffset;

        Instantiate(treePrefab, pos, Quaternion.identity);
    }
}