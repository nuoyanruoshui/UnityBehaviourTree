using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor;

namespace NuoYan.BehaviourTrees
{
    public class InspectorView : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<InspectorView, VisualElement.UxmlTraits> { }

        Editor editor;

        public InspectorView()
        {

        }

        internal void UpdateSelection(NodeView nodeView)
        {
            Clear();

            if (nodeView == null || nodeView.node == null)
            {
                return;
            }

            UnityEngine.Object.DestroyImmediate(editor);

            // 用 Editor.CreateEditor 创建节点的编辑器，
            // 这样节点若有自定义编辑器（如 Repeat 的 RepeatEditor）会被正确使用
            editor = Editor.CreateEditor(nodeView.node);

            IMGUIContainer container = new IMGUIContainer(() =>
            {
                if (editor && editor.target)
                {
                    // 用 HelpBox 显示节点描述（中文）
                    string description = nodeView.node.description;
                    if (!string.IsNullOrWhiteSpace(description))
                    {
                        EditorGUILayout.HelpBox(description, MessageType.Info);
                        EditorGUILayout.Space();
                    }

                    // 调用节点的编辑器：有自定义编辑器用自定义的，否则用默认的
                    editor.OnInspectorGUI();
                }
            });
            Add(container);
        }
    }
}
