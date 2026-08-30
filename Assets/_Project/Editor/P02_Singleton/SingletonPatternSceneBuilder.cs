using Fotbiler.UnityDesignPatterns.SingletonPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class SingletonPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P02_Singleton";

        private const string ScenePath =
            SceneFolder + "/SingletonDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P02_Singleton";

        private const string GroundMaterialPath =
            MaterialFolder + "/M_Singleton_Ground.mat";

        private const string CubeMaterialPath =
            MaterialFolder + "/M_Singleton_Cube.mat";

        private const string SphereMaterialPath =
            MaterialFolder + "/M_Singleton_Sphere.mat";

        [MenuItem("Unity Design Patterns/Build Demos/02 - Singleton Pattern")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            Material groundMaterial = GetOrCreateMaterial(
                GroundMaterialPath,
                new Color(0.30f, 0.30f, 0.30f));

            Material cubeMaterial = GetOrCreateMaterial(
                CubeMaterialPath,
                new Color(0.20f, 0.55f, 0.95f));

            Material sphereMaterial = GetOrCreateMaterial(
                SphereMaterialPath,
                new Color(0.95f, 0.60f, 0.15f));

            CreateCamera();
            CreateLight();
            CreateGround(groundMaterial);

            CreateGameClock();
            CreateRotatingCube(cubeMaterial);
            CreatePulsingSphere(sphereMaterial);
            CreateDemoSystems();

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(SingletonPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            Debug.Log(
                $"[{nameof(SingletonPatternSceneBuilder)}] Singleton Pattern demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();

            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 6.5f, -11f);
            cameraObject.transform.rotation = Quaternion.Euler(24f, 0f, 0f);

            camera.clearFlags = CameraClearFlags.Skybox;
        }

        private static void CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();

            light.type = LightType.Directional;
            light.intensity = 1.2f;

            lightObject.transform.rotation =
                Quaternion.Euler(50f, -30f, 0f);
        }

        private static void CreateGround(Material material)
        {
            GameObject ground =
                GameObject.CreatePrimitive(PrimitiveType.Plane);

            ground.name = "Ground";
            ground.transform.localScale =
                new Vector3(1.5f, 1f, 1f);

            ground.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void CreateGameClock()
        {
            var clockObject = new GameObject("Game Clock");
            clockObject.AddComponent<GameClock>();
        }

        private static void CreateRotatingCube(Material material)
        {
            GameObject cube =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            cube.name = "Clock Consumer - Rotating Cube";
            cube.transform.position = new Vector3(-2.5f, 1f, 0f);
            cube.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            cube.GetComponent<Renderer>().sharedMaterial = material;
            cube.AddComponent<ClockRotator>();
        }

        private static void CreatePulsingSphere(Material material)
        {
            GameObject sphere =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            sphere.name = "Clock Consumer - Pulsing Sphere";
            sphere.transform.position = new Vector3(2.5f, 1f, 0f);
            sphere.transform.localScale =
                new Vector3(1.5f, 1.5f, 1.5f);

            sphere.GetComponent<Renderer>().sharedMaterial = material;
            sphere.AddComponent<ClockPulse>();
        }

        private static void CreateDemoSystems()
        {
            var demoObject = new GameObject("Demo Systems");
            demoObject.AddComponent<SingletonDemoControls>();
            demoObject.AddComponent<SingletonDemoHud>();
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
                        "Built-In Standard shader could not be found.");
                }

                material = new Material(shader)
                {
                    color = color
                };

                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.color = color;
                EditorUtility.SetDirty(material);
            }

            return material;
        }

        private static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return;
            }

            string[] parts = assetPath.Split('/');
            string current = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];

                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
