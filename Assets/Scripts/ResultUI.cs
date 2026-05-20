using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ResultUI : MonoBehaviour
{
    public GameObject resultPanel;
    public Image cardBG;

    public TextMeshProUGUI titleText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI genderText;
    public TextMeshProUGUI familyText;

    public TextMeshProUGUI heartCountText;
    public TextMeshProUGUI awardCountText;
    public TextMeshProUGUI moneyCountText;

    [Header("顯示時間")]
    public float showTime = 5f;

    void Start()
    {
        if (resultPanel != null)
            resultPanel.SetActive(false);
    }

    public void ShowResult()
    {
        if (resultPanel != null)
            resultPanel.SetActive(true);

        titleText.text = "新生身份卡";

        nameText.text = "名字：" + GameManager.instance.finalName;
        genderText.text = "性別：" + GameManager.instance.finalGender;
        familyText.text = "家庭：" + GameManager.instance.finalFamily;

        heartCountText.text = GameManager.instance.loveFamilyPoint.ToString();
        awardCountText.text = GameManager.instance.eliteFamilyPoint.ToString();
        moneyCountText.text = GameManager.instance.richFamilyPoint.ToString();

        UpdateCardStyle();

        StartCoroutine(AutoHide());
    }

    IEnumerator AutoHide()
    {
        yield return new WaitForSecondsRealtime(showTime);

        if (resultPanel != null)
            resultPanel.SetActive(false);
    }

    void UpdateCardStyle()
    {
        if (GameManager.instance.finalFamily == "情感支持型家庭")
        {
            cardBG.color = new Color(1f, 0.85f, 0.85f);
        }
        else if (GameManager.instance.finalFamily == "成就驅動型家庭")
        {
            cardBG.color = new Color(0.85f, 0.9f, 1f);
        }
        else if (GameManager.instance.finalFamily == "資本導向型家庭")
        {
            cardBG.color = new Color(1f, 0.92f, 0.55f);
        }
    }
}