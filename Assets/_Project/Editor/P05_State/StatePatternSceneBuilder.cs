using Fotbiler.UnityDesignPatterns.StatePattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class StatePatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P05_State";

        private const string ScenePath =
            SceneFolder + "/StateDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P05_State";

        private const string GroundMaterialPath =
            MaterialFolder + "/M_State_Ground.mat";

        private const string PlayerMaterialPath =
            MaterialFolder + "/M_State_Player.mat";

        private const string DroneMaterialPath =
            MaterialFolder + "/M_State_Drone.mat";

        private const string RouteMaterialPath =
            MaterialFolder + "/M_State_Route.mat";

        [MenuItem("Unity Design Patterns/Build Demos/05 - State Pattern")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            Material groundMaterial =
                GetOrCreateStandardMaterial(
                    GroundMaterialPath,
                    new Color(0.12f, 0.14f, 0.18f));

            Material playerMaterial =
                GetOrCreateStandardMaterial(
                    PlayerMaterialPath,
                    new Color(0.25f, 0.85f, 1f));

            Material droneMaterial =
                GetOrCreateStandardMaterial(
                    DroneMaterialPath,
                    new Color(0.35f, 0.65f, 1f));

            Material routeMaterial =
                GetOrCreateUnlitMaterial(
                    RouteMaterialPath,
                    new Color(0.25f, 0.8f, 1f));

            CreateCamera();
            CreateLighting();
            CreateArena(groundMaterial);

            Transform player =
                CreatePlayer(playerMaterial);

            PatrolRoute route =
                CreatePatrolRoute(routeMaterial);

            StateEnemyController enemy =
                CreateDrone(
                    player,
                    route,
                    droneMaterial,
                    routeMaterial);

            player.GetComponent<StateDemoPlayerController>()
                .Configure(enemy);

            CreateHud(enemy);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(StatePatternSceneBuilder)}] " +
                    $"Failed to save scene at '{ScenePath}'.");
                return;
            }

            Selection.activeGameObject = enemy.gameObject;

            Debug.Log(
                $"[{nameof(StatePatternSceneBuilder)}] " +
                $"State Pattern demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();

            cameraObject.tag = "MainCamera";
            cameraObject.transform.position =
                new Vector3(0f, 12f, -14f);

            cameraObject.transform.rotation =
                Quaternion.Euler(36f, 0f, 0f);

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.025f, 0.035f, 0.055f);
        }

        private static void CreateLighting()
        {
            var lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;

            lightObject.transform.rotation =
                Quaternion.Euler(52f, -35f, 0f);

            RenderSettings.ambientLight =
                new Color(0.18f, 0.2f, 0.26f);
        }

        private static void CreateArena(Material groundMaterial)
        {
            GameObject ground =
                GameObject.CreatePrimitive(PrimitiveType.Plane);

            ground.name = "Training Arena";
            ground.transform.localScale =
                new Vector3(1.4f, 1f, 1.4f);

            ground.GetComponent<Renderer>().sharedMaterial =
                groundMaterial;

            CreateWall(
                new Vector3(0f, 0.6f, 7f),
                new Vector3(14f, 1.2f, 0.25f),
                groundMaterial);

            CreateWall(
                new Vector3(0f, 0.6f, -7f),
                new Vector3(14f, 1.2f, 0.25f),
                groundMaterial);

            CreateWall(
                new Vector3(7f, 0.6f, 0f),
                new Vector3(0.25f, 1.2f, 14f),
                groundMaterial);

            CreateWall(
                new Vector3(-7f, 0.6f, 0f),
                new Vector3(0.25f, 1.2f, 14f),
                groundMaterial);
        }

        private static void CreateWall(
            Vector3 position,
            Vector3 scale,
            Material material)
        {
            GameObject wall =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            wall.name = "Arena Wall";
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Transform CreatePlayer(Material material)
        {
            GameObject player =
                GameObject.CreatePrimitive(PrimitiveType.Capsule);

            player.name = "Player Target";
            player.transform.position =
                new Vector3(0f, 1f, -6f);

            player.GetComponent<Renderer>().sharedMaterial =
                material;

            Object.DestroyImmediate(
                player.GetComponent<Collider>());

            CharacterController playerController =
                player.AddComponent<CharacterController>();

            playerController.height = 2f;
            playerController.radius = 0.5f;
            playerController.center = Vector3.zero;

            player.AddComponent<StateDemoPlayerController>();

            var pointLightObject = new GameObject("Player Light");
            pointLightObject.transform.SetParent(player.transform);
            pointLightObject.transform.localPosition =
                new Vector3(0f, 1.3f, 0f);

            Light light = pointLightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 4f;
            light.intensity = 1.6f;
            light.color = new Color(0.25f, 0.8f, 1f);

            return player.transform;
        }

        private static PatrolRoute CreatePatrolRoute(
            Material routeMaterial)
        {
            var routeObject = new GameObject("Patrol Route");

            LineRenderer line =
                routeObject.AddComponent<LineRenderer>();

            line.sharedMaterial = routeMaterial;
            line.widthMultiplier = 0.055f;
            line.useWorldSpace = true;

            Vector3[] positions =
            {
                new Vector3(-4f, 0.08f, -1.5f),
                new Vector3(-2.5f, 0.08f, 3.5f),
                new Vector3(3.5f, 0.08f, 3f),
                new Vector3(4f, 0.08f, -2f)
            };

            var waypoints = new Transform[positions.Length];

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject marker =
                    GameObject.CreatePrimitive(PrimitiveType.Sphere);

                marker.name = $"Waypoint {i + 1}";
                marker.transform.position = positions[i];
                marker.transform.localScale =
                    Vector3.one * 0.22f;

                marker.GetComponent<Renderer>().sharedMaterial =
                    routeMaterial;

                Object.DestroyImmediate(
                    marker.GetComponent<Collider>());

                waypoints[i] = marker.transform;
            }

            PatrolRoute route =
                routeObject.AddComponent<PatrolRoute>();

            route.Configure(waypoints, line);

            return route;
        }

        private static StateEnemyController CreateDrone(
            Transform player,
            PatrolRoute route,
            Material droneMaterial,
            Material effectMaterial)
        {
            var drone = new GameObject("Security Drone");
            drone.transform.position = new Vector3(-4f, 1.5f, -1.5f);

            var visualRoot = new GameObject("Visual Root");
            visualRoot.transform.SetParent(drone.transform);
            visualRoot.transform.localPosition = Vector3.zero;

            GameObject body =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            body.name = "Drone Body";
            body.transform.SetParent(visualRoot.transform);
            body.transform.localPosition = Vector3.zero;
            body.transform.localScale =
                new Vector3(1.15f, 0.55f, 1.15f);

            Renderer bodyRenderer =
                body.GetComponent<Renderer>();

            bodyRenderer.sharedMaterial = droneMaterial;

            GameObject eye =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            eye.name = "Drone Eye";
            eye.transform.SetParent(visualRoot.transform);
            eye.transform.localPosition =
                new Vector3(0f, 0f, 0.55f);
            eye.transform.localScale =
                new Vector3(0.24f, 0.18f, 0.14f);

            Renderer eyeRenderer = eye.GetComponent<Renderer>();
            eyeRenderer.sharedMaterial = effectMaterial;

            Object.DestroyImmediate(eye.GetComponent<Collider>());

            var lightObject = new GameObject("State Light");
            lightObject.transform.SetParent(visualRoot.transform);
            lightObject.transform.localPosition =
                new Vector3(0f, 0.45f, 0f);

            Light stateLight =
                lightObject.AddComponent<Light>();

            stateLight.type = LightType.Point;
            stateLight.range = 4.5f;
            stateLight.intensity = 1.8f;

            var trailObject = new GameObject("Chase Trail");
            trailObject.transform.SetParent(visualRoot.transform);
            trailObject.transform.localPosition =
                new Vector3(0f, 0f, -0.55f);

            TrailRenderer trail =
                trailObject.AddComponent<TrailRenderer>();

            trail.sharedMaterial = effectMaterial;
            trail.time = 0.45f;
            trail.startWidth = 0.18f;
            trail.endWidth = 0f;
            trail.emitting = false;

            var particleObject = new GameObject("Attack Burst");
            particleObject.transform.SetParent(visualRoot.transform);
            particleObject.transform.localPosition =
                new Vector3(0f, 0f, 0.75f);

            ParticleSystem particles =
                particleObject.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 0.45f;
            main.startSpeed = 4.5f;
            main.startSize = 0.1f;
            main.startColor = new Color(1f, 0.25f, 0.1f);
            main.maxParticles = 80;

            var emission = particles.emission;
            emission.enabled = false;

            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12f;
            shape.radius = 0.08f;

            ParticleSystemRenderer particleRenderer =
                particleObject.GetComponent<ParticleSystemRenderer>();

            particleRenderer.sharedMaterial = effectMaterial;

            var visuals =
                drone.AddComponent<StateEnemyVisuals>();

            visuals.Configure(
                visualRoot.transform,
                bodyRenderer,
                stateLight,
                trail,
                particles);

            CharacterController droneController =
                drone.AddComponent<CharacterController>();

            droneController.height = 1.4f;
            droneController.radius = 0.65f;
            droneController.center = Vector3.zero;

            Object.DestroyImmediate(
                body.GetComponent<Collider>());

            var controller =
                drone.AddComponent<StateEnemyController>();

            controller.Configure(player, route, visuals);

            return controller;
        }

        private static void CreateHud(StateEnemyController enemy)
        {
            var hudObject = new GameObject("State Demo HUD");
            var hud = hudObject.AddComponent<StateDemoHud>();
            hud.Configure(enemy);
        }

        private static Material GetOrCreateStandardMaterial(
            string path,
            Color color)
        {
            return GetOrCreateMaterial(path, "Standard", color);
        }

        private static Material GetOrCreateUnlitMaterial(
            string path,
            Color color)
        {
            Shader shader = Shader.Find("Sprites/Default");

            if (shader == null)
            {
                return GetOrCreateStandardMaterial(path, color);
            }

            Material material =
                AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(shader)
                {
                    color = color
                };

                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
                material.color = color;
                EditorUtility.SetDirty(material);
            }

            return material;
        }

        private static Material GetOrCreateMaterial(
            string path,
            string shaderName,
            Color color)
        {
            Material material =
                AssetDatabase.LoadAssetAtPath<Material>(path);

            Shader shader = Shader.Find(shaderName);

            if (shader == null)
            {
                throw new System.InvalidOperationException(
                    $"Shader '{shaderName}' could not be found.");
            }

            if (material == null)
            {
                material = new Material(shader)
                {
                    color = color
                };

                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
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
