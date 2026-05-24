using UnityEngine;
using UnityEngine.UI;

public class ChoiceButton : MonoBehaviour
{
    public enum ChoiceType
    {
        MoneyFamily,
        EliteFamily,
        LoveFamily
    }

    public ChoiceType choiceType;

    private Image image;

    void Start()
    {
        image = GetComponent<Image>();
    }

    public void SelectChoice()
    {
        if (image != null)
        {
            image.color = Color.yellow;
        }

        switch (choiceType)
        {
            case ChoiceType.MoneyFamily:
                Debug.Log("選擇：有錢家庭");
                break;

            case ChoiceType.EliteFamily:
                Debug.Log("選擇：精英家庭");
                break;

            case ChoiceType.LoveFamily:
                Debug.Log("選擇：友愛家庭");
                break;
        }

        FindObjectOfType<QuestionSystem>().CloseQuestion();
    }
}