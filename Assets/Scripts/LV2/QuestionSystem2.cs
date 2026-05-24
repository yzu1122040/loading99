using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class QuestionSystem2 : MonoBehaviour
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

   
    IEnumerator PressLeft()
    {
        isChoosing = true;
        canChoose = false;

        PlayClickSound();
        yield return StartCoroutine(ButtonFlash(GetLeftButton()));  
    }

    IEnumerator PressRight()
    {
        isChoosing = true;
        canChoose = false;

        PlayClickSound();
        yield return StartCoroutine(ButtonFlash(GetRightButton()));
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

  

   

   

    void CloseQuestion()
    {
        Time.timeScale = 1f;

        CloseAllPanels();

        currentPanelIndex = -1;
        questionIsOpen = false;
        canChoose = false;
        isChoosing = false;

      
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