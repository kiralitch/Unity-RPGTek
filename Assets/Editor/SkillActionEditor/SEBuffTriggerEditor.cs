using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SEAction_TriggerBuff))] //将编辑器绑定到BaseAction脚本上
public class SEBuffTriggerEditor : SkillActionBaseEditor
{
    private SEAction_TriggerBuff Owner;
    
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Owner = (SEAction_TriggerBuff)target; //强转拿到实例

        EditorGUILayout.Space(); //空格

        #region BuffID编写

        GUILayout.BeginHorizontal();
        
        EditorGUILayout.LabelField("技能绑定的BuffID");
        
        string InputBuffID = EditorGUILayout.TextField(Owner.BuffID);
        if (InputBuffID != Owner.BuffID)
        {
            Owner.BuffID = InputBuffID;
            EditorUtility.SetDirty(Owner.gameObject); //将数据写入文件（记为脏数据）
        }

        GUILayout.EndHorizontal();
        
        #endregion
    }
}