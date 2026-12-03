using System;
using AttackTypeDefine;
using GlobalEnum;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 游戏遥感
/// </summary>

public class CommonJoyButton : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    #region Unity

    #endregion
    
    #region EventSystem Interface
    
    public Transform JoyStickHandle; //把手UI
    public Transform Background;
    public float MaxRadius;
    public Vector3 Dir => _dir;
    public JoyButtonType JoyType;

    public GameButtonEvent PointerDown;
    public GameButtonEvent PointerDrag;
    public GameButtonEvent PointerExit;
    
    private Vector3 _dir; //用于传输给玩家移动的变量
    private Vector3 PointPosition; //触碰的位置
    //手指数
    private int FingerId = int.MinValue; //整型最小值
    
    /// <summary>
    /// 手指按住的逻辑
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerDown(PointerEventData eventData)
    {
        //先赋值后判断
        if ( (FingerId = eventData.pointerId) < -1) return;   //保存手指id
        
        PointPosition = eventData.position;
        
        PointerDown?.Invoke(eventData);
    }

    /// <summary>
    /// 按住中拖动获取遥感位置
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrag(PointerEventData eventData)
    {
        //先赋值后判断
        if ( (FingerId = eventData.pointerId) < -1) return;   //保存手指id
        
        //获取把手位置
        var distance = eventData.position - (Vector2)PointPosition; // 当前指针 - 起点
        //限制当前移动的距离
        var LimitRaduis = Mathf.Clamp(Vector3.Magnitude(distance), 0, MaxRadius);
        var temp = LimitRaduis * distance.normalized; // 限制后的位移向量

        Vector2 localpos = new Vector2
        {
            x = temp.x,
            y = temp.y
        };

        if (JoyStickHandle == null) return;
        //遥感局部位置赋值
        JoyStickHandle.localPosition = localpos;
        
        _dir = JoyStickHandle.localPosition.normalized;
        
        PointerDrag?.Invoke(eventData);
    }

    /// <summary>
    /// 松开后的逻辑
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerUp(PointerEventData eventData)
    {
        //先赋值后判断
        if ( (FingerId = eventData.pointerId) < -1) return;   //保存手指id
        
        if(JoyStickHandle == null) return;

        _dir = JoyStickHandle.localPosition = Vector3.zero;
        
        PointerExit?.Invoke(eventData);
    }

    #endregion
    
}
