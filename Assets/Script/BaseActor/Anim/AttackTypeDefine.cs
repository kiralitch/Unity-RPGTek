using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace AttackTypeDefine
{
    public delegate void NotifySkill();

    public enum SkillType
    {
        LightAttack = 0,
        AngrySkill
    }

    public enum SkillState
    {
        TriggerBegin,
        TriggerEnd
    }

    public class GameButtonEvent : UnityEvent<PointerEventData>
    {
        
    }
}