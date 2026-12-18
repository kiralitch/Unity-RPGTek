using AttackTypeDefine;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SE_ActionTakeDamge))] //将编辑器绑定到BaseAction脚本上
public class SEActionBuffTakeDamageEditor : SkillActionBaseEditor
{
    private SE_ActionTakeDamge Owner;
    private string[] InjureAnimation = new[]
    {
        "受伤",
        "击飞",
    };
    
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Owner = (SE_ActionTakeDamge)target; //先执行父类，后执行子类

        EditorGUILayout.Space();
        EditorGUILayout.Space();
        
        #region 指定播放什么受击动画

        Rect rect = EditorGUILayout.BeginHorizontal();
        
        EditorGUILayout.LabelField("该Buff指定目标执行的动画类型");
        int bindtype = EditorGUILayout.Popup((int)Owner.InjureAnimation, InjureAnimation);
        if (!bindtype.Equals((int)Owner.InjureAnimation))
        {
            Owner.InjureAnimation = (StateID)bindtype;
            EditorUtility.SetDirty(Owner.gameObject);
        }
        
        EditorGUILayout.EndHorizontal();

        #endregion
    }
}
