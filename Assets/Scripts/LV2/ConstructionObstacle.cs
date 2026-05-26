using UnityEngine;

public class ConstructionObstacle : MonoBehaviour
{
    private bool hasTriggered = false;

    [Header("施工碰撞音效")]
    public AudioClip constructionSound;
    public float constructionSoundDuration = 1f;

    [Header("暈倒音效")]
    public AudioClip stunSound;
    public float stunSoundDuration = 2f;

    [Header("施工物件延後消失秒數")]
    public float destroyDelay = 1.5f;

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        Debug.Log("施工區撞到：" + other.name);

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
        {
            status = other.GetComponentInParent<PlayerStatus>();
        }

        if (status == null)
        {
            Debug.Log("撞到的不是玩家，或玩家身上沒有 PlayerStatus");
            return;
        }

        if (FamilySkillManager.ignoreObstacle)
        {
            Debug.Log("菁英家庭技能中：無視施工區暈眩");
            Destroy(gameObject);
            return;
        }

        hasTriggered = true;

        PlaySoundLimited(constructionSound, constructionSoundDuration);
        PlaySoundLimited(stunSound, stunSoundDuration);

        Debug.Log("成功觸發施工區暈眩");

        // 暈倒馬上觸發，不延後
        status.HitConstruction();

        // 只延後施工物件消失
        Destroy(gameObject, destroyDelay);
    }

    void PlaySoundLimited(AudioClip clip, float duration)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempConstructionAudio");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.clip = clip;
        audio.volume = 1f;
        audio.spatialBlend = 0f;
        audio.Play();

        Destroy(temp, duration);
    }
}