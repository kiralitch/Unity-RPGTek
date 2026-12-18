using AttackTypeDefine;
using UnityEngine;

public class SEActinoManager : SE_BaseAction
{
    public SkillBindType BindType;
    public string BindObjName = "";
    
    public override void TriggerAction()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// 设置持有者
    /// </summary>
    /// <param name="onwer"></param>
    public void SetOwner(GameObject onwer)
    {
        SE_DateStore[] sed = gameObject.GetComponentsInChildren<SE_DateStore>(true);

        foreach (SE_DateStore data in sed)
        {
            if (data == null) continue;

            data.Onwer = onwer;
            data.ActionManager = this;
        }
    }
}
