using UnityEngine;

public class NPCUnlockUI : MonoBehaviour
{
    public static NPCUnlockUI instance;

    [Header("奶奶")]
    public GameObject grandmaLocked;
    public GameObject grandmaUnlocked;

    [Header("宣傳")]
    public GameObject promoLocked;
    public GameObject promoUnlocked;

    [Header("爺爺")]
    public GameObject grandpaLocked;
    public GameObject grandpaUnlocked;

    private bool grandmaDone = false;
    private bool promoDone = false;
    private bool grandpaDone = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        if (grandmaLocked != null) grandmaLocked.SetActive(!grandmaDone);
        if (grandmaUnlocked != null) grandmaUnlocked.SetActive(grandmaDone);

        if (promoLocked != null) promoLocked.SetActive(!promoDone);
        if (promoUnlocked != null) promoUnlocked.SetActive(promoDone);

        if (grandpaLocked != null) grandpaLocked.SetActive(!grandpaDone);
        if (grandpaUnlocked != null) grandpaUnlocked.SetActive(grandpaDone);
    }

    public void UnlockGrandma()
    {
        grandmaDone = true;
        RefreshUI();
    }

    public void UnlockPromo()
    {
        promoDone = true;
        RefreshUI();
    }

    public void UnlockGrandpa()
    {
        grandpaDone = true;
        RefreshUI();
    }
}