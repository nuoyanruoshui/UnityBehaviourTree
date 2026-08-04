using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class Inverter : DecoratorNode
    {

        public Inverter()
        {
            description = "将子节点结果取反，成功变失败，失败变成功，运行中保持原样。";
        }
        protected override void OnStart()
        {
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            switch (child.Update())
            {
                case State.Running:
                    return State.Running;
                case State.Failure:
                    return State.Success;
                case State.Success:
                    return State.Failure;
            }
            return State.Failure;
        }
    }
}