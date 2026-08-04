using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{
    public class Selector : CompositeNode
    {

        public Selector()
        {
            description = "依次执行子节点，任一成功即成功，全部失败才失败。";
        }
        protected int current;

        protected override void OnStart()
        {
            current = 0;
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            for (int i = current; i < children.Count; ++i)
            {
                current = i;
                var child = children[current];

                switch (child.Update())
                {
                    case State.Running:
                        return State.Running;
                    case State.Success:
                        return State.Success;
                    case State.Failure:
                        continue;
                }
            }

            return State.Failure;
        }
    }
}