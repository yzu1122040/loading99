using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class StressSystem2 : MonoBehaviour
{
    public float stress = 0f;

    [Header("技能發動壓力值")]
    public float skillReadyStress = 100f;

    [Header("壓力增加速度")]
    public float stressIncreaseSpeed = 3f;

    [Header("UI")]
    public Text stressText;

    // 用來控制放大縮小
    public RectTransform stressIcon;

    // 用來換圖片
    public Image stressIconImage;

    [Header("壓力狀態圖示")]
    public Sprite stressSprite1; // 0~25
    public Sprite stressSprite2; // 26~50
    public Sprite stressSprite3; // 51~75
    public Sprite stressSprite4; // 76~100

    [Header("滿壓力提醒")]
    public float pulseSpeed = 2f;
    public float pulseScale = 1.15f;

    int displayStress = -1;
    Vector3 originalIconScale;

    bool isReducingStress = false;

    void Start()
    {
        if (stressIcon != null)
        {
            originalIconScale = stressIcon.localScale;
        }

        UpdateUI();
        UpdateStressIcon();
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
        UpdateStressIcon();
        UpdateStressWarning();
    }

    void IncreaseStress()
    {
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

    void UpdateStressIcon()
{
    if (stressIconImage == null) return;

    if (stress <= 25f)
    {
        stressIconImage.sprite = stressSprite1;
    }
    else if (stress <= 50f)
    {
        stressIconImage.sprite = stressSprite2;
    }
    else if (stress <= 75f)
    {
        stressIconImage.sprite = stressSprite3;
    }
    else
    {
        stressIconImage.sprite = stressSprite4;
    }
}

    void UpdateStressWarning()
    {
        if (stressIcon == null) return;

        if (stress >= skillReadyStress && !isReducingStress)
        {
            float t = Mathf.PingPong(Time.unscaledTime * pulseSpeed, 1f);
            float scale = Mathf.Lerp(1f, pulseScale, t);

            stressIcon.localScale = originalIconScale * scale;
        }
        else
        {
            stressIcon.localScale = originalIconScale;
        }
    }
}