using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SE_Destruction))] //将编辑器绑定到BaseAction脚本上
public class SEDestructionEditor : SkillActionBaseEditor
{
    private SE_Destruction Owner;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Owner = (SE_Destruction)target;
    }
}
