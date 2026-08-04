using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace NuoYan.BehaviourTrees
{
    public class RandomSelector : CompositeNode
    {
        protected int current;

        public RandomSelector()
        {
            description = "随机选中一个子节点并执行，用于增加行为随机性。";
        }

        protected override void OnStart()
        {
            current = children.Count > 0 ? Random.Range(0, children.Count) : -1;
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            // 子节点为空或索引越界时直接失败，避免崩溃
            if (current < 0 || current >= children.Count)
            {
                return State.Failure;
            }
            var child = children[current];
            return child.Update();
        }
    }
}