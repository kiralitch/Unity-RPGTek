using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/*
 * 随机生成小球
 * 
 */

public class TestLittleGameManager : MonoBehaviour
{
    #region Debug

    public Vector3 BoxSize;
    
    /// <summary>
    /// 编辑器内绘画盒体
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        
        Gizmos.DrawCube(transform.position, BoxSize);
    }

    #endregion
    
    #region unityEngin

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        
        SphereItemList = new List<SpereController>();
        
        AsyncLoadSphere(PrefabPath);
    }
    
    #endregion

    #region Singleton

    private static TestLittleGameManager Instance;

    public static TestLittleGameManager GetInstance
    {
        get
        {
            if (Instance == null) return null;
            return Instance;
        }
    }

    #endregion
    
    #region 随机生成球
    
    [Header("在场的球数量")]
    public int Number;
    public string PrefabPath;
    public Transform PlayerPosition;
    
    private List<SpereController> SphereItemList;
    private GameObject SpherePrefab;
    
    /// <summary>
    /// 异步加载球体预制
    /// </summary>
    private void AsyncLoadSphere(string path)
    {
        if (path == string.Empty) return;

        if (SpherePrefab != null)
        {
            Debug.Log("已加载");
            return;
        }
        
        Resources.LoadAsync<GameObject>(path).completed += (go) =>
        {
            var op = go as ResourceRequest;
            if (op == null || op.asset == null)
            {
                Debug.Log($"加载失败{path}");
                return;
            }
            
            SpherePrefab = op.asset as GameObject; // 拿到预制体
            LoadAllAdd();
        };
    }

    /// <summary>
    /// 加载所有小球
    /// </summary>
    private void LoadAllAdd()
    {
        if (SpherePrefab == null) return;
        
        for (int i = 0; i < Number; i++)
        {
            Add();
        }
    }

    /// <summary>
    /// 创建球体
    /// </summary>
    private SpereController CreateSphere()
    {
        if (SpherePrefab == null) return null;
        
        var position = transform.position + new Vector3
        (
            Random.Range(BoxSize.x * -1 / 2f, BoxSize.x / 2f),
            0,
            Random.Range(BoxSize.z * -1 / 2f, BoxSize.z / 2f)
        );
        
        //初始化到视图里
        var go = Instantiate(SpherePrefab, position, Quaternion.identity);
        if (go != null)
        {
            return go.GetComponent<SpereController>();
        }

        return null;
    }

    private void Add()
    {
        SpereController item = CreateSphere();
        SphereItemList.Add(item);
        item.OnStart(PlayerPosition);
    }

    public void Remove(SpereController target)
    {
        if (target == null)
        {
            Debug.Log("目标无效");
            return;
        }

        if (SphereItemList.Contains(target))
        {
            SphereItemList.Remove(target);
            Destroy(target.gameObject);

            Add(); //摧毁后继续添加
        }
    }

    #endregion
}
