using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FamilySkillManager : MonoBehaviour
{
    [Header("壓力系統")]
    public StressSystem2 stressSystem;

    [Header("技能設定")]
    public float skillDuration = 8f;
    public float pressureCost = 100f;

    [Header("菁英家庭：加速設定")]
    public float speedMultiplier = 2f;

    [Header("有愛家庭：三跑道生成菁英值")]
    public GameObject elitePrefab;
    public Transform[] lanePoints;
    public float eliteSpawnZ = 25f;
    public float eliteSpawnY = 2f;

    [Header("有愛家庭：菁英值布滿設定")]
    public Transform player;
    public int eliteRows = 10;
    public float eliteSpacingZ = 1.5f;
    public float eliteStartOffsetZ = 3f;

    [Header("有愛家庭：布滿範圍")]
    public float eliteNearZ = -5f;
    public float eliteFarZ = 50f;

    List<GameObject> loveSkillElites = new List<GameObject>();

    public static bool ignoreObstacle = false;
    public static bool magnetActive = false;
    public static bool obstacleSpawnPaused = false;

    bool skillRunning = false;
    public static bool eliteSprintActive = false;
    public static bool itemSpawnPaused = false;
    public static float magnetSpeed = 80f;
    public static float magnetRange = 25f;
    public static float eliteSpeedMultiplier = 2f;

    void Start()
    {
        Debug.Log("FamilySkillManager 啟動成功");
        Debug.Log("第二關讀到家庭：" + IdentityData.finalFamily);
        Debug.Log("第二關讀到家庭類型：" + IdentityData.finalFamilyType);
        Debug.Log("第二關讀到技能：" + IdentityData.finalSkill);
    }

    void Update()
    {
        if (skillRunning) return;
        if (Time.timeScale == 0f) return;

        if (stressSystem == null)
        {
            Debug.LogError("FamilySkillManager 沒有拖 StressSystem！");
            return;
        }

        if (!stressSystem.IsFullStress()) return;

        bool pressA = Input.GetKey(KeyCode.A) || InputSimulator.leftPressed;
        bool pressD = Input.GetKey(KeyCode.D) || InputSimulator.rightPressed;

        if (pressA && pressD)
        {
            Debug.Log("壓力達標，A + D 發動家庭技能");
            UseSkill();
        }

    }

    void UseSkill()
    {
        Debug.Log("UseSkill() 已經被呼叫");

        skillRunning = true;
        if (PlayerVisual.instance != null)
{
    PlayerVisual.instance.ShowSkillEffect();
}
else
{
    Debug.LogWarning("PlayerVisual.instance 沒抓到");
}

        if (stressSystem != null)
        {
            stressSystem.StartReduceStressOverTime(skillDuration);
        }

        int familyType = IdentityData.finalFamilyType;

        Debug.Log("從 IdentityData 抓到家庭類型：" + familyType);
        Debug.Log("從 IdentityData 抓到技能：" + IdentityData.finalSkill);

        if (familyType == 0)
        {
            Debug.LogWarning("IdentityData 沒有家庭資料，預設使用菁英家庭");
            familyType = 2;
        }

        if (familyType == 1)
        {
            Debug.Log("目前家庭：豪門家庭，發動技能：吸星大法");
            StartCoroutine(RichFamilySkill());
        }
        else if (familyType == 2)
        {
            Debug.Log("目前家庭：菁英家庭，發動技能：加速衝刺 + 無視障礙");
            StartCoroutine(EliteFamilySkill());
        }
        else if (familyType == 3)
        {
            Debug.Log("目前家庭：溫馨家庭，發動技能：菁英值爆滿 + 障礙物消失");
            StartCoroutine(LoveFamilySkill());
        }
        else
        {
            Debug.LogWarning("家庭類型錯誤：" + familyType + "，預設發動菁英家庭技能");
            StartCoroutine(EliteFamilySkill());
        }
    }

    IEnumerator EliteFamilySkill()
    {
        Debug.Log("菁英家庭技能開始：ItemMove 加速衝刺 + 無視障礙");

        ignoreObstacle = true;
        eliteSpeedMultiplier = speedMultiplier;
        eliteSprintActive = true;

        yield return new WaitForSeconds(skillDuration);

        eliteSprintActive = false;
        ignoreObstacle = false;
        skillRunning = false;

        Debug.Log("菁英家庭技能結束：ItemMove 速度恢復");
        PlayerVisual.instance.HideSkillEffect();
    }

    IEnumerator RichFamilySkill()
    {
        Debug.Log("豪門家庭技能開始：吸星大法，道具往玩家吸過來");

        magnetActive = true;
        magnetRange = 25f;
        magnetSpeed = 80f;

        yield return new WaitForSeconds(skillDuration);

        magnetActive = false;
        skillRunning = false;

        Debug.Log("豪門家庭技能結束");
        PlayerVisual.instance.HideSkillEffect();
    }

    IEnumerator LoveFamilySkill()
    {
        Debug.Log("溫馨家庭技能開始：8秒內持續布滿三道菁英值 + 暫停一般生成");

        itemSpawnPaused = true;
        obstacleSpawnPaused = true;

        DogPackEventSpawner[] dogSpawners = FindObjectsOfType<DogPackEventSpawner>();
        foreach (DogPackEventSpawner dogSpawner in dogSpawners)
        {
            dogSpawner.ClearDogEvent();
        }

        ClearAllObstacles();

        float timer = 0f;

        while (timer < skillDuration)
        {
            SpawnLoveSkillElites();
            yield return new WaitForSeconds(0.5f);
            timer += 0.5f;
        }

        ClearLoveSkillElites();

        itemSpawnPaused = false;
        obstacleSpawnPaused = false;
        skillRunning = false;

        Debug.Log("溫馨家庭技能結束，恢復一般生成");
        PlayerVisual.instance.HideSkillEffect();
    }

    void ClearAllObstacles()
    {
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

        for (int i = 0; i < obstacles.Length; i++)
        {
            Destroy(obstacles[i]);
        }

        Debug.Log("已清除障礙物數量：" + obstacles.Length);
    }

    void SpawnLoveSkillElites()
    {
        ClearLoveSkillElites();

        if (elitePrefab == null)
        {
            Debug.LogWarning("Elite Prefab 沒有拖，無法生成菁英值");
            return;
        }

        if (lanePoints == null || lanePoints.Length == 0)
        {
            Debug.LogWarning("Lane Points 沒有設定，無法生成三跑道菁英值");
            return;
        }

        float nearZ = eliteNearZ;
        float farZ = eliteFarZ;

        for (int row = 0; row < eliteRows; row++)
        {
            float t = 0f;

            if (eliteRows > 1)
                t = (float)row / (eliteRows - 1);

            float z = Mathf.Lerp(nearZ, farZ, t);

            for (int lane = 0; lane < lanePoints.Length; lane++)
            {
                if (lanePoints[lane] == null) continue;

                Vector3 pos = new Vector3(
                    lanePoints[lane].position.x,
                    eliteSpawnY,
                    z
                );

                GameObject elite = Instantiate(elitePrefab, pos, Quaternion.identity);
                loveSkillElites.Add(elite);
            }
        }

        Debug.Log("溫馨家庭：生成菁英值數量：" + loveSkillElites.Count);
    }

    void ClearLoveSkillElites()
    {
        for (int i = 0; i < loveSkillElites.Count; i++)
        {
            if (loveSkillElites[i] != null)
            {
                Destroy(loveSkillElites[i]);
            }
        }

        loveSkillElites.Clear();
    }

    public static float GetNPCSpeedMultiplier()
{
    if (eliteSprintActive)
    {
        return eliteSpeedMultiplier;
    }

    return 1f;
}
}