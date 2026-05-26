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

    // 給其他腳本讀取的技能狀態
    public static bool ignoreObstacle = false;       // 菁英家庭：無視障礙
    public static bool magnetActive = false;         // 有錢家庭：吸道具
    public static bool obstacleSpawnPaused = false;  // 有愛家庭：暫停障礙物生成

    bool skillRunning = false;
    public static bool eliteSprintActive = false;
    public static bool itemSpawnPaused = false;
    public static float magnetSpeed = 80f;
    public static float magnetRange = 25f;
    public static float eliteSpeedMultiplier = 2f;

    void Start()
    {
        Debug.Log("FamilySkillManager 啟動成功");
    }

   void Update()
{
    if (skillRunning) return;

    // 情境題、小遊戲、規則暫停時，不允許放技能
    if (Time.timeScale == 0f) return;

    if (stressSystem == null)
    {
        Debug.LogError("FamilySkillManager 沒有拖 StressSystem！");
        return;
    }

    // 壓力值沒有達到 StressSystem 設定的門檻，就不能發動
    if (!stressSystem.IsFullStress()) return;

    // 同時按 A + D 發動技能
    if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
    {
        Debug.Log("壓力達標，A + D 發動家庭技能");
        UseSkill();
    }
}

    void UseSkill()
    {
        Debug.Log("UseSkill() 已經被呼叫");

        skillRunning = true;

        // 如果是正式 A+D 發動，扣壓力值
        // Space 測試也會扣，如果不想測試扣壓力，可以先註解這行
       if (stressSystem != null)
        {
            stressSystem.StartReduceStressOverTime(skillDuration);
        }


      int familyType = 1; // 預設菁英家庭

if (GameManager.instance != null)
{
    familyType = GameManager.instance.finalFamilyType;
    Debug.Log("從 GameManager 抓到家庭類型：" + familyType);
}
else
{
    Debug.LogWarning("抓不到 GameManager，使用預設家庭類型 1");
}

if (familyType == 1)
{
    Debug.Log("目前家庭：菁英家庭，發動技能：加速衝刺 + 無視障礙");
    StartCoroutine(EliteFamilySkill());
}
else if (familyType == 2)
{
    Debug.Log("目前家庭：有錢家庭，發動技能：吸星大法");
    StartCoroutine(RichFamilySkill());
}
else if (familyType == 3)
{
    Debug.Log("目前家庭：有愛家庭，發動技能：菁英值爆滿 + 障礙物消失");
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
}
   IEnumerator RichFamilySkill()
{
    Debug.Log("有錢家庭技能開始：吸星大法，道具往玩家吸過來");

    magnetActive = true;
    magnetRange = 25f;
    magnetSpeed = 80f;

    yield return new WaitForSeconds(skillDuration);

    magnetActive = false;
    skillRunning = false;

    Debug.Log("有錢家庭技能結束");
}

    IEnumerator LoveFamilySkill()
{
    Debug.Log("有愛家庭技能開始：8秒內持續布滿三道菁英值 + 暫停一般生成");

    // 暫停一般道具生成
    itemSpawnPaused = true;

    // 暫停障礙物生成
    obstacleSpawnPaused = true;

    // 一開始就取消野狗事件，不要放在技能結束
    DogPackEventSpawner[] dogSpawners = FindObjectsOfType<DogPackEventSpawner>();
    foreach (DogPackEventSpawner dogSpawner in dogSpawners)
    {
        dogSpawner.ClearDogEvent();
    }

    // 清掉場上障礙物
    ClearAllObstacles();

    float timer = 0f;

    while (timer < skillDuration)
    {
        SpawnLoveSkillElites();

        yield return new WaitForSeconds(0.5f);

        timer += 0.5f;
    }

    // 清掉技能生成的菁英值
    ClearLoveSkillElites();

    // 恢復生成
    itemSpawnPaused = false;
    obstacleSpawnPaused = false;

    skillRunning = false;

    Debug.Log("有愛家庭技能結束，恢復一般生成");
}

   void SpawnEliteOnAllLanes()
{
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

    Debug.Log("有愛家庭：開始布滿三跑道菁英值");

    for (int row = 0; row < eliteRows; row++)
    {
        for (int lane = 0; lane < lanePoints.Length; lane++)
        {
            if (lanePoints[lane] == null)
            {
                Debug.LogWarning("Lane Point 第 " + lane + " 個是空的");
                continue;
            }

            Vector3 pos = new Vector3(
                lanePoints[lane].position.x,
                eliteSpawnY,
                eliteSpawnZ + row * eliteSpacingZ
            );

            Instantiate(elitePrefab, pos, Quaternion.identity);

            Debug.Log("生成菁英值：第 " + row + " 排，第 " + lane + " 道，位置：" + pos);
        }
    }

    Debug.Log("有愛家庭：三跑道菁英值生成完成");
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

    Debug.Log("有愛家庭：固定範圍布滿三道菁英值");

    for (int row = 0; row < eliteRows; row++)
    {
        float t = 0f;

        if (eliteRows > 1)
        {
            t = (float)row / (eliteRows - 1);
        }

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

    Debug.Log("有愛家庭：生成菁英值數量：" + loveSkillElites.Count);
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
}