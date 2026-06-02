using UnityEngine;
using System.Collections;

public class PlayerStatus : MonoBehaviour
{
    [Header("暈眩時間")]
    public float stunTime = 2f;

    [Header("閃爍無敵時間")]
    public float invincibleTime = 3f;
    public float blinkInterval = 0.15f;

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

        SetAlpha(1f);
    }

    // 撞到施工區：暈倒
    public void HitConstruction()
    {
        if (isStunned || isInvincible) return;

        StartCoroutine(HitRoutine(false));
    }

    // 撞到狗狗：壓扁
    public void HitDog()
    {
        if (isStunned || isInvincible) return;

        StartCoroutine(HitRoutine(true));
    }

    IEnumerator HitRoutine(bool useFlatImage)
    {
        isStunned = true;
        isInvincible = true;
        stopItemMove = true;

        if (PlayerVisual.instance != null)
        {
            if (useFlatImage)
            {
                PlayerVisual.instance.ShowFlat();
            }
            else
            {
                PlayerVisual.instance.ShowStun();
            }
        }

        yield return new WaitForSeconds(stunTime);

        if (PlayerVisual.instance != null)
        {
            PlayerVisual.instance.ShowNormal();
        }

        isStunned = false;
        stopItemMove = false;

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
        if (PlayerVisual.instance != null)
        {
            PlayerVisual.instance.SetAlpha(alpha);
        }
    }
}