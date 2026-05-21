using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class StressSystem : MonoBehaviour
{
   
    public float stress = 0f;
    
    [Header("技能發動壓力值")]
    public float skillReadyStress = 100f;

    [Header("壓力增加速度")]
    public float stressIncreaseSpeed = 3f;

    [Header("UI")]
    public Text stressText;
    public RectTransform stressIcon;

    [Header("滿壓力提醒")]
    public float pulseSpeed = 2f;
    public float pulseScale = 0.01f;

    int displayStress = -1;
    Vector3 originalIconScale;

    bool isReducingStress = false;
    

    void Start()
    {
        

        if (stressIcon != null)
        {
            originalIconScale = stressIcon.localScale;
        }
    }

    void Update()
    {
        // 技能降壓期間，不自動增加壓力
        if (!isReducingStress)
        {
            IncreaseStress();
        }

        stress = Mathf.Clamp(stress, 0f, skillReadyStress);

        UpdateUI();
        UpdateStressWarning();
    }

   void IncreaseStress()
{
    // 到技能門檻後停止增加
    if (stress >= skillReadyStress)
    {
        stress = skillReadyStress;
        return;
    }

    stress += stressIncreaseSpeed * Time.deltaTime;

    if (stress > skillReadyStress)
    {
        stress = skillReadyStress;
    }
}

    public bool IsFullStress()
{
    return stress >= skillReadyStress;
}

    public void AddStress(float amount)
    {
        if (isReducingStress) return;

        stress += amount;
        stress = Mathf.Clamp(stress, 0f, skillReadyStress);
    }

    public void ReduceStress(float amount)
    {
        stress -= amount;
        stress = Mathf.Clamp(stress, 0f, skillReadyStress);
    }

    public void StartReduceStressOverTime(float duration)
    {
        StopAllCoroutines();
        StartCoroutine(ReduceStressOverTime(duration));
    }

    IEnumerator ReduceStressOverTime(float duration)
    {
        isReducingStress = true;

        float startStress = stress;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = timer / duration;
            stress = Mathf.Lerp(startStress, 0f, t);

            yield return null;
        }

        stress = 0f;
        isReducingStress = false;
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

    void UpdateStressWarning()
{
    if (stressIcon == null) return;

    if (stress >= skillReadyStress && !isReducingStress)
    {
        // 0 ~ 1 之間來回變化
        float t = Mathf.PingPong(Time.unscaledTime * pulseSpeed, 1f);

        // 從原本大小 1 倍，放大到 pulseScale 倍
        float scale = Mathf.Lerp(1f, pulseScale, t);

        stressIcon.localScale = originalIconScale * scale;
    }
    else
    {
        stressIcon.localScale = originalIconScale;
    }
}
}