using UnityEngine;

public class DogPackObstacle : MonoBehaviour
{
    [Header("撞到野狗扣菁英值")]
    public int elitePenalty = 20;

    [Header("撞到狗時的踩扁音效")]
    public AudioClip flatSound;

    [Header("踩扁音效音量")]
    [Range(0f, 1f)]
    public float flatVolume = 1f;

    [Header("踩扁音效放大倍率")]
    public float flatVolumeScale = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        PlayerStatus status = other.GetComponent<PlayerStatus>();

        if (status == null)
            status = other.GetComponentInParent<PlayerStatus>();

        if (status == null) return;

        if (FamilySkillManager.ignoreObstacle)
        {
            Destroy(gameObject);
            return;
        }

        if (status.isInvincible) return;

        status.HitDog();

        if (GameManager2.instance.eliteSystem != null)
            GameManager2.instance.eliteSystem.ReduceElite(elitePenalty);

        PlaySound(flatSound, flatVolume, flatVolumeScale);

        Destroy(gameObject);
    }

    void PlaySound(AudioClip clip, float volume, float volumeScale)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempFlatSound");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.spatialBlend = 0f;
        audio.volume = volume;
        audio.PlayOneShot(clip, volumeScale);

        Destroy(temp, clip.length + 0.5f);
    }
}