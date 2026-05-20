using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType
    {
        Heart,
        Award,
        Money,
        Stone,
        ChanceQ
    }

    public ItemType itemType;
    public int eliteValue = 10;
    public AudioClip eatSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        if (itemType == ItemType.Stone)
        {
           GameManager.instance.eliteSystem.ReduceElite(10);
        }
        else if (itemType == ItemType.ChanceQ)
        {
            // 四題完成後，ChanceQ 不再開題，直接消失
            if (GameManager.instance.answeredQuestionCount >= GameManager.instance.needQuestionCount)
            {
                GameManager.instance.questionChanceOnField = false;
                PlayEatSound();
                Destroy(gameObject);
                return;
            }

            GameManager.instance.questionChanceOnField = false;

            if (GameManager.instance.questionSystem != null)
            {
                GameManager.instance.questionSystem.OpenQuestion();
            }
            PlayEatSound();

            Destroy(gameObject);
            return;
        }
        else
        {
            if (GameManager.instance.eliteSystem != null)
            {
                GameManager.instance.eliteSystem.AddElite(eliteValue);
            }

            if (itemType == ItemType.Heart)
            {
                GameManager.instance.loveFamilyPoint++;

                if (GameManager.instance.stressSystem != null)
                    GameManager.instance.stressSystem.ReduceStress(8);
            }
            else if (itemType == ItemType.Award)
            {
                GameManager.instance.eliteFamilyPoint++;

                if (GameManager.instance.stressSystem != null)
                    GameManager.instance.stressSystem.AddStress(5);
            }
            else if (itemType == ItemType.Money)
            {
                GameManager.instance.richFamilyPoint++;

                if (GameManager.instance.stressSystem != null)
                    GameManager.instance.stressSystem.ReduceStress(5);
            }

            // 家庭道具吃完後，檢查是否達成：
            // 四題完成 + 家庭道具總數 >= 50
            GameManager.instance.TryPassGame();
        }

        PlayEatSound();
        Destroy(gameObject);
    }

    void PlayEatSound()
{
     if (eatSound != null)
    {
        GameObject temp = new GameObject("TempAudio");
        AudioSource audio = temp.AddComponent<AudioSource>();

        audio.clip = eatSound;
        audio.volume = 0.8f;
        audio.spatialBlend = 0f; // ⭐ 2D音效
        audio.Play();

        Destroy(temp, eatSound.length);
    }
}
}