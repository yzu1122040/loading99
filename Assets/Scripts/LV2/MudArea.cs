using UnityEngine;
using System.Collections;

public class MudArea : MonoBehaviour
{
    [Header("泥土路速度倍率")]
    public float mudSpeedMultiplier = 0.6f;

    [Header("泥土特效持續秒數")]
    public float mudEffectDuration = 4f;

    bool hasPlayedSound = false;

    // 用 static，避免不同泥土物件重複開一堆倒數
    private static Coroutine mudEffectCoroutine;

    void OnEnable()
    {
        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockOtherObstacles();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("碰到泥土 Trigger：" + other.name);

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
            status = other.GetComponentInParent<PlayerStatus>();

        if (status == null)
        {
            Debug.Log("碰到泥土，但不是玩家");
            return;
        }

        if (FamilySkillManager.ignoreObstacle)
        {
            Debug.Log("菁英家庭技能中：無視泥土路減速");
            return;
        }

        if (status.isInvincible)
        {
            Debug.Log("玩家無敵中：不受泥土影響");
            return;
        }

        PlayerStatus.mudCount++;
        PlayerStatus.itemMoveSpeedMultiplier = mudSpeedMultiplier;

        // 泥土特效：顯示 4 秒後消失
        PlayMudEffectForSeconds(mudEffectDuration);

        if (!hasPlayedSound)
        {
            hasPlayedSound = true;

            if (GameSoundManager.instance != null)
                GameSoundManager.instance.PlayMudSound();
        }

        if (Level2ObstacleTimingManager.instance != null)
        {
            Level2ObstacleTimingManager.instance.BlockOtherObstacles();
        }

        Debug.Log("進入泥土路，速度倍率變成：" + PlayerStatus.itemMoveSpeedMultiplier);
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
            status = other.GetComponentInParent<PlayerStatus>();

        if (status == null) return;

        if (FamilySkillManager.ignoreObstacle) return;

        PlayerStatus.mudCount--;

        if (PlayerStatus.mudCount <= 0)
        {
            PlayerStatus.mudCount = 0;
            PlayerStatus.itemMoveSpeedMultiplier = 1f;

            // 這裡不要 StopMudEffect
            // 泥土特效會自己等 4 秒後消失

            Debug.Log("離開泥土路，速度恢復：" + PlayerStatus.itemMoveSpeedMultiplier);
        }

        hasPlayedSound = false;
    }

    void PlayMudEffectForSeconds(float duration)
    {
        if (MudScreenEffect.instance == null) return;

        MudScreenEffect.instance.PlayMudEffect();

        // 如果 4 秒內又踩到泥土，就重新計時
        if (mudEffectCoroutine != null)
        {
            MudScreenEffect.instance.StopCoroutine(mudEffectCoroutine);
            mudEffectCoroutine = null;
        }

        mudEffectCoroutine = MudScreenEffect.instance.StartCoroutine(MudEffectTimer(duration));
    }

    IEnumerator MudEffectTimer(float duration)
    {
        yield return new WaitForSecondsRealtime(duration);

        if (MudScreenEffect.instance != null)
        {
            MudScreenEffect.instance.StopMudEffect();
        }

        mudEffectCoroutine = null;

        Debug.Log("泥土特效持續 " + duration + " 秒後消失");
    }
}