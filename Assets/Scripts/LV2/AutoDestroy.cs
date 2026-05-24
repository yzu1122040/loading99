using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float destroyZ = -10f;

    void Update()
    {
        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}