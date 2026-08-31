using Fotbiler.UnityDesignPatterns.ObjectPoolPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class ObjectPoolPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P13_ObjectPool";

        private const string ScenePath =
            SceneFolder + "/ObjectPoolDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P13_ObjectPool";

        [MenuItem("Unity Design Patterns/Build Demos/13 - Object Pool")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Material background =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_ObjectPool_Background.mat",
                    new Color(0.02f, 0.035f, 0.06f));

            Material lane =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_ObjectPool_Lane.mat",
                    new Color(0.08f, 0.16f, 0.24f));

            Material projectile =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_ObjectPool_Projectile.mat",
                    new Color(0.28f, 0.92f, 1f));

            Material recycle =
                GetOrCreateMaterial(
                    MaterialFolder + "/M_ObjectPool_Recycle.mat",
                    new Color(0.24f, 0.72f, 0.38f));

            Scene scene =
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);

            CreateCamera();
            CreateBackground(background);
            CreateLane(lane);
            CreateRecycleGate(recycle);

            var controllerObject =
                new GameObject("Projectile Pool Controller");

            var spawnPoint =
                new GameObject("Projectile Spawn");

            spawnPoint.transform.position =
                new Vector3(-7f, 0f, 0f);

            PooledProjectile2D template =
                CreateProjectileTemplate(
                    controllerObject.transform,
                    projectile);

            ProjectilePoolController2D controller =
                controllerObject.AddComponent<ProjectilePoolController2D>();

            controller.Configure(
                template,
                spawnPoint.transform,
                18,
                9f,
                3f);

            CreatePoolRackMarkers(
                new Vector3(-6.4f, -3.7f, 0f),
                projectile);

            CreateControls(controller);
            CreateHud(controller);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(ObjectPoolPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            AssetDatabase.SaveAssets();
            Selection.activeGameObject = controllerObject;

            Debug.Log(
                $"[{nameof(ObjectPoolPatternSceneBuilder)}] Object Pool demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.tag = "MainCamera";

            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.008f, 0.014f, 0.026f);

            cameraObject.transform.position =
                new Vector3(0f, 0f, -10f);
        }

        private static void CreateBackground(
            Material material)
        {
            GameObject background =
                GameObject.CreatePrimitive(
                    PrimitiveType.Quad);

            background.name = "2D Pool Background";
            background.transform.position =
                new Vector3(0f, 0f, 2f);

            background.transform.localScale =
                new Vector3(18f, 10f, 1f);

            ApplyMaterial(background, material);

            MeshCollider collider =
                background.GetComponent<MeshCollider>();

            if (collider != null)
            {
                Object.DestroyImmediate(collider);
            }
        }

        private static void CreateLane(Material material)
        {
            for (int i = -2; i <= 2; i++)
            {
                GameObject line =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Quad);

                line.name = $"Projectile Lane {i + 3}";
                line.transform.position =
                    new Vector3(0f, i * 1.2f, 1f);

                line.transform.localScale =
                    new Vector3(15f, 0.06f, 1f);

                ApplyMaterial(line, material);

                MeshCollider collider =
                    line.GetComponent<MeshCollider>();

                if (collider != null)
                {
                    Object.DestroyImmediate(collider);
                }
            }
        }

        private static void CreateRecycleGate(
            Material material)
        {
            GameObject gate =
                GameObject.CreatePrimitive(
                    PrimitiveType.Quad);

            gate.name = "Recycle Gate";
            gate.transform.position =
                new Vector3(7.4f, 0f, 0f);

            gate.transform.localScale =
                new Vector3(0.45f, 8.8f, 1f);

            ApplyMaterial(gate, material);

            MeshCollider meshCollider =
                gate.GetComponent<MeshCollider>();

            if (meshCollider != null)
            {
                Object.DestroyImmediate(meshCollider);
            }

            BoxCollider2D collider =
                gate.AddComponent<BoxCollider2D>();

            collider.isTrigger = true;

            gate.AddComponent<ProjectileRecycleZone2D>();

            CreateWorldLabel(
                "RECYCLE",
                new Vector3(7.05f, 4.25f, 0f),
                new Color(0.46f, 1f, 0.64f),
                0.085f);
        }

        private static PooledProjectile2D CreateProjectileTemplate(
            Transform parent,
            Material material)
        {
            GameObject template =
                GameObject.CreatePrimitive(
                    PrimitiveType.Quad);

            template.name = "Projectile Template";
            template.transform.SetParent(parent);
            template.transform.localScale =
                new Vector3(0.42f, 0.18f, 1f);

            ApplyMaterial(template, material);

            MeshCollider meshCollider =
                template.GetComponent<MeshCollider>();

            if (meshCollider != null)
            {
                Object.DestroyImmediate(meshCollider);
            }

            Rigidbody2D body =
                template.AddComponent<Rigidbody2D>();

            body.gravityScale = 0f;
            body.freezeRotation = true;

            BoxCollider2D collider =
                template.AddComponent<BoxCollider2D>();

            collider.isTrigger = true;

            PooledProjectile2D projectile =
                template.AddComponent<PooledProjectile2D>();

            template.SetActive(false);
            return projectile;
        }

        private static void CreatePoolRackMarkers(
            Vector3 origin,
            Material material)
        {
            CreateWorldLabel(
                "18 PREWARMED SLOTS",
                origin + new Vector3(1.8f, 0.72f, 0f),
                new Color(0.52f, 0.86f, 1f),
                0.07f);

            for (int i = 0; i < 18; i++)
            {
                int column = i % 9;
                int row = i / 9;

                GameObject marker =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Quad);

                marker.name = $"Pool Slot Marker {i:00}";
                marker.transform.position =
                    origin +
                    new Vector3(
                        column * 0.45f,
                        -row * 0.42f,
                        0f);

                marker.transform.localScale =
                    new Vector3(0.22f, 0.12f, 1f);

                ApplyMaterial(marker, material);

                MeshCollider collider =
                    marker.GetComponent<MeshCollider>();

                if (collider != null)
                {
                    Object.DestroyImmediate(collider);
                }
            }
        }

        private static void CreateControls(
            ProjectilePoolController2D controller)
        {
            ObjectPoolDemoControls controls =
                new GameObject("Object Pool Demo Controls")
                    .AddComponent<ObjectPoolDemoControls>();

            controls.Configure(controller);
        }

        private static void CreateHud(
            ProjectilePoolController2D controller)
        {
            ObjectPoolDemoHud hud =
                new GameObject("Object Pool Demo HUD")
                    .AddComponent<ObjectPoolDemoHud>();

            hud.Configure(controller);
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
                Shader shader = Shader.Find("Unlit/Color");

                if (shader == null)
                {
                    shader = Shader.Find("Standard");
                }

                if (shader == null)
                {
                    throw new System.InvalidOperationException(
                        "A built-in color shader is required.");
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
