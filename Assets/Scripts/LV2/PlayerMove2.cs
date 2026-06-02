using UnityEngine;

public class PlayerMove2 : MonoBehaviour
{
    public float moveSpeed = 5f;

    [Header("左右移動限制")]
    public float minX = -6f;
    public float maxX = 9f;

    [Header("Arduino 輸入設定")]
    public bool useArduinoInput = true;

    [Tooltip("剛進第二關時，先忽略 Arduino 幾秒，避免第一關殘留輸入")]
    public float ignoreArduinoAtStartTime = 0.5f;

    [Header("除錯")]
    public bool showInputDebug = false;

    PlayerStatus status;

    float startTime;

    void OnEnable()
    {
        ResetInputSimulatorState();
    }

    void Start()
    {
        status = GetComponent<PlayerStatus>();
        startTime = Time.time;

        ResetInputSimulatorState();
    }

    void Update()
    {
        if (GameManager2.instance != null && GameManager2.instance.gameEnded)
        {
            return;
        }

        if (status != null && status.isStunned)
        {
            return;
        }

        float h = 0f;

        // 鍵盤 A / D 優先
        bool keyboardLeft =
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.LeftArrow);

        bool keyboardRight =
            Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.RightArrow);

        if (keyboardLeft && !keyboardRight)
        {
            h = -1f;
        }
        else if (keyboardRight && !keyboardLeft)
        {
            h = 1f;
        }
        else if (keyboardLeft && keyboardRight)
        {
            h = 0f;
        }
        else
        {
            // 鍵盤沒按，才讀 Arduino
            bool canReadArduino = useArduinoInput &&
                                  Time.time - startTime >= ignoreArduinoAtStartTime;

            if (canReadArduino)
            {
                bool arduinoLeft = InputSimulator.leftPressed;
                bool arduinoRight = InputSimulator.rightPressed;

                if (arduinoLeft && !arduinoRight)
                {
                    h = -1f;
                }
                else if (arduinoRight && !arduinoLeft)
                {
                    h = 1f;
                }
                else
                {
                    // 兩邊都沒按，或兩邊同時卡住，都不要動
                    h = 0f;
                }
            }
        }

        if (showInputDebug)
        {
            Debug.Log(
                "【PlayerMove2】h=" + h +
                " keyboardA=" + keyboardLeft +
                " keyboardD=" + keyboardRight +
                " simLeft=" + InputSimulator.leftPressed +
                " simRight=" + InputSimulator.rightPressed
            );
        }

        float currentMoveSpeed = moveSpeed;

        if (FamilySkillManager.eliteSprintActive)
        {
            currentMoveSpeed *= FamilySkillManager.eliteSpeedMultiplier;
        }

        transform.Translate(Vector3.right * h * currentMoveSpeed * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    void ResetInputSimulatorState()
    {
        InputSimulator.leftPressed = false;
        InputSimulator.rightPressed = false;
        InputSimulator.leftDown = false;
        InputSimulator.rightDown = false;
        InputSimulator.blockUntilRelease = false;

        Debug.Log("【PlayerMove2】已重置 InputSimulator 左右輸入狀態");
    }
}