using Fotbiler.UnityDesignPatterns.CommandPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class CommandPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P07_Command";

        private const string ScenePath =
            SceneFolder + "/CommandDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P07_Command";

        private const string GridMaterialPath =
            MaterialFolder + "/M_Command_Grid.mat";

        private const string RobotMaterialPath =
            MaterialFolder + "/M_Command_Robot.mat";

        private const string PathMaterialPath =
            MaterialFolder + "/M_Command_Path.mat";

        private const string BeaconMaterialPath =
            MaterialFolder + "/M_Command_Beacon.mat";

        private const int GridWidth = 7;
        private const int GridHeight = 7;
        private const float CellSize = 1f;

        private static readonly Vector3 GridOrigin =
            new Vector3(-3f, 0.5f, -3f);

        [MenuItem("Unity Design Patterns/Build Demos/07 - Command Pattern")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            Material gridMaterial =
                GetOrCreateMaterial(
                    GridMaterialPath,
                    new Color(0.17f, 0.2f, 0.24f));

            Material robotMaterial =
                GetOrCreateMaterial(
                    RobotMaterialPath,
                    new Color(0.25f, 0.72f, 0.95f));

            Material pathMaterial =
                GetOrCreateUnlitMaterial(
                    PathMaterialPath,
                    new Color(1f, 0.72f, 0.15f));

            Material beaconMaterial =
                GetOrCreateMaterial(
                    BeaconMaterialPath,
                    new Color(0.25f, 1f, 0.55f));

            Camera camera =
                CreateCamera();

            Transform cameraAnchor =
                CreateReplayCameraAnchor();

            CreateLighting();

            CommandGridVisualizer grid =
                CreateGrid(gridMaterial, beaconMaterial);

            CommandRobotPresenter robot =
                CreateRobot(robotMaterial);

            CommandPathRenderer path =
                CreatePath(pathMaterial);

            CommandToolPresenter tool =
                CreateBeacon(beaconMaterial);

            CommandReplayRunner replay =
                CreateReplayRunner(
                    camera,
                    cameraAnchor,
                    robot,
                    grid,
                    path,
                    tool);

            CommandDemoController controller =
                CreateController(
                    robot,
                    grid,
                    path,
                    tool,
                    replay);

            CreateHud(controller);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(CommandPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            Selection.activeGameObject = controller.gameObject;

            Debug.Log(
                $"[{nameof(CommandPatternSceneBuilder)}] Command Pattern demo created at '{ScenePath}'.");
        }

        private static Camera CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();

            cameraObject.tag = "MainCamera";
            cameraObject.transform.position =
                new Vector3(8f, 10f, -9f);

            cameraObject.transform.rotation =
                Quaternion.Euler(47f, -38f, 0f);

            camera.fieldOfView = 55f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.025f, 0.035f, 0.05f);

            return camera;
        }

        private static Transform CreateReplayCameraAnchor()
        {
            var anchor =
                new GameObject("Replay Camera Anchor");

            anchor.transform.position =
                new Vector3(0f, 10.5f, 0f);

            anchor.transform.rotation =
                Quaternion.Euler(90f, 0f, 0f);

            return anchor.transform;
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
                Quaternion.Euler(55f, -32f, 0f);

            RenderSettings.ambientLight =
                new Color(0.18f, 0.2f, 0.24f);
        }

        private static CommandGridVisualizer CreateGrid(
            Material gridMaterial,
            Material beaconMaterial)
        {
            var gridRoot =
                new GameObject("Tactical Grid");

            var tiles =
                new Renderer[GridWidth * GridHeight];

            int index = 0;

            for (int y = 0; y < GridHeight; y++)
            {
                for (int x = 0; x < GridWidth; x++)
                {
                    GameObject tile =
                        GameObject.CreatePrimitive(
                            PrimitiveType.Cube);

                    tile.name = $"Cell ({x},{y})";
                    tile.transform.SetParent(gridRoot.transform);

                    tile.transform.position =
                        GridOrigin +
                        new Vector3(
                            x * CellSize,
                            -0.46f,
                            y * CellSize);

                    tile.transform.localScale =
                        new Vector3(
                            0.92f,
                            0.08f,
                            0.92f);

                    Renderer renderer =
                        tile.GetComponent<Renderer>();

                    renderer.sharedMaterial =
                        x == 3 && y == 5
                            ? beaconMaterial
                            : gridMaterial;

                    tiles[index++] = renderer;
                }
            }

            var visualizer =
                gridRoot.AddComponent<CommandGridVisualizer>();

            visualizer.Configure(
                tiles,
                GridWidth,
                GridHeight);

            return visualizer;
        }

        private static CommandRobotPresenter CreateRobot(
            Material material)
        {
            var robotRoot =
                new GameObject("Command Robot");

            GameObject body =
                GameObject.CreatePrimitive(
                    PrimitiveType.Capsule);

            body.name = "Robot Body";
            body.transform.SetParent(robotRoot.transform);
            body.transform.localPosition =
                new Vector3(0f, 0.45f, 0f);

            body.transform.localScale =
                new Vector3(0.55f, 0.55f, 0.55f);

            body.GetComponent<Renderer>().sharedMaterial =
                material;

            GameObject nose =
                GameObject.CreatePrimitive(
                    PrimitiveType.Cube);

            nose.name = "Facing Marker";
            nose.transform.SetParent(robotRoot.transform);
            nose.transform.localPosition =
                new Vector3(0f, 0.45f, 0.42f);

            nose.transform.localScale =
                new Vector3(0.18f, 0.16f, 0.38f);

            nose.GetComponent<Renderer>().sharedMaterial =
                material;

            Object.DestroyImmediate(
                nose.GetComponent<Collider>());

            var presenter =
                robotRoot.AddComponent<CommandRobotPresenter>();

            presenter.Configure(
                robotRoot.transform,
                GridOrigin,
                CellSize);

            return presenter;
        }

        private static CommandPathRenderer CreatePath(
            Material material)
        {
            var pathObject =
                new GameObject("Command History Path");

            LineRenderer line =
                pathObject.AddComponent<LineRenderer>();

            line.sharedMaterial = material;
            line.widthMultiplier = 0.07f;
            line.useWorldSpace = true;
            line.numCapVertices = 4;
            line.numCornerVertices = 3;

            var path =
                pathObject.AddComponent<CommandPathRenderer>();

            path.Configure(line);

            return path;
        }

        private static CommandToolPresenter CreateBeacon(
            Material material)
        {
            var root =
                new GameObject("Tool Beacon");

            root.transform.position =
                GridOrigin +
                new Vector3(
                    3f * CellSize,
                    0.25f,
                    5f * CellSize);

            GameObject beacon =
                GameObject.CreatePrimitive(
                    PrimitiveType.Cylinder);

            beacon.name = "Beacon";
            beacon.transform.SetParent(root.transform);
            beacon.transform.localPosition = Vector3.zero;
            beacon.transform.localScale =
                new Vector3(0.35f, 0.28f, 0.35f);

            beacon.GetComponent<Renderer>().sharedMaterial =
                material;

            Light light = root.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 4f;
            light.intensity = 2.2f;
            light.color = new Color(0.2f, 1f, 0.5f);
            light.enabled = false;

            ParticleSystem particles =
                root.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = 0.55f;
            main.startSpeed = 2.2f;
            main.startSize = 0.11f;
            main.startColor =
                new Color(0.25f, 1f, 0.55f);
            main.maxParticles = 80;

            var emission = particles.emission;
            emission.enabled = false;

            var shape = particles.shape;
            shape.shapeType =
                ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;

            var presenter =
                root.AddComponent<CommandToolPresenter>();

            presenter.Configure(light, particles);
            presenter.Apply(false, false);

            return presenter;
        }

        private static CommandReplayRunner CreateReplayRunner(
            Camera camera,
            Transform cameraAnchor,
            CommandRobotPresenter robot,
            CommandGridVisualizer grid,
            CommandPathRenderer path,
            CommandToolPresenter tool)
        {
            var replayObject =
                new GameObject("UniTask Replay Runner");

            var runner =
                replayObject.AddComponent<CommandReplayRunner>();

            runner.Configure(
                camera,
                cameraAnchor,
                robot,
                grid,
                path,
                tool);

            return runner;
        }

        private static CommandDemoController CreateController(
            CommandRobotPresenter robot,
            CommandGridVisualizer grid,
            CommandPathRenderer path,
            CommandToolPresenter tool,
            CommandReplayRunner replay)
        {
            var controllerObject =
                new GameObject("Command Demo Controller");

            AudioSource source =
                controllerObject.AddComponent<AudioSource>();

            source.playOnAwake = false;
            source.spatialBlend = 0f;

            var audio =
                controllerObject.AddComponent<CommandAudioFeedback>();

            audio.Configure(source);

            var controller =
                controllerObject.AddComponent<CommandDemoController>();

            controller.Configure(
                robot,
                grid,
                path,
                tool,
                replay,
                audio);

            return controller;
        }

        private static void CreateHud(
            CommandDemoController controller)
        {
            var hudObject =
                new GameObject("Command Demo HUD");

            var hud =
                hudObject.AddComponent<CommandDemoHud>();

            hud.Configure(controller);
        }

        private static Material GetOrCreateMaterial(
            string path,
            Color color)
        {
            Material material =
                AssetDatabase.LoadAssetAtPath<Material>(path);

            Shader shader = Shader.Find("Standard");

            if (shader == null)
            {
                throw new System.InvalidOperationException(
                    "Built-In Standard shader could not be found.");
            }

            if (material == null)
            {
                material = new Material(shader)
                {
                    color = color
                };

                AssetDatabase.CreateAsset(
                    material,
                    path);
            }
            else
            {
                material.shader = shader;
                material.color = color;
                EditorUtility.SetDirty(material);
            }

            return material;
        }

        private static Material GetOrCreateUnlitMaterial(
            string path,
            Color color)
        {
            Material material =
                AssetDatabase.LoadAssetAtPath<Material>(path);

            Shader shader = Shader.Find("Sprites/Default");

            if (shader == null)
            {
                return GetOrCreateMaterial(path, color);
            }

            if (material == null)
            {
                material = new Material(shader)
                {
                    color = color
                };

                AssetDatabase.CreateAsset(
                    material,
                    path);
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
