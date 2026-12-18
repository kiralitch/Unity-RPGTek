using System;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

/*
 * 全局工具
 * 
 */

namespace Global
{
    public class GlobalHelper
    {
        /// <summary>
        /// 全局查找子节点
        /// </summary>
        /// <param name="parent">开始查找的父类</param>
        /// <param name="name">需要查找的名字</param>
        /// <returns>返回查找到的结果</returns>
        public static GameObject FindGameObjectByName(GameObject parent, string name)
        {
            if (parent == null) return null;

            GameObject Result = null;

            if (parent.name.Equals(name)) return parent; //优先查看父类是否符合

            var t = parent.transform;
            for (var i = 0; i < t.childCount; i++)
            {
                var child = parent.transform.GetChild(i).gameObject; //获取孩子
                
                if (child.name.Equals(name))
                    return child;           //如果孩子是，则返回

                if (child.transform.childCount > 0) //判断孩子是否继续有孩子
                {
                    Result = FindGameObjectByName(child, name); //如果孩子有后代，以孩子为根递归，在它的子树里继续找
                    
                    if(Result != null) return Result;
                }
            }

            return null;
        }

        /// <summary>
        /// 异步加载并初始化
        /// </summary>
        /// <param name="path"></param>
        /// <param name="pos"></param>
        /// <param name="rot"></param>
        /// <param name="onLoaded"></param>
        public static void InstantiateAsyncMyPrefab(
            string path,
            Vector3 pos,
            Quaternion rot,
            Action<GameObject> onLoaded
            )
        {
            if (path == String.Empty)
            {
                Debug.Log($"{path}路径为空!");
                onLoaded?.Invoke(null);
                return;
            }
            
            //异步加载
            var req = Resources.LoadAsync<GameObject>(path);
            req.completed += (op) =>
            {
                var rr = op as ResourceRequest;
                var asset = rr?.asset as GameObject;
                if (asset == null)
                {
                    Debug.Log($"{path} 加载失败");
                    onLoaded?.Invoke(null);
                    return;
                }

                GameObject prefab = Object.Instantiate(asset);
                prefab.name = asset.name;
                prefab.transform.SetPositionAndRotation(pos, rot);
                prefab.transform.localScale = Vector3.one;

                onLoaded?.Invoke(prefab);
            };
        }
        
        /// <summary>
        /// 重载，可赋上父类骨骼
        /// </summary>
        /// <param name="path"></param>
        /// <param name="parent"></param>
        /// <param name="pos"></param>
        /// <param name="rot"></param>
        /// <param name="onLoaded"></param>
        public static void InstantiateAsyncMyPrefab(
            string path,
            Transform parent,
            Vector3 pos,
            Quaternion rot,
            Action<GameObject> onLoaded
        )
        {
            if (path == String.Empty)
            {
                Debug.Log($"{path}路径为空!");
                onLoaded?.Invoke(null);
                return;
            }
            
            //异步加载
            var req = Resources.LoadAsync<GameObject>(path);
            req.completed += (op) =>
            {
                var rr = op as ResourceRequest;
                var asset = rr?.asset as GameObject;
                if (asset == null)
                {
                    Debug.Log($"{path} 加载失败");
                    onLoaded?.Invoke(null);
                    return;
                }

                if (parent == null)
                {
                    Debug.Log($"{parent.gameObject.name} 父类不存在");
                    onLoaded?.Invoke(null);
                    return;
                }

                GameObject prefab = Object.Instantiate(asset, parent);
                prefab.name = asset.name;
                prefab.transform.SetPositionAndRotation(pos, rot);
                prefab.transform.localScale = Vector3.one;

                onLoaded?.Invoke(prefab);
            };
        }

        /// <summary>
        /// 安全字符串组合，减少GC
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static string CombingString(string a, string b)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(a);
            sb.Append(b);

            return sb.ToString();
        }
    }
}


