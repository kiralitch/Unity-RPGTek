using System;
using System.Collections.Generic;
using AttackTypeDefine;
using UnityEngine;

/*
 * 玩家与Npc通用逻辑
 * 
 */

public class C_BaseActor : MonoBehaviour
{
    public Animator Anim => _animator;
    public int ActorTypeID => _typeId;

    public ActorSide SideType; 
    
    public List<Vector2> CombotEnableColliderTime;
    public List<Vector2> SkillColliderTime;
    
    [HideInInspector]
    public Vector3 CacheHitPoint;

    public BaseAttributes BaseAttri => _BaseAttributes;
    
    private BaseAttributes _BaseAttributes;
    
    protected int _typeId;
    protected Animator _animator;

    protected virtual void Start()
    {
        _animator = GetComponent<Animator>();
        
    }

    /// <summary>
    /// 通用Actor播放动画
    /// </summary>
    /// <param name="animaName">动画名需保持Animator一致</param>
    public void PlayAnimation(string animaName)
    {
        Anim.SetTrigger(animaName);
    }
}
