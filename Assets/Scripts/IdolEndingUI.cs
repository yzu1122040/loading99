using UnityEngine;
using TMPro;

public class IdolEndingUI : MonoBehaviour
{
    [Header("偶像結局統計文字")]
    public TextMeshProUGUI usedTimeText;
    public TextMeshProUGUI totalGainedExpText;
    public TextMeshProUGUI totalLostExpText;
    public TextMeshProUGUI finalExpText;

    [Header("是否一開始自動顯示")]
    public bool showOnStart = false;

    void Start()
    {
        if (showOnStart)
        {
            ShowStats();
        }
    }

    public void ShowStats()
    {
        if (Level2StatsManager.instance == null)
        {
            Debug.LogWarning("【IdolEndingUI】找不到 Level2StatsManager，無法顯示統計資料");
            return;
        }

        Level2StatsManager stats = Level2StatsManager.instance;

        if (usedTimeText != null)
        {
            usedTimeText.text = "花費時間 " + stats.GetUsedTimeText();
        }

        if (totalGainedExpText != null)
        {
            totalGainedExpText.text = "累積經驗值+ " + stats.totalEliteGained;
        }

        if (totalLostExpText != null)
        {
            totalLostExpText.text = "流逝經驗值- " + stats.totalEliteLost;
        }

        if (finalExpText != null)
        {
            finalExpText.text = "最後結算經驗值 " + stats.endEliteValue;
        }

        Debug.Log("【IdolEndingUI】偶像結局統計 UI 已更新");
    }
}