using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class Breakpoint : ActionNode
    {

        public Breakpoint()
        {
            description = "进入节点时调用 Debug.Break() 暂停编辑器，用于调试节点执行时机。";
        }
        protected override void OnStart()
        {
            Debug.Log("Trigging Breakpoint");
            Debug.Break();
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            return State.Success;
        }
    }
}
