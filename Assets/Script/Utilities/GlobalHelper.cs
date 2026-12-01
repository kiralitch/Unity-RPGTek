using UnityEngine;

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
    }
}


