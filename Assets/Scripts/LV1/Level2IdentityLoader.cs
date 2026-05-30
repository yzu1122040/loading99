using UnityEngine;

public class Level2IdentityLoader : MonoBehaviour
{
    public GameObject boyPlayer;
    public GameObject girlPlayer;

    void Start()
    {
        Debug.Log("Run2 讀到性別：" + IdentityData.finalGender);

        if (IdentityData.finalGender == "女")
        {
            boyPlayer.SetActive(false);
            girlPlayer.SetActive(true);
        }
        else
        {
            boyPlayer.SetActive(true);
            girlPlayer.SetActive(false);
        }
    }
}