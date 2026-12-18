using AttackTypeDefine;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
[CustomEditor(typeof(SEActinoManager))] //将编辑器绑定到BaseAction脚本上
public class SEActinoManagerEditor : SkillActionBaseEditor
{
    private SEActinoManager Owner;
    private string[] BindTypeName = new[]
    {
        "世界位置",
        "自身位置",
        "伤害绑定自己"
    };
    
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Owner = (SEActinoManager)target; //先执行父类，后执行子类

        EditorGUILayout.Space();
        
        #region 输入游戏对象的类型和名称

        Rect rect = EditorGUILayout.BeginHorizontal(GUILayout.Height(50));
        
        EditorGUILayout.LabelField("新建脚本绑定类型");
        int bindtype = EditorGUILayout.Popup((int)Owner.BindType, BindTypeName);
        if (!bindtype.Equals((int)Owner.BindType))
        {
            Owner.BindType = (SkillBindType)bindtype;
            EditorUtility.SetDirty(Owner.gameObject);
        }
        
        EditorGUILayout.EndHorizontal();
        
        rect = EditorGUILayout.BeginHorizontal(GUILayout.Height(30));
        
        EditorGUILayout.LabelField("新建脚本名称");
        string objName = EditorGUILayout.TextField(Owner.BindObjName);
        if (!objName.Equals(Owner.BindObjName))
        {
            Owner.BindObjName = objName;
            EditorUtility.SetDirty(Owner.gameObject);
        }

        EditorGUILayout.EndHorizontal();
        
        #endregion
        
        //用于快速使用编辑器来生成游戏对象，不需要频繁操作
        #region 确认按钮

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("创建游戏对象")) //将游戏对象创建出来
        {
            GameObject obj = new GameObject(Owner.BindObjName);
            obj.transform.parent = Owner.gameObject.transform;
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;

            obj.AddComponent<SE_DateStore>();

            switch (Owner.BindType)
            {
                case SkillBindType.EffectWorld:
                {
                    obj.AddComponent<SE_SpawnWorld>();
                    break;
                }
                case SkillBindType.EffectOwner:
                {
                    //TODO 
                    
                    break;
                }
                case SkillBindType.DamageBindOwner:
                {
                    obj.AddComponent<SE_ActionDamage_BindOwner>();
                    obj.AddComponent<SE_Destruction>();
                    BoxCollider boxCollider = obj.AddComponent<BoxCollider>();
                    boxCollider.isTrigger = true;
                    boxCollider.enabled = false;
                    
                    break;
                }
            }
        }
        
        EditorGUILayout.EndHorizontal();

        #endregion
    }
}
