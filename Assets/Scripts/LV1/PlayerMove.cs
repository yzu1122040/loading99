using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private float moveSpeed = 6f;

    // 硬性鎖死左右邊界，不吃 Inspector 舊數值
    private float minX = -5.0f;
  private float maxX = 8.7f;

    void Update()
    {
        if (Time.timeScale == 0f) return;

        float move = 0f;

        if (Input.GetKey(KeyCode.A) || InputSimulator.leftPressed)
        {
            move = -1f;
        }
        else if (Input.GetKey(KeyCode.D) || InputSimulator.rightPressed)
        {
            move = 1f;
        }


        Vector3 pos = transform.position;
        pos.x += move * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }
}