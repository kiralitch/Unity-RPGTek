using System;
using AttackTypeDefine;
using UnityEditor;
using UnityEngine;


[ExecuteInEditMode]
[CustomEditor(typeof(SE_BaseAction))] //将编辑器绑定到BaseAction脚本上
public class SkillActionBaseEditor : Editor
{
    private SE_BaseAction Owner;
    private string[] ConditionName = new [] //触发方式命名
    {
        "自动",
        "条件"
    };
    
    #region GUI

    private Rect _rect;
    
    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();

        Owner = (SE_BaseAction)target; //强转拿到实例
        EditorGUILayout.Space(); //空格
        
        #region 触发方式布局 自动/条件

        /* 横向布局 Begin */
        _rect = EditorGUILayout.BeginHorizontal(GUILayout.Height(30));
        
        EditorGUILayout.LabelField("触发方式");
        //选项 选择自动还是条件
        int condition = EditorGUILayout.Popup((int)Owner.TimeTriggerType, ConditionName);
        if (condition != (int)Owner.TimeTriggerType) //如果发生改变，则修改BaseAction的值
        {
            Owner.TimeTriggerType = (TriggerType)condition;
            EditorUtility.SetDirty(Owner.gameObject); //将数据写入文件（记为脏数据）
        }
        EditorGUILayout.EndHorizontal();
        /* 横向布局 End */

        #endregion

        EditorGUILayout.Space(); //空格
        
        #region 触发延时
        
        float DelayTime = EditorGUILayout.FloatField("延迟时长", Owner.Duration); //浮点输入领域
        if (!DelayTime.Equals(Owner.Duration))
        {
            Owner.Duration = DelayTime;
            EditorUtility.SetDirty(Owner.gameObject);
        }
        
        #endregion
        
    }

    #endregion
    

}
