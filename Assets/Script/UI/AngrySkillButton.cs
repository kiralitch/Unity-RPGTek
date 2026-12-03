using AttackTypeDefine;
using GlobalEnum;
using UnityEngine;
using UnityEngine.UI;

public class AngrySkillButton : CommonJoyButton
{
    public Color NormalColor;
    public Color DisableColor;

    private CanvasGroup _canvasGroup;
    private Image _handle;
    private Image _background;

    #region Unity

    private void Awake()
    {
        PointerDown = new GameButtonEvent();
        PointerDrag = new GameButtonEvent();
        PointerExit = new GameButtonEvent();
        
        if (JoyType == JoyButtonType.SkillJoyButton)
        {
            AngrySkillInit();
        }

        _canvasGroup = GetComponent<CanvasGroup>();
    }
    
    #endregion

    #region Main

    private void AngrySkillInit()
    {
        if (JoyStickHandle == null || Background == null) return;

        _handle = JoyStickHandle.GetComponent<Image>();
        _background = Background.GetComponent<Image>();
    }

    public void SetSkillButton(bool bOn)
    {
        if(_handle == null || _background == null) return;

        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = bOn;

        //_handle.color = bOn ? NormalColor : DisableColor; //判断
        _background.color = bOn ? NormalColor : DisableColor;
    }

    #endregion
}
