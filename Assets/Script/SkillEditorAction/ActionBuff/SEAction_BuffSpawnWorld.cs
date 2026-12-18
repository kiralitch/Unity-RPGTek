using UnityEngine;

/*
 * 击中特效生成类
 * 
 */

public class SEAction_BuffSpawnWorld : SE_BaseAction
{
    [HideInInspector]
    [Header("需要生成的特效")]
    public GameObject BuffSpawnObject;

    [HideInInspector]
    public float EffectDestoryDelay;
    
    private SE_DateStore data;
    
    /// <summary>
    /// 特效初始化
    /// </summary>
    private void BuffInit()
    {
        data = GetComponent<SE_DateStore>();
        if (data == null)
        {
            // Buff 的 SE_DateStore 通常挂在 Buff 根节点上，子节点需要向上查找
            data = GetComponentInParent<SE_DateStore>();
        }

        if (data == null)
        {
            Debug.LogWarning($"[{name}] 缺少 SE_DateStore，无法获取 Buff 数据，跳过特效生成。", this);
            return;
        }

        if (BuffSpawnObject == null)
        {
            Debug.LogWarning($"[{name}] 未配置 BuffSpawnObject，跳过特效生成。", this);
            return;
        }

        GameObject Defencer = data.Target;
        if (Defencer == null)
        {
            Debug.LogWarning($"[{name}] 未获取到 Buff 目标，跳过特效生成。", this);
            return;
        }

        C_BaseActor DefencerCop = Defencer.GetComponent<C_BaseActor>();
        
        //spawn effect
        var effct = Instantiate(BuffSpawnObject, gameObject.transform);

        //将延迟传入BUff里
        var buffde = effct.GetComponent<SE_Destruction>();
        if (buffde != null)
        {
            buffde.Duration = EffectDestoryDelay;
            buffde.OnTriggerStart(); //传入后特效会在规定时间内消除
        }

        effct.transform.position = DefencerCop != null
            ? DefencerCop.CacheHitPoint //将击中特效赋予上去
            : Defencer.transform.position;

    }

    #region ParentInterface

    public override void TriggerAction()
    {
        BuffInit(); //延迟触发特效
    }

    #endregion
}
