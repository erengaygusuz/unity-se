using Fotbiler.UnityDesignPatterns.StrategyPattern;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.Editor
{
    public static class StrategyPatternSceneBuilder
    {
        private const string SceneFolder =
            "Assets/_Project/Demos/Scenes/P06_Strategy";

        private const string ScenePath =
            SceneFolder + "/StrategyDemo.unity";

        private const string MaterialFolder =
            "Assets/_Project/Demos/Materials/P06_Strategy";

        private const string AnimationFolder =
            "Assets/_Project/Demos/Animations/P06_Strategy";

        private const string GroundMaterialPath =
            MaterialFolder + "/M_Strategy_Ground.mat";

        private const string TurretMaterialPath =
            MaterialFolder + "/M_Strategy_Turret.mat";

        private const string TargetMaterialPath =
            MaterialFolder + "/M_Strategy_Target.mat";

        private const string ProjectileMaterialPath =
            MaterialFolder + "/M_Strategy_Projectile.mat";

        private const string RecoilClipPath =
            AnimationFolder + "/StrategyRecoil.anim";

        private const string AnimatorControllerPath =
            AnimationFolder + "/StrategyTurret.controller";

        [MenuItem("Unity Design Patterns/Build Demos/06 - Strategy Pattern")]
        public static void Build()
        {
            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);
            EnsureFolder(AnimationFolder);

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            Material ground =
                GetOrCreateMaterial(
                    GroundMaterialPath,
                    new Color(0.12f, 0.13f, 0.16f));

            Material turret =
                GetOrCreateMaterial(
                    TurretMaterialPath,
                    new Color(0.18f, 0.48f, 0.75f));

            Material target =
                GetOrCreateMaterial(
                    TargetMaterialPath,
                    new Color(0.82f, 0.28f, 0.22f));

            Material projectile =
                GetOrCreateMaterial(
                    ProjectileMaterialPath,
                    new Color(1f, 0.72f, 0.16f));

            RuntimeAnimatorController animatorController =
                CreateRecoilAnimatorController();

            CreateCamera();
            CreateLight();
            CreateRange(ground);

            Rigidbody[] targets =
                CreateTargets(target);

            StrategyTargetResetter resetter =
                CreateTargetResetter(targets);

            StrategyWeaponController weapon =
                CreateTurret(
                    turret,
                    projectile,
                    animatorController,
                    resetter);

            CreateControls(weapon);
            CreateHud(weapon);

            EditorSceneManager.MarkSceneDirty(scene);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError(
                    $"[{nameof(StrategyPatternSceneBuilder)}] Failed to save scene at '{ScenePath}'.");
                return;
            }

            Selection.activeGameObject = weapon.gameObject;

            Debug.Log(
                $"[{nameof(StrategyPatternSceneBuilder)}] Strategy Pattern demo created at '{ScenePath}'.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();

            cameraObject.tag = "MainCamera";
            cameraObject.transform.position =
                new Vector3(0f, 8.5f, -12f);

            cameraObject.transform.rotation =
                Quaternion.Euler(25f, 0f, 0f);

            camera.fieldOfView = 55f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.025f, 0.03f, 0.045f);
        }

        private static void CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;

            lightObject.transform.rotation =
                Quaternion.Euler(48f, -28f, 0f);

            RenderSettings.ambientLight =
                new Color(0.2f, 0.21f, 0.24f);
        }

        private static void CreateRange(Material material)
        {
            GameObject floor =
                GameObject.CreatePrimitive(PrimitiveType.Plane);

            floor.name = "Firing Range";
            floor.transform.localScale =
                new Vector3(1.3f, 1f, 1.6f);

            floor.GetComponent<Renderer>().sharedMaterial =
                material;

            GameObject backstop =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            backstop.name = "Backstop";
            backstop.transform.position =
                new Vector3(0f, 2f, 7f);

            backstop.transform.localScale =
                new Vector3(14f, 4f, 0.35f);

            backstop.GetComponent<Renderer>().sharedMaterial =
                material;
        }

        private static Rigidbody[] CreateTargets(Material material)
        {
            Vector3[] positions =
            {
                new Vector3(-3.4f, 1f, 3.7f),
                new Vector3(-1.7f, 1f, 4.4f),
                new Vector3(0f, 1f, 4.8f),
                new Vector3(1.7f, 1f, 4.4f),
                new Vector3(3.4f, 1f, 3.7f)
            };

            var bodies = new Rigidbody[positions.Length];

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject target =
                    GameObject.CreatePrimitive(PrimitiveType.Cube);

                target.name = $"Physics Target {i + 1}";
                target.transform.position = positions[i];
                target.transform.localScale =
                    new Vector3(0.9f, 1.8f, 0.45f);

                target.GetComponent<Renderer>().sharedMaterial =
                    material;

                Rigidbody body =
                    target.AddComponent<Rigidbody>();

                body.useGravity = false;
                body.mass = 1f;
                body.constraints =
                    RigidbodyConstraints.FreezePositionY;

                bodies[i] = body;
            }

            return bodies;
        }

        private static StrategyTargetResetter CreateTargetResetter(
            Rigidbody[] targets)
        {
            var resetObject =
                new GameObject("Target Resetter");

            var resetter =
                resetObject.AddComponent<StrategyTargetResetter>();

            resetter.Configure(targets);

            return resetter;
        }

        private static StrategyWeaponController CreateTurret(
            Material turretMaterial,
            Material projectileMaterial,
            RuntimeAnimatorController animatorController,
            StrategyTargetResetter resetter)
        {
            var turretRoot = new GameObject("Strategy Turret");
            turretRoot.transform.position =
                new Vector3(0f, 0f, -5f);

            GameObject baseObject =
                GameObject.CreatePrimitive(PrimitiveType.Cylinder);

            baseObject.name = "Base";
            baseObject.transform.SetParent(turretRoot.transform);
            baseObject.transform.localPosition =
                new Vector3(0f, 0.45f, 0f);

            baseObject.transform.localScale =
                new Vector3(1.2f, 0.45f, 1.2f);

            baseObject.GetComponent<Renderer>().sharedMaterial =
                turretMaterial;

            GameObject barrel =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            barrel.name = "Barrel";
            barrel.transform.SetParent(turretRoot.transform);
            barrel.transform.localPosition =
                new Vector3(0f, 1.15f, 0.75f);

            barrel.transform.localScale =
                new Vector3(0.42f, 0.36f, 1.65f);

            barrel.GetComponent<Renderer>().sharedMaterial =
                turretMaterial;

            var muzzleObject =
                new GameObject("Muzzle");

            muzzleObject.transform.SetParent(turretRoot.transform);
            muzzleObject.transform.localPosition =
                new Vector3(0f, 1.15f, 1.72f);

            muzzleObject.transform.localRotation =
                Quaternion.identity;

            Animator animator =
                turretRoot.AddComponent<Animator>();

            animator.runtimeAnimatorController =
                animatorController;

            var visuals =
                turretRoot.AddComponent<StrategyWeaponVisuals>();

            visuals.Configure(animator);

            StrategyProjectile template =
                CreateProjectileTemplate(
                    turretRoot.transform,
                    projectileMaterial);

            var weapon =
                turretRoot.AddComponent<StrategyWeaponController>();

            weapon.Configure(
                muzzleObject.transform,
                template,
                visuals,
                resetter);

            return weapon;
        }

        private static StrategyProjectile CreateProjectileTemplate(
            Transform parent,
            Material material)
        {
            GameObject projectileObject =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            projectileObject.name = "Projectile Template";
            projectileObject.transform.SetParent(parent);
            projectileObject.transform.localPosition =
                new Vector3(0f, -10f, 0f);

            projectileObject.transform.localScale =
                Vector3.one * 0.22f;

            projectileObject.GetComponent<Renderer>().sharedMaterial =
                material;

            Rigidbody body =
                projectileObject.AddComponent<Rigidbody>();

            body.useGravity = false;
            body.mass = 0.12f;
            body.collisionDetectionMode =
                CollisionDetectionMode.ContinuousDynamic;

            var projectile =
                projectileObject.AddComponent<StrategyProjectile>();

            projectileObject.SetActive(false);

            return projectile;
        }

        private static void CreateControls(
            StrategyWeaponController weapon)
        {
            var controlsObject =
                new GameObject("Demo Controls");

            var controls =
                controlsObject.AddComponent<StrategyDemoControls>();

            controls.Configure(weapon);
        }

        private static void CreateHud(
            StrategyWeaponController weapon)
        {
            var hudObject =
                new GameObject("Strategy Demo HUD");

            var hud =
                hudObject.AddComponent<StrategyDemoHud>();

            hud.Configure(weapon);
        }

        private static RuntimeAnimatorController
            CreateRecoilAnimatorController()
        {
            AssetDatabase.DeleteAsset(RecoilClipPath);
            AssetDatabase.DeleteAsset(AnimatorControllerPath);

            var clip = new AnimationClip
            {
                name = "Strategy Recoil"
            };

            var curve = new AnimationCurve(
                new Keyframe(0f, 0.75f),
                new Keyframe(0.05f, 0.38f),
                new Keyframe(0.16f, 0.75f));

            clip.SetCurve(
                "Barrel",
                typeof(Transform),
                "m_LocalPosition.z",
                curve);

            AssetDatabase.CreateAsset(
                clip,
                RecoilClipPath);

            AnimatorController controller =
                AnimatorController.CreateAnimatorControllerAtPath(
                    AnimatorControllerPath);

            controller.AddParameter(
                "Fire",
                AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine machine =
                controller.layers[0].stateMachine;

            AnimatorState idle =
                machine.AddState("Idle");

            AnimatorState recoil =
                machine.AddState("Recoil");

            recoil.motion = clip;
            machine.defaultState = idle;

            AnimatorStateTransition toRecoil =
                idle.AddTransition(recoil);

            toRecoil.hasExitTime = false;
            toRecoil.duration = 0f;
            toRecoil.AddCondition(
                AnimatorConditionMode.If,
                0f,
                "Fire");

            AnimatorStateTransition toIdle =
                recoil.AddTransition(idle);

            toIdle.hasExitTime = true;
            toIdle.exitTime = 1f;
            toIdle.duration = 0.02f;

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();

            return controller;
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
