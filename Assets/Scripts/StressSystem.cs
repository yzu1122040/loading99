using UnityEngine;
using UnityEngine.UI;

public class StressSystem : MonoBehaviour
{
    public float stress = 0f;

    // ⭐ 上限要大於失敗門檻（200）
    public float maxStress = 300f;

    public Text stressText;

    float timer = 0f;
    int displayStress = -1;

    void Update()
    {
        IncreaseStress();
        UpdateUI();
    }

    void IncreaseStress()
    {
        timer += Time.deltaTime;

        // ⭐ 每秒增加壓力
        stress += 3f * Time.deltaTime;

        stress = Mathf.Clamp(stress, 0, maxStress);

        CheckFail(); // ⭐ 每幀檢查是否爆掉
    }

    public void AddStress(float amount)
    {
        stress += amount;
        stress = Mathf.Clamp(stress, 0, maxStress);

        CheckFail(); // ⭐ 增加時也要檢查
    }

    public void ReduceStress(float amount)
    {
        stress -= amount;
        stress = Mathf.Clamp(stress, 0, maxStress);
    }

    void CheckFail()
    {
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        // ⭐ 壓力超過門檻直接失敗
        if (stress >= GameManager.instance.maxStressToFail)
        {
            Debug.Log("壓力爆表：" + stress);
            GameManager.instance.FailGame();
        }
    }

    void UpdateUI()
    {
        if (stressText == null) return;

        int current = Mathf.FloorToInt(stress);

        if (current != displayStress)
        {
            displayStress = current;
            stressText.text = displayStress.ToString();
        }
    }
}