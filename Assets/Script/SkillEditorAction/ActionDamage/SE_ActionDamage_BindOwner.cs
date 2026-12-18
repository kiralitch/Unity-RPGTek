using System.Collections.Generic;
using AttackTypeDefine;
using Global;
using UnityEngine;

/*
 * 获取动画进度并绑定伤害（绑定组件中带有collider）
 * 
 */

public class SE_ActionDamage_BindOwner : SE_BaseAction
{
    [HideInInspector]
    public string SocketName;
    [HideInInspector]
    public Vector3 OffsetPosition;
    [HideInInspector]
    public Vector3 OffsetRotation;

    private GameObject owner;
    private bool bIsTriggered = false;
    private BoxCollider WeaponCollider;
    private Animator _animator;
    private AnimatorStateInfo _animatorStateInfo;
    private C_BaseActor OwnerActor;

    private float StartColliderPrecent;
    private float EndColliderPrecent;

    private List<C_BaseActor> ColliderVaildActors;
    private SE_DateStore CacheDataStore;
    
    private SEAction_TriggerBuff BuffTriggerInstance;
    
    #region Interface

    public override void TriggerAction()
    {
        base.TriggerAction();

        CacheDataStore = GetDateStore();
        if (CacheDataStore == null) return;

        owner = CacheDataStore.Onwer;
        
        WeaponCollider = GetComponent<BoxCollider>();
        if (WeaponCollider != null)
        {
            ResetColliderOffset(OffsetPosition, OffsetRotation);
        }
        
        _animator = owner.GetComponent<Animator>();

        if (_animator == null)
        {
            Debug.Log("动画机获取失败");
            return;
        }

        OwnerActor = owner.GetComponent<C_BaseActor>();
        
        var skillName = int.Parse(CacheDataStore.ActionManager.name);
        var skillIndex = skillName - OwnerActor.ActorTypeID;
        if (skillIndex < 10) //大于10是 1011，属于技能； 小于10是 1001，属于普功
        {
            StartColliderPrecent = OwnerActor.CombotEnableColliderTime[skillIndex - 1].x;
            EndColliderPrecent = OwnerActor.CombotEnableColliderTime[skillIndex - 1].y;
        }
        else //技能
        {
            StartColliderPrecent = OwnerActor.SkillColliderTime[skillIndex - 1].x;
            EndColliderPrecent = OwnerActor.SkillColliderTime[skillIndex - 1].y;
        }

        bIsTriggered = true;
    }

    #endregion

    #region Unity

    private void Awake()
    {
        ColliderVaildActors = new List<C_BaseActor>();
        BuffTriggerInstance = GetComponent<SEAction_TriggerBuff>();
    }

    private void Update()
    {
        if (!bIsTriggered) return;

        //处理存入数组的被攻击者
        if (ColliderVaildActors.Count > 0)
        {
            C_BaseActor actor = ColliderVaildActors[0];
            ColliderVaildActors.Remove(actor);
            Debug.Log("Trigger Success");
            
            //初始化Buff，将目标传入Buff后执行Buff
            if (CacheDataStore != null)
                CacheDataStore.Target = actor.gameObject; //获取目标者
            
            if(BuffTriggerInstance != null)
                BuffTriggerInstance.OnTriggerStart(); //条件触发
        }

        //判断是否开启碰撞器 -》动画进度
        _animatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        float percent = _animatorStateInfo.normalizedTime % 1.0f;

        // 进入区间开，离开区间关
        if (percent >= StartColliderPrecent && percent <= EndColliderPrecent)
        {
            SetBoxColliderEnable(true);
        }
        else if (percent > EndColliderPrecent)
        {
            SetBoxColliderEnable(false); // 本刀命中窗口结束
        }
    }

    #endregion

    #region ColliderInterface

    private void OnTriggerEnter(Collider other)
    {
        C_BaseActor ba = other.gameObject.GetComponent<C_BaseActor>();
        if (ba == null) return;
        
        var Attacker = OwnerActor;
        var Defencer = ba;
        
        //阵营问题
        if 
        ((Attacker.SideType == ActorSide.Player && Defencer.SideType == ActorSide.Enemy) ||
         (Attacker.SideType == ActorSide.Enemy && Defencer.SideType == ActorSide.Player))
        {
            Vector3 dir = (Defencer.transform.position - Attacker.transform.position).normalized;
            
            
            Vector3 HitPoint = other.ClosestPointOnBounds(other.gameObject.transform.position); //获取碰撞周围最近的那个点
            Defencer.CacheHitPoint = HitPoint;
            //有效碰撞
            ColliderVaildActors.Add(Defencer);
            
        }
    }

    #endregion

    #region Main

    /// <summary>
    /// 将武器碰撞绑定到偏移位置中
    /// </summary>
    /// <param name="offsetPosition"></param>
    /// <param name="offsetRotation"></param>
    private void ResetColliderOffset(Vector3 offsetPosition, Vector3 offsetRotation)
    {
        GameObject socket = GlobalHelper.FindGameObjectByName(owner, SocketName);
        
        if (socket == null)
        {
            socket = owner;
        }

        transform.parent = socket.transform; //绑定父类
        transform.localPosition = offsetPosition;
        transform.localRotation = Quaternion.Euler(offsetRotation);
    }

    private void SetBoxColliderEnable(bool p0)
    {
        if (WeaponCollider == null) return;

        WeaponCollider.enabled = p0;
    }
    
    #endregion
}
