using UnityEngine;
using System.Collections;

public class DogPackEventSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject warningPrefab;
    public GameObject dogPackPrefab;

    [Header("三條跑道 X 位置")]
    public float[] laneX = { -6f, 0f, 9f };

    [Header("警告位置")]
    public float warningX = 9f;
    public float warningY = 2f;

    [Header("野狗位置")]
    public float dogY = 2f;

    [Header("共同 Z 位置")]
    public float spawnZ = 30f;

    [Header("時間設定")]
    public float eventInterval = 8f;
    public float warningTime = 2f;
    public float blinkInterval = 0.2f;

    [Header("警告音效")]
    public AudioClip warningSound;

    float timer = 0f;
    bool eventRunning = false;
   

    void Update()
    {
        if (FamilySkillManager.obstacleSpawnPaused) return;
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;
        if (PlayerStatus.stopItemMove) return;
        if (eventRunning) return;

        timer += Time.deltaTime;

        if (timer >= eventInterval)
        {
            StartCoroutine(DogEventRoutine());
            timer = 0f;
        }
    }

    IEnumerator DogEventRoutine()
{
    eventRunning = true;

    // 警告固定在中間
    float fixedWarningX = warningX;

    // 野狗隨機選一條跑道
    float randomDogX = laneX[Random.Range(0, laneX.Length)];

    GameObject warning = null;

    if (warningPrefab != null)
    {
        Vector3 warningPos = new Vector3(fixedWarningX, warningY, spawnZ);
        warning = Instantiate(warningPrefab, warningPos, Quaternion.identity);

        PlaySound(warningSound);

        // 如果不要閃爍，用這行
        yield return new WaitForSeconds(warningTime);

        // 如果你要閃爍，才改回這行
        // yield return StartCoroutine(BlinkWarning(warning));
    }
    else
    {
        yield return new WaitForSeconds(warningTime);
    }

    if (warning != null)
    {
        Destroy(warning);
    }

    if (dogPackPrefab != null)
    {
        Vector3 dogPos = new Vector3(randomDogX, dogY, spawnZ);
        Instantiate(dogPackPrefab, dogPos, Quaternion.identity);
    }

    eventRunning = false;
}

    IEnumerator BlinkWarning(GameObject warning)
    {
        SpriteRenderer sr = warning.GetComponentInChildren<SpriteRenderer>();

        float timer = 0f;

        while (timer < warningTime)
        {
            if (sr != null)
            {
                sr.enabled = false;
            }

            yield return new WaitForSeconds(blinkInterval);

            if (sr != null)
            {
                sr.enabled = true;
            }

            yield return new WaitForSeconds(blinkInterval);

            timer += blinkInterval * 2f;
        }

        if (sr != null)
        {
            sr.enabled = true;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            GameObject temp = new GameObject("TempWarningAudio");
            AudioSource audio = temp.AddComponent<AudioSource>();

            audio.clip = clip;
            audio.volume = 0.9f;
            audio.spatialBlend = 0f;
            audio.Play();

            Destroy(temp, clip.length);
        }
    }

    public void ClearDogEvent()
{
    StopAllCoroutines();

    eventRunning = false;
    timer = 0f;

    GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
    foreach (GameObject obj in obstacles)
    {
        Destroy(obj);
    }
}
}