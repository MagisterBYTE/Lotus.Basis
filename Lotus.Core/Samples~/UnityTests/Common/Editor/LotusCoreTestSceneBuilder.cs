#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lotus.Core.UnityTests.Editor
{
    /// <summary>
    /// Builds play-mode smoke-test scenes for Lotus.Core Unity APIs.
    /// Menu: Lotus → Core Tests → Build All Scenes
    /// </summary>
    public static class LotusCoreTestSceneBuilder
    {
        internal static string Root
        {
            get
            {
                if (_root == null)
                {
                    var assemblyName = typeof(LotusCoreTestHud).Assembly.GetName().Name;
                    foreach (var guid in AssetDatabase.FindAssets(assemblyName + " t:AssemblyDefinitionAsset"))
                    {
                        var asmdefPath = AssetDatabase.GUIDToAssetPath(guid);
                        if (Path.GetFileNameWithoutExtension(asmdefPath) == assemblyName)
                        {
                            // <Root>/Lotus.Core.UnityTests.asmdef
                            _root = Path.GetDirectoryName(asmdefPath).Replace('\\', '/');
                            break;
                        }
                    }

                    if (_root == null)
                    {
                        throw new FileNotFoundException(assemblyName + ".asmdef was not found.");
                    }
                }

                return _root;
            }
        }

        private static string _root;

        private static string ResourcesDataDir => TopicDir("Common", "Resources/Data");
        private static string ResourcesSamplesDir => TopicDir("Common", "Resources/Samples");
        private static string LocalizationDir => TopicDir("Localization", "Resources/Localization");
        private static string TweenAssetsDir => TopicDir("Tween", "Assets");
        private static string ContainerAssetsDir => TopicDir("ContainerComponent", "Assets");
        private static string AssetsDir => Root + "/Assets";

        private static string TopicDir(string topic, string kind) => $"{Root}/{topic}/{kind}";

        private static int _createdCount;
        private static int _skippedCount;

        [MenuItem("Lotus/Core Tests/Build All Scenes", false, 10)]
        public static void BuildAllScenes()
        {
            EnsureFolders();
            EnsureActiveInputSystemOnly();

            _createdCount = 0;
            _skippedCount = 0;

            var settings = EnsureSystemSettings();
            var curveStorage = EnsureCurveStorage();
            var spriteStorage = EnsureSpriteStorage();
            EnsureSampleResources();

            var scenePaths = new List<string>
            {
                BuildSystemHub(),
                BuildCamera(),
                BuildTween(curveStorage, spriteStorage),
                BuildLocalization(),
                BuildSerialization(),
                BuildInputConsole(),
                BuildGameObjectComponents(),
                BuildResourcesHelpers(),
                BuildExtensionsMath(),
                BuildInspectorAttrs(),
                BuildContainerComponent(),
                BuildReorderableList(),
                BuildTreeViewControl()
            };

            MergeBuildSettings(scenePaths);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var summary = $"Created {_createdCount}, skipped existing {_skippedCount} (existing scenes are never overwritten).";
            Debug.Log($"[Lotus.Core.UnityTests] {summary} SystemSettings={settings.name}");
            EditorUtility.DisplayDialog(
                "Lotus.Core Tests",
                $"{summary}\nOpen a scene in {Root}/<Topic>/Scenes and press Play.\nActive Input Handling set to Input System Package.",
                "OK");
        }

        [MenuItem("Lotus/Core Tests/Open Tests Folder", false, 11)]
        public static void OpenTestsFolder()
        {
            var obj = AssetDatabase.LoadAssetAtPath<Object>(Root);
            Selection.activeObject = obj;
            EditorGUIUtility.PingObject(obj);
        }

        private static void EnsureFolders()
        {
            EnsureFolder(ResourcesDataDir);
            EnsureFolder(ResourcesSamplesDir);
            EnsureFolder(TweenAssetsDir);
            EnsureFolder(ContainerAssetsDir);
            EnsureFolder(AssetsDir);
        }

        private static void EnsureFolder(string dir)
        {
            if (AssetDatabase.IsValidFolder(dir))
            {
                return;
            }

            Directory.CreateDirectory(dir.Replace('/', Path.DirectorySeparatorChar));
            AssetDatabase.Refresh();
        }

        private static void EnsureActiveInputSystemOnly()
        {
            // 0=Input Manager, 1=Input System Package, 2=Both
            try
            {
                var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (assets == null || assets.Length == 0)
                {
                    return;
                }

                var so = new SerializedObject(assets[0]);
                var prop = so.FindProperty("activeInputHandler");
                if (prop != null && prop.intValue != 1)
                {
                    prop.intValue = 1;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    Debug.Log("[Lotus.Core.UnityTests] Active Input Handling set to Input System Package.");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[Lotus.Core.UnityTests] Could not set Active Input Handling: {ex.Message}");
            }
        }

        private static LotusSystemSettingsService EnsureSystemSettings()
        {
            var path = ResourcesDataDir + "/SystemSettingsService.asset";
            var existing = AssetDatabase.LoadAssetAtPath<LotusSystemSettingsService>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<LotusSystemSettingsService>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static LotusTweenCurveStorage EnsureCurveStorage()
        {
            var path = TweenAssetsDir + "/TweenCurveStorage.asset";
            var existing = AssetDatabase.LoadAssetAtPath<LotusTweenCurveStorage>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<LotusTweenCurveStorage>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static LotusTweenSpriteStorage EnsureSpriteStorage()
        {
            var path = TweenAssetsDir + "/TweenSpriteStorage.asset";
            var existing = AssetDatabase.LoadAssetAtPath<LotusTweenSpriteStorage>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<LotusTweenSpriteStorage>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureSampleResources()
        {
            var texPath = ResourcesSamplesDir + "/LotusSampleTexture.png";
            if (!File.Exists(texPath.Replace('/', Path.DirectorySeparatorChar)))
            {
                var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                var pixels = new Color32[32 * 32];
                for (var i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = new Color32(51, 102, 255, 255);
                }

                tex.SetPixels32(pixels);
                tex.Apply();
                File.WriteAllBytes(texPath.Replace('/', Path.DirectorySeparatorChar), tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(texPath);
            }

            var matPath = ResourcesSamplesDir + "/LotusSampleMaterial.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(matPath) == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                var mat = new Material(shader) { name = "LotusSampleMaterial", color = Color.cyan };
                AssetDatabase.CreateAsset(mat, matPath);
            }
        }

        private static string BuildSystemHub()
        {
            if (TrySkipExisting("00_SystemHub", out var existing))
            {
                return existing;
            }

            var scene = NewScene("00_SystemHub");
            AddDefaultEnvironment();

            var system = new GameObject("System");
            var dispatcher = system.AddComponent<LotusSystemDispatcher>();
            dispatcher.IsMainInstance = true;
            dispatcher.UseIMGUI = true;
            dispatcher.IsFpsShow = true;
            dispatcher.ConsoleVisible = true;

            system.AddComponent<SystemHubTestHarness>();
            return SaveScene(scene, "00_SystemHub");
        }

        private static string BuildCamera()
        {
            if (TrySkipExisting("01_Camera", out var existing))
            {
                return existing;
            }

            var scene = NewScene("01_Camera");
            AddDefaultEnvironment(includeMainCamera: false);

            var target = GameObject.CreatePrimitive(PrimitiveType.Cube);
            target.name = "CameraTarget";
            target.transform.position = Vector3.zero;

            var roots = new GameObject[6];
            roots[0] = CreateCameraRoot("Cam_Free", new Vector3(0, 2, -6), go => go.AddComponent<LotusCameraFree>());
            roots[1] = CreateCameraRoot("Cam_Editor", new Vector3(0, 2, -6), go => go.AddComponent<LotusCameraEditor>());

            roots[2] = CreateCameraRoot("Cam_SmoothFollow", new Vector3(0, 3, -8), go =>
            {
                var c = go.AddComponent<LotusCameraSmoothFollow>();
                c.Target = target.transform;
            });
            roots[3] = CreateCameraRoot("Cam_FixedFollow", new Vector3(0, 3, -8), go =>
            {
                var c = go.AddComponent<LotusCameraFixedFollow>();
                c.Target = target.transform;
                c.Distance = new Vector3(0, 2, -6);
            });
            roots[4] = CreateCameraRoot("Cam_Trackball", new Vector3(0, 2, -6), go =>
            {
                var c = go.AddComponent<LotusCameraTrackball>();
                c.Target = target.transform;
            });
            roots[5] = CreateCameraRoot("Cam_MouseEllipseOrbit", new Vector3(0, 2, -6), go =>
            {
                var c = go.AddComponent<LotusCameraMouseEllipseOrbit>();
                c.Target = target.transform;
            });

            var harnessGo = new GameObject("CameraHarness");
            var harness = harnessGo.AddComponent<CameraTestHarness>();
            var so = new SerializedObject(harness);
            so.FindProperty("_cameraRoots").arraySize = roots.Length;
            for (var i = 0; i < roots.Length; i++)
            {
                so.FindProperty("_cameraRoots").GetArrayElementAtIndex(i).objectReferenceValue = roots[i];
            }

            so.FindProperty("_activeIndex").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();

            for (var i = 0; i < roots.Length; i++)
            {
                roots[i].SetActive(i == 0);
            }

            return SaveScene(scene, "01_Camera");
        }

        private static string BuildTween(LotusTweenCurveStorage curves, LotusTweenSpriteStorage sprites)
        {
            if (TrySkipExisting("02_Tween", out var existing))
            {
                return existing;
            }

            var scene = NewScene("02_Tween");
            AddDefaultEnvironment();

            var tweenGo = new GameObject("TweenDispatcher");
            var tweenDispatcher = tweenGo.AddComponent<LotusTweenDispatcher>();
            tweenDispatcher.IsMainInstance = true;
            var tweenSo = new SerializedObject(tweenDispatcher);
            tweenSo.FindProperty("_curveStorage").objectReferenceValue = curves;
            tweenSo.FindProperty("_spriteStorage").objectReferenceValue = sprites;
            tweenSo.ApplyModifiedPropertiesWithoutUndo();

            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "TweenCube";
            cube.transform.position = new Vector3(0, 1, 0);
            var vec = cube.AddComponent<LotusTweenVector3D>();
            var color = cube.AddComponent<LotusTweenColor>();
            var single = cube.AddComponent<LotusTweenSingle>();

            var spriteGo = new GameObject("TweenSprite");
            spriteGo.transform.position = new Vector3(2, 1, 0);
            var sr = spriteGo.AddComponent<SpriteRenderer>();
            sr.sprite = CreateFallbackSprite();
            var spriteTween = spriteGo.AddComponent<LotusTweenSpriteRender>();

            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            var imageGo = new GameObject("TweenImage", typeof(RectTransform));
            imageGo.transform.SetParent(canvasGo.transform, false);
            var image = imageGo.AddComponent<Image>();
            image.sprite = sr.sprite;
            imageGo.AddComponent<LotusTweenSpriteImage>();

            var harnessGo = new GameObject("TweenHarness");
            var harness = harnessGo.AddComponent<TweenTestHarness>();
            var hSo = new SerializedObject(harness);
            hSo.FindProperty("_vector3D").objectReferenceValue = vec;
            hSo.FindProperty("_color").objectReferenceValue = color;
            hSo.FindProperty("_single").objectReferenceValue = single;
            hSo.FindProperty("_spriteRender").objectReferenceValue = spriteTween;
            hSo.ApplyModifiedPropertiesWithoutUndo();

            return SaveScene(scene, "02_Tween");
        }

        private static string BuildLocalization()
        {
            if (TrySkipExisting("03_Localization", out var existing))
            {
                return existing;
            }

            var scene = NewScene("03_Localization");
            AddDefaultEnvironment();

            var en = AssetDatabase.LoadAssetAtPath<TextAsset>(LocalizationDir + "/en.txt");
            var ru = AssetDatabase.LoadAssetAtPath<TextAsset>(LocalizationDir + "/ru.txt");

            var go = new GameObject("Localization");
            var dispatcher = go.AddComponent<LotusLocalizationDispatcher>();
            dispatcher.IsMainInstance = true;

            var so = new SerializedObject(dispatcher);
            var languages = so.FindProperty("_languages");
            languages.arraySize = 2;
            SetLanguageElement(languages.GetArrayElementAtIndex(0), "English", "en", en);
            SetLanguageElement(languages.GetArrayElementAtIndex(1), "Russian", "ru", ru);
            var currentIndex = so.FindProperty("_currentIndexLanguage");
            if (currentIndex != null)
            {
                currentIndex.intValue = 0;
            }

            so.ApplyModifiedPropertiesWithoutUndo();

            // AddComponent/Reset may create an empty list before FileData is assigned; clear and reload.
            SetPrivateField(dispatcher, "_localizeListDefault", null);
            SetPrivateField(dispatcher, "_localizeDictionaryDefault", null);
            dispatcher.Reset();

            go.AddComponent<LocalizationTestHarness>();
            return SaveScene(scene, "03_Localization");
        }

        private static void SetLanguageElement(SerializedProperty element, string name, string abbr, TextAsset file)
        {
            element.FindPropertyRelative("_name").stringValue = name;
            element.FindPropertyRelative("_abbreviation").stringValue = abbr;
            element.FindPropertyRelative("_fileData").objectReferenceValue = file;
        }

        private static string BuildSerialization()
        {
            if (TrySkipExisting("04_Serialization", out var existing))
            {
                return existing;
            }

            var scene = NewScene("04_Serialization");
            AddDefaultEnvironment();

            var root = new GameObject("SerialRoot");
            var rootSerial = root.AddComponent<LotusSerializationComponent>();
            rootSerial.IDKeySerial = 100;
            rootSerial.SerializationVolume = TSerializationVolume.Transform | TSerializationVolume.Renderer;
            rootSerial.IsSerializableChild = true;

            var childA = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            childA.name = "SerialChild_A";
            childA.transform.SetParent(root.transform);
            childA.transform.localPosition = new Vector3(-1.5f, 1f, 0);
            var serialA = childA.AddComponent<LotusSerializationComponent>();
            serialA.IDKeySerial = 101;
            serialA.SerializationVolume = TSerializationVolume.Transform;

            var childB = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            childB.name = "SerialChild_B";
            childB.transform.SetParent(root.transform);
            childB.transform.localPosition = new Vector3(1.5f, 1f, 0);
            var serialB = childB.AddComponent<LotusSerializationComponent>();
            serialB.IDKeySerial = 102;
            serialB.IsSerializablePrefab = true;
            serialB.SerializationVolume = TSerializationVolume.Transform | TSerializationVolume.Renderer;

            new GameObject("SerializationHarness").AddComponent<SerializationTestHarness>();
            return SaveScene(scene, "04_Serialization");
        }

        private static string BuildInputConsole()
        {
            if (TrySkipExisting("05_InputConsole", out var existing))
            {
                return existing;
            }

            var scene = NewScene("05_InputConsole");
            AddDefaultEnvironment();

            var system = new GameObject("System");
            var dispatcher = system.AddComponent<LotusSystemDispatcher>();
            dispatcher.IsMainInstance = true;
            dispatcher.UseIMGUI = true;
            dispatcher.ConsoleVisible = true;
            dispatcher.IsFpsShow = true;

            system.AddComponent<InputConsoleTestHarness>();
            return SaveScene(scene, "05_InputConsole");
        }

        private static string BuildGameObjectComponents()
        {
            if (TrySkipExisting("06_GameObjectComponents", out var existing))
            {
                return existing;
            }

            var scene = NewScene("06_GameObjectComponents");
            AddDefaultEnvironment();

            var named = GameObject.CreatePrimitive(PrimitiveType.Cube);
            named.name = "Lotus_Test_Named";
            named.tag = "Player";
            named.transform.position = new Vector3(0, 1, 0);

            var child = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            child.name = "Lotus_Test_Child";
            child.transform.SetParent(named.transform);
            child.transform.localPosition = Vector3.up;

            new GameObject("GOComponentsHarness").AddComponent<GameObjectComponentsTestHarness>();
            return SaveScene(scene, "06_GameObjectComponents");
        }

        private static string BuildResourcesHelpers()
        {
            if (TrySkipExisting("07_ResourcesHelpers", out var existing))
            {
                return existing;
            }

            var scene = NewScene("07_ResourcesHelpers");
            AddDefaultEnvironment();
            new GameObject("ResourcesHarness").AddComponent<ResourcesHelpersTestHarness>();
            return SaveScene(scene, "07_ResourcesHelpers");
        }

        private static string BuildExtensionsMath()
        {
            if (TrySkipExisting("08_ExtensionsMath", out var existing))
            {
                return existing;
            }

            var scene = NewScene("08_ExtensionsMath");
            AddDefaultEnvironment();
            new GameObject("ExtensionsHarness").AddComponent<ExtensionsMathTestHarness>();
            return SaveScene(scene, "08_ExtensionsMath");
        }

        private static string BuildInspectorAttrs()
        {
            const string fileName = "InspectorAttrs";
            if (TrySkipExisting(fileName, out var existing))
            {
                return existing;
            }

            var scene = NewScene("InspectorAttrs");
            AddDefaultEnvironment();
            var go = new GameObject("InspectorAttrsDemo");
            go.AddComponent<InspectorAttrsDemo>();
            return SaveScene(scene, fileName);
        }

        private static string BuildContainerComponent()
        {
            const string fileName = "ContainerComponent";
            if (TrySkipExisting(fileName, out var existing))
            {
                return existing;
            }

            var prefab = EnsureContainerItemPrefab();
            var scene = NewScene("ContainerComponent");

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.13f, 0.16f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            var root = new GameObject("ContainerComponentDemo");
            var demo = root.AddComponent<ContainerComponentDemo>();

            var manualRoot = CreateContainerColumn(root.transform, "ManualContainer", "Manual: ContainerComponent<TItem>", -6f);
            var boundRoot = CreateContainerColumn(root.transform, "BoundContainer", "Data-bound: ItemsSource", 0f);
            var detachedRoot = CreateContainerColumn(root.transform, "Detached", "Detached (RemoveItem)", 6f);

            demo.Manual.Parent = manualRoot;
            demo.Manual.ItemPrefab = prefab;
            demo.Bound.Parent = boundRoot;
            demo.Bound.ItemPrefab = (RectTransform)prefab.transform;

            demo.DetachedRoot = detachedRoot;

            for (var i = 0; i < 4; i++)
            {
                demo.AddManualItem();
                demo.AddBoundItem();
            }

            demo.DetachManualItem();
            EditorUtility.SetDirty(demo);
            return SaveScene(scene, fileName);
        }

        private static Transform CreateContainerColumn(Transform parent, string name, string title, float x)
        {
            var header = CreateText(parent, name + "Header", title, 0.07f);
            header.transform.localPosition = new Vector3(x, 5.2f, 0f);

            var column = new GameObject(name).transform;
            column.SetParent(parent, false);
            column.localPosition = new Vector3(x, 4.2f, 0f);
            return column;
        }

        private static TextMesh CreateText(Transform parent, string name, string text, float characterSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var mesh = go.AddComponent<TextMesh>();
            mesh.font = font;
            mesh.text = text;
            mesh.fontSize = 48;
            mesh.characterSize = characterSize;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = Color.white;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = font.material;
            renderer.sortingOrder = 1;
            return mesh;
        }

        private static ContainerComponentDemoItem EnsureContainerItemPrefab()
        {
            var path = ContainerAssetsDir + "/ContainerComponentDemoItem.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<ContainerComponentDemoItem>(path);
            if (existing != null)
            {
                return existing;
            }

            var spritePath = ContainerAssetsDir + "/ContainerItemSprite.png";
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var pixels = new Color32[16];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(spritePath.Replace('/', Path.DirectorySeparatorChar), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(spritePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(spritePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 4f;
            importer.SaveAndReimport();

            var root = new GameObject("ContainerComponentDemoItem", typeof(RectTransform));
            var item = root.AddComponent<ContainerComponentDemoItem>();

            var background = new GameObject("Background").AddComponent<SpriteRenderer>();
            background.transform.SetParent(root.transform, false);
            background.transform.localScale = new Vector3(5f, 0.75f, 1f);
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);

            var label = CreateText(root.transform, "Label", "Item", 0.065f);
            label.transform.localPosition = new Vector3(0f, 0f, -0.1f);

            var so = new SerializedObject(item);
            so.FindProperty("_background").objectReferenceValue = background;
            so.FindProperty("_label").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab.GetComponent<ContainerComponentDemoItem>();
        }

        private static string BuildReorderableList()
        {
            if (TrySkipExisting("10_ReorderableList", out var existing))
            {
                return existing;
            }

            var scene = NewScene("10_ReorderableList");
            AddDefaultEnvironment();
            var go = new GameObject("ReorderableListDemo");
            go.AddComponent<ReorderableListDemo>();
            return SaveScene(scene, "10_ReorderableList");
        }

        private static string BuildTreeViewControl()
        {
            if (TrySkipExisting("11_TreeViewControl", out var existing))
            {
                return existing;
            }

            var scene = NewScene("11_TreeViewControl");
            AddDefaultEnvironment();
            var go = new GameObject("TreeViewControlDemo");
            go.AddComponent<TreeViewControlDemo>();
            return SaveScene(scene, "11_TreeViewControl");
        }

        private static Scene NewScene(string name)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = name;
            return scene;
        }

        private static string ScenePath(string fileName)
        {
            // "01_Camera" -> Camera/Scenes/01_Camera.unity
            var topic = fileName.Substring(fileName.IndexOf('_') + 1);
            return $"{TopicDir(topic, "Scenes")}/{fileName}.unity";
        }

        private static bool TrySkipExisting(string fileName, out string path)
        {
            path = ScenePath(fileName);
            var osPath = path.Replace('/', Path.DirectorySeparatorChar);
            if (File.Exists(osPath) || AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
            {
                _skippedCount++;
                Debug.Log($"[Lotus.Core.UnityTests] Skip existing scene: {path}");
                return true;
            }

            return false;
        }

        private static string SaveScene(Scene scene, string fileName)
        {
            var path = ScenePath(fileName);
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            EditorSceneManager.SaveScene(scene, path);
            _createdCount++;
            return path;
        }

        private static void AddDefaultEnvironment(bool includeMainCamera = true)
        {
            if (includeMainCamera)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                var cam = camGo.AddComponent<Camera>();
                cam.transform.position = new Vector3(0, 2, -8);
                cam.transform.LookAt(Vector3.zero);
                camGo.AddComponent<AudioListener>();
            }

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
        }

        private static GameObject CreateCameraRoot(string name, Vector3 position, System.Action<GameObject> addBehaviour)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.AddComponent<Camera>();
            go.tag = "Untagged";
            addBehaviour(go);
            return go;
        }

        private static Sprite CreateFallbackSprite()
        {
            var path = ResourcesSamplesDir + "/LotusSampleSprite.png";
            if (!File.Exists(path.Replace('/', Path.DirectorySeparatorChar)))
            {
                var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
                var pixels = new Color32[16 * 16];
                for (var i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Color.yellow;
                }

                tex.SetPixels32(pixels);
                tex.Apply();
                File.WriteAllBytes(path.Replace('/', Path.DirectorySeparatorChar), tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path);
            }

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void MergeBuildSettings(List<string> paths)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var path in paths)
            {
                if (list.Exists(scene => scene.path == path))
                {
                    continue;
                }

                list.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = list.ToArray();
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (field != null)
            {
                field.SetValue(target, value);
            }
        }
    }
}
#endif
