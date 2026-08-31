using Fotbiler.UnityDesignPatterns.EventBusPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class EventBusPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P04_EventBus";

        private const string ScenePath =
            SceneFolder + "/EventBusDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P04_EventBus";

        private const string GroundMaterialPath =
            MaterialFolder + "/M_EventBus_Ground.mat";

        private const string ScoreMaterialPath =
            MaterialFolder + "/M_EventBus_Score.mat";

        private const string DamageMaterialPath =
            MaterialFolder + "/M_EventBus_Damage.mat";

        [MenuItem("Unity Design Patterns/Build Demos/04 - Event Bus Pattern")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            Material groundMaterial = GetOrCreateMaterial(
                GroundMaterialPath,
                new Color(0.28f, 0.28f, 0.30f));

            Material scoreMaterial = GetOrCreateMaterial(
                ScoreMaterialPath,
                new Color(0.20f, 0.80f, 0.35f));

            Material damageMaterial = GetOrCreateMaterial(
                DamageMaterialPath,
                new Color(0.25f, 0.55f, 0.90f));

            CreateCamera();
            CreateLight();
            CreateGround(groundMaterial);

            EventBusHub hub = CreateHub();
            CreateScoreListener(hub, scoreMaterial);
            CreateDamageListener(hub, damageMaterial);
            CreateHud(hub);
            CreateControls(hub);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(EventBusPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            Selection.activeGameObject = hub.gameObject;

            Debug.Log(
                $"[{nameof(EventBusPatternSceneBuilder)}] Event Bus Pattern demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();

            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 6f, -11f);
            cameraObject.transform.rotation = Quaternion.Euler(22f, 0f, 0f);
            camera.clearFlags = CameraClearFlags.Skybox;
        }

        private static void CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();

            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static void CreateGround(Material material)
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(1.6f, 1f, 1.2f);
            ground.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static EventBusHub CreateHub()
        {
            var hubObject = new GameObject("Event Bus Hub");
            return hubObject.AddComponent<EventBusHub>();
        }

        private static void CreateScoreListener(
            EventBusHub hub,
            Material material)
        {
            GameObject meter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            meter.name = "Score Event Listener";
            meter.transform.position = new Vector3(-2.5f, 1f, 0f);
            meter.transform.localScale = new Vector3(1.5f, 0.75f, 0.75f);
            meter.GetComponent<Renderer>().sharedMaterial = material;

            var listener = meter.AddComponent<ScoreEventListener>();
            listener.Configure(hub, meter.transform);
        }

        private static void CreateDamageListener(
            EventBusHub hub,
            Material material)
        {
            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            target.name = "Damage Event Listener";
            target.transform.position = new Vector3(2.5f, 1f, 0f);
            target.transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);

            Renderer renderer = target.GetComponent<Renderer>();
            renderer.sharedMaterial = material;

            var listener = target.AddComponent<DamageEventListener>();
            listener.Configure(hub, renderer);
        }

        private static void CreateHud(EventBusHub hub)
        {
            var hudObject = new GameObject("Event Bus HUD");
            var hud = hudObject.AddComponent<EventBusDemoHud>();
            hud.Configure(hub);
        }

        private static void CreateControls(EventBusHub hub)
        {
            var controlsObject = new GameObject("Demo Controls");
            var controls = controlsObject.AddComponent<EventBusDemoControls>();
            controls.Configure(hub);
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
