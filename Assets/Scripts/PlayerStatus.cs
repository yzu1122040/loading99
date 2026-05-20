using UnityEngine;
using System.Collections;

public class PlayerStatus : MonoBehaviour
{
    [Header("暈眩時間")]
    public float stunTime = 2f;

    [Header("閃爍無敵時間")]
    public float invincibleTime = 3f;
    public float blinkInterval = 0.15f;

    [Header("玩家本體")]
    public SpriteRenderer playerSprite;
    public Animator playerAnimator;

    [Header("圖片大小")]
    public Transform playerVisual;
    public Vector3 normalScale = new Vector3(0.25f, 0.25f, 0.69f);
    public Vector3 stunScale = new Vector3(0.35f, 0.35f, 0.69f);

    public bool isStunned = false;
    public bool isInvincible = false;

    public static bool stopItemMove = false;
    public static float itemMoveSpeedMultiplier = 1f;
    public static int mudCount = 0;

    void Start()
    {
        stopItemMove = false;
        itemMoveSpeedMultiplier = 1f;
        mudCount = 0;
        
        if (playerSprite == null)
        {
            playerSprite = GetComponentInChildren<SpriteRenderer>();
        }

        if (playerAnimator == null)
        {
            playerAnimator = GetComponentInChildren<Animator>();
        }

        if (playerVisual == null && playerSprite != null)
        {
            playerVisual = playerSprite.transform;
        }

        if (playerVisual != null)
        {
            normalScale = playerVisual.localScale;
        }

        stopItemMove = false;
        SetAlpha(1f);
    }

    public void HitConstruction()
    {
        if (isStunned || isInvincible) return;

        StartCoroutine(HitRoutine());
    }

    IEnumerator HitRoutine()
    {
        // 第一段：暈眩
        isStunned = true;
        isInvincible = true;
        stopItemMove = true;

        // 切成暈眩動畫
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isStunned", true);
        }

        // 暈眩圖放大
        if (playerVisual != null)
        {
            playerVisual.localScale = stunScale;
        }

        yield return new WaitForSeconds(stunTime);

        // 切回奔跑動畫
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isStunned", false);
        }

        // 大小恢復
        if (playerVisual != null)
        {
            playerVisual.localScale = normalScale;
        }

        isStunned = false;
        stopItemMove = false;

        // 第二段：閃爍無敵
        float timer = 0f;

        while (timer < invincibleTime)
        {
            SetAlpha(0.25f);
            yield return new WaitForSeconds(blinkInterval);

            SetAlpha(1f);
            yield return new WaitForSeconds(blinkInterval);

            timer += blinkInterval * 2f;
        }

        SetAlpha(1f);
        isInvincible = false;
    }

    void SetAlpha(float alpha)
    {
        if (playerSprite == null) return;

        Color c = playerSprite.color;
        c.a = alpha;
        playerSprite.color = c;
    }
}