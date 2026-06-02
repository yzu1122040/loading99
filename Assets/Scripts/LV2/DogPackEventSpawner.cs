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
    public float warningX = 2f;
    public float warningY = 11f;

    [Header("野狗位置")]
    public float dogY = 3f;

    [Header("共同 Z 位置")]
    public float spawnZ = 99f;

    [Header("前期 0~30 秒")]
    public float earlyMinInterval = 10f;
    public float earlyMaxInterval = 14f;

    [Header("中期 30~60 秒")]
    public float middleMinInterval = 9f;
    public float middleMaxInterval = 12f;

    [Header("後期 60 秒後")]
    public float lateMinInterval = 8f;
    public float lateMaxInterval = 10.5f;

    [Header("警告時間")]
    public float warningTime = 2f;

    [Header("狗生成後，繼續鎖住其他 NPC / 障礙物幾秒")]
    public float dogScreenLockTime = 7f;

    [Header("如果目前有其他 NPC / 障礙物，幾秒後再檢查一次")]
    public float retrySpawnCheckDelay = 1.5f;

    [Header("野狗速度倍率")]
    public float dogSpeedMultiplier = 4f;

    [Header("警告音效")]
    public AudioClip warningSound;
    public float warningSoundDuration = 2f;
    [Range(0f, 1f)] public float warningVolume = 1f;
    public float warningVolumeScale = 2f;

    [Header("野狗音效")]
    public AudioClip dogSound;
    public float dogSoundDuration = 1.2f;
    [Range(0f, 1f)] public float dogVolume = 1f;
    public float dogVolumeScale = 2f;

    [Header("小孩尖叫音效")]
    public AudioClip childScreamSound;
    public float childScreamDuration = 1.2f;
    [Range(0f, 1f)] public float childScreamVolume = 1f;
    public float childScreamVolumeScale = 2f;

    [Header("踩扁音效")]
    public AudioClip flatSound;
    [Range(0f, 1f)] public float flatVolume = 1f;
    public float flatVolumeScale = 3f;

    private float timer = 0f;
    private float nextEventTime = 0f;
    private float startTime = 0f;
    private bool eventRunning = false;
    private bool obstacleMarked = false;

    void Start()
    {
        startTime = Time.time;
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
            TryStartDogEvent();
        }
    }

    void TryStartDogEvent()
    {
        // 新版：狗屬於障礙物組
        // 如果現在有 NPC / 其他障礙物在畫面上，就先不要生成狗
        if (Level2SpawnBlockManager.instance != null &&
            !Level2SpawnBlockManager.instance.CanSpawnObstacle())
        {
            Debug.Log("【野狗生成】目前有其他 NPC 或障礙物在畫面上，野狗暫時不生成");

            // 往後延一點，避免跟 NPC 擠在同一拍
            timer = Mathf.Max(0f, nextEventTime - retrySpawnCheckDelay);
            return;
        }

        // 保留原本的舊障礙物冷卻管理
        if (Level2ObstacleTimingManager.instance != null &&
            !Level2ObstacleTimingManager.instance.CanTriggerObstacle())
        {
            Debug.Log("【野狗生成】Level2ObstacleTimingManager 判定冷卻中，野狗暫時不生成");

            timer = Mathf.Max(0f, nextEventTime - retrySpawnCheckDelay);
            return;
        }

        StartCoroutine(DogEventRoutine());

        timer = 0f;
        ResetNextEventTime();
    }

    void ResetNextEventTime()
    {
        float playTime = Time.time - startTime;

        if (playTime < 30f)
            nextEventTime = Random.Range(earlyMinInterval, earlyMaxInterval);
        else if (playTime < 60f)
            nextEventTime = Random.Range(middleMinInterval, middleMaxInterval);
        else
            nextEventTime = Random.Range(lateMinInterval, lateMaxInterval);
    }

    IEnumerator DogEventRoutine()
    {
        eventRunning = true;
        obstacleMarked = false;

        // 狗警告一出現，就先鎖住障礙物事件
        // 這樣阿公不會在狗警告期間突然生成
        if (Level2SpawnBlockManager.instance != null)
        {
            Level2SpawnBlockManager.instance.MarkObstacleSpawned();
            obstacleMarked = true;
        }

        // 保留舊版管理器
        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockOtherObstacles();
            Level2ObstacleTimingManager.instance.BlockNPCBecauseObstacle();
        }

        float randomDogX = laneX[Random.Range(0, laneX.Length)];

        GameObject warning = null;

        if (warningPrefab != null)
        {
            warning = Instantiate(
                warningPrefab,
                new Vector3(warningX, warningY, spawnZ),
                Quaternion.identity
            );

            PlaySoundLimited(warningSound, warningSoundDuration, warningVolume, warningVolumeScale);

            yield return new WaitForSeconds(warningTime);
        }
        else
        {
            yield return new WaitForSeconds(warningTime);
        }

        if (warning != null)
            Destroy(warning);

        if (dogPackPrefab != null)
        {
            GameObject dog = Instantiate(
                dogPackPrefab,
                new Vector3(randomDogX, dogY, spawnZ),
                Quaternion.identity
            );

            SlowDownDog(dog);

            DogPackObstacle dogObstacle = dog.GetComponentInChildren<DogPackObstacle>();
            if (dogObstacle != null)
            {
                dogObstacle.flatSound = flatSound;
                dogObstacle.flatVolume = flatVolume;
                dogObstacle.flatVolumeScale = flatVolumeScale;
            }

            PlaySoundLimited(dogSound, dogSoundDuration, dogVolume, dogVolumeScale);
            PlaySoundLimited(childScreamSound, childScreamDuration, childScreamVolume, childScreamVolumeScale);

            Debug.Log("【野狗生成】野狗已生成，適度鎖定，避免 NPC 太快重疊");
        }
        else
        {
            Debug.LogWarning("【DogPackEventSpawner】dogPackPrefab 沒有拖");
        }

        // 綜合版：從 9 秒降到 7 秒
        // 狗不會太密，也讓 NPC 比較有機會出現
        yield return new WaitForSeconds(dogScreenLockTime);

        ReleaseObstacleBlock();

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

    void PlaySoundLimited(AudioClip clip, float duration, float volume, float volumeScale)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempDogAudio");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.spatialBlend = 0f;
        audio.volume = volume;
        audio.PlayOneShot(clip, volumeScale);

        Destroy(temp, duration);
    }

    void ReleaseObstacleBlock()
    {
        if (obstacleMarked)
        {
            obstacleMarked = false;

            if (Level2SpawnBlockManager.instance != null)
            {
                Level2SpawnBlockManager.instance.MarkObstacleGone();
            }

            Debug.Log("【野狗生成】野狗事件釋放，其他 NPC / 障礙物可以排隊出現");
        }
    }

    public void ClearDogEvent()
    {
        StopAllCoroutines();

        eventRunning = false;
        timer = 0f;

        ReleaseObstacleBlock();

        ResetNextEventTime();

        Debug.Log("【野狗生成】ClearDogEvent，清除野狗事件狀態");
    }
}