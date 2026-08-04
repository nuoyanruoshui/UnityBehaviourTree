using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace NuoYan.BehaviourTrees
{
    public class Parallel : CompositeNode
    {

        public Parallel()
        {
            description = "并行执行所有子节点，任一失败立即中止其余并返回失败，全部成功才成功。";
        }
        List<State> childrenLeftToExecute = new List<State>();

        protected override void OnStart()
        {
            childrenLeftToExecute.Clear();
            children.ForEach(a =>
            {
                childrenLeftToExecute.Add(State.Running);
            });
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            bool stillRunning = false;
            for (int i = 0; i < childrenLeftToExecute.Count(); ++i)
            {
                if (childrenLeftToExecute[i] == State.Running)
                {
                    var status = children[i].Update();
                    if (status == State.Failure)
                    {
                        AbortRunningChildren();
                        return State.Failure;
                    }

                    if (status == State.Running)
                    {
                        stillRunning = true;
                    }

                    childrenLeftToExecute[i] = status;
                }
            }

            return stillRunning ? State.Running : State.Success;
        }

        void AbortRunningChildren()
        {
            for (int i = 0; i < childrenLeftToExecute.Count(); ++i)
            {
                if (childrenLeftToExecute[i] == State.Running)
                {
                    children[i].Abort();
                }
            }
        }
    }
}