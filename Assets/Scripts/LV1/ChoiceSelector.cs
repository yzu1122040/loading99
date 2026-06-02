using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ChoiceSelector : MonoBehaviour
{
    public enum FamilyType
    {
        Money,  // 豪門
        Elite,  // 菁英
        Love    // 溫馨
    }

    [Header("選項圖片")]
    public Image[] choices;

    [Header("每個選項對應家庭")]
    public FamilyType[] familyTypes;

    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    public AudioClip moveSound;
    public AudioClip confirmSound;

    public float confirmWaitTime = 0.7f;

    private AudioSource audioSource;
    private int currentIndex = 0;
    private bool hasConfirmed = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

     void OnEnable()
{
    currentIndex = 0;
    hasConfirmed = false;

    InputSimulator.leftDown = false;
    InputSimulator.rightDown = false;
    InputSimulator.blockUntilRelease = true;

    UpdateSelection();
}

    void Update()
    {
        if (hasConfirmed) return;
        if (choices == null || choices.Length == 0) return;

       if (InputSimulator.blockUntilRelease)
    {
        if (!InputSimulator.leftPressed && !InputSimulator.rightPressed)
        {
            InputSimulator.blockUntilRelease = false;
        }
        else
        {
            return;
        }
    }

    // A：切換選項
    if (Input.GetKeyDown(KeyCode.A) || InputSimulator.leftDown)
    {
        InputSimulator.leftDown = false;

        currentIndex++;

        if (currentIndex >= choices.Length)
            currentIndex = 0;

        UpdateSelection();

        if (moveSound != null)
            audioSource.PlayOneShot(moveSound);
    }

    // D：確認選項
    if (Input.GetKeyDown(KeyCode.D) || InputSimulator.rightDown)
    {
        InputSimulator.rightDown = false;

        hasConfirmed = true;

        AddFamilyPoint();

        if (confirmSound != null)
            audioSource.PlayOneShot(confirmSound);

        StartCoroutine(ConfirmAfterSound());
    }
    }

    void AddFamilyPoint()
    {
        if (GameManager.instance == null) return;
        if (familyTypes == null || currentIndex >= familyTypes.Length) return;

        if (familyTypes[currentIndex] == FamilyType.Money)
        {
            GameManager.instance.moneyPoint++;
            Debug.Log("豪門 +1");
        }
        else if (familyTypes[currentIndex] == FamilyType.Elite)
        {
            GameManager.instance.elitePoint++;
            Debug.Log("菁英 +1");
        }
        else if (familyTypes[currentIndex] == FamilyType.Love)
        {
            GameManager.instance.lovePoint++;
            Debug.Log("溫馨 +1");
        }

        Debug.Log(
            "目前分數：豪門=" + GameManager.instance.moneyPoint +
            " 菁英=" + GameManager.instance.elitePoint +
            " 溫馨=" + GameManager.instance.lovePoint
        );
    }

    IEnumerator ConfirmAfterSound()
    {
        yield return new WaitForSecondsRealtime(confirmWaitTime);

        QuestionSystem qs = FindObjectOfType<QuestionSystem>();

        if (qs != null)
            qs.CloseQuestion();
    }

    void UpdateSelection()
    {
        for (int i = 0; i < choices.Length; i++)
        {
            if (choices[i] == null) continue;

            choices[i].color = (i == currentIndex) ? selectedColor : normalColor;
        }
    }
}