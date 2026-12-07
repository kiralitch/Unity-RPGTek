using AttackTypeDefine;
using UnityEngine;

/*
 *  动画层管理
 * 
 */

public class AnimatorManager : MonoBehaviour
{
    private NotifySkill notifyReadyInstance;
    private AnimController _animController;
    private StateMachine _stateMachine;
    
    #region MainAnimMethon

    public void InitAnima(AnimController animController)
    {
        if (animController == null) return;
        
        _animController = animController;
        _stateMachine = _animController.Animator.GetBehaviour<StateMachine>(); //获取动画层Behaviour
    }

    /// <summary>
    /// 开始动画
    /// </summary>
    /// <param name="animname"></param>
    /// <param name="notifyReady">动画准备帧</param>
    /// <param name="notifybegin">动画开始帧</param>
    /// <param name="notifyend">动画结束帧</param>
    public void StartAnimation(string animname, NotifySkill notifyReady, NotifySkill notifybegin, NotifySkill notifyend, NotifySkill notifyend1)
    {
        if (_animController == null) return;
        
        //清空
        _stateMachine.ClearAllCallback();
        
        _stateMachine.RegisterCallBack(SkillState.TriggerBegin, notifybegin); //将回调传进去
        _stateMachine.RegisterCallBack(SkillState.TriggerEnd, () =>
        {
            if (notifyend1 != null)
                notifyend1();

            this.InvokeNextFrame(() => //下一帧通知
           {
               _stateMachine.RegisterCallBack(SkillState.TriggerEnd, notifyend);
           }); //在当前帧的下一帧 有两个end，前一个end注册的是下一帧的end
        });
        
        _animController.Animator.SetTrigger(animname);
        
        notifyReadyInstance = notifyReady;
    }

    /// <summary>
    /// 打断时清空所有回调，防止残留的 end/nextFrame 回调触发
    /// </summary>
    public void ClearCallbacks()
    {
        notifyReadyInstance = null;
        _stateMachine?.ClearAllCallback();
    }

    /// <summary>
    /// 执行NotifyReady回调
    /// </summary>
    private void EventSkillReady()
    {
        notifyReadyInstance();
    }
    
    #endregion
}
