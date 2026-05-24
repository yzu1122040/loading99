using UnityEngine;

public class QuestionSystem : MonoBehaviour
{
    [Header("五個情境題 Panel")]
    public GameObject questionPanel1;
    public GameObject questionPanel2;
    public GameObject questionPanel3;
    public GameObject questionPanel4;
    public GameObject questionPanel5;

    [Header("情境1通知播完後的選項 Panel")]
    public GameObject questionPanel1Choice;

    [Header("情境3影片播完後的選項 Panel")]
    public GameObject questionPanel3Choice;

    [Header("背景音樂")]
    public AudioSource backgroundMusic;

    [Header("身份卡系統")]
    public ResultCardSystem resultCardSystem;

    [Header("統一轉場播放器")]
    public FamilyTransitionPlayer familyTransitionPlayer;

    private bool isQuestionOpen = false;
    private int currentQuestionIndex = 0;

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

        if (currentQuestionIndex == 1 && questionPanel1 != null)
            questionPanel1.SetActive(true);
        else if (currentQuestionIndex == 2 && questionPanel2 != null)
            questionPanel2.SetActive(true);
        else if (currentQuestionIndex == 3 && questionPanel3 != null)
            questionPanel3.SetActive(true);
        else if (currentQuestionIndex == 4 && questionPanel4 != null)
            questionPanel4.SetActive(true);
        else if (currentQuestionIndex == 5 && questionPanel5 != null)
            questionPanel5.SetActive(true);

        isQuestionOpen = true;

        Debug.Log("開啟第 " + currentQuestionIndex + " 題");
    }

    public void OpenQuestion1ChoicePanel()
    {
        if (questionPanel1 != null)
            questionPanel1.SetActive(false);

        if (questionPanel1Choice != null)
            questionPanel1Choice.SetActive(true);
    }

    public void CloseQuestion()
    {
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
        if (questionPanel1 != null) questionPanel1.SetActive(false);
        if (questionPanel2 != null) questionPanel2.SetActive(false);
        if (questionPanel3 != null) questionPanel3.SetActive(false);
        if (questionPanel4 != null) questionPanel4.SetActive(false);
        if (questionPanel5 != null) questionPanel5.SetActive(false);

        if (questionPanel1Choice != null) questionPanel1Choice.SetActive(false);
        if (questionPanel3Choice != null) questionPanel3Choice.SetActive(false);
    }
}