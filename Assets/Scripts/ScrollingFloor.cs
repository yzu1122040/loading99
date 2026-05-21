using UnityEngine;

public class ScrollingFloor : MonoBehaviour
{
    [Header("操場跑道")]
    public Transform floor1;
    public Transform floor2;
    public float floorLength = 152f;
    public float floorResetZ = -152f;

    [Header("左草地")]
    public Transform grassLeft1;
    public Transform grassLeft2;
    public float grassLeftLength = 100f;
    public float grassLeftResetZ = -100f;

    [Header("右草地")]
    public Transform grassRight1;
    public Transform grassRight2;
    public float grassRightLength = 100f;
    public float grassRightResetZ = -100f;

    [Header("移動速度")]
    public float moveSpeed = 10f;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameEnded) return;
        if (PlayerStatus.stopItemMove) return;

        float finalSpeed = moveSpeed;

        // 菁英家庭技能發動時，地板一起加速
        if (FamilySkillManager.eliteSprintActive)
        {
            finalSpeed *= FamilySkillManager.eliteSpeedMultiplier;
        }

        MovePair(floor1, floor2, floorLength, floorResetZ, finalSpeed);
        MovePair(grassLeft1, grassLeft2, grassLeftLength, grassLeftResetZ, finalSpeed);
        MovePair(grassRight1, grassRight2, grassRightLength, grassRightResetZ, finalSpeed);
    }

    void MovePair(Transform obj1, Transform obj2, float length, float resetZ, float finalSpeed)
    {
        if (obj1 == null || obj2 == null) return;

        Vector3 move = Vector3.back * finalSpeed * Time.deltaTime;

        obj1.position += move;
        obj2.position += move;

        if (obj1.position.z <= resetZ)
        {
            obj1.position = new Vector3(
                obj1.position.x,
                obj1.position.y,
                obj2.position.z + length
            );
        }

        if (obj2.position.z <= resetZ)
        {
            obj2.position = new Vector3(
                obj2.position.x,
                obj2.position.y,
                obj1.position.z + length
            );
        }
    }
}