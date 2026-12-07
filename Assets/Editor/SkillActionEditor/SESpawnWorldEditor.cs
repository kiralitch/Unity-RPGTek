using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SE_SpawnWorld))] //将编辑器绑定到BaseAction脚本上
public class SESpawnWorldEditor : SkillActionBaseEditor
{
    private SE_SpawnWorld Owner;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Owner = (SE_SpawnWorld)target;

        EditorGUILayout.Space(); //空格
        EditorGUILayout.Space();
        
        #region 特效实例对象

        EditorGUILayout.BeginHorizontal();
        
        EditorGUILayout.LabelField("特效实例对象");
        var tempEffect = EditorGUILayout.ObjectField(
            (Object)Owner.SkillSpawnObject,
            typeof(GameObject),
            false //true无法使用，已过时
            ) as GameObject;
        if (tempEffect != Owner.SkillSpawnObject)
        {
            Owner.SkillSpawnObject = tempEffect;
            EditorUtility.SetDirty(Owner.gameObject); //将数据写入文件（记为脏数据）
        }

        EditorGUILayout.EndHorizontal();

        #endregion

        EditorGUILayout.Space(); //空格
        
        #region 特效挂载节点名称

        EditorGUILayout.BeginHorizontal();
        
        EditorGUILayout.LabelField("特效挂载节点");
        string tempSocket = EditorGUILayout.TextField(Owner.SocketName);
        if (tempSocket != Owner.SocketName)
        {
            Owner.SocketName = tempSocket;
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
        
        EditorGUILayout.Space(); //空格
        
        #region 位置与旋转偏移

        EditorGUILayout.BeginVertical();

        Vector3 tempPos = EditorGUILayout.Vector3Field("位置偏移", Owner.OffsetPosition);
        if (tempPos != Owner.OffsetPosition)
        {
            Owner.OffsetPosition = tempPos;
            EditorUtility.SetDirty(Owner.gameObject); //将数据写入文件（记为脏数据）
        }
        
        EditorGUILayout.Space(); //空格
        
        Vector3 tempRot = EditorGUILayout.Vector3Field("旋转偏移", Owner.OffsetRotation);
        if (tempRot != Owner.OffsetRotation)
        {
            Owner.OffsetRotation = tempRot;
            EditorUtility.SetDirty(Owner.gameObject); //将数据写入文件（记为脏数据）
        }

        EditorGUILayout.EndVertical();

        #endregion
    }
}
