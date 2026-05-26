using UnityEngine;
using System.Collections;

public class PlayerVisual : MonoBehaviour
{
    public static PlayerVisual instance;

    [Header("男生角色圖片")]
    public GameObject boyNormalObject;
    public GameObject boyStunObject;

    [Header("女生角色圖片")]
    public GameObject girlNormalObject;
    public GameObject girlStunObject;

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
    }

   string GetGender()
{
    if (GameManager.instance != null)
    {
        string gender = GameManager.instance.finalGender.Trim();

        if (!string.IsNullOrEmpty(gender))
        {
            return gender;
        }
    }
    return defaultGender;
}

   public void ShowNormal()
{
    string gender = GetGender();

    HideAllCharacters();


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
        string gender = GetGender();

        HideAllCharacters();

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

    void ShowObject(GameObject obj)
    {
        if (obj == null)
        {
            return;
        }

        // 先把自己跟父物件都打開，避免父層關掉導致看不到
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

        // 只打開這個目標物件底下的 SpriteRenderer
        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>(true);


        foreach (SpriteRenderer sr in renderers)
        {
            sr.enabled = true;

            Color c = sr.color;
            c.a = 1f;
            sr.color = c;

            Debug.Log("已打開 SpriteRenderer：" + sr.gameObject.name);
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
    }

    public Transform GetCurrentVisualTransform()
    {
        if (currentObject == null) return null;
        return currentObject.transform;
    }
}