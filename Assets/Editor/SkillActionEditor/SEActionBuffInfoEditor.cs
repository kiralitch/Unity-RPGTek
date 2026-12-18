using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SEAction_BuffInfo))] //将编辑器绑定到BaseAction脚本上
public class SEActionBuffInfoEditor : SkillActionBaseEditor
{
     private SEAction_BuffInfo Owner;
    private string[] BindTypeName = new[]
    {
        "世界位置",
        "自身位置",
        "伤害绑定自己"
    };
    
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Owner = (SEAction_BuffInfo)target; //先执行父类，后执行子类

        EditorGUILayout.Space();
        
    }
}
