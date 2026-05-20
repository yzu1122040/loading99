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
    public float timeValue = 3f;
    public int eliteValue = 10;
    public int obstacleElitePenalty = 10;

    [Header("音效")]
    public AudioClip eatSound;
    public AudioClip hitSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.instance == null) return;
         if (GameManager.instance.gameEnded) return;
         if (PlayerStatus.stopItemMove) return;

        // 無敵閃爍狀態：道具和障礙物都不觸發
        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status != null && status.isInvincible)
        {
            return;
        }
        if (itemType == ItemType.Time)
        {
            if (GameManager.instance.timerSystem != null)
            {
                GameManager.instance.timerSystem.AddTime(timeValue);
            }

            PlaySound(eatSound);
        }
        else if (itemType == ItemType.Elite)
{
    // 吃到菁英值道具：增加菁英值
    if (GameManager.instance.eliteSystem != null)
    {
        GameManager.instance.eliteSystem.AddElite(eliteValue);
    }

    // 吃到菁英值道具：額外增加 2 秒
    if (GameManager.instance.timerSystem != null)
    {
        GameManager.instance.timerSystem.AddTime(2f);
    }

    PlaySound(eatSound);
}
        else if (itemType == ItemType.Obstacle)
        {
            if (GameManager.instance.eliteSystem != null)
            {
                GameManager.instance.eliteSystem.ReduceElite(obstacleElitePenalty);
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