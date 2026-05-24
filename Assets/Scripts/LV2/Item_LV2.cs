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

    [Header("音效")]
    public AudioClip eatSound;
    public AudioClip hitSound;

    private void OnTriggerEnter(Collider other)
{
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
        {
            GameManager2.instance.timerSystem.AddTime(timeValue);
        }

        PlaySound(eatSound);
    }
    else if (itemType == ItemType.Elite)
    {
        if (GameManager2.instance.eliteSystem != null)
        {
            GameManager2.instance.eliteSystem.AddElite(eliteValue);
        }

        if (GameManager2.instance.timerSystem != null)
        {
            GameManager2.instance.timerSystem.AddTime(2f);
        }

        PlaySound(eatSound);
    }
    else if (itemType == ItemType.Obstacle)
    {
        if (FamilySkillManager.ignoreObstacle)
        {
            Debug.Log("菁英家庭技能中：無視障礙物");
            Destroy(gameObject);
            return;
        }

        if (GameManager2.instance.eliteSystem != null)
        {
            GameManager2.instance.eliteSystem.ReduceElite(obstacleElitePenalty);
        }

        PlaySound(hitSound);
    }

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