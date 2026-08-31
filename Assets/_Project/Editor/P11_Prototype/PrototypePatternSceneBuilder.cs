using Fotbiler.UnityDesignPatterns.PrototypePattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class PrototypePatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P11_Prototype";

        private const string ScenePath =
            SceneFolder + "/PrototypeDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P11_Prototype";

        private const string DataFolder =
            "Assets/_Project/Demos/Data/P11_Prototype";

        private const string SwiftAssetPath =
            DataFolder + "/DA_SwiftScout.asset";

        private const string BulwarkAssetPath =
            DataFolder + "/DA_BulwarkGuardian.asset";

        [MenuItem("Unity Design Patterns/Build Demos/11 - Prototype")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);
            EnsureFolder(DataFolder);

            DronePrototypeAsset swiftAsset =
                GetOrCreatePrototypeAsset(
                    SwiftAssetPath,
                    "Swift Scout",
                    PrototypeFrameStyle.Capsule,
                    0.82f,
                    70,
                    new[]
                    {
                        new PrototypeModuleConfiguration("Pulse Drive", 18),
                        new PrototypeModuleConfiguration("Recon Lens", 12)
                    });

            DronePrototypeAsset bulwarkAsset =
                GetOrCreatePrototypeAsset(
                    BulwarkAssetPath,
                    "Bulwark Guardian",
                    PrototypeFrameStyle.Cube,
                    1.12f,
                    160,
                    new[]
                    {
                        new PrototypeModuleConfiguration("Barrier Core", 28),
                        new PrototypeModuleConfiguration("Anchor Plating", 22)
                    });

            Material floorMaterial =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Prototype_Floor.mat",
                    new Color(0.055f, 0.07f, 0.09f));

            Material platformMaterial =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Prototype_Platform.mat",
                    new Color(0.2f, 0.25f, 0.31f));

            Material swiftMaterial =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Prototype_Swift.mat",
                    new Color(0.16f, 0.76f, 0.96f));

            Material bulwarkMaterial =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Prototype_Bulwark.mat",
                    new Color(0.96f, 0.48f, 0.18f));

            Material moduleMaterial =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Prototype_Module.mat",
                    new Color(0.68f, 0.34f, 0.94f));

            Scene scene =
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);

            CreateCamera();
            CreateLighting();
            CreateFloor(floorMaterial);

            CreateSourceDisplay(
                swiftAsset.CreateRuntimePrototype(),
                new Vector3(-5f, 1f, 3.7f),
                swiftMaterial,
                platformMaterial,
                "SOURCE A");

            CreateSourceDisplay(
                bulwarkAsset.CreateRuntimePrototype(),
                new Vector3(5f, 1f, 3.7f),
                bulwarkMaterial,
                platformMaterial,
                "SOURCE B");

            var originObject =
                new GameObject("Clone Grid Origin");

            originObject.transform.position =
                new Vector3(0f, 1f, -2.2f);

            var labObject =
                new GameObject("Prototype Clone Lab");

            PrototypeCloneLab lab =
                labObject.AddComponent<PrototypeCloneLab>();

            lab.Configure(
                swiftAsset,
                bulwarkAsset,
                originObject.transform,
                swiftMaterial,
                bulwarkMaterial,
                moduleMaterial,
                8);

            CreateControls(lab);
            CreateHud(lab);
            CreateInstructionBoard(platformMaterial);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(PrototypePatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            AssetDatabase.SaveAssets();
            Selection.activeGameObject = labObject;

            Debug.Log(
                $"[{nameof(PrototypePatternSceneBuilder)}] Prototype demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position =
                new Vector3(0f, 9.2f, -15.8f);
            cameraObject.transform.rotation =
                Quaternion.Euler(27f, 0f, 0f);
            camera.fieldOfView = 52f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.012f, 0.02f, 0.032f);
        }

        private static void CreateLighting()
        {
            var lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation =
                Quaternion.Euler(48f, -28f, 0f);

            var accentObject = new GameObject("Prototype Accent Light");
            Light accent = accentObject.AddComponent<Light>();
            accent.type = LightType.Point;
            accent.range = 18f;
            accent.intensity = 5f;
            accent.color = new Color(0.28f, 0.66f, 1f);
            accentObject.transform.position =
                new Vector3(0f, 6f, 0f);
        }

        private static void CreateFloor(Material material)
        {
            GameObject floor =
                GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Clone Lab Floor";
            floor.transform.position = new Vector3(0f, -0.35f, 1f);
            floor.transform.localScale = new Vector3(13f, 0.5f, 11f);
            ApplyMaterial(floor, material);
        }

        private static void CreateSourceDisplay(
            CombatDronePrototype prototype,
            Vector3 position,
            Material bodyMaterial,
            Material platformMaterial,
            string sourceLabel)
        {
            GameObject platform =
                GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            platform.name = $"{sourceLabel} Platform";
            platform.transform.position = position + Vector3.down * 0.7f;
            platform.transform.localScale = new Vector3(2f, 0.25f, 2f);
            ApplyMaterial(platform, platformMaterial);

            GameObject body =
                GameObject.CreatePrimitive(ToPrimitiveType(prototype.FrameStyle));
            body.name = $"{prototype.ModelName} Prototype";
            body.transform.position = position;
            body.transform.localScale =
                Vector3.one * prototype.VisualScale;
            ApplyMaterial(body, bodyMaterial);

            CreateWorldLabel(
                $"{sourceLabel}\n{prototype.ModelName}\n" +
                $"{prototype.Modules[0].DisplayName}: {prototype.Modules[0].Power}",
                position + Vector3.up * 2f,
                new Color(0.88f, 0.94f, 1f),
                0.13f);
        }

        private static void CreateInstructionBoard(Material material)
        {
            GameObject board =
                GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Prototype Explanation Board";
            board.transform.position = new Vector3(0f, 2.8f, 6.3f);
            board.transform.localScale = new Vector3(6.8f, 1.7f, 0.18f);
            ApplyMaterial(board, material);

            CreateWorldLabel(
                "PROTOTYPE CLONE LAB\n" +
                "Clone configured objects, then mutate a clone independently\n" +
                "1 Swift  |  2 Bulwark  |  U Upgrade latest  |  C Clear",
                board.transform.position + new Vector3(0f, 0f, -0.14f),
                Color.white,
                0.11f);
        }

        private static void CreateControls(PrototypeCloneLab lab)
        {
            var controlsObject = new GameObject("Prototype Demo Controls");
            PrototypeDemoControls controls =
                controlsObject.AddComponent<PrototypeDemoControls>();
            controls.Configure(lab);
        }

        private static void CreateHud(PrototypeCloneLab lab)
        {
            var hudObject = new GameObject("Prototype Demo HUD");
            PrototypeDemoHud hud =
                hudObject.AddComponent<PrototypeDemoHud>();
            hud.Configure(lab);
        }

        private static void CreateWorldLabel(
            string text,
            Vector3 position,
            Color color,
            float characterSize)
        {
            var labelObject = new GameObject("World Label");
            labelObject.transform.position = position;
            labelObject.transform.rotation = Quaternion.identity;

            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = text;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 44;
            label.characterSize = characterSize;
            label.color = color;
        }

        private static DronePrototypeAsset GetOrCreatePrototypeAsset(
            string path,
            string modelName,
            PrototypeFrameStyle frameStyle,
            float scale,
            int integrity,
            PrototypeModuleConfiguration[] modules)
        {
            DronePrototypeAsset asset =
                AssetDatabase.LoadAssetAtPath<DronePrototypeAsset>(path);

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<DronePrototypeAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Configure(
                modelName,
                frameStyle,
                scale,
                integrity,
                modules);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static Material GetOrCreateMaterial(
            string path,
            Color color)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                Shader shader = Shader.Find("Standard");

                if (shader == null)
                {
                    throw new System.InvalidOperationException(
                        "The built-in Standard shader is required.");
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static PrimitiveType ToPrimitiveType(
            PrototypeFrameStyle frameStyle)
        {
            switch (frameStyle)
            {
                case PrototypeFrameStyle.Capsule:
                    return PrimitiveType.Capsule;
                case PrototypeFrameStyle.Cube:
                    return PrimitiveType.Cube;
                case PrototypeFrameStyle.Sphere:
                    return PrimitiveType.Sphere;
                default:
                    throw new System.ArgumentOutOfRangeException(
                        nameof(frameStyle),
                        frameStyle,
                        "Unsupported prototype frame style.");
            }
        }

        private static void ApplyMaterial(
            GameObject target,
            Material material)
        {
            Renderer renderer = target.GetComponent<Renderer>();

            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static void EnsureFolder(string folderPath)
        {
            string[] segments = folderPath.Split('/');
            string current = segments[0];

            for (int i = 1; i < segments.Length; i++)
            {
                string next = current + "/" + segments[i];

                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[i]);
                }

                current = next;
            }
        }
    }
}
