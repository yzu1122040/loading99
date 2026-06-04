using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerVisual : MonoBehaviour
{
    public static PlayerVisual instance;

    [Header("男生角色圖片")]
    public GameObject boyNormalObject;
    public GameObject boyStunObject;
    public GameObject boyFlatObject;

    [Header("女生角色圖片")]
    public GameObject girlNormalObject;
    public GameObject girlStunObject;
    public GameObject girlFlatObject;

    [Header("預設性別")]
    public string defaultGender = "男";

    [Header("技能疊加圖片")]
    public GameObject skillEffectObject;

    GameObject currentObject;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        StartCoroutine(DelayShowNormal());
        if (skillEffectObject != null)
            skillEffectObject.SetActive(false);
    }

    IEnumerator DelayShowNormal()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        ShowNormal();
    }

    void HideAllCharacters()
    {
        SpriteRenderer[] allRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer sr in allRenderers)
        {
            sr.enabled = false;
        }

        Image[] allImages = GetComponentsInChildren<Image>(true);

        foreach (Image img in allImages)
        {
            img.enabled = false;
        }
    }

    string GetGender()
    {
        string gender = IdentityData.finalGender;

        if (!string.IsNullOrEmpty(gender))
        {
            return gender.Trim();
        }

        return defaultGender;
    }

    public void ShowNormal()
    {
        HideAllCharacters();

        string gender = GetGender();

        if (gender == "女")
        {
            currentObject = girlNormalObject;
        }
        else
        {
            currentObject = boyNormalObject;
        }

        ShowObject(currentObject);
    }

    public void ShowStun()
    {
        HideAllCharacters();

        string gender = GetGender();

        if (gender == "女")
        {
            currentObject = girlStunObject;
        }
        else
        {
            currentObject = boyStunObject;
        }

        ShowObject(currentObject);
         // 暈眩時技能圖也關掉，避免疊在暈眩圖上
        if (skillEffectObject != null)
            skillEffectObject.SetActive(false);
    }

    public void ShowFlat()
    {
        HideAllCharacters();

        string gender = GetGender();

        if (gender == "女")
        {
            currentObject = girlFlatObject;
        }
        else
        {
            currentObject = boyFlatObject;
        }

        ShowObject(currentObject);
    }

    void ShowObject(GameObject obj)
    {
        if (obj == null)
        {
            Debug.LogWarning("PlayerVisual：沒有拖指定的角色圖片物件");
            return;
        }

        Transform t = obj.transform;
        while (t != null)
        {
            t.gameObject.SetActive(true);

            if (t == transform)
            {
                break;
            }

            t = t.parent;
        }

        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer sr in renderers)
        {
            sr.enabled = true;

            Color c = sr.color;
            c.a = 1f;
            sr.color = c;
        }

        Image[] images = obj.GetComponentsInChildren<Image>(true);

        foreach (Image img in images)
        {
            img.enabled = true;

            Color c = img.color;
            c.a = 1f;
            img.color = c;
        }
    }

    public void SetAlpha(float alpha)
    {
        if (currentObject == null) return;

        SpriteRenderer[] renderers = currentObject.GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer sr in renderers)
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }

        Image[] images = currentObject.GetComponentsInChildren<Image>(true);

        foreach (Image img in images)
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }

    public Transform GetCurrentVisualTransform()
    {
        if (currentObject == null) return null;
        return currentObject.transform;
    }

   public void ShowSkillEffect()
{
    Debug.Log("【PlayerVisual】ShowSkillEffect 被呼叫");

    // 先確保正常角色圖有顯示
    ShowNormal();

    if (skillEffectObject == null)
    {
        Debug.LogWarning("【PlayerVisual】skillEffectObject 沒有拖！");
        return;
    }

    skillEffectObject.SetActive(true);

    // 重要：因為 HideAllCharacters() 會把 SpriteRenderer 關掉，
    // 所以這裡一定要重新打開 SkillEffect 的 Renderer
    SpriteRenderer[] renderers = skillEffectObject.GetComponentsInChildren<SpriteRenderer>(true);

    foreach (SpriteRenderer sr in renderers)
    {
        sr.enabled = true;

        Color c = sr.color;
        c.a = 1f;
        sr.color = c;

        sr.sortingOrder = 100;
    }

    Image[] images = skillEffectObject.GetComponentsInChildren<Image>(true);

    foreach (Image img in images)
    {
        img.enabled = true;

        Color c = img.color;
        c.a = 1f;
        img.color = c;
    }

    Debug.Log("【PlayerVisual】技能圖已打開：" + skillEffectObject.name);
}

    public void HideSkillEffect()
{
    if (skillEffectObject != null)
        skillEffectObject.SetActive(false);
}
}