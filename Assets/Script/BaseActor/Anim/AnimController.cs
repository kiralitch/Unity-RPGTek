using System.Collections.Generic;
using AttackTypeDefine;
using DG.Tweening;
using Global;
using UnityEngine;
using UnityEngine.EventSystems;

/*
 * 动画控制指令
 * 
 */

public class AnimController : C_BaseActor
{
    public Animator Anima => _animator;
    public int MaxCombotAttack = 3;
    public int MinCombotAttack = 1;
    public bool IsPlaying => _bIsPlaying;
    public bool CanBeInterrupted => _bIsPlaying && _canInterrupt;

    public string WeaponSocket = "add_weapon_r";
    
    public int TYPEID = 1000;
    
    //UI
    public UIManager UIMgr;
    
    private string CurrentAnimName;
    private string AttackPre = "Base Layer.Attack";
    private string SkillPre = "Base Layer.Skill";
    private AnimatorManager _animatorManager;
    private int CurrentAttackIndex = 1;
    private bool bIsReady = true;
    private bool _bIsPlaying;
    private bool _canInterrupt;
    private string SkillPrePath = "Skills/";

    private Camera Cam;
    
    //武器
    //private Player_Katana KatanaWeapon;
    private bool bIsUsingSkill = false;
    private SkillType _skillType;
    
    #region UnityEngine

    private void Awake()
    {
        _animatorManager = gameObject.AddComponent<AnimatorManager>(); //动态加载
    }

    protected override void Start()
    {
        base.Start();
        
        _typeId = TYPEID;
        _animatorManager.InitAnima(this);
        Cam = Camera.main;
        
        /*var go = GlobalHelper.FindGameObjectByName(gameObject, "KatanaWeapon");
        if (go != null)
        {
            //KatanaWeapon = go.GetComponent<Player_Katana>();
            //KatanaWeapon.OnAnimaInit(this);
        }*/

        BindEventLister();
        
        LoadSkillArrow(ArrowPath);
        SkillInstance = UIMgr.AngrySkillBtn;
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
            CastSkill(SkillType.LightAttack);
        }
#else
        
#endif

    }

    /// <summary>
    /// 技能执行
    /// </summary>
    private void CastSkill(SkillType skillType)
    {
        if (!bIsReady) return; //收招动画前不执行

        _skillType = skillType;
        
        if (skillType == SkillType.LightAttack) //普通攻击
        {
            if (CurrentAttackIndex > MaxCombotAttack)
                CurrentAttackIndex = MinCombotAttack;
            
            CurrentAnimName = AttackPre + CurrentAttackIndex.ToString();
        }
        else if (skillType == SkillType.AngrySkill) //技能攻击
        {
            CurrentAnimName = SkillPre + ((int)skillType).ToString();
        }
        
        bIsReady = false;           // 出招立即锁连招，直到收招事件
        _canInterrupt = false;      // 出招阶段不可打断
        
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
        _canInterrupt = true;  //播放收招动画时可打断
        //Debug.Log("动画准备");
    }

    private void CastSkillBegin()
    {
        bIsReady = false;

        if (_skillType == SkillType.LightAttack)
        {   
            //加载特效
            string path = SkillPrePath + (1000 + CurrentAttackIndex).ToString();
            GameObject skillPrefab = null;
            GlobalHelper.InstantiateAsyncMyPrefab(
                path, 
                GlobalHelper.FindGameObjectByName(gameObject, WeaponSocket).transform,
                transform.position,
                Quaternion.identity,
                (go) =>
                {
                    skillPrefab = go;
                    
                    var manager = skillPrefab.GetComponent<SEActinoManager>();
                    manager?.SetOwner(gameObject);
                });
            
            CurrentAttackIndex++;
        }
        
        _bIsPlaying = true;
    }

    /// <summary>
    /// 结束，恢复不可打断s
    /// </summary>
    private void CastSkillEnd()
    {
        if (_skillType == SkillType.LightAttack)
        {
            CurrentAttackIndex = MinCombotAttack;
        }
        
        _canInterrupt = false;
        bIsReady = true;
        _bIsPlaying = false;
    }

    /// <summary>
    /// 没有融合动画的真实动画时间
    /// </summary>
    private void CastSkillEnd1()
    {
        
        
        /*Vector2 temp = Vector2.zero;
        
        if (_skillType == SkillType.LightAttack)
        {
            int idx = CurrentAttackIndex - 2; //获取不同连招的伤害区间
            if (CombotEnableColliderTime == null || idx < 0 || idx >= CombotEnableColliderTime.Count) 
            {
                return;
            }
        
            temp = CombotEnableColliderTime[idx];
        }
        else if (_skillType == SkillType.AngrySkill)
        {
            temp = SkillColliderTime[(int)_skillType - 1];
        }*/
        
        //KatanaWeapon.OnStartWeaponController(Animator, temp.x, temp.y); //存储动画伤害区间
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

    #region AngrySkill

    public float AngrySkillDistance = 1f;

    private bool bIsFinishAngrySkill = false;
    private AngrySkillButton SkillInstance;
    private Vector3 SkillTransform;
    
    public void OnNotifyAngry()
    {
        OnModifyFSV(10);
    }

    public void OnModifyFSV(int value)
    {
        if (UIMgr == null) return;

        UIMgr.OnModifyFSV(value);
    }

    #region EventSystem Interface

    public void OnAngrySkillBegin(PointerEventData eventData)
    {
        //Debug.Log("OnAngryEventBegin");

        if (bIsUsingSkill)
            return;

        bIsFinishAngrySkill = true;
        bIsUsingSkill = true;
        //Time.timeScale = 0.1f;  //按下时时间变慢（子弹时间）
        CacheSkillArrow.SetActive(true);
        
        SkillTransform =
            SkillInstance.Dir.x * Cam.transform.right + SkillInstance.Dir.y * Cam.transform.forward;

        if (SkillTransform == Vector3.zero)
            SkillTransform = transform.forward;

        SkillTransform.y = 0f;

        CacheSkillArrow.transform.forward = SkillTransform; //将箭头方向指向拖拽方向
    }

    public void OnAngrySkillDrag(PointerEventData eventData)
    {
        if (!bIsFinishAngrySkill) return;
        
        //Debug.Log("OnAngryEventDrag");
        //设置箭头向前位置为缓存的摇杆位置的向量(相机位置)
        SkillTransform =
            SkillInstance.Dir.x * Cam.transform.right + SkillInstance.Dir.y * Cam.transform.forward;

        if (SkillTransform == Vector3.zero)
            SkillTransform = transform.forward;

        SkillTransform.y = 0f;

        CacheSkillArrow.transform.forward = SkillTransform;
    }

    public void OnAngrySkillExit(PointerEventData eventData)
    {
        //Debug.Log("OnAngryEventExit");
        if (!bIsFinishAngrySkill) return;
        
        SkillTransform = Vector3.zero;
        CacheSkillArrow.SetActive(false);
        
        //TODO 释放技能
        CastSkill(SkillType.AngrySkill);

        var pos = transform.position + CacheSkillArrow.transform.forward * AngrySkillDistance;
        transform.DOMove(pos, 0.7f).onComplete += () =>
        {
            bIsUsingSkill = false;
            bIsFinishAngrySkill = false;
        };

        transform.DOLookAt(pos, 0.35f);
        
        OnModifyFSV(-25);
    }

    #endregion
    
    /// <summary>
    /// 绑定摇杆事件函数
    /// </summary>
    private void BindEventLister()
    {
        UIMgr.AngrySkillBtn.PointerDown.AddListener((evt) => OnAngrySkillBegin(evt));
        UIMgr.AngrySkillBtn.PointerDrag.AddListener((evt)=> OnAngrySkillDrag(evt));
        UIMgr.AngrySkillBtn.PointerExit.AddListener((evt) => OnAngrySkillExit(evt));
    }

    #endregion

    #region LoadSkillUI

    public GameObject CacheSkillArrow => _cacheSkillArrow;
    public string ArrowPath;
    
    private GameObject _cacheSkillArrow = null;

    /// <summary>
    /// 异步加载技能箭头
    /// </summary>
    /// <param name="path"></param>
    private void LoadSkillArrow(string path)
    {
        if (_cacheSkillArrow != null) return;

        Resources.LoadAsync<GameObject>(path).completed += (op) =>
        {
            var rr = op as ResourceRequest;
            if (rr == null || rr.asset == null)
            {
                Debug.Log($"{ArrowPath}加载失败");
                return;
            }

            //初始化
            _cacheSkillArrow = Instantiate(
                rr.asset as GameObject,
                transform.position,
                transform.rotation
                );

            _cacheSkillArrow.transform.parent = transform;

            //设置向量、旋转和缩放均为初始
            _cacheSkillArrow.transform.localPosition = Vector3.zero;
            _cacheSkillArrow.transform.localRotation = Quaternion.identity;
            _cacheSkillArrow.transform.localScale = Vector3.one;  
            
            _cacheSkillArrow.SetActive(false);
        };
    }

    #endregion
}
