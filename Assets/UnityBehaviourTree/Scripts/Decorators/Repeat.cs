using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace NuoYan.BehaviourTrees
{
    public class Repeat : DecoratorNode
    {
        public Repeat()
        {
            description = "重复执行子节点指定次数（-1 表示无限次），达到次数上限后返回最后一次执行的结果。";
        }

        [Tooltip("子节点执行次数上限；-1 等负数表示无限次，0 表示不执行")]
        public int repeatCount = -1;
        [Tooltip("无限次模式下：子节点成功后是否重新开始（有限次数模式下无效）")]
        public bool restartOnSuccess = true;
        [Tooltip("无限次模式下：子节点失败后是否重新开始（有限次数模式下无效）")]
        public bool restartOnFailure = false;

        // 已执行的次数，进入节点时归零
        private int currentCount;

        protected override void OnStart()
        {
            currentCount = 0;
        }

        protected override void OnStop()
        {
        }

        protected override State OnUpdate()
        {
            // 重复 0 次：不执行子节点，直接成功
            if (repeatCount == 0)
            {
                return State.Success;
            }

            State childState = child.Update();

            // 子节点仍在执行中，继续等待
            if (childState == State.Running)
            {
                return State.Running;
            }

            // 有限次数模式（正数）：硬性执行 repeatCount 次，不计成功/失败
            if (repeatCount > 0)
            {
                currentCount++;
                if (currentCount >= repeatCount)
                {
                    return childState;
                }
                return State.Running;
            }

            // 无限次数模式（负数）：由 restartOnSuccess / restartOnFailure 决定是否继续
            bool shouldRestart = childState == State.Success ? restartOnSuccess : restartOnFailure;
            return shouldRestart ? State.Running : childState;
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(Repeat))]
    public class RepeatEditor : Editor
    {
        private SerializedProperty repeatCountProp;
        private SerializedProperty restartOnSuccessProp;
        private SerializedProperty restartOnFailureProp;
        void OnEnable()
        {
            repeatCountProp = serializedObject.FindProperty("repeatCount");
            restartOnSuccessProp = serializedObject.FindProperty("restartOnSuccess");
            restartOnFailureProp = serializedObject.FindProperty("restartOnFailure");
        }
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(repeatCountProp);
            if (repeatCountProp.intValue < 0)
            {
                EditorGUILayout.PropertyField(restartOnSuccessProp);
                EditorGUILayout.PropertyField(restartOnFailureProp);
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
#endif
}
