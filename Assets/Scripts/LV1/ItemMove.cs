using UnityEngine;

public class ItemMove : MonoBehaviour
{
    public float destroyZ = -10f;
    public bool isChanceQ = false;

    void Update()
    {
        if (GameManager.instance == null) return;
        if (GameManager.instance.gameEnded) return;

        float speed = GameManager.instance.globalMoveSpeed;

        transform.Translate(Vector3.back * speed * Time.deltaTime);

        if (transform.position.z < destroyZ)
        {
            if (isChanceQ)
            {
                GameManager.instance.questionChanceOnField = false;
                GameManager.instance.lastChanceQEndTime = Time.time;
            }

            Destroy(gameObject);
        }
    }
}