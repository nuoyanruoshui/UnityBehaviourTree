using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class Succeed : DecoratorNode
    {

        public Succeed()
        {
            description = "强制子节点结果为成功，子节点失败也视为成功。";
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
            if (state == State.Failure)
            {
                return State.Success;
            }
            return state;
        }
    }
}