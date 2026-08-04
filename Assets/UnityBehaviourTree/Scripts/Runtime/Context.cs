using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace NuoYan.BehaviourTrees
{
    //缓存当前GameObject中的所有组件
    public class Context
    {
        private List<Component> m_Components = new List<Component>();

        public static Context CreateFromGameObject(GameObject gameObject)
        {
            Context context = new Context();
            context.m_Components.AddRange(gameObject.GetComponents<Component>());
            return context;
        }
        /// <summary>
        /// 获得缓存的目标组件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Get<T>() where T : Component
        {
            foreach (var component in m_Components)
            {
                if (component is T)
                {
                    return component as T;
                }
            }
            return null;
        }
    }
}