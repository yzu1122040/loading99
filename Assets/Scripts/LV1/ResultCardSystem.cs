using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System.Collections;

public class ResultCardSystem : MonoBehaviour
{
    [Header("身份卡總 Panel")]
    public GameObject resultCardPanel;

    [Header("三張家庭卡")]
    public GameObject moneyCard;
    public GameObject eliteCard;
    public GameObject loveCard;

    [Header("有圖面：一開始出現")]
    public GameObject moneyImageSide;
    public GameObject eliteImageSide;
    public GameObject loveImageSide;

    [Header("豪門男女背面")]
    public GameObject moneyMaleBack;
    public GameObject moneyFemaleBack;

    [Header("菁英男女背面")]
    public GameObject eliteMaleBack;
    public GameObject eliteFemaleBack;

    [Header("溫馨男女背面")]
    public GameObject loveMaleBack;
    public GameObject loveFemaleBack;

    [Header("豪門男文字")]
    public TextMeshProUGUI moneyMaleNameText;
    public TextMeshProUGUI moneyMaleGenderText;
    public TextMeshProUGUI moneyMaleFamilyText;

    [Header("豪門女文字")]
    public TextMeshProUGUI moneyFemaleNameText;
    public TextMeshProUGUI moneyFemaleGenderText;
    public TextMeshProUGUI moneyFemaleFamilyText;

    [Header("菁英男文字")]
    public TextMeshProUGUI eliteMaleNameText;
    public TextMeshProUGUI eliteMaleGenderText;
    public TextMeshProUGUI eliteMaleFamilyText;

    [Header("菁英女文字")]
    public TextMeshProUGUI eliteFemaleNameText;
    public TextMeshProUGUI eliteFemaleGenderText;
    public TextMeshProUGUI eliteFemaleFamilyText;

    [Header("溫馨男文字")]
    public TextMeshProUGUI loveMaleNameText;
    public TextMeshProUGUI loveMaleGenderText;
    public TextMeshProUGUI loveMaleFamilyText;

    [Header("溫馨女文字")]
    public TextMeshProUGUI loveFemaleNameText;
    public TextMeshProUGUI loveFemaleGenderText;
    public TextMeshProUGUI loveFemaleFamilyText;

    [Header("翻卡後轉場影片")]
    public GameObject transitionVideoPanel;
    public VideoPlayer transitionVideo;

    [Header("第二關規則說明")]
    public Level2RuleGuide level2RuleGuide;
    public float waitBeforeRuleGuide = 2f;

    [Header("音效")]
    public AudioSource audioSource;
    public AudioClip cardAppearSound;
    public AudioClip flipSound;

    [Header("卡片停留時間")]
    public float waitBeforeFlip = 4f;

    [Header("翻卡音效提前時間")]
    public float flipSoundLeadTime = 0.12f;

    private RectTransform card;
    private GameObject currentImageSide;
    private GameObject currentMaleBack;
    private GameObject currentFemaleBack;

    private bool canFlip = false;
    private bool flipped = false;

    string[] names =
    {
        "牛頓一下", "特斯拉風", "達文西瓜", "霍金不語", "居禮不累",
        "哥白尼想", "馬克思考", "達爾沒文", "蘇格拉底薪", "柏拉沒有圖",
        "亞里很多德", "孟德沒爾", "法拉第五天", "歐本海沒默", "牛頓頓",
        "特斯不拉", "居禮夫人", "霍金有夢", "圖靈不了", "哥白你說",
        "達文不西", "愛迪生氣", "愛因沒斯坦", "法拉不第", "亞里士多夢"
    };

    string[] genders = { "男", "女" };

    void Start()
    {
        if (resultCardPanel != null)
            resultCardPanel.SetActive(false);

        if (transitionVideoPanel != null)
            transitionVideoPanel.SetActive(false);

        if (level2RuleGuide != null)
            level2RuleGuide.gameObject.SetActive(false);

        if (transitionVideo != null)
        {
            transitionVideo.playOnAwake = false;
            transitionVideo.isLooping = false;
            transitionVideo.Stop();
        }

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (!canFlip || flipped) return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D) ||
            InputSimulator.leftDown || InputSimulator.rightDown)
        {
            InputSimulator.leftDown = false;
            InputSimulator.rightDown = false;

            flipped = true;
            StartCoroutine(FlipCard());
        }

    }

    public void ShowResultCard()
    {
        if (resultCardPanel != null)
            resultCardPanel.SetActive(true);

        if (transitionVideoPanel != null)
            transitionVideoPanel.SetActive(false);

        if (moneyCard != null) moneyCard.SetActive(false);
        if (eliteCard != null) eliteCard.SetActive(false);
        if (loveCard != null) loveCard.SetActive(false);

        HideAllBackSides();

        GenerateResultAndShowCard();

        if (currentImageSide != null)
            currentImageSide.SetActive(true);

        HideCurrentBackSides();

        if (card != null)
            card.localScale = Vector3.one;

        if (audioSource != null && cardAppearSound != null)
            audioSource.PlayOneShot(cardAppearSound);

        canFlip = false;
        flipped = false;

        Time.timeScale = 0f;

        StartCoroutine(EnableFlipAfterDelay());
    }

    IEnumerator EnableFlipAfterDelay()
    {
        yield return new WaitForSecondsRealtime(waitBeforeFlip);
        canFlip = true;
    }

    void GenerateResultAndShowCard()
    {
        GameManager gm = GameManager.instance;

        string finalName = names[Random.Range(0, names.Length)];
        string finalGender = genders[Random.Range(0, genders.Length)];

        IdentityData.finalName = finalName;
        IdentityData.SetGender(finalGender);

        if (gm != null)
        {
            gm.finalName = finalName;
            gm.finalGender = finalGender;
        }

        if (PlayerVisual.instance != null)
            PlayerVisual.instance.ShowNormal();

        if (gm != null && gm.moneyPoint >= gm.elitePoint && gm.moneyPoint >= gm.lovePoint)
        {
            SetFamilyAndCard("豪門家庭", moneyCard, moneyImageSide, moneyMaleBack, moneyFemaleBack, gm);
            SetTextGroup(moneyMaleNameText, moneyMaleGenderText, moneyMaleFamilyText);
            SetTextGroup(moneyFemaleNameText, moneyFemaleGenderText, moneyFemaleFamilyText);
        }
        else if (gm != null && gm.elitePoint >= gm.moneyPoint && gm.elitePoint >= gm.lovePoint)
        {
            SetFamilyAndCard("菁英家庭", eliteCard, eliteImageSide, eliteMaleBack, eliteFemaleBack, gm);
            SetTextGroup(eliteMaleNameText, eliteMaleGenderText, eliteMaleFamilyText);
            SetTextGroup(eliteFemaleNameText, eliteFemaleGenderText, eliteFemaleFamilyText);
        }
        else
        {
            SetFamilyAndCard("溫馨家庭", loveCard, loveImageSide, loveMaleBack, loveFemaleBack, gm);
            SetTextGroup(loveMaleNameText, loveMaleGenderText, loveMaleFamilyText);
            SetTextGroup(loveFemaleNameText, loveFemaleGenderText, loveFemaleFamilyText);
        }
    }

    void SetFamilyAndCard(
        string family,
        GameObject cardObject,
        GameObject imageSide,
        GameObject maleBack,
        GameObject femaleBack,
        GameManager gm
    )
    {
        IdentityData.SetFamily(family);

        if (gm != null)
            gm.finalFamily = family;

        if (cardObject != null)
        {
            cardObject.SetActive(true);
            card = cardObject.GetComponent<RectTransform>();
        }

        currentImageSide = imageSide;
        currentMaleBack = maleBack;
        currentFemaleBack = femaleBack;
    }

    void SetTextGroup(
        TextMeshProUGUI nameText,
        TextMeshProUGUI genderText,
        TextMeshProUGUI familyText
    )
    {
        if (nameText != null) nameText.text = IdentityData.finalName;
        if (genderText != null) genderText.text = IdentityData.finalGender;
        if (familyText != null) familyText.text = IdentityData.finalFamily;
    }

    void HideAllBackSides()
    {
        if (moneyMaleBack != null) moneyMaleBack.SetActive(false);
        if (moneyFemaleBack != null) moneyFemaleBack.SetActive(false);

        if (eliteMaleBack != null) eliteMaleBack.SetActive(false);
        if (eliteFemaleBack != null) eliteFemaleBack.SetActive(false);

        if (loveMaleBack != null) loveMaleBack.SetActive(false);
        if (loveFemaleBack != null) loveFemaleBack.SetActive(false);
    }

    void HideCurrentBackSides()
    {
        if (currentMaleBack != null)
            currentMaleBack.SetActive(false);

        if (currentFemaleBack != null)
            currentFemaleBack.SetActive(false);
    }

    void ShowGenderBackSide()
    {
        HideCurrentBackSides();

        if (IdentityData.finalGender == "男")
        {
            if (currentMaleBack != null)
                currentMaleBack.SetActive(true);
        }
        else
        {
            if (currentFemaleBack != null)
                currentFemaleBack.SetActive(true);
        }
    }

    IEnumerator FlipCard()
    {
        if (card == null)
            yield break;

        if (audioSource != null && flipSound != null)
            audioSource.PlayOneShot(flipSound);

        if (flipSoundLeadTime > 0f)
            yield return new WaitForSecondsRealtime(flipSoundLeadTime);

        float t = 0f;

        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;
            float x = Mathf.Lerp(1f, 0f, t / 0.25f);
            card.localScale = new Vector3(x, 1f, 1f);
            yield return null;
        }

        if (currentImageSide != null)
            currentImageSide.SetActive(false);

        ShowGenderBackSide();

        t = 0f;

        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;
            float x = Mathf.Lerp(0f, 1f, t / 0.25f);
            card.localScale = new Vector3(x, 1f, 1f);
            yield return null;
        }

        card.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(waitBeforeRuleGuide);

        if (resultCardPanel != null)
            resultCardPanel.SetActive(false);

        yield return StartCoroutine(PlayTransitionVideo());

        if (level2RuleGuide != null)
            level2RuleGuide.OpenRules();
    }

    IEnumerator PlayTransitionVideo()
    {
        if (transitionVideoPanel == null || transitionVideo == null)
            yield break;

        transitionVideoPanel.SetActive(true);

        transitionVideo.playOnAwake = false;
        transitionVideo.isLooping = false;

        transitionVideo.Stop();
        transitionVideo.time = 0;
        transitionVideo.Prepare();

        while (!transitionVideo.isPrepared)
            yield return null;

        transitionVideo.Play();

        yield return new WaitForSecondsRealtime(0.3f);

        while (transitionVideo.isPlaying)
            yield return null;

        transitionVideo.Stop();

        if (transitionVideoPanel != null)
            transitionVideoPanel.SetActive(false);
    }
}