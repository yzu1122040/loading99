using UnityEngine;
using System.Collections;

public class StarQuestionTrigger : MonoBehaviour
{
    public float triggerDistance = 3f;
    public GameObject questionSystemObject;

    [Header("碰到星星音效")]
    public AudioClip starSound;

    [Header("碰到星星特效")]
    public GameObject hitEffectPrefab;

    private Transform player;
    private bool triggered = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (triggered) return;
        if (player == null) return;

        Vector2 starPos = new Vector2(transform.position.x, transform.position.z);
        Vector2 playerPos = new Vector2(player.position.x, player.position.z);

        float distance = Vector2.Distance(starPos, playerPos);

        if (distance <= triggerDistance)
        {
            triggered = true;
            StartCoroutine(TriggerStarEffect());
        }
    }

    IEnumerator TriggerStarEffect()
    {
        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 1f);
        }

        if (starSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(starSound, Camera.main.transform.position);
        }

        GetComponent<SpriteRenderer>().enabled = false;

        yield return new WaitForSecondsRealtime(0.25f);

        OpenQuestionPanel();

        Destroy(gameObject);
    }

    void OpenQuestionPanel()
    {
        if (questionSystemObject == null)
            questionSystemObject = GameObject.Find("QuestionSystem");

        if (questionSystemObject != null)
        {
            questionSystemObject.SendMessage(
                "OpenQuestion",
                SendMessageOptions.DontRequireReceiver
            );

            Debug.Log("星星觸發情境題");
        }
    }
}