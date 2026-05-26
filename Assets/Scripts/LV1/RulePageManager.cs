using UnityEngine;

public class RulePageManager : MonoBehaviour
{
    [Header("四張規則圖")]
    public GameObject[] rulePages;

    int currentPage = 0;

    void Start()
    {
        ShowPage(0);
    }

    public void NextPage()
    {
        currentPage++;

        if (currentPage >= rulePages.Length)
        {
            currentPage = rulePages.Length - 1;
            return;
        }

        ShowPage(currentPage);
    }

    void ShowPage(int index)
    {
        for (int i = 0; i < rulePages.Length; i++)
        {
            rulePages[i].SetActive(false);
        }

        rulePages[index].SetActive(true);
    }
}