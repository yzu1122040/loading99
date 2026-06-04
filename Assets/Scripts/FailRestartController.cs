using UnityEngine;
using UnityEngine.SceneManagement;

public class FailRestartController : MonoBehaviour
{
    [Header("重玩選擇 Panel")]
    public GameObject failRestartPanel;

    [Header("場景名稱")]
    public string level1SceneName = "Run_1(0430)";
    public string level2SceneName = "Run2";

    private bool canChooseRestart = false;

    void Start()
    {
        canChooseRestart = false;

        if (failRestartPanel != null)
            failRestartPanel.SetActive(false);
    }

    void Update()
    {
       if (!canChooseRestart) return;

if (Input.GetKeyDown(KeyCode.LeftArrow) || 
    Input.GetKeyDown(KeyCode.A) || 
    InputSimulator.leftDown)
{
    canChooseRestart = false;
    RestartFromLevel1();
}

if (Input.GetKeyDown(KeyCode.RightArrow) || 
    Input.GetKeyDown(KeyCode.D) || 
    InputSimulator.rightDown)
{
    canChooseRestart = false;
    RestartFromLevel2();
}
    }

    public void ShowRestartPanelOnly()
    {
        Time.timeScale = 0f;
        canChooseRestart = true;

        if (failRestartPanel != null)
        {
            failRestartPanel.SetActive(true);
            failRestartPanel.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogWarning("【FailRestartController】FailRestartPanel 沒有拖");
        }
    }

    void RestartFromLevel1()
    {
        canChooseRestart = false;
        Time.timeScale = 1f;

        ResetSecondLevelStaticStates();

        if (GameManager.instance != null)
            Destroy(GameManager.instance.gameObject);

        SceneManager.LoadScene(level1SceneName);
    }

    void RestartFromLevel2()
    {
        canChooseRestart = false;
        Time.timeScale = 1f;

        ResetSecondLevelStaticStates();

        SceneManager.LoadScene(level2SceneName);
    }

    void ResetSecondLevelStaticStates()
    {
        if (GameManager2.instance != null)
        {
            GameManager2.instance.gameEnded = false;
        }

        PlayerStatus.stopItemMove = false;
        PlayerStatus.itemMoveSpeedMultiplier = 1f;
        PlayerStatus.mudCount = 0;

        InputSimulator.leftPressed = false;
        InputSimulator.rightPressed = false;
        InputSimulator.leftDown = false;
        InputSimulator.rightDown = false;
        InputSimulator.blockUntilRelease = false;

        FamilySkillManager.eliteSprintActive = false;
        FamilySkillManager.magnetActive = false;
        FamilySkillManager.ignoreObstacle = false;
        FamilySkillManager.itemSpawnPaused = false;
        FamilySkillManager.obstacleSpawnPaused = false;
    }
}