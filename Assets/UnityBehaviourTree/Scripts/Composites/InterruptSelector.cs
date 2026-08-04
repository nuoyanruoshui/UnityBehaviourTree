using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class InterruptSelector : Selector
    {

        public InterruptSelector()
        {
            description = "选择器的增强版，更高优先级子节点获得执行权时自动中断之前运行中的子节点。";
        }
        protected override State OnUpdate()
        {
            // 无子节点时直接失败，避免访问 children[previous] 越界
            if (children.Count == 0)
            {
                return State.Failure;
            }

            int previous = current;
            base.OnStart();
            var status = base.OnUpdate();
            if (previous != current)
            {
                if (previous >= 0 && previous < children.Count && children[previous].state == State.Running)
                {
                    children[previous].Abort();
                }
            }

            return status;
        }
    }
}