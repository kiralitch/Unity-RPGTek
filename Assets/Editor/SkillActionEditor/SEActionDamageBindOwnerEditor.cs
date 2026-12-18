using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SE_ActionDamage_BindOwner))] //将编辑器绑定到BaseAction脚本上
public class SEActionDamageBindOwnerEditor : SkillActionBaseEditor
{
    private SE_ActionDamage_BindOwner Owner;

    public override void OnInspectorGUI()
    {
       base.OnInspectorGUI();
       Owner = (SE_ActionDamage_BindOwner)target; //实例初始化
       
       EditorGUILayout.Space();
       
       #region 伤害挂载节点名称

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
