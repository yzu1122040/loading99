using UnityEngine;

public class DogPackObstacle : MonoBehaviour
{
    [Header("撞到野狗扣菁英值")]
    public int elitePenalty = 20;

    [Header("音效")]
    public AudioClip hitSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
        {
            status = other.GetComponentInParent<PlayerStatus>();
        }

        if (status == null) return;

        // 菁英家庭技能期間：不暈眩、不扣菁英值、不播撞擊音效
        if (FamilySkillManager.ignoreObstacle)
        {
            Debug.Log("菁英家庭技能中：無視野狗障礙");
            Destroy(gameObject);
            return;
        }

        if (status.isInvincible)
        {
            return;
        }

        // 撞到野狗：暈眩
        status.HitConstruction();

        // 撞到野狗：扣菁英值
        if (GameManager2.instance.eliteSystem != null)
        {
            GameManager2.instance.eliteSystem.ReduceElite(elitePenalty);
        }

        PlaySound(hitSound);

        Destroy(gameObject);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            GameObject temp = new GameObject("TempAudio");
            AudioSource audio = temp.AddComponent<AudioSource>();

            audio.clip = clip;
            audio.volume = 0.8f;
            audio.spatialBlend = 0f;
            audio.Play();

            Destroy(temp, clip.length);
        }
    }
}