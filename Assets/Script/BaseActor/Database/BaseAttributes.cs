using AttackTypeDefine;
using Unity.VisualScripting;
using UnityEngine;

/*
 * 通过数组保存属性
 * 
 * 数值存法 AttributeData[] 0:HP 1:Attack
 */

public class BaseAttributes : MonoBehaviour
{
    //数值存法  0:HP 1:Attack
    private int[] AttributeData;

    #region Unity

    private void Awake()
    {
        AttributeData = new int[(int)AttributesType.Size]; //约束大小
    }

    #endregion

    /*
     * TODO 建立表格
     * 读写表格数据
     * 读取表格数据
     * 将表格数据赋值给BaseAttributes的成员变量们
     */ 
    
    //初始化基础信息
    public void InitAttributes()
    {
        
    }

    /// <summary>
    /// 检索器：通过类名获取数值
    /// </summary>
    /// <param name="datatype">数值名称</param>
    public int this[AttributesType datatype]
    {
        get
        {
            if (datatype <= AttributesType.NULL)
                return -1;
            
            return AttributeData[(int)datatype];
        }
        set
        {
            if (datatype <= AttributesType.NULL)
            {
                Debug.LogError($"数值类型错误{datatype.DisplayName()}");
                return;
            }
            
            if (value != AttributeData[(int)datatype])
            {
                AttributeData[(int)datatype] = value;
            }
            
        }

    }
}
