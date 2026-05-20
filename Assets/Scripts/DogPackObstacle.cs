using UnityEngine;

public class DogPackObstacle : MonoBehaviour
{
    [Header("撞到野狗扣菁英值")]
    public int elitePenalty = 10;

    [Header("音效")]
    public AudioClip hitSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
        {
            status = other.GetComponentInParent<PlayerStatus>();
        }

        if (status == null) return;

        if (status.isInvincible)
        {
            return;
        }

        status.HitConstruction();

        if (GameManager.instance.eliteSystem != null)
        {
            GameManager.instance.eliteSystem.ReduceElite(elitePenalty);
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