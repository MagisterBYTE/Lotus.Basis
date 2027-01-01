# Lotus.Core Unity Tests

Play-mode and Editor smoke tests for `com.lotus.core` (`Source/Unity` + `Editor`).

## Setup

1. Open a URP project in Unity **7+** with the `com.lotus.core` package.
2. Import the sample: **Package Manager → Lotus Core → Samples → Unity Tests → Import**.
3. Menu: **Lotus → Core Tests → Build All Scenes** (creates **missing** scenes only — existing `.unity` files are never overwritten).
4. Project Settings → Player → **Active Input Handling = Input System Package** (не Both / не Old). Builder тоже выставляет это.
5. Open a scene under `<Topic>/Scenes/` of the imported sample and press Play.

## Layout

Each test topic has its own folder with the subfolders it needs: `Editor`, `Scenes`, `Scripts`, `Resources`, `Assets`.

- `Common/` holds shared scripts, the scene builder and shared resources.
- `Assets/` at the root is reserved for shared assets.
- A new `Editor` folder inside a topic needs a `.asmref` to `Lotus.Core.UnityTests.Editor`.

## Scenes

| Scene | Covers |
|-------|--------|
| `SystemHub/Scenes/00_SystemHub` | `LotusSystemDispatcher`, FPS/Info IMGUI, console bridge |
| `Camera/Scenes/01_Camera` | Free / Editor / SmoothFollow / FixedFollow / Trackball / MouseEllipseOrbit |
| `Tween/Scenes/02_Tween` | Tween MBs + `LotusTweenDispatcher` + Curve/Sprite storages |
| `Localization/Scenes/03_Localization` | `LotusLocalizationDispatcher` + sample EN/RU TextAssets |
| `Serialization/Scenes/04_Serialization` | `LotusSerializableEntity` hierarchy, system component flags and scene snapshot save/load |
| `InputConsole/Scenes/05_InputConsole` | `XInputDispatcher` pointers + `XConsoleDispatcher` command |
| `GameObjectComponents/Scenes/06_GameObjectComponents` | `XGameObjectDispatcher` / `XComponentDispatcher` + extensions |
| `ResourcesHelpers/Scenes/07_ResourcesHelpers` | `XResourcesDispatcher` + color/texture helpers |
| `ExtensionsMath/Scenes/08_ExtensionsMath` | Vector/Color/Rect extensions + helpers |
| `ReorderableList/Scenes/10_ReorderableList` | Editor `CReorderableList` via `[LotusReorderable]` (Inspector, not Play) |
| `TreeViewControl/Scenes/11_TreeViewControl` | Editor `CTreeViewControl` (Inspector + window **Lotus → Core Tests → TreeView Control**) |
| `InspectorAttrs/Scenes/InspectorAttrs` | Lotus Inspector attributes / drawers (Editor focus) |
| `ContainerComponent/Scenes/ContainerComponent` | `ContainerComponent<TItem>` and `ContainerRectTransform` with `ItemsSource` |
| `Message/Scenes/SceneConsole` | `XMessageDispatcher` with pooled messages between colliding bodies |

### ContainerComponent check (`ContainerComponent/Scenes/ContainerComponent`)

1. Open scene and select `ContainerComponentDemo` (works in Edit Mode and Play Mode).
2. Use the Inspector buttons for the manual container: add, insert, duplicate, move, sort, delete, detach and attach.
3. Reorder children of `ManualContainer` in Hierarchy and press **Take order from Hierarchy**.
4. Use the data-bound buttons: they change an `ObservableCollection`, and the container updates its items automatically.

### ReorderableList check (`10_ReorderableList`)

1. Open scene, select `ReorderableListDemo` (Play Mode not required).
2. In Inspector expand lists: strings / DemoEntry / ints.
3. Add / remove / drag-reorder items — Console should log callback events.
4. For entries list: verify element titles use `Name` (`TitleFieldName`).

### TreeView check (`11_TreeViewControl`)

1. Menu **Lotus → Core Tests → TreeView Control** (or select `TreeViewControlDemo` in the scene).
2. Objects tab: expand/collapse, click nodes, toggle checkboxes, Delete selected.
3. Filesystem tab: tree of `Assets/`, search by file/folder name.

## Editor windows checklist (manual)

- Lotus → Core → Create SystemDispatcher / System Settings Service
- Lotus → Core → Localization → Create Localization Dispatcher
- Lotus → Core → Tween → Create Tween Dispatcher
- Lotus → Core → Serialization → Scene Snapshot Window
- Lotus → Core → BaseUtility → System Parameters / Viewer Editor Styles / Generate Code

## Legacy notes

- Cameras and harnesses use `XInputDispatcher` (Unity Input System). No `UnityEngine.Input` / `XUnityInput`.
- Runtime IMGUI (`OnGUI` console text field) may not receive keyboard events when handling is Input System only — FPS overlay still draws.
- WWW resource load modes and Yandex translator are obsolete — not covered.
- Scene snapshots are saved and restored through `SceneSerializationRegistry` and `Lotus/Core/Serialization`.
- System Unity components are included only when the matching `SerializationVolume` flags are set on `LotusSerializableEntity`.
