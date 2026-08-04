using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class Log : ActionNode
    {

        public Log()
        {
            description = "向控制台输出一条日志，常用于调试树的执行顺序。";
        }
        public string message;

        protected override void OnStart()
        {
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            Debug.Log($"{message}");
            return State.Success;
        }
    }
}
