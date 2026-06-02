using UnityEngine;

public class MudScreenEffect : MonoBehaviour
{
    public static MudScreenEffect instance;

    [Header("泥巴畫面 Panel")]
    public GameObject mudEffectPanel;

    [Header("真正掛 Animator 的泥巴動畫物件")]
    public GameObject mudAnimationObject;

    [Header("動畫名稱 / Animator State 名稱")]
    public string animationName = "MudScreen";

    private Animator mudAnimator;

    void Awake()
    {
        instance = this;

        if (mudAnimationObject != null)
            mudAnimator = mudAnimationObject.GetComponent<Animator>();

        if (mudEffectPanel != null)
            mudEffectPanel.SetActive(false);
    }

    public void PlayMudEffect()
    {
        if (mudEffectPanel == null)
        {
            Debug.LogWarning("【泥巴特效】mudEffectPanel 沒有拖");
            return;
        }

        mudEffectPanel.SetActive(true);

        if (mudAnimationObject != null)
            mudAnimationObject.SetActive(true);

        if (mudAnimator == null && mudAnimationObject != null)
            mudAnimator = mudAnimationObject.GetComponent<Animator>();

        if (mudAnimator != null)
        {
            // 每次踩到泥巴都讓動畫從頭播
            mudAnimator.Rebind();
            mudAnimator.Update(0f);
            mudAnimator.Play(animationName, 0, 0f);

            Debug.Log("【泥巴特效】播放動畫：" + animationName);
        }
        else
        {
            Debug.LogWarning("【泥巴特效】找不到 Animator，請確認 Animator 掛在 mudAnimationObject 上");
        }
    }

    public void StopMudEffect()
    {
        if (mudEffectPanel != null)
            mudEffectPanel.SetActive(false);

        Debug.Log("【泥巴特效】關閉泥巴 Panel");
    }
}