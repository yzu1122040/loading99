using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class QuestionSystem : MonoBehaviour
{
    [Header("五個情境題 Panel")]
    public GameObject questionPanel1;
    public GameObject questionPanel2;
    public GameObject questionPanel3;
    public GameObject questionPanel4;
    public GameObject questionPanel5;

    [Header("遊戲規則 Panel：只會在第一題前顯示一次")]
    public GameObject rulePanel;

    [Header("規則 Panel 顯示秒數")]
    public float ruleShowTime = 2f;

    [Header("情境2播完後的選項 Panel")]
    public GameObject questionPanel2Choice;

    [Header("情境3播完後的選項 Panel")]
    public GameObject questionPanel3Choice;

    [Header("背景音樂")]
    public AudioSource backgroundMusic;

    [Header("身份卡系統")]
    public ResultCardSystem resultCardSystem;

    [Header("統一轉場播放器")]
    public FamilyTransitionPlayer familyTransitionPlayer;

    private bool isQuestionOpen = false;
    private int currentQuestionIndex = 0;

    // 避免規則 Panel 重複顯示
    private bool hasShownRulePanel = false;

    void Start()
    {
        Time.timeScale = 1f;
        CloseAllPanels();
    }

    public void OpenQuestion()
    {
        if (isQuestionOpen) return;
        if (currentQuestionIndex >= 5) return;

        Time.timeScale = 0f;

        if (backgroundMusic != null)
            backgroundMusic.Pause();

        CloseAllPanels();

        currentQuestionIndex++;
        isQuestionOpen = true;

        // 只有第一題前顯示一次遊戲規則
        if (currentQuestionIndex == 1 && !hasShownRulePanel)
        {
            hasShownRulePanel = true;
            ShowRulePanel();
        }
        else
        {
            // 第二題以後直接顯示題目，不再跳提示 Panel
            ShowCurrentQuestionPanel();
        }
    }

    void ShowRulePanel()
    {
        CloseAllPanels();

        if (rulePanel != null)
        {
            rulePanel.SetActive(true);
            rulePanel.transform.SetAsLastSibling();
        }

        StartCoroutine(RuleThenShowQuestion());
    }

    IEnumerator RuleThenShowQuestion()
    {
        yield return new WaitForSecondsRealtime(ruleShowTime);

        CloseAllPanels();
        ShowCurrentQuestionPanel();
    }

    void ShowCurrentQuestionPanel()
    {
        GameObject questionPanel = GetCurrentQuestionPanel();

        if (questionPanel != null)
        {
            questionPanel.SetActive(true);
            questionPanel.transform.SetAsLastSibling();
        }

        Time.timeScale = 0f;
        isQuestionOpen = true;
    }

    GameObject GetCurrentQuestionPanel()
    {
        if (currentQuestionIndex == 1) return questionPanel1;
        if (currentQuestionIndex == 2) return questionPanel2;
        if (currentQuestionIndex == 3) return questionPanel3;
        if (currentQuestionIndex == 4) return questionPanel4;
        if (currentQuestionIndex == 5) return questionPanel5;

        return null;
    }

    public void OpenQuestion2ChoicePanel()
    {
        StopVideosInside(questionPanel2);

        if (questionPanel2 != null)
            questionPanel2.SetActive(false);

        if (questionPanel3 != null)
            questionPanel3.SetActive(false);

        if (questionPanel2Choice != null)
        {
            questionPanel2Choice.SetActive(true);
            questionPanel2Choice.transform.SetAsLastSibling();
        }

        if (questionPanel3Choice != null)
            questionPanel3Choice.SetActive(false);

        Time.timeScale = 0f;
        isQuestionOpen = true;
    }

    public void OpenQuestion3ChoicePanel()
    {
        StopVideosInside(questionPanel3);

        if (questionPanel2 != null)
            questionPanel2.SetActive(false);

        if (questionPanel3 != null)
            questionPanel3.SetActive(false);

        if (questionPanel2Choice != null)
            questionPanel2Choice.SetActive(false);

        if (questionPanel3Choice != null)
        {
            questionPanel3Choice.SetActive(true);
            questionPanel3Choice.transform.SetAsLastSibling();
        }

        Time.timeScale = 0f;
        isQuestionOpen = true;
    }

    public void OpenQuestion1ChoicePanel()
    {
        OpenQuestion2ChoicePanel();
    }

    public void CloseQuestion()
    {
        StopAllCoroutines();

        CloseAllPanels();
        isQuestionOpen = false;

        if (GameManager.instance != null)
            GameManager.instance.answeredQuestionCount++;

        if (currentQuestionIndex >= 5)
        {
            DecideFamily();

            if (familyTransitionPlayer != null)
                familyTransitionPlayer.PlayTransition(ShowResultCard);
            else
                ShowResultCard();
        }
        else
        {
            Time.timeScale = 1f;

            if (backgroundMusic != null)
                backgroundMusic.UnPause();
        }
    }

    void StopVideosInside(GameObject panel)
    {
        if (panel == null) return;

        VideoPlayer[] videos = panel.GetComponentsInChildren<VideoPlayer>(true);

        foreach (VideoPlayer vp in videos)
        {
            if (vp != null)
                vp.Stop();
        }
    }

    void DecideFamily()
    {
        GameManager gm = GameManager.instance;

        if (gm == null) return;

        if (gm.moneyPoint >= gm.elitePoint && gm.moneyPoint >= gm.lovePoint)
            gm.finalFamily = "豪門家庭";
        else if (gm.elitePoint >= gm.moneyPoint && gm.elitePoint >= gm.lovePoint)
            gm.finalFamily = "菁英家庭";
        else
            gm.finalFamily = "溫馨家庭";
    }

    void ShowResultCard()
    {
        if (resultCardSystem != null)
            resultCardSystem.ShowResultCard();
        else if (GameManager.instance != null)
            GameManager.instance.EndGame();
    }

    void CloseAllPanels()
    {
        StopVideosInside(questionPanel1);
        StopVideosInside(questionPanel2);
        StopVideosInside(questionPanel3);
        StopVideosInside(questionPanel4);
        StopVideosInside(questionPanel5);

        if (questionPanel1 != null) questionPanel1.SetActive(false);
        if (questionPanel2 != null) questionPanel2.SetActive(false);
        if (questionPanel3 != null) questionPanel3.SetActive(false);
        if (questionPanel4 != null) questionPanel4.SetActive(false);
        if (questionPanel5 != null) questionPanel5.SetActive(false);

        if (rulePanel != null) rulePanel.SetActive(false);

        if (questionPanel2Choice != null) questionPanel2Choice.SetActive(false);
        if (questionPanel3Choice != null) questionPanel3Choice.SetActive(false);
    }
}