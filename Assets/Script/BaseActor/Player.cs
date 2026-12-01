using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    #region UnityFunction
    
    private void Awake()
    {
        AnimInit();
        Cam = Camera.main;
    }

    private void Update()
    {
        if (AnimCTR != null && AnimCTR.CanBeInterrupted && HasMoveInput())
        {
            AnimCTR.InterruptAttack();
        }
        
        if (CanMove())
        {
            SetPlayerAnimationParam();
        }
    }

    #endregion

    #region Anima

    //实际移动速度
    [Range(1f, 5f)]
    public float MoveSpeed = 2.25f;

    public UIJoyStickManager _UIJoyStickManager;
    
    private Animator _anim;
    private CharacterController _characterController;
    private float _horizontal;
    private float _vertical;
    private float _speed;
    private float KeyBoardInput; //键盘输入
    private float JoyStickInput; //遥感输入
    private AnimController AnimCTR;
    
    //相机变量
    private Camera Cam;

    /// <summary>
    /// 动画机初始化
    /// </summary>
    private void AnimInit()
    {
        _anim = GetComponentInChildren<Animator>(true);
        _characterController = GetComponent<CharacterController>();

        if (AnimCTR == null && _anim != null)
        {
            AnimCTR = _anim.transform.GetComponent<AnimController>();
        }
    }

    private bool CanMove()
    {
        if (AnimCTR == null) return false;
        
        return !AnimCTR.IsPlaying;
    }
    
    /// <summary>是否读取到任何移动输入</summary>
    private bool HasMoveInput()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool keyboard = MathF.Abs(h) > 0.01f || MathF.Abs(v) > 0.01f;
        bool joy = _UIJoyStickManager != null && _UIJoyStickManager.Direction.magnitude > 0.01f;
        return keyboard || joy;
    }

    /// <summary>
    /// 玩家输入控制混合树
    /// </summary>
    private void SetPlayerAnimationParam()
    {
        if (_anim == null) return;
        
#if UNITY_EDITOR //只能在unity编辑器上执行
        _horizontal = Input.GetAxis("Horizontal");
        _vertical = Input.GetAxis("Vertical");
        
        KeyBoardInput = MathF.Sqrt(_horizontal * _horizontal + _vertical * _vertical); //平方根计算
        //如果有摇杆输入则获取摇杆的值
        JoyStickInput = null != _UIJoyStickManager ? _UIJoyStickManager.Direction.magnitude : 0f;

        //动画参数只用一个 
        _speed = KeyBoardInput > JoyStickInput ? KeyBoardInput : JoyStickInput;

        //哪个输入更大就优先使用哪个输入
        if (JoyStickInput > KeyBoardInput)
        {
            _horizontal = _UIJoyStickManager.Direction.x;
            _vertical = _UIJoyStickManager.Direction.y;
        }
#else
        _speed = _UIJoyStickManager.Direction.magnitude; //打包后直接使用摇杆输入
        
        _horizontal = _UIJoyStickManager.Direction.x;
        _vertical = _UIJoyStickManager.Direction.y;
#endif
        //动画计算
        _anim.SetFloat("IdleForWalk", _speed);

        if (_speed > 0.01f)
        {
            PlayerMove(_horizontal, _vertical);
        }
    }

    /// <summary>
    /// 玩家移动处理
    /// </summary>
    private void PlayerMove(float x, float z)
    {
        if (_characterController == null) return;

        Vector3 direction = x * Cam.transform.right + z * Cam.transform.forward; //x为向量左右方向，z为上下方向

        direction.y = 0f; //因为相机有角度是有y轴的，于是为了把y轴锁定为0就可以了

        transform.forward = direction; //改变当前坐标移动方向
        
        _characterController.Move(MoveSpeed * Time.deltaTime * direction);
    }

    #endregion
}
