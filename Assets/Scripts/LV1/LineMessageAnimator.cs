using UnityEngine;
using System.Collections;

public class LineMessageAnimator : MonoBehaviour
{
    public enum AfterMessageAction
    {
        OpenQuestion2Choice,
        OpenQuestion3Choice
    }

    [Header("播完訊息後要開哪個選項")]
    public AfterMessageAction afterMessageAction;

    [Header("依序跳出的訊息")]
    public GameObject[] messages;

    [Header("每則訊息間隔秒數")]
    public float messageDelay = 0.8f;

    [Header("全部訊息播完後停留秒數")]
    public float waitBeforeChoice = 1.5f;

    [Header("訊息音效")]
    public AudioClip popSound;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(PlayMessages());
    }

    IEnumerator PlayMessages()
    {
        foreach (GameObject msg in messages)
        {
            if (msg != null)
                msg.SetActive(false);
        }

        yield return new WaitForSecondsRealtime(0.3f);

        foreach (GameObject msg in messages)
        {
            if (msg != null)
            {
                msg.SetActive(true);

                if (popSound != null && audioSource != null)
                    audioSource.PlayOneShot(popSound);
            }

            yield return new WaitForSecondsRealtime(messageDelay);
        }

        yield return new WaitForSecondsRealtime(waitBeforeChoice);

        QuestionSystem qs = FindObjectOfType<QuestionSystem>();

        if (qs == null) yield break;

        if (afterMessageAction == AfterMessageAction.OpenQuestion2Choice)
            qs.OpenQuestion2ChoicePanel();
        else if (afterMessageAction == AfterMessageAction.OpenQuestion3Choice)
            qs.OpenQuestion3ChoicePanel();
    }
}