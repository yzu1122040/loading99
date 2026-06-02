using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class StressSystem2 : MonoBehaviour
{
    public float stress = 0f;

    [Header("技能發動壓力值")]
    public float skillReadyStress = 100f;

    [Header("階段門檻")]
    public float greenStress = 25f;
    public float yellowStress = 60f;
    public float redStress = 100f;

    [Header("壓力增加速度")]
    public float stressIncreaseSpeed = 3f;

    [Header("UI 數字")]
    public Text stressText;

    [Header("四階段 UI")]
    public GameObject emptyUI;
    public GameObject greenUI;
    public GameObject yellowUI;
    public GameObject redUI;

    [Header("技能提示 UI，壓力100才顯示")]
    public GameObject skillHintUI;

    [Header("滿壓力提醒")]
    public RectTransform redIcon;
    public float pulseSpeed = 2f;
    public float pulseScale = 1.15f;

    int displayStress = -1;
    Vector3 originalRedScale;

    bool isReducingStress = false;

    void Start()
    {
        stress = 0f;

        if (redIcon != null)
            originalRedScale = redIcon.localScale;

        if (skillHintUI != null)
            skillHintUI.SetActive(false);

        UpdateUI();
        UpdateStressStageUI();
        UpdateStressWarning();
    }

    void Update()
    {
        if (!isReducingStress)
            IncreaseStress();

        stress = Mathf.Clamp(stress, 0f, skillReadyStress);

        UpdateUI();
        UpdateStressStageUI();
        UpdateSkillHintUI();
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
            stress = skillReadyStress;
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

    public void ResetStress()
    {
        StopAllCoroutines();

        stress = 0f;
        isReducingStress = false;

        UpdateUI();
        UpdateStressStageUI();
        UpdateSkillHintUI();
        UpdateStressWarning();
    }

    public void UseSkillAndResetStress()
    {
        if (!IsFullStress()) return;

        ResetStress();
    }

    public void StartReduceStressOverTime(float duration)
    {
        ResetStress();
    }

    IEnumerator ReduceStressOverTime(float duration)
    {
        ResetStress();
        yield break;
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

    void UpdateStressStageUI()
    {
        if (emptyUI != null) emptyUI.SetActive(false);
        if (greenUI != null) greenUI.SetActive(false);
        if (yellowUI != null) yellowUI.SetActive(false);
        if (redUI != null) redUI.SetActive(false);

        if (stress >= redStress)
        {
            if (redUI != null) redUI.SetActive(true);
        }
        else if (stress >= yellowStress)
        {
            if (yellowUI != null) yellowUI.SetActive(true);
        }
        else if (stress >= greenStress)
        {
            if (greenUI != null) greenUI.SetActive(true);
        }
        else
        {
            if (emptyUI != null) emptyUI.SetActive(true);
        }
    }

    void UpdateSkillHintUI()
    {
        if (skillHintUI == null) return;

        skillHintUI.SetActive(stress >= skillReadyStress);
    }

    void UpdateStressWarning()
    {
        if (redIcon == null) return;

        if (stress >= skillReadyStress && !isReducingStress)
        {
            float t = Mathf.PingPong(Time.unscaledTime * pulseSpeed, 1f);
            float scale = Mathf.Lerp(1f, pulseScale, t);

            redIcon.localScale = originalRedScale * scale;
        }
        else
        {
            redIcon.localScale = originalRedScale;
        }
    }
}