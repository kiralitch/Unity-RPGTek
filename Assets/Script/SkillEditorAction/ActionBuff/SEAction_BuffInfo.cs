using UnityEngine;

public class SEAction_BuffInfo : SE_BaseAction
{
    public override void TriggerAction()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// 设置持有者
    /// </summary>
    /// <param name="owner"></param>
    public void SetOwner(GameObject owner, GameObject target)
    {
        SE_DateStore[] sed = gameObject.GetComponentsInChildren<SE_DateStore>(true);

        foreach (SE_DateStore data in sed)
        {
            if (data == null) continue;

            data.Onwer = owner;
            data.BuffInfo = this;
            data.Target = target;
        }
    }
}
