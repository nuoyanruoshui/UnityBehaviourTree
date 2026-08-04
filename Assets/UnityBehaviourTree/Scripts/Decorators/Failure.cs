using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class Failure : DecoratorNode
    {

        public Failure()
        {
            description = "强制子节点结果为失败，子节点成功也视为失败。";
        }
        protected override void OnStart()
        {
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            var state = child.Update();
            if (state == State.Success)
            {
                return State.Failure;
            }
            return state;
        }
    }
}