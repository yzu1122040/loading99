using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class QuestionSystem : MonoBehaviour
{
    public GameObject[] questionPanels;
    public Button[] leftButtons;
    public Button[] rightButtons;

    public Color normalColor = Color.white;
    public Color pressedColor = Color.yellow;

    public bool questionIsOpen = false;

    List<int> remainingQuestions = new List<int>();

    int currentPanelIndex = -1;
    float openTime = 0f;
    bool canChoose = false;
    bool isChoosing = false;
    public AudioClip clickSound;
    AudioSource audioSource;

    void Start()
    {
       audioSource = gameObject.AddComponent<AudioSource>();
    audioSource.playOnAwake = false;
    audioSource.spatialBlend = 0f;

    CloseAllPanels();

    remainingQuestions.Clear();

        audioSource = gameObject.AddComponent<AudioSource>(); 

        for (int i = 0; i < questionPanels.Length; i++)
        {
            remainingQuestions.Add(i);
        }

        questionIsOpen = false;
        currentPanelIndex = -1;
    }

    void Update()
    {
        if (!questionIsOpen) return;
        if (currentPanelIndex < 0) return;
        if (isChoosing) return;

        if (!canChoose && Time.unscaledTime - openTime >= 1f)
        {
            canChoose = true;
        }

        if (!canChoose) return;

        if (Input.GetKeyDown(KeyCode.A))
        {
            StartCoroutine(PressLeft());
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            StartCoroutine(PressRight());
        }
    }

    public void OpenQuestion()
    {
        if (questionIsOpen) return;
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        if (GameManager.instance.answeredQuestionCount >= GameManager.instance.needQuestionCount)
        {
            Debug.Log("四題已完成，不再開啟情境題");
            return;
        }

        if (remainingQuestions.Count <= 0)
        {
            Debug.Log("已完成全部情境題");
            return;
        }
        Debug.Log("【QS】把 timeScale 設成 0");
        Time.timeScale = 0f;
        CloseAllPanels();

        int randomListIndex = Random.Range(0, remainingQuestions.Count);
        currentPanelIndex = remainingQuestions[randomListIndex];

        questionPanels[currentPanelIndex].SetActive(true);

        openTime = Time.unscaledTime;
        canChoose = false;
        isChoosing = false;
        questionIsOpen = true;

        Debug.Log("開啟 Panel " + (currentPanelIndex + 1));
    }

    IEnumerator PressLeft()
    {
        isChoosing = true;
        canChoose = false;

        PlayClickSound();
        yield return StartCoroutine(ButtonFlash(GetLeftButton()));  
        ApplyLeftChoice();
    }

    IEnumerator PressRight()
    {
        isChoosing = true;
        canChoose = false;

        PlayClickSound();
        yield return StartCoroutine(ButtonFlash(GetRightButton()));
        ApplyRightChoice();
    }

    Button GetLeftButton()
    {
        if (currentPanelIndex < 0) return null;
        if (leftButtons == null || currentPanelIndex >= leftButtons.Length) return null;

        return leftButtons[currentPanelIndex];
    }

    Button GetRightButton()
    {
        if (currentPanelIndex < 0) return null;
        if (rightButtons == null || currentPanelIndex >= rightButtons.Length) return null;

        return rightButtons[currentPanelIndex];
    }

    IEnumerator ButtonFlash(Button button)
    {
        Image img = null;

        if (button != null)
        {
            img = button.GetComponent<Image>();
            if (img != null)
                img.color = pressedColor;
        }

        yield return new WaitForSecondsRealtime(0.15f);

        if (img != null)
            img.color = normalColor;
    }

    void ApplyLeftChoice()
    {
        if (currentPanelIndex < 0) return;

        if (currentPanelIndex == 0)
        {
            GameManager.instance.stressSystem.ReduceStress(40);
        }
        else if (currentPanelIndex == 1)
        {
            GameManager.instance.femalePoint++;
        }
        else if (currentPanelIndex == 2)
        {
            GameManager.instance.femalePoint++;
        }
        else if (currentPanelIndex == 3)
        {
            GameManager.instance.femalePoint++;
            GameManager.instance.stressSystem.ReduceStress(5);
        }

        FinishQuestion();
    }

    void ApplyRightChoice()
    {
        if (currentPanelIndex < 0) return;

        if (currentPanelIndex == 0)
        {
            GameManager.instance.stressSystem.AddStress(10);
        }
        else if (currentPanelIndex == 1)
        {
            GameManager.instance.malePoint++;
        }
        else if (currentPanelIndex == 2)
        {
            GameManager.instance.malePoint++;
        }
        else if (currentPanelIndex == 3)
        {
            GameManager.instance.malePoint++;
            GameManager.instance.stressSystem.AddStress(5);
        }

        FinishQuestion();
    }

    void FinishQuestion()
    {
        remainingQuestions.Remove(currentPanelIndex);
        GameManager.instance.answeredQuestionCount++;

        CloseQuestion();

        if (GameManager.instance.answeredQuestionCount >= GameManager.instance.needQuestionCount)
        {
            Debug.Log("四題完成 → 清除所有情境道具 + 停止生成");

            GameManager.instance.ClearAllChanceQ();
            GameManager.instance.TryPassGame();
        }
    }

    void CloseQuestion()
    {
        Time.timeScale = 1f;

        CloseAllPanels();

        currentPanelIndex = -1;
        questionIsOpen = false;
        canChoose = false;
        isChoosing = false;

        GameManager.instance.questionChanceOnField = false;
        GameManager.instance.lastChanceQEndTime = Time.time;
    }

    void CloseAllPanels()
    {
        for (int i = 0; i < questionPanels.Length; i++)
        {
            if (questionPanels[i] != null)
                questionPanels[i].SetActive(false);
        }

        ResetButtonColors();
    }

    void ResetButtonColors()
    {
        if (leftButtons != null)
        {
            for (int i = 0; i < leftButtons.Length; i++)
            {
                if (leftButtons[i] != null)
                {
                    Image img = leftButtons[i].GetComponent<Image>();
                    if (img != null)
                        img.color = normalColor;
                }
            }
        }

        if (rightButtons != null)
        {
            for (int i = 0; i < rightButtons.Length; i++)
            {
                if (rightButtons[i] != null)
                {
                    Image img = rightButtons[i].GetComponent<Image>();
                    if (img != null)
                        img.color = normalColor;
                }
            }
        }
    }

    void PlayClickSound()
{
    if (clickSound != null && audioSource != null)
    {
        audioSource.PlayOneShot(clickSound, 5f);
    }
}
}