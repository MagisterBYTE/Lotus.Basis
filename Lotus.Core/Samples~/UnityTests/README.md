# Lotus.Core Unity Tests

Play-mode and Editor smoke tests for `com.lotus.core` (`Source/Unity` + `Editor`).

## Setup

1. Open a URP project in Unity **7+** with the `com.lotus.core` package.
2. Import the sample: **Package Manager → Lotus Core → Samples → Unity Tests → Import**.
3. Menu: **Lotus → Core Tests → Build All Scenes** (creates **missing** scenes only — existing `.unity` files are never overwritten).
4. Project Settings → Player → **Active Input Handling = Input System Package** (не Both / не Old). Builder тоже выставляет это.
5. Open a scene under `Scenes/` of the imported sample and press Play.

## Scenes

| Scene | Covers |
|-------|--------|
| `00_SystemHub` | `LotusSystemDispatcher`, FPS/Info IMGUI, console bridge |
| `01_Camera` | Free / Editor / SmoothFollow / FixedFollow / Trackball / MouseEllipseOrbit |
| `02_Tween` | Tween MBs + `LotusTweenDispatcher` + Curve/Sprite storages |
| `03_Localization` | `LotusLocalizationDispatcher` + sample EN/RU TextAssets |
| `04_Serialization` | `LotusSerializationComponent` hierarchy (save pipeline incomplete upstream) |
| `05_InputConsole` | `XInputDispatcher` pointers + `XConsoleDispatcher` command |
| `06_GameObjectComponents` | `XGameObjectDispatcher` / `XComponentDispatcher` + extensions |
| `07_ResourcesHelpers` | `XResourcesDispatcher` + color/texture helpers |
| `08_ExtensionsMath` | Vector/Color/Rect extensions + helpers |
| `09_InspectorAttrs` | Lotus Inspector attributes / drawers (Editor focus) |
| `10_ReorderableList` | Editor `CReorderableList` via `[LotusReorderable]` (Inspector, not Play) |
| `11_TreeViewControl` | Editor `CTreeViewControl` (Inspector + window **Lotus → Core Tests → TreeView Control**) |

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
- Lotus → Core → Serialization → Service
- Lotus → Core → BaseUtility → System Parameters / Viewer Editor Styles / Generate Code

## Legacy notes

- Cameras and harnesses use `XInputDispatcher` (Unity Input System). No `UnityEngine.Input` / `XUnityInput`.
- Runtime IMGUI (`OnGUI` console text field) may not receive keyboard events when handling is Input System only — FPS overlay still draws.
- WWW resource load modes and Yandex translator are obsolete — not covered.
- Full Unity serialization dispatcher registration is commented out in Lotus.Core.
