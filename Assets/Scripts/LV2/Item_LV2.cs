using UnityEngine;

public class Item_Level2 : MonoBehaviour
{
    public enum ItemType
    {
        Time,
        Elite,
        Obstacle
    }

    public ItemType itemType;

    [Header("數值設定")]
    public float timeValue = 15f;
    public int eliteValue = 10;
    public int obstacleElitePenalty = 10;

    [Header("吃到道具特效")]
    public GameObject starHitEffectPrefab;
    public float effectDestroyTime = 1f;

    [Header("音效")]
    public AudioClip eatSound;
    public AudioClip hitSound;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("碰到：" + other.name + " / Tag：" + other.tag);

        if (!other.CompareTag("Player")) return;

        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;
        if (PlayerStatus.stopItemMove) return;

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status != null && status.isInvincible)
        {
            return;
        }

        if (itemType == ItemType.Time)
        {
            if (GameManager2.instance.timerSystem != null)
                GameManager2.instance.timerSystem.AddTime(timeValue);

            PlayStarEffect();
            PlaySound(eatSound);
        }
        else if (itemType == ItemType.Elite)
        {
            if (GameManager2.instance.eliteSystem != null)
                GameManager2.instance.eliteSystem.AddElite(eliteValue);

            if (GameManager2.instance.timerSystem != null)
                GameManager2.instance.timerSystem.AddTime(timeValue);

            PlayStarEffect();
            PlaySound(eatSound);
        }
        else if (itemType == ItemType.Obstacle)
        {
            if (FamilySkillManager.ignoreObstacle)
            {
                Destroy(gameObject);
                return;
            }

            if (GameManager2.instance.eliteSystem != null)
                GameManager2.instance.eliteSystem.ReduceElite(obstacleElitePenalty);

            PlaySound(hitSound);
        }

        Destroy(gameObject);
    }

    void PlayStarEffect()
    {
        if (starHitEffectPrefab == null) return;

        GameObject effect = Instantiate(
            starHitEffectPrefab,
            transform.position,
            Quaternion.identity
        );

        Destroy(effect, effectDestroyTime);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempAudio");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.clip = clip;
        audio.volume = 0.8f;
        audio.spatialBlend = 0f;
        audio.Play();

        Destroy(temp, clip.length);
    }
}