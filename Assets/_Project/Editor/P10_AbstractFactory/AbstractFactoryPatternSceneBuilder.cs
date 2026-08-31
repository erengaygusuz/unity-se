using Fotbiler.UnityDesignPatterns.AbstractFactoryPattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class AbstractFactoryPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P10_AbstractFactory";

        private const string ScenePath =
            SceneFolder + "/AbstractFactoryDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P10_AbstractFactory";

        private const string FloorMaterialPath =
            MaterialFolder + "/M_AbstractFactory_Floor.mat";

        private const string FantasyUnitMaterialPath =
            MaterialFolder + "/M_AbstractFactory_Fantasy_Unit.mat";

        private const string FantasyWeaponMaterialPath =
            MaterialFolder + "/M_AbstractFactory_Fantasy_Weapon.mat";

        private const string FantasyAbilityMaterialPath =
            MaterialFolder + "/M_AbstractFactory_Fantasy_Ability.mat";

        private const string SciFiUnitMaterialPath =
            MaterialFolder + "/M_AbstractFactory_SciFi_Unit.mat";

        private const string SciFiWeaponMaterialPath =
            MaterialFolder + "/M_AbstractFactory_SciFi_Weapon.mat";

        private const string SciFiAbilityMaterialPath =
            MaterialFolder + "/M_AbstractFactory_SciFi_Ability.mat";

        private const string StationMaterialPath =
            MaterialFolder + "/M_AbstractFactory_Station.mat";

        [MenuItem(
            "Unity Design Patterns/Build Demos/10 - Abstract Factory")]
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
                    new Color(0.07f, 0.08f, 0.1f));

            Material station =
                GetOrCreateMaterial(
                    StationMaterialPath,
                    new Color(0.24f, 0.26f, 0.32f));

            Material fantasyUnit =
                GetOrCreateMaterial(
                    FantasyUnitMaterialPath,
                    new Color(0.85f, 0.62f, 0.24f));

            Material fantasyWeapon =
                GetOrCreateMaterial(
                    FantasyWeaponMaterialPath,
                    new Color(0.72f, 0.48f, 0.18f));

            Material fantasyAbility =
                GetOrCreateMaterial(
                    FantasyAbilityMaterialPath,
                    new Color(0.34f, 0.86f, 0.54f));

            Material sciFiUnit =
                GetOrCreateMaterial(
                    SciFiUnitMaterialPath,
                    new Color(0.22f, 0.72f, 0.98f));

            Material sciFiWeapon =
                GetOrCreateMaterial(
                    SciFiWeaponMaterialPath,
                    new Color(0.18f, 0.38f, 0.95f));

            Material sciFiAbility =
                GetOrCreateMaterial(
                    SciFiAbilityMaterialPath,
                    new Color(0.78f, 0.42f, 0.98f));

            CreateCamera();
            CreateLighting();
            CreateFloor(floor);

            AbstractFactoryFamilyStation fantasyStation =
                CreateFamilyStation(
                    "Fantasy Workshop",
                    -3.6f,
                    new FantasyCombatKitFactory(),
                    station,
                    fantasyUnit,
                    fantasyWeapon,
                    fantasyAbility,
                    new Color(1f, 0.66f, 0.28f));

            AbstractFactoryFamilyStation sciFiStation =
                CreateFamilyStation(
                    "Sci-Fi Lab",
                    3.6f,
                    new SciFiCombatKitFactory(),
                    station,
                    sciFiUnit,
                    sciFiWeapon,
                    sciFiAbility,
                    new Color(0.28f, 0.72f, 1f));

            CreateInstructionBoard();
            CreateLegendLabels();
            CreateControls(
                fantasyStation,
                sciFiStation);

            CreateHud(
                fantasyStation,
                sciFiStation);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(
                    scene,
                    ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(AbstractFactoryPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");

                return;
            }

            Selection.activeGameObject =
                fantasyStation.gameObject;

            Debug.Log(
                $"[{nameof(AbstractFactoryPatternSceneBuilder)}] Abstract Factory demo created at '{ScenePath}'.");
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
                new Vector3(0f, 8.2f, -14.5f);

            cameraObject.transform.rotation =
                Quaternion.Euler(24f, 0f, 0f);

            camera.fieldOfView = 54f;
            camera.clearFlags =
                CameraClearFlags.SolidColor;

            camera.backgroundColor =
                new Color(0.018f, 0.022f, 0.034f);
        }

        private static void CreateLighting()
        {
            var lightObject =
                new GameObject("Directional Light");

            Light light =
                lightObject.AddComponent<Light>();

            light.type = LightType.Directional;
            light.intensity = 1.1f;

            lightObject.transform.rotation =
                Quaternion.Euler(52f, -18f, 0f);

            RenderSettings.ambientLight =
                new Color(0.17f, 0.18f, 0.22f);
        }

        private static void CreateFloor(
            Material material)
        {
            GameObject floor =
                GameObject.CreatePrimitive(
                    PrimitiveType.Plane);

            floor.name = "Abstract Factory Floor";
            floor.transform.localScale =
                new Vector3(1.45f, 1f, 1.05f);

            floor.GetComponent<Renderer>()
                .sharedMaterial = material;
        }

        private static AbstractFactoryFamilyStation CreateFamilyStation(
            string stationName,
            float x,
            ICombatKitFactory factory,
            Material stationMaterial,
            Material unitMaterial,
            Material weaponMaterial,
            Material abilityMaterial,
            Color lightColor)
        {
            var root =
                new GameObject(stationName);

            root.transform.position =
                new Vector3(x, 0f, 1f);

            GameObject platform =
                GameObject.CreatePrimitive(
                    PrimitiveType.Cube);

            platform.name = "Family Platform";
            platform.transform.SetParent(root.transform);
            platform.transform.localPosition =
                new Vector3(0f, 0.18f, 0f);

            platform.transform.localScale =
                new Vector3(3.2f, 0.35f, 2.3f);

            platform.GetComponent<Renderer>()
                .sharedMaterial = stationMaterial;

            var assemblyPoint =
                new GameObject("Assembly Point");

            assemblyPoint.transform.SetParent(root.transform);
            assemblyPoint.transform.localPosition =
                new Vector3(0f, 1.45f, 0f);

            var lightObject =
                new GameObject("Family Light");

            lightObject.transform.SetParent(root.transform);
            lightObject.transform.localPosition =
                new Vector3(0f, 3f, -0.2f);

            Light light =
                lightObject.AddComponent<Light>();

            light.type = LightType.Point;
            light.range = 5.5f;
            light.intensity = 1.55f;
            light.color = lightColor;

            AbstractFactoryFamilyStation station =
                root.AddComponent<AbstractFactoryFamilyStation>();

            station.Configure(
                factory,
                assemblyPoint.transform,
                unitMaterial,
                weaponMaterial,
                abilityMaterial,
                light,
                3f);

            return station;
        }

        private static void CreateInstructionBoard()
        {
            var boardObject =
                new GameObject("Abstract Factory Explanation");

            boardObject.transform.position =
                new Vector3(0f, 5.25f, 5.35f);

            TextMesh text =
                boardObject.AddComponent<TextMesh>();

            text.text =
                "ABSTRACT FACTORY\n" +
                "ICombatKitFactory\n" +
                "  creates compatible family\n" +
                "Unit + Weapon + Ability";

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

        private static void CreateLegendLabels()
        {
            CreateLabel(
                "Fantasy Workshop\nKnight / Archer / Cleric",
                new Vector3(-3.6f, 2.3f, 3.2f),
                new Color(1f, 0.76f, 0.35f));

            CreateLabel(
                "Sci-Fi Lab\nMarine / Sniper / Medic",
                new Vector3(3.6f, 2.3f, 3.2f),
                new Color(0.38f, 0.78f, 1f));
        }

        private static void CreateLabel(
            string value,
            Vector3 position,
            Color color)
        {
            var labelObject =
                new GameObject("Factory Label");

            labelObject.transform.position = position;

            TextMesh text =
                labelObject.AddComponent<TextMesh>();

            text.text = value;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 36;
            text.characterSize = 0.11f;
            text.color = color;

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
            AbstractFactoryFamilyStation fantasy,
            AbstractFactoryFamilyStation sciFi)
        {
            var controlsObject =
                new GameObject("Demo Controls");

            AbstractFactoryDemoControls controls =
                controlsObject.AddComponent<AbstractFactoryDemoControls>();

            controls.Configure(
                fantasy,
                sciFi);
        }

        private static void CreateHud(
            AbstractFactoryFamilyStation fantasy,
            AbstractFactoryFamilyStation sciFi)
        {
            var hudObject =
                new GameObject("Demo HUD");

            AbstractFactoryDemoHud hud =
                hudObject.AddComponent<AbstractFactoryDemoHud>();

            hud.Configure(
                fantasy,
                sciFi);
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
