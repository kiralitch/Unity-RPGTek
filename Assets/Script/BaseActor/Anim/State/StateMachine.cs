using System.Collections.Generic;
using AttackTypeDefine;
using UnityEngine;

/*
 * 状态机
 * 
 * 
 */

public class StateMachine : StateMachineBehaviour
{
    private bool bIsLastTransition; //上一帧的转换
    private bool bIsCurrentTransition; //当前转换
    private AnimatorStateInfo LastStateInfo; //上一帧的动画数据
    private Dictionary<SkillState, List<NotifySkill> > SkillDic = new Dictionary<SkillState, List<NotifySkill> >(); //保存回调的字典
    
    #region AnimaMethon
    
    /// <summary>
    /// 动画状态更新后调用的
    /// </summary>
    /// <param name="animator">动画机</param>
    /// <param name="stateInfo">当前状态信息</param>
    /// <param name="layerIndex">当前动画层</param>
    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Debug.Log($"Time:{stateInfo.normalizedTime.ToString()}");
        
        bIsCurrentTransition = animator.IsInTransition(layerIndex); //第一帧是当前
        if (!bIsCurrentTransition) 
        {
            if (stateInfo.normalizedTime % 1.0f < LastStateInfo.normalizedTime % 1.0f) //上一帧还没播放完毕，到下一帧信息
            {
                //CastSkillEnd
                TriggerNotify(SkillState.TriggerEnd);
            }
        }

        if (bIsCurrentTransition && !bIsLastTransition) //刚进入过渡
        {
            //CastSkillBegin
            TriggerNotify(SkillState.TriggerBegin);
        }

        if (!bIsCurrentTransition && bIsLastTransition) //刚离开过渡
        {
            //CastSkillEnd1
            TriggerNotify(SkillState.TriggerEnd);
        }
        
        bIsLastTransition = bIsCurrentTransition; //下一帧后上一帧为上一个动画切换
        LastStateInfo = stateInfo;
    }

    #endregion

    #region MainMethon

    /// <summary>
    /// 执行回调
    /// </summary>
    /// <param name="state"></param>
    private void TriggerNotify(SkillState state)
    {
        if (SkillDic.ContainsKey(state))
        {
            var skills = SkillDic[state];
            while (skills.Count > 0)
            {
                var node = skills[0]; //排前面的先执行，后面删除后下一个会变成0
                skills.Remove(node);
                node();
            }
        }
    }

    /// <summary>
    /// 注册回调
    /// </summary>
    /// <param name="state">回调状态</param>
    /// <param name="notify">回调函数</param>
    public void RegisterCallBack(SkillState state, NotifySkill notify)
    {
        if (notify == null) return;
        
        List<NotifySkill> skills;
        
        if (SkillDic.ContainsKey(state)) //如果字典有状态，就直接拿字典的技能
        {
            skills = SkillDic[state];
            skills.Add(notify);
        }
        else                             //没有状态则初始化添加状态
        {
            skills = new List<NotifySkill>();
            skills.Add(notify);
            SkillDic.Add(state, skills);
        }
    }

    /// <summary>
    /// 清理所有回调
    /// </summary>
    public void ClearAllCallback()
    {
        if (null == SkillDic) return;
        
        List<NotifySkill> skills;
        for (var i = SkillState.TriggerBegin; i <= SkillState.TriggerEnd; i++)
        {
            if (SkillDic.ContainsKey(i))
            {
                skills = SkillDic[i];
                skills.Clear();
            }
        }

    }

    #endregion
    
    
}
