using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class Timeout : DecoratorNode
    {

        public Timeout()
        {
            description = "限制子节点的执行时间，超时则强制返回失败。";
        }
        public float duration = 1.0f;
        float startTime;

        protected override void OnStart()
        {
            startTime = Time.time;
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            if (Time.time - startTime > duration)
            {
                // 子节点可能仍在运行中：超时中断时必须重置它，
                // 否则之后重新进入本节点时，子节点会带着残留状态"恢复"而不是重新开始
                child.Abort();
                return State.Failure;
            }

            return child.Update();
        }
    }
}