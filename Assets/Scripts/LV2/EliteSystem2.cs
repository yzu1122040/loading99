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

    public int eliteValue = 0;
    public Text eliteText;

    public int maxElite = 9999;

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
        eliteValue += amount;

        if (eliteValue < 0)
            eliteValue = 0;

        if (eliteValue > maxElite)
            eliteValue = maxElite;

        UpdateUI();

        if (amount > 0)
        {
            PlayEliteBounce();
            PlayStarEffect();
        }
    }

    public void ReduceElite(int amount)
    {
        eliteValue -= amount;

        if (eliteValue < 0)
            eliteValue = 0;

        UpdateUI();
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