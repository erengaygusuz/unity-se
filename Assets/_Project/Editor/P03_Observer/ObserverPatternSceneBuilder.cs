using Fotbiler.UnityDesignPatterns.ObserverPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class ObserverPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P03_Observer";

        private const string ScenePath =
            SceneFolder + "/ObserverDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P03_Observer";

        private const string GroundMaterialPath =
            MaterialFolder + "/M_Observer_Ground.mat";

        private const string BarBackgroundMaterialPath =
            MaterialFolder + "/M_Observer_BarBackground.mat";

        private const string BarForegroundMaterialPath =
            MaterialFolder + "/M_Observer_BarForeground.mat";

        [MenuItem("Unity Design Patterns/Build Demos/03 - Observer Pattern")]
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

            Material barBackgroundMaterial = GetOrCreateMaterial(
                BarBackgroundMaterialPath,
                new Color(0.15f, 0.15f, 0.15f));

            Material barForegroundMaterial = GetOrCreateMaterial(
                BarForegroundMaterialPath,
                new Color(0.20f, 0.85f, 0.30f));

            CreateCamera();
            CreateLight();
            CreateGround(groundMaterial);

            ObservableHealthComponent subject = CreateSubject();

            CreateHealthBar(
                subject,
                barBackgroundMaterial,
                barForegroundMaterial);

            CreateHud(subject);
            CreateControls(subject);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(ObserverPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            Selection.activeGameObject = subject.gameObject;

            Debug.Log(
                $"[{nameof(ObserverPatternSceneBuilder)}] Observer Pattern demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();

            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 6f, -10f);
            cameraObject.transform.rotation =
                Quaternion.Euler(24f, 0f, 0f);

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
                new Vector3(1.4f, 1f, 1f);

            ground.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static ObservableHealthComponent CreateSubject()
        {
            GameObject subjectObject =
                GameObject.CreatePrimitive(PrimitiveType.Capsule);

            subjectObject.name = "Health Subject";
            subjectObject.transform.position = new Vector3(0f, 1f, 0f);
            subjectObject.transform.localScale =
                new Vector3(1.6f, 1.6f, 1.6f);

            var subject =
                subjectObject.AddComponent<ObservableHealthComponent>();

            var colorObserver =
                subjectObject.AddComponent<HealthColorObserver>();

            colorObserver.Configure(subject);

            return subject;
        }

        private static void CreateHealthBar(
            ObservableHealthComponent subject,
            Material backgroundMaterial,
            Material foregroundMaterial)
        {
            GameObject background =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            background.name = "Health Bar Background";
            background.transform.position =
                new Vector3(0f, 3.4f, 0f);

            background.transform.localScale =
                new Vector3(4.4f, 0.35f, 0.35f);

            background.GetComponent<Renderer>().sharedMaterial =
                backgroundMaterial;

            GameObject foreground =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            foreground.name = "Health Bar Observer";
            foreground.transform.position =
                new Vector3(0f, 3.4f, -0.25f);

            foreground.transform.localScale =
                new Vector3(4f, 0.22f, 0.22f);

            foreground.GetComponent<Renderer>().sharedMaterial =
                foregroundMaterial;

            var observer =
                foreground.AddComponent<HealthBarObserver>();

            observer.Configure(subject);
        }

        private static void CreateHud(
            ObservableHealthComponent subject)
        {
            var hudObject = new GameObject("HUD Observer");
            var hud = hudObject.AddComponent<ObserverDemoHud>();
            hud.Configure(subject);
        }

        private static void CreateControls(
            ObservableHealthComponent subject)
        {
            var controlsObject = new GameObject("Demo Controls");
            var controls =
                controlsObject.AddComponent<ObserverDemoControls>();
            controls.Configure(subject);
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
