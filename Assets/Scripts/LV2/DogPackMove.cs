using UnityEngine;

public class DogPackMove : MonoBehaviour
{
    public float moveSpeed = 18f;
    public float destroyZ = -10f;

    void Update()
    {
        if (GameManager2.instance == null) return;
        if (GameManager2.instance.gameEnded) return;

        if (PlayerStatus.stopItemMove)
        {
            return;
        }

        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}