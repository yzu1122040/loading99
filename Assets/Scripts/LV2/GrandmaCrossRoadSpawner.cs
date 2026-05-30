using UnityEngine;
using System.Collections;

public class GrandmaCrossRoadSpawner : MonoBehaviour
{
    [Header("奶奶 NPC Prefab")]
    public GameObject grandmaPrefab;

    [Header("生成位置")]
    public Vector3 spawnPosition = new Vector3(-30f, 1.5f, 50f);

    [Header("走出畫面 X")]
    public float destroyX = 50f;

    [Header("奶奶 X 軸橫穿速度")]
    public float grandmaCrossSpeed = 2f;

    [Header("奶奶 Z 軸往玩家方向速度")]
    public float grandmaForwardSpeed = 5f;

    [Header("沒撞到後幾秒再出現")]
    public float retryDelay = 3f;

    private bool grandmaOnField = false;
    private bool eventFinished = false;

    private L2GrandmaEvent grandmaEvent;

    public void StartGrandmaNPCEvent(L2GrandmaEvent targetEvent)
    {
        if (eventFinished) return;
        if (grandmaOnField) return;

        grandmaEvent = targetEvent;

        SpawnGrandma();
    }

    void SpawnGrandma()
    {
        if (grandmaPrefab == null)
        {
            Debug.LogWarning("【GrandmaNPCSpawner】grandmaPrefab 沒有拖");
            return;
        }

        Debug.Log("【Spawner】生成奶奶 spawnX=" + spawnPosition.x + " destroyX=" + destroyX);

        GameObject grandma = Instantiate(grandmaPrefab, spawnPosition, Quaternion.identity);

        GrandmaNPC npc = grandma.GetComponent<GrandmaNPC>();

       if (npc != null)
{
    npc.crossSpeed = grandmaCrossSpeed;
    npc.forwardSpeed = grandmaForwardSpeed;
    npc.destroyX = destroyX;
    npc.Init(this);

    Debug.Log("【Spawner】有抓到 GrandmaNPC.cs，已設定奶奶獨立速度");
}
        else
        {
            Debug.LogWarning("【Spawner】生成的奶奶身上沒有 GrandmaNPC.cs，所以不會移動");
        }

        grandmaOnField = true;

        Debug.Log("【GrandmaNPCSpawner】奶奶 NPC 已生成");
    }

    public void OnGrandmaHitPlayer()
    {
        if (eventFinished) return;

        grandmaOnField = false;
        eventFinished = true;

        Debug.Log("【GrandmaNPCSpawner】玩家碰到奶奶，開啟情境一規則");

        if (grandmaEvent != null && grandmaEvent.grandmaRuleFlow != null)
        {
            grandmaEvent.grandmaRuleFlow.OpenRules();
        }
        else if (grandmaEvent != null)
        {
            Debug.LogWarning("【GrandmaNPCSpawner】grandmaRuleFlow 沒有拖，直接開始奶奶關");
            grandmaEvent.StartMiniGame();
        }
    }

    public void OnGrandmaMissed()
    {
        if (eventFinished) return;

        grandmaOnField = false;

        Debug.Log("【GrandmaNPCSpawner】玩家沒碰到奶奶，等等再出現");

        StartCoroutine(RetrySpawn());
    }

    IEnumerator RetrySpawn()
    {
        yield return new WaitForSeconds(retryDelay);

        if (!eventFinished && !grandmaOnField)
        {
            SpawnGrandma();
        }
    }
}