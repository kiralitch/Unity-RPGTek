using System.Collections;
using UnityEngine;

/*
 * Unity引擎扩展接口
 *
 * 
 */

public static class UnityExtension
{
    public delegate void Callback();

    /// <summary>
    /// 下一帧通知
    /// </summary>
    /// <param name="_behaviour"></param>
    /// <param name="_callback"></param>
    public static void InvokeNextFrame(this MonoBehaviour _behaviour, Callback _callback)
    {
        _behaviour.StartCoroutine(ProcessNextFrame(_callback));
    }

    private static IEnumerator ProcessNextFrame(Callback callback)
    {
        yield return null;
        
        callback();
    }
}
