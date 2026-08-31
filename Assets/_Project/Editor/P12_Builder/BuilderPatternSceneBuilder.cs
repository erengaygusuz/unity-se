using Fotbiler.UnityDesignPatterns.BuilderPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class BuilderPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P12_Builder";

        private const string ScenePath =
            SceneFolder + "/BuilderDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P12_Builder";

        [MenuItem("Unity Design Patterns/Build Demos/12 - Builder")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Material floor =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Builder_Floor.mat",
                    new Color(0.045f, 0.052f, 0.065f));

            Material chassis =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Builder_Chassis.mat",
                    new Color(0.28f, 0.7f, 0.94f));

            Material locomotion =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Builder_Locomotion.mat",
                    new Color(0.18f, 0.22f, 0.28f));

            Material tool =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Builder_Tool.mat",
                    new Color(0.96f, 0.54f, 0.22f));

            Material sensor =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Builder_Sensor.mat",
                    new Color(0.42f, 0.96f, 0.62f));

            Material conveyor =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_Builder_Conveyor.mat",
                    new Color(0.16f, 0.18f, 0.22f));

            Scene scene =
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);

            CreateCamera();
            CreateLights();
            CreateFloor(floor);
            CreateAssemblyCell(conveyor);

            var outputOrigin =
                new GameObject("Robot Output Origin");

            outputOrigin.transform.position =
                new Vector3(0f, 0f, 0.3f);

            RobotAssemblyWorkshop workshop =
                new GameObject("Robot Assembly Workshop")
                    .AddComponent<RobotAssemblyWorkshop>();

            workshop.Configure(
                outputOrigin.transform,
                chassis,
                locomotion,
                tool,
                sensor,
                6);

            CreatePartRack(
                new Vector3(-5.25f, 0f, 2.7f),
                chassis,
                locomotion,
                tool,
                sensor);

            CreateControls(workshop);
            CreateHud(workshop);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(BuilderPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            AssetDatabase.SaveAssets();
            Selection.activeGameObject = workshop.gameObject;

            Debug.Log(
                $"[{nameof(BuilderPatternSceneBuilder)}] Builder demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.tag = "MainCamera";

            cameraObject.transform.position =
                new Vector3(0f, 8.5f, -15.8f);

            cameraObject.transform.rotation =
                Quaternion.Euler(25f, 0f, 0f);

            camera.fieldOfView = 52f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.014f, 0.018f, 0.028f);
        }

        private static void CreateLights()
        {
            var directionalObject =
                new GameObject("Directional Light");

            Light directional =
                directionalObject.AddComponent<Light>();

            directional.type = LightType.Directional;
            directional.intensity = 1f;

            directionalObject.transform.rotation =
                Quaternion.Euler(50f, -30f, 0f);

            CreatePointLight(
                "Assembly Light",
                new Vector3(0f, 5.5f, 1f),
                new Color(0.32f, 0.72f, 1f),
                4f,
                11f);

            CreatePointLight(
                "Parts Rack Light",
                new Vector3(-5.2f, 4.2f, 2.7f),
                new Color(1f, 0.62f, 0.28f),
                2.6f,
                7f);

            RenderSettings.ambientLight =
                new Color(0.14f, 0.15f, 0.18f);
        }

        private static void CreatePointLight(
            string name,
            Vector3 position,
            Color color,
            float intensity,
            float range)
        {
            var lightObject = new GameObject(name);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            lightObject.transform.position = position;
        }

        private static void CreateFloor(Material material)
        {
            GameObject floor =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            floor.name = "Assembly Workshop Floor";
            floor.transform.position =
                new Vector3(0f, -0.38f, 1f);

            floor.transform.localScale =
                new Vector3(14.5f, 0.5f, 11f);

            ApplyMaterial(floor, material);
        }

        private static void CreateAssemblyCell(Material material)
        {
            GameObject platform =
                GameObject.CreatePrimitive(
                    PrimitiveType.Cylinder);

            platform.name = "Assembly Turntable";
            platform.transform.position =
                new Vector3(0f, -0.08f, 0.25f);

            platform.transform.localScale =
                new Vector3(3.1f, 0.18f, 3.1f);

            ApplyMaterial(platform, material);

            for (int i = 0; i < 3; i++)
            {
                GameObject rail =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Cube);

                rail.name = $"Output Rail {i + 1}";
                rail.transform.position =
                    new Vector3(
                        (i - 1) * 3.15f,
                        -0.12f,
                        3.2f);

                rail.transform.localScale =
                    new Vector3(2.15f, 0.12f, 4.6f);

                ApplyMaterial(rail, material);
            }

            CreateWorldLabel(
                "ROBOT ASSEMBLY",
                new Vector3(0f, 4.6f, 5.6f),
                new Color(0.68f, 0.86f, 1f),
                0.12f);
        }

        private static void CreatePartRack(
            Vector3 position,
            Material chassis,
            Material locomotion,
            Material tool,
            Material sensor)
        {
            var root = new GameObject("Parts Rack");
            root.transform.position = position;

            CreateWorldLabel(
                "PARTS",
                position + new Vector3(0f, 3.1f, 0f),
                new Color(1f, 0.72f, 0.38f),
                0.095f);

            CreateRackPart(
                root.transform,
                "Chassis Part",
                PrimitiveType.Cube,
                new Vector3(0f, 2.1f, 0f),
                new Vector3(1.2f, 0.55f, 0.7f),
                chassis);

            CreateRackPart(
                root.transform,
                "Locomotion Part",
                PrimitiveType.Cylinder,
                new Vector3(0f, 1.35f, 0f),
                new Vector3(0.6f, 0.22f, 0.6f),
                locomotion);

            CreateRackPart(
                root.transform,
                "Tool Part",
                PrimitiveType.Cube,
                new Vector3(0f, 0.7f, 0f),
                new Vector3(0.85f, 0.18f, 0.22f),
                tool);

            CreateRackPart(
                root.transform,
                "Sensor Part",
                PrimitiveType.Sphere,
                new Vector3(0f, 0.2f, 0f),
                new Vector3(0.42f, 0.3f, 0.42f),
                sensor);
        }

        private static void CreateRackPart(
            Transform parent,
            string name,
            PrimitiveType primitive,
            Vector3 localPosition,
            Vector3 localScale,
            Material material)
        {
            GameObject part =
                GameObject.CreatePrimitive(primitive);

            part.name = name;
            part.transform.SetParent(parent);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            ApplyMaterial(part, material);
        }

        private static void CreateControls(
            RobotAssemblyWorkshop workshop)
        {
            BuilderDemoControls controls =
                new GameObject("Builder Demo Controls")
                    .AddComponent<BuilderDemoControls>();

            controls.Configure(workshop);
        }

        private static void CreateHud(
            RobotAssemblyWorkshop workshop)
        {
            BuilderDemoHud hud =
                new GameObject("Builder Demo HUD")
                    .AddComponent<BuilderDemoHud>();

            hud.Configure(workshop);
        }

        private static void CreateWorldLabel(
            string value,
            Vector3 position,
            Color color,
            float characterSize)
        {
            var labelObject =
                new GameObject($"Label - {value}");

            labelObject.transform.position = position;

            TextMesh label =
                labelObject.AddComponent<TextMesh>();

            label.text = value;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 44;
            label.characterSize = characterSize;
            label.fontStyle = FontStyle.Bold;
            label.color = color;
        }

        private static Material GetOrCreateMaterial(
            string path,
            Color color)
        {
            Material material =
                AssetDatabase.LoadAssetAtPath<Material>(path);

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

        private static void ApplyMaterial(
            GameObject target,
            Material material)
        {
            Renderer renderer =
                target.GetComponent<Renderer>();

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
