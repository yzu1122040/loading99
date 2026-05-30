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

    [Header("資料面：按 A/D 後出現")]
    public GameObject moneyDataSide;
    public GameObject eliteDataSide;
    public GameObject loveDataSide;

    [Header("豪門文字")]
    public TextMeshProUGUI moneyNameText;
    public TextMeshProUGUI moneyGenderText;
    public TextMeshProUGUI moneyFamilyText;

    [Header("菁英文字")]
    public TextMeshProUGUI eliteNameText;
    public TextMeshProUGUI eliteGenderText;
    public TextMeshProUGUI eliteFamilyText;

    [Header("溫馨文字")]
    public TextMeshProUGUI loveNameText;
    public TextMeshProUGUI loveGenderText;
    public TextMeshProUGUI loveFamilyText;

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
    private GameObject currentDataSide;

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

        GenerateResultAndShowCard();

        if (currentImageSide != null)
            currentImageSide.SetActive(true);

        if (currentDataSide != null)
            currentDataSide.SetActive(false);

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

        if (gm == null)
            Debug.LogWarning("找不到 GameManager，但仍會用 IdentityData 儲存身份資料");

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
            SetFamilyAndCard("豪門家庭", moneyCard, moneyImageSide, moneyDataSide, moneyNameText, moneyGenderText, moneyFamilyText, gm);
        }
        else if (gm != null && gm.elitePoint >= gm.moneyPoint && gm.elitePoint >= gm.lovePoint)
        {
            SetFamilyAndCard("菁英家庭", eliteCard, eliteImageSide, eliteDataSide, eliteNameText, eliteGenderText, eliteFamilyText, gm);
        }
        else
        {
            SetFamilyAndCard("溫馨家庭", loveCard, loveImageSide, loveDataSide, loveNameText, loveGenderText, loveFamilyText, gm);
        }
    }

    void SetFamilyAndCard(
        string family,
        GameObject cardObject,
        GameObject imageSide,
        GameObject dataSide,
        TextMeshProUGUI nameText,
        TextMeshProUGUI genderText,
        TextMeshProUGUI familyText,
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
        currentDataSide = dataSide;

        if (nameText != null) nameText.text = IdentityData.finalName;
        if (genderText != null) genderText.text = IdentityData.finalGender;
        if (familyText != null) familyText.text = IdentityData.finalFamily;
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

        if (currentDataSide != null)
            currentDataSide.SetActive(true);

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

        transitionVideo.Stop();
        transitionVideo.time = 0;
        transitionVideo.Play();

        yield return new WaitForSecondsRealtime(0.1f);

        while (transitionVideo.isPlaying)
            yield return null;

        transitionVideo.Stop();

        if (transitionVideoPanel != null)
            transitionVideoPanel.SetActive(false);
    }
}