using Global;
using UnityEngine;

/*
 * 用于绑定在需要生成的特效上
 * 
 */

public class SE_SpawnWorld : SE_BaseAction
{
    [HideInInspector]
    [Header("需要生成的特效")]
    public GameObject SkillSpawnObject;
    [HideInInspector]
    public string SocketName;

    [HideInInspector]
    public float EffectDestoryDelay;
    
    [HideInInspector]
    public Vector3 OffsetPosition;
    [HideInInspector]
    public Vector3 OffsetRotation;
    
    private SE_DateStore data;
    private GameObject _owner;
    
    /// <summary>
    /// 特效初始化
    /// </summary>
    private void FXInit()
    {
        data = GetComponent<SE_DateStore>();
        _owner = data?.Onwer;

        if (_owner == null) return;
        
        GameObject socket = GlobalHelper.FindGameObjectByName(_owner, SocketName);
        
        if (socket == null)
        {
            _owner = socket;
        }
        
        //spawn effect
        var effct = Instantiate(SkillSpawnObject, gameObject.transform);

        //将延迟传入特效里
        var fxde = effct.GetComponent<SE_Destruction>();
        if (fxde != null)
        {
            fxde.Duration = EffectDestoryDelay;
            fxde.OnTriggerStart(); //传入后特效会在规定时间内消除
        }

        effct.transform.position = socket.transform.position;
        effct.transform.Translate(OffsetPosition, Space.Self); //Space.Self当前坐标系
        
        //先把节点的旋转赋予进去，然后再去旋转
        effct.transform.rotation = socket.transform.rotation;
        effct.transform.Rotate(OffsetRotation, Space.Self);
    }

    #region ParentInterface

    public override void TriggerAvtion()
    {
        FXInit(); //延迟触发特效
    }

    #endregion

}
