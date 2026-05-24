using UnityEngine;
using System.Collections;

public class GameManager2 : MonoBehaviour
{
    public static GameManager2 instance;

    [Header("系統")]
    public EliteSystem2 eliteSystem;
    public StressSystem2 stressSystem;
    public TimerSystem2 timerSystem;
    public QuestionSystem2 questionSystem;


    [Header("遊戲控制")]
    public float globalMoveSpeed = 20f;
    public bool gameEnded = false;


  
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

  


    public void TimeUpCheckResult()
    {
        if (gameEnded) return;
    }

    public void FinalResult()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
            timerSystem.StopTimer();
        Debug.Log("【GameManager2】把 timeScale 設成 0");
        Time.timeScale = 0f;

    }

       public void FailGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (timerSystem != null)
            timerSystem.StopTimer();
        Debug.Log("【GameManager2】把 timeScale 設成 0");
        Time.timeScale = 0f;

        
    }



}