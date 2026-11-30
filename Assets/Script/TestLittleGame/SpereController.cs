using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpereController : MonoBehaviour
{
    [Header("上升参数")] public float speed;
    public float duration;
    public string ButtlePath;

    [Header("子弹参数")] public float MinButtleWaitTime;
    public float MaxButtleWaitTime;

    private bool bIsDead = false;
    private float StartTime;
    private bool bIsTrigger = false;
    private SphereCollider _collider;
    private GameObject ButtlePrefab;
    private Transform playerTransform;

    #region UnityEngin

    private void Awake()
    {
        Init();
        AsyncLoadButtle(ButtlePath);
    }

    private void Update()
    {
        if (!bIsTrigger) return;

        OnDeath();
    }

    #endregion

    #region MainMethon

    private void Init()
    {
        _collider = GetComponent<SphereCollider>();
        if (_collider != null)
        {
            _collider.isTrigger = true;
        }
    }

    /// <summary>
    /// 死亡升天
    /// </summary>
    private void OnDeath()
    {
        if (Time.time - StartTime > duration) //现时间减去开始的时间得到中间的时间
        {
            TestLittleGameManager.GetInstance.Remove(this);
            return;
        }

        if (bIsDead)
        {
            StopCoroutine(StartShootAmmo());
        }

        transform.position += Vector3.up * Time.deltaTime * speed; //升天
    }

    /// <summary>
    /// 碰撞后的更新函数
    /// </summary>
    private void ColliderUpdate()
    {
        Debug.Log("开始碰撞");

        bIsTrigger = true;
        StartTime = Time.time;
        bIsDead = true;
    }

    /// <summary>
    /// 异步加载子弹
    /// </summary>
    /// <param name="path"></param>
    private void AsyncLoadButtle(string path)
    {
        if (path == string.Empty) return;

        if (ButtlePrefab != null)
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

            ButtlePrefab = op.asset as GameObject; // 拿到预制体

            //开始协程
            //StartCoroutine(StartShootAmmo());
        };
    }

    /// <summary>
    /// 发射子弹协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator StartShootAmmo()
    {
        while (!bIsTrigger) //没被碰撞前射击
        {
            var durationButtle = Random.Range(MinButtleWaitTime, MaxButtleWaitTime); //随机发射子弹 

            yield return new WaitForSeconds(durationButtle);

            if (ButtlePrefab != null)
            {
                //播放动画
                transform.DOShakeScale(1.12f, 0.5f);
                
                var meshRender = transform.GetComponent<MeshRenderer>();
                meshRender.material.DOColor(
                    new Color(
                        Random.Range(0f, 1f),
                        Random.Range(0f, 1f),
                        Random.Range(0f, 1f)
                    ),
                    1f
                );

                yield return new WaitForSeconds(1f); //一秒后再发射子弹

                ShootButtle();
                
                meshRender.material.DOColor(
                    new Color(
                        1f,
                        1f,
                        1f
                    ),
                    1f
                );
            }
            else
            {
                AsyncLoadButtle(ButtlePath);
            }
        }
    }
    
    /// <summary>
    /// 发射子弹
    /// </summary>
    private void ShootButtle()
    {
        var buttle = Instantiate(
            ButtlePrefab,
            transform.position,
            Quaternion.identity
        );

        //已经设置射击方向，所以不需要传入玩家位置
        buttle.transform.forward = (playerTransform.position - transform.position).normalized;

        var ammo = buttle.GetComponent<TestButtle>();
        if (ammo != null)
        {
            ammo.OnShot();
        }
    }

    public void OnStart(Transform pos)
    {
        //bIsTrigger = true;
        playerTransform = pos;
        StartCoroutine(StartShootAmmo());
    }

    #endregion

    #region 碰撞接口
    
    /// <summary>
    /// 触发器碰撞
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        ColliderUpdate();
    }

    #endregion
    
}
