using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SEAction_BuffSpawnWorld))] //将编辑器绑定到BaseAction脚本上
public class SEBuffSpawnWorldEditor : SkillActionBaseEditor
{
    private SEAction_BuffSpawnWorld Owner;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Owner = (SEAction_BuffSpawnWorld)target;

        EditorGUILayout.Space(); //空格
        EditorGUILayout.Space();
        
        #region 特效实例对象

        EditorGUILayout.BeginHorizontal();
        
        EditorGUILayout.LabelField("特效实例对象");
        var tempEffect = EditorGUILayout.ObjectField(
            (Object)Owner.BuffSpawnObject,
            typeof(GameObject),
            false //true无法使用，已过时
            ) as GameObject;
        if (tempEffect != Owner.BuffSpawnObject)
        {
            Owner.BuffSpawnObject = tempEffect;
            EditorUtility.SetDirty(Owner.gameObject); //将数据写入文件（记为脏数据）
        }

        EditorGUILayout.EndHorizontal();

        #endregion

        EditorGUILayout.Space(); //空格

        #region 特效摧毁延迟

        float DestoryDelayTime = EditorGUILayout.FloatField("特效摧毁延迟", Owner.EffectDestoryDelay); //浮点输入领域
        if (!DestoryDelayTime.Equals(Owner.EffectDestoryDelay))
        {
            Owner.EffectDestoryDelay = DestoryDelayTime;
            EditorUtility.SetDirty(Owner.gameObject);
        }

        #endregion
        
    }
}
