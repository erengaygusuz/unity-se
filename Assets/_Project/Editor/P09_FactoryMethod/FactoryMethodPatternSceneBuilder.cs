using Fotbiler.UnityDesignPatterns.FactoryMethodPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class FactoryMethodPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P09_FactoryMethod";

        private const string ScenePath =
            SceneFolder + "/FactoryMethodDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P09_FactoryMethod";

        private const string FloorMaterialPath =
            MaterialFolder + "/M_FactoryMethod_Floor.mat";

        private const string StationMaterialPath =
            MaterialFolder + "/M_FactoryMethod_Station.mat";

        private const string ScoutMaterialPath =
            MaterialFolder + "/M_FactoryMethod_Scout.mat";

        private const string BruteMaterialPath =
            MaterialFolder + "/M_FactoryMethod_Brute.mat";

        private const string DroneMaterialPath =
            MaterialFolder + "/M_FactoryMethod_Drone.mat";

        [MenuItem(
            "Unity Design Patterns/Build Demos/09 - Factory Method")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Scene scene =
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);

            Material floor =
                GetOrCreateMaterial(
                    FloorMaterialPath,
                    new Color(0.08f, 0.09f, 0.12f));

            Material station =
                GetOrCreateMaterial(
                    StationMaterialPath,
                    new Color(0.24f, 0.27f, 0.33f));

            Material scout =
                GetOrCreateMaterial(
                    ScoutMaterialPath,
                    new Color(0.20f, 0.76f, 0.95f));

            Material brute =
                GetOrCreateMaterial(
                    BruteMaterialPath,
                    new Color(0.95f, 0.45f, 0.18f));

            Material drone =
                GetOrCreateMaterial(
                    DroneMaterialPath,
                    new Color(0.63f, 0.39f, 0.92f));

            CreateCamera();
            CreateLighting();
            CreateFloor(floor);

            FactoryMethodCreatorStation scoutStation =
                CreateStation(
                    "Scout Creator Bay",
                    -4f,
                    new ScoutDeploymentCreator(),
                    station,
                    scout,
                    new Color(0.20f, 0.76f, 0.95f));

            FactoryMethodCreatorStation bruteStation =
                CreateStation(
                    "Brute Creator Bay",
                    0f,
                    new BruteDeploymentCreator(),
                    station,
                    brute,
                    new Color(0.95f, 0.45f, 0.18f));

            FactoryMethodCreatorStation droneStation =
                CreateStation(
                    "Drone Creator Bay",
                    4f,
                    new DroneDeploymentCreator(),
                    station,
                    drone,
                    new Color(0.63f, 0.39f, 0.92f));

            CreateInstructionBoard();
            CreateControls(
                scoutStation,
                bruteStation,
                droneStation);

            CreateHud(
                scoutStation,
                bruteStation,
                droneStation);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(
                    scene,
                    ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(FactoryMethodPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");

                return;
            }

            Selection.activeGameObject =
                bruteStation.gameObject;

            Debug.Log(
                $"[{nameof(FactoryMethodPatternSceneBuilder)}] Factory Method demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject =
                new GameObject("Main Camera");

            Camera camera =
                cameraObject.AddComponent<Camera>();

            cameraObject.AddComponent<AudioListener>();
            cameraObject.tag = "MainCamera";

            cameraObject.transform.position =
                new Vector3(0f, 7.5f, -13.5f);

            cameraObject.transform.rotation =
                Quaternion.Euler(22f, 0f, 0f);

            camera.fieldOfView = 52f;
            camera.clearFlags =
                CameraClearFlags.SolidColor;

            camera.backgroundColor =
                new Color(0.018f, 0.022f, 0.035f);
        }

        private static void CreateLighting()
        {
            var lightObject =
                new GameObject("Directional Light");

            Light light =
                lightObject.AddComponent<Light>();

            light.type = LightType.Directional;
            light.intensity = 1.15f;

            lightObject.transform.rotation =
                Quaternion.Euler(48f, -25f, 0f);

            RenderSettings.ambientLight =
                new Color(0.18f, 0.19f, 0.23f);
        }

        private static void CreateFloor(
            Material material)
        {
            GameObject floor =
                GameObject.CreatePrimitive(
                    PrimitiveType.Plane);

            floor.name = "Creator Hangar Floor";
            floor.transform.localScale =
                new Vector3(1.35f, 1f, 1.05f);

            floor.GetComponent<Renderer>()
                .sharedMaterial = material;
        }

        private static FactoryMethodCreatorStation CreateStation(
            string stationName,
            float x,
            EnemyDeploymentCreator creator,
            Material stationMaterial,
            Material productMaterial,
            Color lightColor)
        {
            var root =
                new GameObject(stationName);

            root.transform.position =
                new Vector3(x, 0f, 1f);

            GameObject pedestal =
                GameObject.CreatePrimitive(
                    PrimitiveType.Cylinder);

            pedestal.name = "Creator Pedestal";
            pedestal.transform.SetParent(root.transform);
            pedestal.transform.localPosition =
                new Vector3(0f, 0.35f, 0f);

            pedestal.transform.localScale =
                new Vector3(1.4f, 0.35f, 1.4f);

            pedestal.GetComponent<Renderer>()
                .sharedMaterial = stationMaterial;

            var launchPoint =
                new GameObject("Launch Point");

            launchPoint.transform.SetParent(root.transform);
            launchPoint.transform.localPosition =
                new Vector3(0f, 1.4f, 0f);

            var lightObject =
                new GameObject("Creator Light");

            lightObject.transform.SetParent(root.transform);
            lightObject.transform.localPosition =
                new Vector3(0f, 2.6f, -0.4f);

            Light light =
                lightObject.AddComponent<Light>();

            light.type = LightType.Point;
            light.range = 5f;
            light.intensity = 1.6f;
            light.color = lightColor;

            FactoryMethodCreatorStation station =
                root.AddComponent<FactoryMethodCreatorStation>();

            station.Configure(
                creator,
                launchPoint.transform,
                productMaterial,
                light,
                2.5f);

            return station;
        }

        private static void CreateInstructionBoard()
        {
            var boardObject =
                new GameObject("Factory Method Explanation");

            boardObject.transform.position =
                new Vector3(0f, 4.8f, 5.4f);

            TextMesh text =
                boardObject.AddComponent<TextMesh>();

            text.text =
                "BASE CREATOR: Deploy()\n" +
                "       calls\n" +
                "CreateEnemy()\n" +
                "  /      |      \\\n" +
                "Scout  Brute   Drone";

            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 42;
            text.characterSize = 0.14f;
            text.color =
                new Color(0.88f, 0.91f, 0.98f);

            Font font =
                Resources.GetBuiltinResource<Font>(
                    "LegacyRuntime.ttf");

            if (font != null)
            {
                text.font = font;
                text.GetComponent<MeshRenderer>()
                    .sharedMaterial = font.material;
            }
        }

        private static void CreateControls(
            FactoryMethodCreatorStation scout,
            FactoryMethodCreatorStation brute,
            FactoryMethodCreatorStation drone)
        {
            var controlsObject =
                new GameObject("Demo Controls");

            FactoryMethodDemoControls controls =
                controlsObject.AddComponent<FactoryMethodDemoControls>();

            controls.Configure(
                scout,
                brute,
                drone);
        }

        private static void CreateHud(
            FactoryMethodCreatorStation scout,
            FactoryMethodCreatorStation brute,
            FactoryMethodCreatorStation drone)
        {
            var hudObject =
                new GameObject("Demo HUD");

            FactoryMethodDemoHud hud =
                hudObject.AddComponent<FactoryMethodDemoHud>();

            hud.Configure(
                scout,
                brute,
                drone);
        }

        private static Material GetOrCreateMaterial(
            string path,
            Color color)
        {
            Material existing =
                AssetDatabase.LoadAssetAtPath<Material>(
                    path);

            if (existing != null)
            {
                existing.color = color;
                EditorUtility.SetDirty(existing);
                return existing;
            }

            Shader shader =
                Shader.Find("Standard");

            if (shader == null)
            {
                throw new System.InvalidOperationException(
                    "Built-in Standard shader could not be found.");
            }

            var material =
                new Material(shader)
                {
                    color = color
                };

            AssetDatabase.CreateAsset(
                material,
                path);

            return material;
        }

        private static void EnsureFolder(
            string folderPath)
        {
            string[] parts =
                folderPath.Split('/');

            string current =
                parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next =
                    current + "/" + parts[i];

                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(
                        current,
                        parts[i]);
                }

                current = next;
            }
        }
    }
}
