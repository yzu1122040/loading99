using UnityEngine;
using System.Collections;

public class SituationChoiceAnim : MonoBehaviour
{
    [Header("題目物件：Things")]
    public RectTransform thingsGroup;

    [Header("左右箭頭")]
    public RectTransform leftArrow;   // MyBag
    public RectTransform rightArrow;  // fruits

    [Header("Things 滑動淡出設定")]
    public float slideX = 120f;
    public float slideDuration = 0.25f;

    [Header("箭頭縮放設定")]
    public float arrowScaleUp = 1.2f;
    public float arrowScaleDuration = 0.12f;

    CanvasGroup thingsCanvas;
    CanvasGroup leftArrowCanvas;
    CanvasGroup rightArrowCanvas;

    Vector2 thingsStartPos;
    Vector3 thingsStartScale;

    Vector3 leftArrowStartScale;
    Vector3 rightArrowStartScale;

    bool hasInit = false;
    bool isAnimating = false;

    void Awake()
    {
        Init();
    }

    void Start()
    {
        Init();
        ResetEffect();
    }

    void Init()
    {
        if (hasInit) return;

        if (thingsGroup != null)
        {
            thingsStartPos = thingsGroup.anchoredPosition;
            thingsStartScale = thingsGroup.localScale;

            thingsCanvas = GetOrAddCanvasGroup(thingsGroup.gameObject);
        }

        if (leftArrow != null)
        {
            leftArrowStartScale = leftArrow.localScale;
            leftArrowCanvas = GetOrAddCanvasGroup(leftArrow.gameObject);
        }

        if (rightArrow != null)
        {
            rightArrowStartScale = rightArrow.localScale;
            rightArrowCanvas = GetOrAddCanvasGroup(rightArrow.gameObject);
        }

        hasInit = true;
    }

    CanvasGroup GetOrAddCanvasGroup(GameObject obj)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();

        if (cg == null)
            cg = obj.AddComponent<CanvasGroup>();

        return cg;
    }

    public IEnumerator PlayLeftAndWait()
    {
        yield return StartCoroutine(PlaySlideFade(-1, leftArrow, leftArrowCanvas));
    }

    public IEnumerator PlayRightAndWait()
    {
        yield return StartCoroutine(PlaySlideFade(1, rightArrow, rightArrowCanvas));
    }

    IEnumerator PlaySlideFade(int direction, RectTransform selectedArrow, CanvasGroup selectedArrowCanvas)
    {
        if (isAnimating) yield break;
        isAnimating = true;

        Init();

        if (thingsGroup == null)
        {
            Debug.LogWarning("【SituationChoiceAnim】Things 沒有拖");
            isAnimating = false;
            yield break;
        }

        if (thingsCanvas == null)
            thingsCanvas = GetOrAddCanvasGroup(thingsGroup.gameObject);

        Vector2 fromPos = thingsGroup.anchoredPosition;
        Vector2 toPos = fromPos + new Vector2(slideX * direction, 0);

        Vector3 arrowOriginalScale = selectedArrow != null ? selectedArrow.localScale : Vector3.one;
        Vector3 arrowBigScale = arrowOriginalScale * arrowScaleUp;

        float t = 0f;

        while (t < slideDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / slideDuration);
            float eased = Mathf.SmoothStep(0f, 1f, p);

            // Things 往左 / 右滑
            thingsGroup.anchoredPosition = Vector2.Lerp(fromPos, toPos, eased);

            // Things 淡出
            thingsCanvas.alpha = Mathf.Lerp(1f, 0f, eased);

            // 被選到的箭頭淡出 + 稍微放大
            if (selectedArrow != null)
            {
                float scaleP = Mathf.Sin(p * Mathf.PI); 
                selectedArrow.localScale = Vector3.Lerp(
                    arrowOriginalScale,
                    arrowBigScale,
                    scaleP
                );
            }

            if (selectedArrowCanvas != null)
            {
                selectedArrowCanvas.alpha = Mathf.Lerp(1f, 0f, eased);
            }

            yield return null;
        }

        thingsGroup.anchoredPosition = toPos;
        thingsCanvas.alpha = 0f;

        if (selectedArrow != null)
            selectedArrow.localScale = arrowOriginalScale;

        if (selectedArrowCanvas != null)
            selectedArrowCanvas.alpha = 0f;

        isAnimating = false;
    }

    public void ResetEffect()
    {
        Init();

        isAnimating = false;

        if (thingsGroup != null)
        {
            thingsGroup.gameObject.SetActive(true);
            thingsGroup.anchoredPosition = thingsStartPos;
            thingsGroup.localScale = thingsStartScale;

            if (thingsCanvas == null)
                thingsCanvas = GetOrAddCanvasGroup(thingsGroup.gameObject);

            thingsCanvas.alpha = 1f;
        }

        if (leftArrow != null)
        {
            leftArrow.gameObject.SetActive(true);
            leftArrow.localScale = leftArrowStartScale;

            if (leftArrowCanvas == null)
                leftArrowCanvas = GetOrAddCanvasGroup(leftArrow.gameObject);

            leftArrowCanvas.alpha = 1f;
        }

        if (rightArrow != null)
        {
            rightArrow.gameObject.SetActive(true);
            rightArrow.localScale = rightArrowStartScale;

            if (rightArrowCanvas == null)
                rightArrowCanvas = GetOrAddCanvasGroup(rightArrow.gameObject);

            rightArrowCanvas.alpha = 1f;
        }
    }
}