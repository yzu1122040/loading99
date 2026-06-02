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

    GameObject currentObject;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        StartCoroutine(DelayShowNormal());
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
}