using UnityEngine;
using UnityEngine.UI;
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

    [Header("音效")]
    public AudioSource audioSource;

    [Header("卡片出現音效")]
    public AudioClip cardAppearSound;

    [Header("翻卡音效")]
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
        "牛頓一下",
        "特斯拉風",
        "達文西瓜",
        "霍金不語",
        "居禮不累",
        "哥白尼想",
        "馬克思考",
        "達爾沒文",
        "蘇格拉底薪",
        "柏拉沒有圖",
        "亞里很多德",
        "孟德沒爾",
        "法拉第五天",
        "歐本海沒默",
        "牛頓頓",
        "特斯不拉",
        "居禮夫人",
        "霍金有夢",
        "圖靈不了",
        "哥白你說",
        "達文不西",
        "愛迪生氣",
        "愛因沒斯坦",
        "法拉不第",
        "亞里士多夢"
    };

    string[] genders = { "男", "女" };

    void Start()
    {
        if (resultCardPanel != null)
            resultCardPanel.SetActive(false);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (!canFlip || flipped) return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            flipped = true;
            StartCoroutine(FlipCard());
        }
    }

    public void ShowResultCard()
    {
        if (resultCardPanel != null)
            resultCardPanel.SetActive(true);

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

        // 卡片一出現立刻播音效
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

        if (gm == null) return;

        gm.finalName = names[Random.Range(0, names.Length)];
        gm.finalGender = genders[Random.Range(0, genders.Length)];

        if (gm.moneyPoint >= gm.elitePoint && gm.moneyPoint >= gm.lovePoint)
        {
            gm.finalFamily = "豪門家庭";

            if (moneyCard != null)
                moneyCard.SetActive(true);

            card = moneyCard.GetComponent<RectTransform>();

            currentImageSide = moneyImageSide;
            currentDataSide = moneyDataSide;

            SetCardText(
                moneyNameText,
                moneyGenderText,
                moneyFamilyText,
                gm
            );
        }
        else if (gm.elitePoint >= gm.moneyPoint && gm.elitePoint >= gm.lovePoint)
        {
            gm.finalFamily = "菁英家庭";

            if (eliteCard != null)
                eliteCard.SetActive(true);

            card = eliteCard.GetComponent<RectTransform>();

            currentImageSide = eliteImageSide;
            currentDataSide = eliteDataSide;

            SetCardText(
                eliteNameText,
                eliteGenderText,
                eliteFamilyText,
                gm
            );
        }
        else
        {
            gm.finalFamily = "溫馨家庭";

            if (loveCard != null)
                loveCard.SetActive(true);

            card = loveCard.GetComponent<RectTransform>();

            currentImageSide = loveImageSide;
            currentDataSide = loveDataSide;

            SetCardText(
                loveNameText,
                loveGenderText,
                loveFamilyText,
                gm
            );
        }
    }

    void SetCardText(
        TextMeshProUGUI name,
        TextMeshProUGUI gender,
        TextMeshProUGUI family,
        GameManager gm
    )
    {
        if (name != null)
            name.text = gm.finalName;

        if (gender != null)
            gender.text = gm.finalGender;

        if (family != null)
            family.text = gm.finalFamily;
    }

    IEnumerator FlipCard()
    {
        if (card == null)
            yield break;

        // 翻卡音效提前播放
        if (audioSource != null && flipSound != null)
            audioSource.PlayOneShot(flipSound);

        if (flipSoundLeadTime > 0f)
            yield return new WaitForSecondsRealtime(flipSoundLeadTime);

        float t = 0f;

        // 縮成一條線
        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;

            float x = Mathf.Lerp(1f, 0f, t / 0.25f);

            card.localScale = new Vector3(x, 1f, 1f);

            yield return null;
        }

        // 換面
        if (currentImageSide != null)
            currentImageSide.SetActive(false);

        if (currentDataSide != null)
            currentDataSide.SetActive(true);

        t = 0f;

        // 翻開
        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;

            float x = Mathf.Lerp(0f, 1f, t / 0.25f);

            card.localScale = new Vector3(x, 1f, 1f);

            yield return null;
        }

        card.localScale = Vector3.one;
    }
}