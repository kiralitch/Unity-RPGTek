using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace AttackTypeDefine
{
    public delegate void NotifySkill();

    public enum SkillBindType
    {
        EffectWorld = 0,
        EffectOwner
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

    /* 用于EventSystem的交互接口 */
    public class GameButtonEvent : UnityEvent<PointerEventData>
    {
        
    }
}