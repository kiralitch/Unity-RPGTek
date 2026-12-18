using System.Collections;
using AttackTypeDefine;
using UnityEngine;

/*
 * 特效父类，用于延迟触发
 * 
 */

public class SE_BaseAction : MonoBehaviour
{
    [HideInInspector]
    [Header("时间 Manager为持续时间" + "\n" +
            "SpawnWorld为触发延迟时间" + "\n" + 
            "注：Manager时间 > SpawnWorld时间")]
    public float Duration;

    [HideInInspector]
    [Header("触发类型 - 自动 or 条件")]
    public TriggerType TimeTriggerType;
    
    private bool bIsTriggered = false;
    private float _startTime = 0f; //开始时间
    
    /// <summary>
    /// 用于刚被创建出来后自动计时
    /// </summary>
    private void Start()
    {
        StopCoroutine(TimeTriggerAction());
        
        if (TimeTriggerType == TriggerType.Auto)
        {
            //_startTime = Time.time;
            bIsTriggered = true;
            StartCoroutine(TimeTriggerAction());
        }
    }

    /// <summary>
    /// 用于特效刚刚初始化后被其他脚本计时
    /// </summary>
    public virtual void OnTriggerStart()
    {
        StopCoroutine(TimeTriggerAction());
        
        if (TimeTriggerType == TriggerType.Condition)
        {
            //_startTime = Time.time;
            
            bIsTriggered = true;
            StartCoroutine(TimeTriggerAction());
        }
    }

    /// <summary>
    /// 延迟执行
    /// </summary>
    /// <returns></returns>
    private IEnumerator TimeTriggerAction()
    {
        yield return new WaitForSeconds(Duration);
        
        if(!bIsTriggered) yield break;
        
        TriggerAction();
    }

    /// <summary>
    /// 用于重写延迟触发的函数
    /// </summary>
    public virtual void TriggerAction()
    {
        
    }

    public SE_DateStore GetDateStore()
    {
        SE_DateStore ds = gameObject.GetComponent<SE_DateStore>();

        return ds != null ? ds : null;
    }
}
