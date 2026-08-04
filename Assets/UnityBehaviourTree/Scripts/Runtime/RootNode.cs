using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NuoYan.BehaviourTrees
{

    public class RootNode : Node
    {
        [Tooltip("是否在场景中绘制Gizmos")]
        public bool drawGizmos = false;

        public RootNode()
        {
            description = "行为树的根节点，会随着树的创建而创建，是整棵树的入口，只能有一个子节点。";
        }
        [HideInInspector]
        public Node child;

        protected override void OnStart()
        {

        }

        protected override void OnStop()
        {

        }

        protected override State OnUpdate()
        {
            // 根节点未连接任何子节点时，避免空引用崩溃
            if (child == null)
            {
                return State.Failure;
            }
            return child.Update();
        }

        public override Node Clone()
        {
            RootNode node = Instantiate(this);
            node.child = child.Clone();
            return node;
        }
    }
}