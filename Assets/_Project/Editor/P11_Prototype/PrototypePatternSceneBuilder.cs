using Fotbiler.UnityDesignPatterns.PrototypePattern;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class PrototypePatternSceneBuilder
    {
        private const string SceneFolder = "Assets/_Project/Demos/Scenes/P11_Prototype";
        private const string ScenePath = SceneFolder + "/PrototypeDemo.unity";
        private const string MaterialFolder = "Assets/_Project/Demos/Materials/P11_Prototype";
        private const string DataFolder = "Assets/_Project/Demos/Data/P11_Prototype";
        private const string SwiftAssetPath = DataFolder + "/DA_SwiftScout.asset";
        private const string BulwarkAssetPath = DataFolder + "/DA_BulwarkGuardian.asset";
        private const int CloneCapacity = 8;

        [MenuItem("Unity Design Patterns/Build Demos/11 - Prototype")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);
            EnsureFolder(DataFolder);

            DronePrototypeAsset swiftAsset = GetOrCreatePrototypeAsset(
                SwiftAssetPath,
                "Swift Scout",
                PrototypeFrameStyle.Capsule,
                0.82f,
                70,
                new[]
                {
                    new PrototypeModuleConfiguration("Pulse Drive", 18),
                    new PrototypeModuleConfiguration("Recon Lens", 12)
                });

            DronePrototypeAsset bulwarkAsset = GetOrCreatePrototypeAsset(
                BulwarkAssetPath,
                "Bulwark Guardian",
                PrototypeFrameStyle.Cube,
                1.12f,
                160,
                new[]
                {
                    new PrototypeModuleConfiguration("Barrier Core", 28),
                    new PrototypeModuleConfiguration("Anchor Plating", 22)
                });

            Material floorMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_Floor.mat",
                new Color(0.035f, 0.045f, 0.065f));
            Material platformMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_Platform.mat",
                new Color(0.17f, 0.2f, 0.27f));
            Material vaultMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_SourceVault.mat",
                new Color(0.12f, 0.16f, 0.23f));
            Material railMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_CloneRail.mat",
                new Color(0.12f, 0.5f, 0.68f));
            Material mutationMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_Mutation.mat",
                new Color(0.22f, 0.58f, 0.38f));
            Material swiftMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_Swift.mat",
                new Color(0.16f, 0.76f, 0.96f));
            Material bulwarkMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_Bulwark.mat",
                new Color(0.96f, 0.48f, 0.18f));
            Material moduleMaterial = GetOrCreateMaterial(
                MaterialFolder + "/M_Prototype_Module.mat",
                new Color(0.68f, 0.34f, 0.94f));

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            CreateCamera();
            CreateLighting();
            CreateFloor(floorMaterial);
            CreateBackWall(vaultMaterial);
            CreateSourceVault(
                swiftAsset.CreateRuntimePrototype(),
                bulwarkAsset.CreateRuntimePrototype(),
                swiftMaterial,
                bulwarkMaterial,
                platformMaterial,
                vaultMaterial);

            var originObject = new GameObject("Clone Gallery Origin");
            originObject.transform.position = new Vector3(0f, 1.05f, 0.25f);

            CreateCloneGallery(originObject.transform, platformMaterial, railMaterial);
            CreateMutationStation(platformMaterial, mutationMaterial);

            var labObject = new GameObject("Prototype Clone Lab");
            PrototypeCloneLab lab = labObject.AddComponent<PrototypeCloneLab>();
            lab.Configure(
                swiftAsset,
                bulwarkAsset,
                originObject.transform,
                swiftMaterial,
                bulwarkMaterial,
                moduleMaterial,
                CloneCapacity);

            CreateControls(lab);
            CreateHud(lab);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(PrototypePatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            AssetDatabase.SaveAssets();
            Selection.activeGameObject = labObject;
            Debug.Log(
                $"[{nameof(PrototypePatternSceneBuilder)}] Redesigned Prototype demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 8.7f, -17.2f);
            cameraObject.transform.rotation = Quaternion.Euler(23f, 0f, 0f);
            camera.fieldOfView = 50f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.008f, 0.014f, 0.026f);
        }

        private static void CreateLighting()
        {
            var directionalObject = new GameObject("Directional Light");
            Light directional = directionalObject.AddComponent<Light>();
            directional.type = LightType.Directional;
            directional.intensity = 0.9f;
            directionalObject.transform.rotation = Quaternion.Euler(52f, -34f, 0f);

            CreatePointLight(
                "Source Vault Light",
                new Vector3(-4.1f, 5.2f, 4.1f),
                new Color(0.22f, 0.66f, 1f),
                4.3f,
                10f);
            CreatePointLight(
                "Clone Gallery Light",
                new Vector3(0f, 4.8f, -1.8f),
                new Color(0.25f, 0.72f, 0.92f),
                3.2f,
                11f);
            CreatePointLight(
                "Mutation Light",
                new Vector3(5.3f, 4.4f, 1.25f),
                new Color(0.34f, 0.92f, 0.58f),
                4f,
                7f);

            RenderSettings.ambientLight = new Color(0.12f, 0.14f, 0.19f);
        }

        private static void CreatePointLight(
            string name,
            Vector3 position,
            Color color,
            float intensity,
            float range)
        {
            var lightObject = new GameObject(name);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            lightObject.transform.position = position;
        }

        private static void CreateFloor(Material material)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Prototype Laboratory Floor";
            floor.transform.position = new Vector3(0f, -0.38f, 0.5f);
            floor.transform.localScale = new Vector3(15f, 0.55f, 12.5f);
            ApplyMaterial(floor, material);
        }

        private static void CreateBackWall(Material material)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Prototype Laboratory Back Wall";
            wall.transform.position = new Vector3(0f, 3.2f, 6.65f);
            wall.transform.localScale = new Vector3(15f, 7f, 0.28f);
            ApplyMaterial(wall, material);
        }

        private static void CreateSourceVault(
            CombatDronePrototype swift,
            CombatDronePrototype bulwark,
            Material swiftMaterial,
            Material bulwarkMaterial,
            Material platformMaterial,
            Material vaultMaterial)
        {
            var root = new GameObject("Source Prototype Vault");
            root.transform.position = new Vector3(-4.25f, 0f, 4.35f);

            CreateBlock("Vault Base", root.transform, new Vector3(0f, 0.18f, 0f), new Vector3(4.3f, 0.35f, 2.6f), vaultMaterial);
            CreateBlock("Vault Left Pillar", root.transform, new Vector3(-2.05f, 2f, 0.55f), new Vector3(0.28f, 4f, 0.28f), vaultMaterial);
            CreateBlock("Vault Center Pillar", root.transform, new Vector3(0f, 2f, 0.55f), new Vector3(0.22f, 4f, 0.22f), vaultMaterial);
            CreateBlock("Vault Right Pillar", root.transform, new Vector3(2.05f, 2f, 0.55f), new Vector3(0.28f, 4f, 0.28f), vaultMaterial);
            CreateBlock("Vault Header", root.transform, new Vector3(0f, 3.9f, 0.55f), new Vector3(4.35f, 0.25f, 0.3f), vaultMaterial);

            CreateWorldLabel(
                "SOURCE PROTOTYPES",
                root.transform.position + new Vector3(0f, 4.05f, -0.15f),
                new Color(0.64f, 0.84f, 1f),
                0.13f,
                FontStyle.Bold);

            CreateSourceDisplay(
                root.transform,
                swift,
                new Vector3(-1.55f, 1.15f, -0.2f),
                swiftMaterial,
                platformMaterial,
                "1  SWIFT SCOUT",
                new Color(0.28f, 0.82f, 1f));

            CreateSourceDisplay(
                root.transform,
                bulwark,
                new Vector3(1.55f, 1.15f, -0.2f),
                bulwarkMaterial,
                platformMaterial,
                "2  BULWARK",
                new Color(1f, 0.58f, 0.28f));
        }

        private static void CreateSourceDisplay(
            Transform parent,
            CombatDronePrototype prototype,
            Vector3 localPosition,
            Material bodyMaterial,
            Material platformMaterial,
            string label,
            Color labelColor)
        {
            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            platform.name = $"{prototype.ModelName} Source Pedestal";
            platform.transform.SetParent(parent);
            platform.transform.localPosition = localPosition + Vector3.down * 0.82f;
            platform.transform.localScale = new Vector3(1.25f, 0.18f, 1.25f);
            ApplyMaterial(platform, platformMaterial);

            GameObject body = GameObject.CreatePrimitive(ToPrimitiveType(prototype.FrameStyle));
            body.name = $"{prototype.ModelName} Source Prototype";
            body.transform.SetParent(parent);
            body.transform.localPosition = localPosition;
            body.transform.localScale = Vector3.one * prototype.VisualScale;
            ApplyMaterial(body, bodyMaterial);

            CreateWorldLabel(
                label,
                parent.TransformPoint(localPosition + new Vector3(0f, 1.72f, -0.1f)),
                labelColor,
                0.092f,
                FontStyle.Bold);

            CreateWorldLabel(
                $"{prototype.Modules[0].DisplayName}  {prototype.Modules[0].Power}",
                parent.TransformPoint(localPosition + new Vector3(0f, -1.25f, -0.65f)),
                new Color(0.82f, 0.88f, 0.96f),
                0.068f,
                FontStyle.Normal);
        }

        private static void CreateCloneGallery(
            Transform cloneOrigin,
            Material slotMaterial,
            Material railMaterial)
        {
            CreateWorldLabel(
                "CLONE GALLERY",
                new Vector3(0f, 2.4f, -5.35f),
                new Color(0.42f, 0.84f, 1f),
                0.12f,
                FontStyle.Bold);

            for (int i = 0; i < CloneCapacity; i++)
            {
                Vector3 position = cloneOrigin.position + GetCloneSlotOffset(i, CloneCapacity);
                GameObject slot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                slot.name = $"Clone Slot {i + 1:00}";
                slot.transform.position = position + Vector3.down * 0.92f;
                slot.transform.localScale = new Vector3(0.82f, 0.08f, 0.82f);
                ApplyMaterial(slot, slotMaterial);

                CreateWorldLabel(
                    $"{i + 1:00}",
                    slot.transform.position + new Vector3(0f, 0.18f, -0.68f),
                    new Color(0.54f, 0.77f, 0.9f),
                    0.055f,
                    FontStyle.Bold);
            }

            CreateFlowRail(
                new Vector3(-4.15f, 0.12f, 3.1f),
                new Vector3(-1.9f, 0.12f, 0.45f),
                railMaterial);
            CreateFlowRail(
                new Vector3(-2.8f, 0.12f, 3.1f),
                new Vector3(1.9f, 0.12f, 0.45f),
                railMaterial);
        }

        private static void CreateMutationStation(
            Material platformMaterial,
            Material mutationMaterial)
        {
            var root = new GameObject("Mutation Verification Station");
            root.transform.position = new Vector3(5.25f, 0f, 1.55f);

            GameObject basePlatform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basePlatform.name = "Mutation Platform";
            basePlatform.transform.SetParent(root.transform);
            basePlatform.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            basePlatform.transform.localScale = new Vector3(1.65f, 0.22f, 1.65f);
            ApplyMaterial(basePlatform, platformMaterial);

            for (int i = 0; i < 3; i++)
            {
                GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ring.name = $"Mutation Ring {i + 1}";
                ring.transform.SetParent(root.transform);
                ring.transform.localPosition = new Vector3(0f, 0.65f + i * 0.72f, 0f);
                float size = 1.2f - i * 0.16f;
                ring.transform.localScale = new Vector3(size, 0.07f, size);
                ApplyMaterial(ring, mutationMaterial);
            }

            CreateWorldLabel(
                "MUTATION TEST",
                root.transform.position + new Vector3(0f, 3.2f, 0f),
                new Color(0.48f, 1f, 0.68f),
                0.105f,
                FontStyle.Bold);
            CreateWorldLabel(
                "U  upgrades latest clone only",
                root.transform.position + new Vector3(0f, 2.75f, 0f),
                new Color(0.78f, 0.94f, 0.84f),
                0.064f,
                FontStyle.Normal);
            CreateWorldLabel(
                "source stays unchanged",
                root.transform.position + new Vector3(0f, 2.43f, 0f),
                new Color(0.66f, 0.8f, 0.72f),
                0.056f,
                FontStyle.Normal);
        }

        private static void CreateFlowRail(Vector3 start, Vector3 end, Material material)
        {
            Vector3 midpoint = (start + end) * 0.5f;
            Vector3 direction = end - start;

            GameObject rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = "Clone Transfer Rail";
            rail.transform.position = midpoint;
            rail.transform.localScale = new Vector3(0.09f, 0.05f, direction.magnitude);
            rail.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            ApplyMaterial(rail, material);
        }

        private static Vector3 GetCloneSlotOffset(int index, int capacity)
        {
            if (capacity <= 1)
            {
                return new Vector3(0f, 0f, -3.6f);
            }

            float t = index / (float)(capacity - 1);
            float angle = Mathf.Lerp(-68f, 68f, t) * Mathf.Deg2Rad;
            const float radius = 4.65f;

            return new Vector3(
                Mathf.Sin(angle) * radius,
                0f,
                -Mathf.Cos(angle) * radius);
        }

        private static void CreateBlock(
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(parent);
            block.transform.localPosition = localPosition;
            block.transform.localScale = localScale;
            ApplyMaterial(block, material);
        }

        private static void CreateControls(PrototypeCloneLab lab)
        {
            var controlsObject = new GameObject("Prototype Demo Controls");
            PrototypeDemoControls controls = controlsObject.AddComponent<PrototypeDemoControls>();
            controls.Configure(lab);
        }

        private static void CreateHud(PrototypeCloneLab lab)
        {
            var hudObject = new GameObject("Prototype Demo HUD");
            PrototypeDemoHud hud = hudObject.AddComponent<PrototypeDemoHud>();
            hud.Configure(lab);
        }

        private static void CreateWorldLabel(
            string text,
            Vector3 position,
            Color color,
            float characterSize,
            FontStyle fontStyle)
        {
            var labelObject = new GameObject($"Label - {text}");
            labelObject.transform.position = position;
            labelObject.transform.rotation = Quaternion.identity;

            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = text;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 44;
            label.characterSize = characterSize;
            label.fontStyle = fontStyle;
            label.color = color;
            label.lineSpacing = 1f;
        }

        private static DronePrototypeAsset GetOrCreatePrototypeAsset(
            string path,
            string modelName,
            PrototypeFrameStyle frameStyle,
            float scale,
            int integrity,
            PrototypeModuleConfiguration[] modules)
        {
            DronePrototypeAsset asset = AssetDatabase.LoadAssetAtPath<DronePrototypeAsset>(path);

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<DronePrototypeAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Configure(modelName, frameStyle, scale, integrity, modules);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static Material GetOrCreateMaterial(string path, Color color)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null)
                {
                    throw new System.InvalidOperationException("The built-in Standard shader is required.");
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static PrimitiveType ToPrimitiveType(PrototypeFrameStyle frameStyle)
        {
            switch (frameStyle)
            {
                case PrototypeFrameStyle.Capsule:
                    return PrimitiveType.Capsule;
                case PrototypeFrameStyle.Cube:
                    return PrimitiveType.Cube;
                case PrototypeFrameStyle.Sphere:
                    return PrimitiveType.Sphere;
                default:
                    throw new System.ArgumentOutOfRangeException(
                        nameof(frameStyle), frameStyle, "Unsupported prototype frame style.");
            }
        }

        private static void ApplyMaterial(GameObject target, Material material)
        {
            Renderer renderer = target.GetComponent<Renderer>();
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
