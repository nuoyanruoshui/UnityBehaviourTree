# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

A Unity Behaviour Tree framework living in `Assets/UnityBehaviourTree/` (fork/adaptation of TheKiwiCoder's asset; the editor menu is under `Tools/NuoYan/...` and code uses the unified `NuoYan.BehaviourTrees` namespace). Trees are authored visually in a GraphView editor and run on GameObjects via `BehaviourTreeRunner`. Unity Editor **2022.3.62f3c1 (LTS)**. Root of the repo is not a git repository; `Assets/UnityBehaviourTree/` carries its own `.gitignore`/`.gitattributes`.

## Commands

There is no CLI build/lint/test toolchain — this is a plain Unity project, opened in the Unity Editor (or via Unity batch mode). Only `com.unity.test-framework` 1.1.33 is installed and there are currently **no test assemblies** in the project.

- Open the project: launch Unity Hub → 2022.3.62f3c1 → open `D:\Unity\Unity\BehaviourTree`; the demo scene is `Assets/Scenes/SampleScene.unity`.
- Run edit-mode tests from the CLI (needs test assemblies to exist first):
  `Unity.exe -projectPath . -runTests -testPlatform EditMode -batchmode -logFile -`
- Debugging in VS Code: `.vscode/launch.json` has an "Attach to Unity" config (requires the `visualstudiotoolsforunity.vstuc` extension; `BehaviourTree.sln` is the default solution).
- The `Assembly-CSharp.csproj` / `BehaviourTree.sln` files at the root are Unity-generated — do not edit by hand.

## Architecture

### Node taxonomy (all `ScriptableObject`s)

Every node subclasses one of four base classes in `Scripts/Runtime/`, each overriding the three abstract lifecycle methods:

- `ActionNode` — leaf, no children (e.g. `Wait`, `Log`, `Breakpoint`).
- `CompositeNode` — list of children; editor connects a **multi** output port.
- `DecoratorNode` — exactly one `child`; editor connects a **single** output port.
- `RootNode` — single child, the tree entry point; auto-created when a tree first opens in the editor.

The class hierarchy drives everything else: `NodeView` port count, editor node color, `BehaviourTree.GetChildren()`, and right-click menu grouping all use `is` checks against these four types. The concrete node classes are auto-discovered by the editor via `TypeCache.GetTypesDerivedFrom<...>()`, so **a new node subclass appears in the editor right-click menu automatically** — no registration needed.

### Tree structure is not stored in a generic list

Parent/child relationships live on the node classes themselves (`CompositeNode.children`, `DecoratorNode.child`, `RootNode.child`), not in a uniform edge list. The two static helpers in `BehaviourTree.cs` abstract over this and are used everywhere (runtime, editor graph building, cloning):

- `BehaviourTree.GetChildren(parent)` — returns children regardless of node kind.
- `BehaviourTree.Traverse(root, visitor)` — depth-first walk using `GetChildren`.

### Node lifecycle (`Node.cs`)

`Node.Update()` is the single tick entry point: calls `OnStart()` once (guarded by the `started` flag), assigns `state = OnUpdate()`, and when the state leaves `Running`, calls `OnStop()` and clears `started`. Nodes must therefore **reset any per-run state (indexes, timers) in `OnStart()`**, not in the field initializer — `OnStart` is re-entered every time the node re-runs.

`Node.Abort()` resets a node *and its whole subtree* via `Traverse` (clears `started`, sets `state = Running`, calls `OnStop`). Composites use it to kill still-running siblings when a sibling fails (`Parallel`) or when a higher-priority child preempts (`InterruptSelector`, `Timeout`).

### Runtime execution model

`BehaviourTreeRunner` (a MonoBehaviour) in `Start()`:

1. Caches components on the GameObject into a `Context`.
2. `tree.Clone()` — `Instantiate` the asset and deep-clone the node graph, so runtime mutations never dirty the authored asset.
3. `tree.Bind(context)` — `Traverse` injects `node.context` and `node.blackboard` into every node.

Then `Update()` ticks `tree.Update()` → `rootNode.Update()` every frame. Note `BehaviourTree.Update()` only descends into the root while `rootNode.state == Running`, so **a tree that has fully succeeded/failed stops ticking**; there is no built-in auto-restart.

### Sharing data between nodes

- `Context` (`Scripts/Runtime/Context.cs`) caches every component on the owner GameObject once at start; nodes should read components via `context.Get<T>()` instead of `GetComponent<T>()` (this is the intended performance pattern — every node gets the same context reference via `Bind`).
- `Blackboard` (`Scripts/Runtime/Blackboard.cs`) is a `[Serializable]` class that is currently **empty** — it's the intended slot for shared node data (authored per-tree in the editor's blackboard panel via the serialized `blackboard` property). Extend it here.

## Adding a new node

1. Subclass the right base type under `Scripts/Actions|Composites|Decorators/` and implement `OnStart`/`OnStop`/`OnUpdate`, returning `State.Running/Failure/Success`.
2. Set a human-readable `description` (currently in Chinese, shown as a HelpBox in the inspector) in the constructor — e.g. `Sequencer`, `Parallel`.
3. For reusable fields, `[Tooltip]` + public serialized fields; a node with a `[CustomEditor]` (see `RepeatEditor` in `Repeat.cs`) overrides the default inspector.
4. Optionally use the editor's right-click "Create Script.../New X Node" (backed by `ScriptTemplates/*.cs.txt`) to scaffold from the right base class.

## Editor (GraphView)

- `Scripts/Editor/BehaviourTreeEditor.cs` — the `EditorWindow` (menu: `Tools/NuoYan/BehaviourTreeEditor ...`); auto-opens when a `BehaviourTree` asset is selected (`OnOpenAsset`). Loads its UI from UXML/USS referenced by `BehaviourTreeSettings`.
- `BehaviourTreeView.cs` — the `GraphView` subclass: builds `NodeView`s and edges from `tree.nodes`, applies graph edits back to the tree (`OnGraphViewChanged`), the right-click contextual menu (node creation + script creation + copy/paste/clone), Ctrl+C/V/X/A shortcuts, and clipboard that can paste across trees.
- `NodeView.cs` — visual wrapper over a node; supports subtree collapse (collapsed node drags move descendants) and drives the running/failure/success CSS classes in play mode.
- `InspectorView.cs` — shows the node's `description` HelpBox then its `Editor` (custom editor if one exists).
- `BehaviourTreeSettings.cs` + `Assets/UnityBehaviourTree/BehaviourTreeSettings.asset` — single ScriptableObject holding UXML/USS/template references and `newNodeBasePath`; exposes a Project Settings provider labeled "BehaviourTree".
- `BTNodeCleaner.cs` — menu `Tools/NuoYan/清理无效节点`; deletes broken/null node references across all tree assets (useful after deleted scripts leave orphans).

The editor is built on `UnityEditor.Experimental.GraphView` (not `com.unity.modules.ui`/UI Toolkit's stable GraphView), so keep using that namespace for any new GraphView code.

## Gotchas

- **No asmdefs and editor code is not wrapped in `#if UNITY_EDITOR`.** Everything compiles into the single default `Assembly-CSharp`, so this package only compiles while running in the Unity Editor (it would fail a player build). Only `BehaviourTreeSettings.cs` guards with `#if UNITY_EDITOR`. Follow the existing pattern; don't add asmdefs.
- `Scripts/Runtime/NodePort.cs` depends on `UnityEditor.Experimental.GraphView` despite living in the "Runtime" folder — it's editor-only in practice.
- Node `state`/`started` are serialized on the ScriptableObject. Stale success/failure state can leak between edits and runs; runtime clones isolate the asset from these mutations.
- Tree asset files store nodes as embedded sub-assets (`AssetDatabase.AddObjectToAsset`); deleting a node script leaves a broken reference that `BTNodeCleaner` exists to clean up.
