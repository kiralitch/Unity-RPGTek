using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region Unity

    private void Start()
    {
        if (AngrySkillBtn != null)
        {
            AngrySkillBtn.SetSkillButton(bShowAngrySkill);
        }
    }

    #endregion
    
    #region JoyStick

    public CommonJoyButton ComJoyStick;
    public Vector2 Direction => (ComJoyStick.Dir);

    #endregion

    #region Angry

    public Image AngrySlider;
    public Transform AngryHightLight1;
    public Transform AngryHightLight2;

    public bool bShowAngrySkill => (AngrySlider.fillAmount >= 0.3f);
    
    [Range(100f, 300f)]
    public float MaxIncrease = 100;
    public int AngryIncrease = 10;

    private float MixIncrease = 0f;

    /// <summary>
    /// 管理怒气
    /// </summary>
    /// <param name="value">怒气修改值</param>
    public void OnModifyFSV(int value)
    {
        if (AngrySlider == null) return;

        var temp = Mathf.Clamp(AngrySlider.fillAmount, MixIncrease, MaxIncrease); //上一帧的数
        AngrySlider.fillAmount = Mathf.Clamp01(
            temp + value / 100f
            );

        AngryHightLight1.gameObject.SetActive(false);
        AngryHightLight2.gameObject.SetActive(false);
        
        if (AngrySlider.fillAmount >= 0.3)
        {
            AngryHightLight1.gameObject.SetActive(true);
        }
        else if (AngrySlider.fillAmount >= 0.7)
        {
            AngryHightLight2.gameObject.SetActive(true);
        }

        //显示技能按钮
        if (AngrySkillBtn != null)
        {
            AngrySkillBtn.SetSkillButton(bShowAngrySkill);
        }
    }
    
    #endregion

    #region SkillBtn

    public AngrySkillButton AngrySkillBtn;

    #endregion

}
