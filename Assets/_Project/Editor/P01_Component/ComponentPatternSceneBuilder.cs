using Fotbiler.UnityDesignPatterns.ComponentPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class ComponentPatternSceneBuilder
    {
        private const string SceneFolder = "Assets/_Project/Demos/Scenes/P01_Component";
        private const string ScenePath = SceneFolder + "/ComponentDemo.unity";
        private const string MaterialFolder = "Assets/_Project/Demos/Materials/P01_Component";
        private const string GroundMaterialPath = MaterialFolder + "/M_Component_Ground.mat";
        private const string DamageZoneMaterialPath = MaterialFolder + "/M_Component_DamageZone.mat";

        [MenuItem("Unity Design Patterns/Build Demos/01 - Component Pattern")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Material groundMaterial = GetOrCreateMaterial(
                GroundMaterialPath,
                new Color(0.35f, 0.35f, 0.35f));

            Material damageZoneMaterial = GetOrCreateMaterial(
                DamageZoneMaterialPath,
                new Color(0.85f, 0.12f, 0.12f));

            CreateCamera();
            CreateLight();
            CreateGround(groundMaterial);

            ActorHealth actorHealth = CreateActor();
            CreateDamageZone(damageZoneMaterial);
            CreateHud(actorHealth);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(ComponentPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            Selection.activeGameObject = actorHealth.gameObject;

            Debug.Log(
                $"[{nameof(ComponentPatternSceneBuilder)}] Component Pattern demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 8.5f, -10.5f);
            cameraObject.transform.rotation = Quaternion.Euler(32f, 0f, 0f);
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
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(1.8f, 1f, 1.4f);
            ground.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static ActorHealth CreateActor()
        {
            GameObject actor = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            actor.name = "Demo Actor";
            actor.transform.position = new Vector3(-4f, 1f, 0f);

            Rigidbody body = actor.AddComponent<Rigidbody>();
            body.constraints =
                RigidbodyConstraints.FreezeRotationX |
                RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            ActorHealth actorHealth = actor.AddComponent<ActorHealth>();
            actor.AddComponent<ActorMovement>();
            actor.AddComponent<ActorDamageVisual>();
            actor.AddComponent<ActorHealthResetInput>();

            return actorHealth;
        }

        private static void CreateDamageZone(Material material)
        {
            GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            zone.name = "Damage Zone";
            zone.transform.position = new Vector3(3f, 0.05f, 0f);
            zone.transform.localScale = new Vector3(4f, 0.1f, 3f);

            BoxCollider collider = zone.GetComponent<BoxCollider>();
            collider.isTrigger = true;
            zone.GetComponent<Renderer>().sharedMaterial = material;
            zone.AddComponent<DamageZone>();
        }

        private static void CreateHud(ActorHealth actorHealth)
        {
            var hudObject = new GameObject("Demo HUD");
            ComponentDemoHud hud = hudObject.AddComponent<ComponentDemoHud>();
            hud.Configure(actorHealth);
        }

        private static Material GetOrCreateMaterial(string path, Color color)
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

                material = new Material(shader) { color = color };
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
