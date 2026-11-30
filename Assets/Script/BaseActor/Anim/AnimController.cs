using System;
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

    private string CurrentAnimName;
    private string AttackPre = "Base Layer.Attack";
    private AnimatorManager _animatorManager;
    private Animator _animator;
    private int CurrentAttackIndex = 1;
    private bool bIsReady = true;
    
    #region UnityEngine

    private void Awake()
    {
        _animatorManager = gameObject.AddComponent<AnimatorManager>(); //动态加载
    }

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _animatorManager.InitAnima(this);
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
        
        CurrentAnimName = AttackPre + CurrentAttackIndex.ToString();
        _animatorManager.StartAnimation(CurrentAnimName, CastSkillReady, CastSkillBegin, CastSkillEnd); //执行动画并将Begin接口传入
    }

    /// <summary>
    /// 攻击缓冲，在Ready之前无法执行动画
    /// </summary>
    private void CastSkillReady()
    {
        bIsReady = true;
        Debug.Log("动画准备");
    }

    private void CastSkillBegin()
    {
        bIsReady = false;
        CurrentAttackIndex++;

        //TODO 加载特效

        //计算连招index
    }

    private void CastSkillEnd()
    {
        Debug.Log($"攻击结束:{CurrentAttackIndex}");
        CurrentAttackIndex = MinCombotAttack;

        bIsReady = true;
    }

    #endregion
    
}
