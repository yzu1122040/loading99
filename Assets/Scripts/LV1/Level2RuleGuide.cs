using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Level2RuleGuide : MonoBehaviour
{
    [Header("規則圖片顯示")]
    public Image ruleImage;

    [Header("四張規則圖片")]
    public Sprite[] ruleSprites;

    [Header("下一關場景名稱")]
    public string nextSceneName = "Run2";

    int currentIndex = 0;
    bool isOpen = false;

    public void OpenRules()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;

        currentIndex = 0;
        isOpen = true;

        ShowCurrentRule();
    }

    void Update()
    {
        if (!isOpen) return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            NextRule();
        }
    }

    public void NextRule()
    {
        currentIndex++;

        if (currentIndex >= ruleSprites.Length)
        {
            isOpen = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        ShowCurrentRule();
    }

    void ShowCurrentRule()
    {
        if (ruleImage != null && ruleSprites != null && ruleSprites.Length > 0)
        {
            ruleImage.sprite = ruleSprites[currentIndex];
        }
    }
}