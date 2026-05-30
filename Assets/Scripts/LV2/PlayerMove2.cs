using UnityEngine;

public class PlayerMove2 : MonoBehaviour
{
    public float moveSpeed = 5f;

    [Header("左右移動限制")]
    public float minX = -6f;
    public float maxX = 9f;

    PlayerStatus status;

    void Start()
    {
        status = GetComponent<PlayerStatus>();
    }

    void Update()
    {
        if (status != null && status.isStunned)
        {
            return;
        }

        float h = Input.GetAxis("Horizontal");

        // Arduino 左右按鈕
        if (InputSimulator.leftPressed)
        {
            h = -1f;
        }
        else if (InputSimulator.rightPressed)
        {
            h = 1f;
        }

        //  Debug.Log("h = " + h + 
        //   " left=" + InputSimulator.leftPressed + 
        //   " right=" + InputSimulator.rightPressed);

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
}