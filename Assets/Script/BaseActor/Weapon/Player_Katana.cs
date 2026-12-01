using System.Collections;
using UnityEngine;

/*
 * 根据角色攻击动画百分比控制大刀攻击
 * 
 */

public class Player_Katana : MonoBehaviour
{
    private BoxCollider _boxCollider;
    private Animator _animator;

    private float StartPercent;
    private float EndPercent;
    private float CurrentPercent;
    private float LastPercent;
    private AnimatorStateInfo _stateInfo;
    private bool _isActive;

    #region Unity

    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider>();
        SetBoxColliderEnable(false);
    }

    #endregion

    #region Weapon

    public void OnStartWeaponController(Animator animator, float StartPer, float EndPer)
    {
        if (animator == null) return;
        if (StartPer < 0f || EndPer <= StartPer) return;
        
        _animator = animator;
        StartPercent = StartPer;
        EndPercent = EndPer;
        _isActive = false;
        SetBoxColliderEnable(false); // 每刀启动先确保关闭
        
        StopAllCoroutines();
        //检测动画百分比
        StartCoroutine(WaitToPlayAsync());
    }

    private IEnumerator WaitToPlayAsync()
    {
        // 等攻击过渡结束、真正进入攻击 State
        while (_animator.IsInTransition(0))
            yield return null;

        while (true)
        {
            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);

            // 若已切离攻击状态，直接关闭退出
            if (!info.IsTag("Attack") && !IsAttackStateName(info))
            {
                SetBoxColliderEnable(false);
                _isActive = false;
                yield break;
            }

            float percent = info.normalizedTime % 1.0f;

            // 进入区间开，离开区间关
            if (!_isActive && percent >= StartPercent && percent <= EndPercent)
            {
                _isActive = true;
                SetBoxColliderEnable(true);
            }
            else if (_isActive && percent > EndPercent)
            {
                _isActive = false;
                SetBoxColliderEnable(false);
                yield break; // 本刀命中窗口结束
            }

            yield return null;
        }
        
    }

    //TODO 只碰一次，碰到后就关闭
    
    
    
    private bool IsAttackStateName(AnimatorStateInfo info)
    {
        return info.IsName("Attack1") || info.IsName("Attack2") || info.IsName("Attack3");
    }
    
    private void SetBoxColliderEnable(bool bSetAble)
    {
        if (_boxCollider == null) return;
        //Debug.Log(bSetAble);
        _boxCollider.enabled = bSetAble;
    }

    #endregion

    //旧攻击区间
    /*while (true) //持续循环获取动画播放参数
        {
            _stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

            CurrentPercent = _stateInfo.normalizedTime % 1.0f; //获取当前播放时间

            if (CurrentPercent >= StartPercent && LastPercent < StartPercent)
            {
                SetBoxColliderEnable(true);
            }
            else if (CurrentPercent > EndPercent && LastPercent <= EndPercent)
            {
                SetBoxColliderEnable(false);
                break;
            }

            LastPercent = CurrentPercent; //获取上一帧播放时间

            yield return null;
        }*/
}
