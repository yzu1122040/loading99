using UnityEngine;
using UnityEngine.UI;

public class EliteSystem : MonoBehaviour
{
    public int eliteValue = 0;
    public Text eliteText;

    // ⭐ 上限拉高
    public int maxElite = 9999;

    void Start()
    {
        UpdateUI();
    }

    public void AddElite(int amount)
    {
        eliteValue += amount;
        eliteValue = Mathf.Clamp(eliteValue, 0, maxElite);
        UpdateUI();
    }

    public void ReduceElite(int amount)
    {
        eliteValue -= amount;
        if (eliteValue < 0) eliteValue = 0;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (eliteText != null)
        {
            eliteText.text = eliteValue.ToString();
        }
    }
}