using Global;
using UnityEngine;

public class SEAction_TriggerBuff : SE_BaseAction
{
    [HideInInspector]
    public string BuffID = "100101";
    
    private string ConstBuffPath = "Buffs/";
    private GameObject BuffPrefab;
    
    public override void TriggerAction()
    {
        SE_DateStore ds = GetDateStore();
        if (ds == null)
        {
            Debug.LogWarning($"[{name}] 缺少 SE_DateStore，无法获取 Buff 的 Owner/Target，跳过触发 Buff {BuffID}。", this);
            return;
        }
        
        //实例化buff
        string path = GlobalHelper.CombingString(ConstBuffPath, BuffID);
        
        GlobalHelper.InstantiateAsyncMyPrefab(path, transform.position, Quaternion.identity, (go) =>
        {
            if (go == null) return;

            BuffPrefab = go;

            SEAction_BuffInfo buffInfo = BuffPrefab.GetComponent<SEAction_BuffInfo>();
            if (buffInfo == null)
            {
                Debug.LogWarning($"[{name}] Buff 预制体 {BuffID} 缺少 SEAction_BuffInfo，无法设置 Owner/Target。", go);
                return;
            }
            
            //Attacker
            //Defencer
            buffInfo.SetOwner(ds.Onwer, ds.Target);
        });
    }
}
