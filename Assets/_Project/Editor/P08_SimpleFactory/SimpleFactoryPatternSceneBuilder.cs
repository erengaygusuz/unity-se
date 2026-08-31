using Fotbiler.UnityDesignPatterns.SimpleFactoryPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class SimpleFactoryPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P08_SimpleFactory";

        private const string ScenePath =
            SceneFolder + "/SimpleFactoryDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P08_SimpleFactory";

        private const string GroundMaterialPath =
            MaterialFolder + "/M_SimpleFactory_Ground.mat";

        private const string LaneMaterialPath =
            MaterialFolder + "/M_SimpleFactory_Lane.mat";

        private const string ScoutMaterialPath =
            MaterialFolder + "/M_SimpleFactory_Scout.mat";

        private const string BruteMaterialPath =
            MaterialFolder + "/M_SimpleFactory_Brute.mat";

        private const string DroneMaterialPath =
            MaterialFolder + "/M_SimpleFactory_Drone.mat";

        [MenuItem(
            "Unity Design Patterns/Build Demos/08 - Simple Factory")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Scene scene =
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);

            Material ground =
                GetOrCreateMaterial(
                    GroundMaterialPath,
                    new Color(0.10f, 0.11f, 0.14f));

            Material lane =
                GetOrCreateMaterial(
                    LaneMaterialPath,
                    new Color(0.22f, 0.24f, 0.29f));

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
            CreateDeploymentFloor(ground, lane);

            Transform spawnPoint =
                CreateSpawnPoint();

            SimpleFactorySpawner spawner =
                CreateSpawner(
                    spawnPoint,
                    scout,
                    brute,
                    drone);

            CreateControls(spawner);
            CreateHud(spawner);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(
                    scene,
                    ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(SimpleFactoryPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");

                return;
            }

            Selection.activeGameObject =
                spawner.gameObject;

            Debug.Log(
                $"[{nameof(SimpleFactoryPatternSceneBuilder)}] Simple Factory demo created at '{ScenePath}'.");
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
                new Vector3(0f, 8.5f, -12.5f);

            cameraObject.transform.rotation =
                Quaternion.Euler(25f, 0f, 0f);

            camera.fieldOfView = 55f;
            camera.clearFlags =
                CameraClearFlags.SolidColor;

            camera.backgroundColor =
                new Color(0.025f, 0.03f, 0.045f);
        }

        private static void CreateLighting()
        {
            var lightObject =
                new GameObject("Directional Light");

            Light light =
                lightObject.AddComponent<Light>();

            light.type = LightType.Directional;
            light.intensity = 1.2f;

            lightObject.transform.rotation =
                Quaternion.Euler(50f, -30f, 0f);

            RenderSettings.ambientLight =
                new Color(0.22f, 0.23f, 0.27f);
        }

        private static void CreateDeploymentFloor(
            Material groundMaterial,
            Material laneMaterial)
        {
            GameObject floor =
                GameObject.CreatePrimitive(
                    PrimitiveType.Plane);

            floor.name = "Deployment Floor";
            floor.transform.localScale =
                new Vector3(1.2f, 1f, 1.25f);

            floor.GetComponent<Renderer>()
                .sharedMaterial = groundMaterial;

            float[] laneX =
            {
                -3f,
                0f,
                3f
            };

            for (int i = 0; i < laneX.Length; i++)
            {
                GameObject lane =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Cube);

                lane.name =
                    $"Deployment Lane {i + 1}";

                lane.transform.position =
                    new Vector3(
                        laneX[i],
                        0.06f,
                        0.5f);

                lane.transform.localScale =
                    new Vector3(
                        1.6f,
                        0.08f,
                        10f);

                lane.GetComponent<Renderer>()
                    .sharedMaterial = laneMaterial;

                Object.DestroyImmediate(
                    lane.GetComponent<BoxCollider>());
            }

            CreateEndMarker(-3f);
            CreateEndMarker(0f);
            CreateEndMarker(3f);
        }

        private static void CreateEndMarker(float x)
        {
            GameObject marker =
                GameObject.CreatePrimitive(
                    PrimitiveType.Cylinder);

            marker.name =
                $"Arrival Marker {x:0.0}";

            marker.transform.position =
                new Vector3(x, 0.12f, 5f);

            marker.transform.localScale =
                new Vector3(0.95f, 0.08f, 0.95f);

            Object.DestroyImmediate(
                marker.GetComponent<CapsuleCollider>());
        }

        private static Transform CreateSpawnPoint()
        {
            var spawnPoint =
                new GameObject("Spawn Point");

            spawnPoint.transform.position =
                new Vector3(0f, 1f, -4.5f);

            return spawnPoint.transform;
        }

        private static SimpleFactorySpawner CreateSpawner(
            Transform spawnPoint,
            Material scout,
            Material brute,
            Material drone)
        {
            var spawnerObject =
                new GameObject("Simple Factory Spawner");

            var spawner =
                spawnerObject.AddComponent<SimpleFactorySpawner>();

            spawner.Configure(
                spawnPoint,
                5f,
                scout,
                brute,
                drone,
                12);

            return spawner;
        }

        private static void CreateControls(
            SimpleFactorySpawner spawner)
        {
            var controlsObject =
                new GameObject("Demo Controls");

            var controls =
                controlsObject.AddComponent<SimpleFactoryDemoControls>();

            controls.Configure(spawner);
        }

        private static void CreateHud(
            SimpleFactorySpawner spawner)
        {
            var hudObject =
                new GameObject("Demo HUD");

            var hud =
                hudObject.AddComponent<SimpleFactoryDemoHud>();

            hud.Configure(spawner);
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
