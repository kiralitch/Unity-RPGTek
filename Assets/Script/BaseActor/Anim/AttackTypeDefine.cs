using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace AttackTypeDefine
{
    public delegate void NotifySkill();

    public enum SkillBindType
    {
        EffectWorld = 0,
        EffectOwner,
        DamageBindOwner
    }

    /* 触发类型（自动 or 手动） */
    public enum TriggerType
    {
        Auto = 0,
        Condition
    }

    /* 技能类型 */
    public enum SkillType
    {
        LightAttack = 0,
        AngrySkill
    }

    /* 动画过渡触发状态 */
    public enum SkillState
    {
        TriggerBegin,
        TriggerEnd
    }

    /* 角色阵容 */
    public enum ActorSide
    {
        Player,
        Enemy,
        NPC
    }

    /* 受击状态 */
    public enum StateID
    {
        NULL = -1, 
        GetHit, //受击
        FlyAway //击飞
    }

    /* 数据库类型：用于存放角色属性 */
    public enum AttributesType
    {
        NULL = -1,
        HP,
        Attack,
        Size, //数组大小
    }

    /* 用于EventSystem的交互接口 */
    public class GameButtonEvent : UnityEvent<PointerEventData>
    {
        
    }
}