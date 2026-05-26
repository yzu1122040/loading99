using UnityEngine;
using System.Collections;

public class DogPackEventSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject warningPrefab;
    public GameObject dogPackPrefab;

    [Header("三條跑道 X 位置")]
    public float[] laneX = { -6f, 0f, 6f };

    [Header("警告位置")]
    public float warningX = 6f;
    public float warningY = 2f;

    [Header("野狗位置")]
    public float dogY = 2f;

    [Header("共同 Z 位置")]
    public float spawnZ = 99f;

    [Header("時間設定")]
    public float minEventInterval = 10f;
    public float maxEventInterval = 20f;
    public float warningTime = 2f;

    [Header("野狗速度倍率")]
    public float dogSpeedMultiplier = 0.85f;

    [Header("警告音效")]
    public AudioClip warningSound;
    public float warningSoundDuration = 2f;

    [Header("野狗音效")]
    public AudioClip dogSound;
    public float dogSoundDuration = 1.5f;

    [Header("小孩尖叫音效")]
    public AudioClip childScreamSound;
    public float childScreamDuration = 3f;

    float timer = 0f;
    float nextEventTime = 0f;
    bool eventRunning = false;

    void Start()
    {
        ResetNextEventTime();
    }

    void Update()
    {
        if (FamilySkillManager.obstacleSpawnPaused) return;
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;
        if (PlayerStatus.stopItemMove) return;
        if (eventRunning) return;

        timer += Time.deltaTime;

        if (timer >= nextEventTime)
        {
            if (Level2ObstacleTimingManager.instance != null &&
                !Level2ObstacleTimingManager.instance.CanTriggerObstacle())
            {
                timer = nextEventTime - 2f;
                return;
            }

            StartCoroutine(DogEventRoutine());
            timer = 0f;
            ResetNextEventTime();
        }
    }

    void ResetNextEventTime()
    {
        nextEventTime = Random.Range(minEventInterval, maxEventInterval);
    }

    IEnumerator DogEventRoutine()
    {
        eventRunning = true;

        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockOtherObstacles();
        }

        float randomDogX = laneX[Random.Range(0, laneX.Length)];

        GameObject warning = null;

        if (warningPrefab != null)
        {
            warning = Instantiate(warningPrefab, new Vector3(warningX, warningY, spawnZ), Quaternion.identity);

            PlaySoundLimited(warningSound, warningSoundDuration);

            yield return new WaitForSeconds(warningTime);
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
            GameObject dog = Instantiate(dogPackPrefab, new Vector3(randomDogX, dogY, spawnZ), Quaternion.identity);

            SlowDownDog(dog);

            PlaySoundLimited(dogSound, dogSoundDuration);

            // 警告結束後，小孩看到野狗開始尖叫
            PlaySoundLimited(childScreamSound, childScreamDuration);
        }

        eventRunning = false;
    }

    void SlowDownDog(GameObject dog)
    {
        MonoBehaviour[] scripts = dog.GetComponentsInChildren<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            if (script == null) continue;

            System.Type type = script.GetType();

            var field = type.GetField("moveSpeed");
            if (field != null && field.FieldType == typeof(float))
            {
                float originalSpeed = (float)field.GetValue(script);
                field.SetValue(script, originalSpeed * dogSpeedMultiplier);
                return;
            }

            field = type.GetField("speed");
            if (field != null && field.FieldType == typeof(float))
            {
                float originalSpeed = (float)field.GetValue(script);
                field.SetValue(script, originalSpeed * dogSpeedMultiplier);
                return;
            }
        }
    }

    void PlaySoundLimited(AudioClip clip, float duration)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempDogAudio");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.clip = clip;
        audio.volume = 0.9f;
        audio.spatialBlend = 0f;
        audio.Play();

        Destroy(temp, duration);
    }

    public void ClearDogEvent()
    {
        StopAllCoroutines();

        eventRunning = false;
        timer = 0f;
        ResetNextEventTime();
    }
}