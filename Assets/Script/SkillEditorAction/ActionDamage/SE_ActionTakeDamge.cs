using AttackTypeDefine;
using UnityEngine;

/*
 * 伤害造成
 * 
 */

public class SE_ActionTakeDamge : SE_BaseAction
{
    //public bool bIsTakeDamage = true;

    [HideInInspector]
    public StateID InjureAnimation;
    
    public override void TriggerAction()
    {
        base.TriggerAction();
        
        // 初始化DataStroe
        SE_DateStore ds = GetDateStore();

        C_BaseActor Attacker = ds.Onwer.GetComponent<C_BaseActor>();
        C_BaseActor Defencer = ds.Target.GetComponent<C_BaseActor>();

        //TODO if (bIsTakeDamage)
       
        // Defencer的HP
        var hp = Defencer.BaseAttri[AttributesType.HP];
        // Attacker的攻击力
        var attack = Attacker.BaseAttri[AttributesType.Attack];

        hp -= attack;

        if (hp < 0)
        {
            //die
            Defencer.BaseAttri[AttributesType.HP] = 0;
            Defencer.PlayAnimation("Base Layer.Die");
        }
        else
        {
            Defencer.BaseAttri[AttributesType.HP] = hp;
            
            //播放动画
            switch (InjureAnimation)
            {
                case StateID.GetHit:
                {
                    Defencer.PlayAnimation("Base Layer.GetHit");
                    break;
                }
                case StateID.FlyAway:
                {
                    //TODO 击飞
                    
                    break;
                }
            }    
        }
    }
}
