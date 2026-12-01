using System.Collections.Generic;
using Global;
using UnityEngine;

/*
 * 动画控制指令
 * 
 */

public class AnimController : MonoBehaviour
{
    public Animator Animator => _animator;
    public int MaxCombotAttack = 3;
    public int MinCombotAttack = 1;
    public bool IsPlaying => _bIsPlaying;
    public bool CanBeInterrupted => _bIsPlaying && _canInterrupt;
    public List<Vector2> CombotEnableColliderTime;

    private string CurrentAnimName;
    private string AttackPre = "Base Layer.Attack";
    private AnimatorManager _animatorManager;
    private Animator _animator;
    private int CurrentAttackIndex = 1;
    private bool bIsReady = true;
    private bool _bIsPlaying;
    private bool _canInterrupt;
    
    //武器
    private Player_Katana KatanaWeapon;
    
    #region UnityEngine

    private void Awake()
    {
        _animatorManager = gameObject.AddComponent<AnimatorManager>(); //动态加载
    }

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _animatorManager.InitAnima(this);
        
        var go = GlobalHelper.FindGameObjectByName(gameObject, "KatanaWeapon");
        if (go != null)
        {
            KatanaWeapon = go.GetComponent<Player_Katana>();
        }
    }

    private void Update()
    {
        UpdateSkillInput();
    }

    #endregion

    #region CastAttak

    private void UpdateSkillInput()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.J)) //J键
        {
            CastSkill();
        }
#else
        
#endif

    }

    /// <summary>
    /// 技能执行
    /// </summary>
    private void CastSkill()
    {
        if (!bIsReady) return; //收招动画前不执行
        
        if (CurrentAttackIndex > MaxCombotAttack)
            CurrentAttackIndex = MinCombotAttack;
        
        bIsReady = false;           // 出招立即锁连招，直到收招事件
        _canInterrupt = false;      // 出招阶段不可打断
        
        CurrentAnimName = AttackPre + CurrentAttackIndex.ToString();
        _animatorManager.StartAnimation(
            CurrentAnimName,
            CastSkillReady,
            CastSkillBegin,  //执行动画并将Begin接口传入
            CastSkillEnd,
            CastSkillEnd1
            );
    }

    /// <summary>
    ///技能准备
    /// </summary>
    private void CastSkillReady()
    {
        bIsReady = true;
        _canInterrupt = true; 
        //Debug.Log("动画准备");
    }

    private void CastSkillBegin()
    {
        bIsReady = false;
        
        //KatanaWeapon.OnStartWeaponController(Animator, 0.1f, 0.3f); //通知动画开始
        CurrentAttackIndex++;
        _bIsPlaying = true;

        //TODO 加载特效
        
    }

    private void CastSkillEnd()
    {
        //Debug.Log($"攻击结束:{CurrentAttackIndex}");
        CurrentAttackIndex = MinCombotAttack;
        _bIsPlaying = false;
        _canInterrupt = false;

        bIsReady = true;
    }

    /// <summary>
    /// 没有融合动画的真实动画时间
    /// </summary>
    private void CastSkillEnd1()
    {
        //Debug.Log(CurrentAttackIndex - 1);
        Vector2 temp = CombotEnableColliderTime[CurrentAttackIndex - 2];
        KatanaWeapon.OnStartWeaponController(Animator, temp.x, temp.y); //通知动画开始
    }

    /// <summary>
    /// 打断收招
    /// </summary>
    public void InterruptAttack()
    {
        if (!CanBeInterrupted) return;

        CurrentAttackIndex = MinCombotAttack;
        _bIsPlaying = false;
        _canInterrupt = false;
        bIsReady = true;

        if (_animatorManager != null)
            _animatorManager.ClearCallbacks();

        // 重置攻击 trigger，切回默认态
        if (_animator != null)
        {
            _animator.ResetTrigger(AttackPre + "1");
            _animator.ResetTrigger(AttackPre + "2");
            _animator.ResetTrigger(AttackPre + "3");
            _animator.Play("IdleAndRun", 0, 0f); // 改成你移动状态的实际 State 名
        }
    }
    
    #endregion
}
