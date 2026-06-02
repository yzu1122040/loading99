using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EliteSystem2 : MonoBehaviour
{
    [Header("菁英值跳動效果")]
    public RectTransform eliteUI;
    public float bounceScale = 7f;
    public float bounceTime = 0.25f;

    [Header("吃到菁英特效")]
    public GameObject starHitEffectPrefab;

    [Header("特效生成位置")]
    public Transform effectSpawnPoint;

    Vector3 originalEliteScale;
    Vector2 originalElitePosition;
    Coroutine eliteBounceCoroutine;

    [Header("菁英值資料")]
    public int eliteValue = 0;
    public int maxElite = 9999;

    [Header("菁英值文字")]
    public Text eliteText;

    void Start()
    {
        UpdateUI();

        if (eliteUI != null)
        {
            SetPivotWithoutMoving(eliteUI, new Vector2(0.5f, 0.5f));

            originalEliteScale = eliteUI.localScale;
            originalElitePosition = eliteUI.anchoredPosition;
        }
    }

    public void AddElite(int amount)
    {
        // 如果有人用 AddElite(-10) 來扣分，也幫他轉成 ReduceElite(10)
        // 這樣統計不會漏掉
        if (amount < 0)
        {
            ReduceElite(Mathf.Abs(amount));
            return;
        }

        if (amount == 0) return;

        int beforeValue = eliteValue;

        eliteValue += amount;

        if (eliteValue > maxElite)
            eliteValue = maxElite;

        if (eliteValue < 0)
            eliteValue = 0;

        int actualAdded = eliteValue - beforeValue;

        UpdateUI();

        // 只有真的有加到值，才統計、跳動、播特效
        if (actualAdded > 0)
        {
            // 第五步：回報第二關統計，加了多少經歷值
            if (Level2StatsManager.instance != null)
            {
                Level2StatsManager.instance.AddElite(actualAdded);
            }

            PlayEliteBounce();
            PlayStarEffect();
        }
    }

    public void ReduceElite(int amount)
    {
        if (amount <= 0) return;

        int beforeValue = eliteValue;

        eliteValue -= amount;

        if (eliteValue < 0)
            eliteValue = 0;

        int actualLost = beforeValue - eliteValue;

        UpdateUI();

        // 只有真的有扣到值，才統計
        if (actualLost > 0)
        {
            // 第六步：回報第二關統計，扣了多少經歷值
            if (Level2StatsManager.instance != null)
            {
                Level2StatsManager.instance.LoseElite(actualLost);
            }
        }
    }

    void UpdateUI()
    {
        if (eliteText != null)
            eliteText.text = eliteValue.ToString();
    }

    void PlayEliteBounce()
    {
        if (eliteUI == null) return;

        if (eliteBounceCoroutine != null)
            StopCoroutine(eliteBounceCoroutine);

        eliteBounceCoroutine = StartCoroutine(EliteBounceRoutine());
    }

    IEnumerator EliteBounceRoutine()
    {
        eliteUI.anchoredPosition = originalElitePosition;
        eliteUI.localScale = originalEliteScale * bounceScale;

        yield return new WaitForSecondsRealtime(bounceTime);

        eliteUI.localScale = originalEliteScale;
        eliteUI.anchoredPosition = originalElitePosition;

        eliteBounceCoroutine = null;
    }

    void SetPivotWithoutMoving(RectTransform rt, Vector2 newPivot)
    {
        Vector2 oldPivot = rt.pivot;
        Vector2 size = rt.rect.size;

        Vector2 deltaPivot = newPivot - oldPivot;
        Vector2 deltaPosition = new Vector2(
            deltaPivot.x * size.x * rt.localScale.x,
            deltaPivot.y * size.y * rt.localScale.y
        );

        rt.pivot = newPivot;
        rt.anchoredPosition += deltaPosition;
    }

    void PlayStarEffect()
    {
        if (starHitEffectPrefab == null) return;

        Vector3 spawnPos = effectSpawnPoint != null
            ? effectSpawnPoint.position
            : transform.position;

        GameObject effect = Instantiate(starHitEffectPrefab, spawnPos, Quaternion.identity);

        Destroy(effect, 1f);
    }
}