using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class EliteSystem2 : MonoBehaviour
{

    [Header("菁英值跳動效果")]
public RectTransform eliteUI;
public float bounceScale = 1.25f;
public float bounceTime = 0.12f;

Vector3 originalEliteScale;
Coroutine eliteBounceCoroutine;
    public int eliteValue = 0;
    public Text eliteText;

    // ⭐ 上限拉高
    public int maxElite = 9999;

    void Start()
    {
        UpdateUI();
        if (eliteUI != null)
{
    originalEliteScale = eliteUI.localScale;
}
    }

    public void AddElite(int amount)
{
    eliteValue += amount;

    if (eliteValue < 0)
        eliteValue = 0;

    UpdateUI();

    if (amount > 0)
    {
        PlayEliteBounce();
    }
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
    void PlayEliteBounce()
{
    if (eliteUI == null) return;

    if (eliteBounceCoroutine != null)
    {
        StopCoroutine(eliteBounceCoroutine);
    }

    eliteBounceCoroutine = StartCoroutine(EliteBounceRoutine());
}

IEnumerator EliteBounceRoutine()
{
    eliteUI.localScale = originalEliteScale * bounceScale;

    yield return new WaitForSecondsRealtime(bounceTime);

    eliteUI.localScale = originalEliteScale;

    eliteBounceCoroutine = null;
}
}