using System.Collections;
using Fotbiler.UnityDesignPatterns.StatePattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.StatePattern
{
    public sealed class StatePatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator Enemy_WhenTargetEntersDetection_ChangesToChase()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Target.position =
                fixture.Enemy.transform.position + Vector3.forward * 5f;

            yield return null;

            Assert.That(
                fixture.Enemy.CurrentState,
                Is.EqualTo(EnemyStateId.Chase));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator Enemy_WhenTargetEntersAttackRange_ChangesToAttack()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Target.position =
                fixture.Enemy.transform.position + Vector3.forward * 1f;

            yield return null;

            Assert.That(
                fixture.Enemy.CurrentState,
                Is.EqualTo(EnemyStateId.Attack));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator ChaseState_EnablesTrail()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Target.position =
                fixture.Enemy.transform.position + Vector3.forward * 5f;

            yield return null;

            Assert.That(fixture.Visuals.IsChaseTrailActive, Is.True);

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator AttackVisual_EmitsParticles()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Visuals.TriggerAttack();

            yield return null;

            Assert.That(
                fixture.Particles.particleCount,
                Is.GreaterThan(0));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator ResetDemo_ReturnsEnemyToIdleAndInitialPosition()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            Vector3 initial = fixture.Enemy.transform.position;

            fixture.Target.position =
                fixture.Enemy.transform.position + Vector3.forward * 1f;

            yield return null;

            fixture.Enemy.transform.position += Vector3.right * 2f;
            fixture.Enemy.ResetDemo();

            Assert.That(fixture.Enemy.CurrentState, Is.EqualTo(EnemyStateId.Idle));
            Assert.That(fixture.Enemy.transform.position, Is.EqualTo(initial));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator Enemy_WithoutTarget_LogsErrorAndDisablesItself()
        {
            var root = new GameObject("State Pattern Missing Target Test");
            var routeObject = new GameObject("Route");
            routeObject.transform.SetParent(root.transform);

            var line = routeObject.AddComponent<LineRenderer>();
            var route = routeObject.AddComponent<PatrolRoute>();

            Transform first = CreateWaypoint(root.transform, "A", Vector3.zero);
            Transform second = CreateWaypoint(root.transform, "B", Vector3.right);

            route.Configure(new[] { first, second }, line);

            StateEnemyVisuals visuals = CreateVisuals(root.transform, out _);

            var enemyObject = new GameObject("Enemy");
            enemyObject.transform.SetParent(root.transform);
            var enemy = enemyObject.AddComponent<StateEnemyController>();
            enemy.Configure(null, route, visuals);

            LogAssert.Expect(
                LogType.Error,
                "[StateEnemyController] A target Transform is required.");

            yield return null;

            Assert.That(enemy.enabled, Is.False);

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator PatrolRoute_WithTooFewWaypoints_LogsErrorAndDisables()
        {
            var root = new GameObject("Invalid Route Test");
            var line = root.AddComponent<LineRenderer>();
            var route = root.AddComponent<PatrolRoute>();
            Transform only = CreateWaypoint(root.transform, "Only", Vector3.zero);

            route.Configure(new[] { only }, line);

            LogAssert.Expect(
                LogType.Error,
                "[PatrolRoute] At least two waypoints are required.");

            yield return null;

            Assert.That(route.enabled, Is.False);

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator PlayerMovement_CharacterControllerStopsAtWall()
        {
            var root = new GameObject("Player Collision Test");

            GameObject wall =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            wall.name = "Wall";
            wall.transform.SetParent(root.transform);
            wall.transform.position = new Vector3(0f, 1f, 1.5f);
            wall.transform.localScale =
                new Vector3(4f, 2f, 0.25f);

            var playerObject =
                new GameObject("Player");

            playerObject.transform.SetParent(root.transform);
            playerObject.transform.position = Vector3.zero;

            CharacterController controller =
                playerObject.AddComponent<CharacterController>();

            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = Vector3.up;

            var player =
                playerObject.AddComponent<StateDemoPlayerController>();

            // Let Awake/Start run, then prevent keyboard-driven Update
            // from affecting this deterministic movement test.
            yield return null;
            player.enabled = false;

            // Make runtime-created collider transforms visible to Physics
            // before exercising CharacterController.Move.
            Physics.SyncTransforms();

            for (int i = 0; i < 100; i++)
            {
                player.Move(Vector2.up, 0.02f);
                yield return null;
            }

            Assert.That(
                playerObject.transform.position.z,
                Is.LessThan(1.2f));

            Assert.That(
                playerObject.transform.position.z,
                Is.GreaterThan(0f));

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator ChaseMovement_CharacterControllerStopsAtWall()
        {
            DemoFixture fixture = CreateFixture();

            GameObject wall =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            wall.name = "Wall";
            wall.transform.SetParent(fixture.Root.transform);
            wall.transform.position =
                new Vector3(0f, 1f, 1.5f);

            wall.transform.localScale =
                new Vector3(4f, 2f, 0.25f);

            fixture.Target.position =
                new Vector3(0f, 0f, 5f);

            for (int i = 0; i < 120; i++)
            {
                yield return null;
            }

            Assert.That(
                fixture.Enemy.CurrentState,
                Is.EqualTo(EnemyStateId.Chase));

            Assert.That(
                fixture.Enemy.transform.position.z,
                Is.LessThan(1.2f));

            Object.Destroy(fixture.Root);
        }

        private static DemoFixture CreateFixture()
        {
            var root = new GameObject("State Pattern Test Root");

            var targetObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            targetObject.name = "Target";
            targetObject.transform.SetParent(root.transform);
            targetObject.transform.position = new Vector3(20f, 0f, 20f);

            var routeObject = new GameObject("Patrol Route");
            routeObject.transform.SetParent(root.transform);
            var line = routeObject.AddComponent<LineRenderer>();
            var route = routeObject.AddComponent<PatrolRoute>();

            Transform first =
                CreateWaypoint(root.transform, "Waypoint A", new Vector3(-2f, 0f, 0f));
            Transform second =
                CreateWaypoint(root.transform, "Waypoint B", new Vector3(2f, 0f, 0f));

            route.Configure(new[] { first, second }, line);

            StateEnemyVisuals visuals =
                CreateVisuals(root.transform, out ParticleSystem particles);

            var enemyObject = new GameObject("Enemy");
            enemyObject.transform.SetParent(root.transform);
            enemyObject.transform.position = Vector3.zero;

            var enemy = enemyObject.AddComponent<StateEnemyController>();
            enemy.Configure(targetObject.transform, route, visuals);

            return new DemoFixture(
                root,
                targetObject.transform,
                enemy,
                visuals,
                particles);
        }

        private static Transform CreateWaypoint(
            Transform parent,
            string name,
            Vector3 position)
        {
            var waypoint = new GameObject(name);
            waypoint.transform.SetParent(parent);
            waypoint.transform.position = position;
            return waypoint.transform;
        }

        private static StateEnemyVisuals CreateVisuals(
            Transform parent,
            out ParticleSystem particles)
        {
            var visualObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visualObject.name = "Visuals";
            visualObject.transform.SetParent(parent);

            Renderer renderer = visualObject.GetComponent<Renderer>();
            Light light = visualObject.AddComponent<Light>();
            TrailRenderer trail = visualObject.AddComponent<TrailRenderer>();
            particles = visualObject.AddComponent<ParticleSystem>();

            var visuals = visualObject.AddComponent<StateEnemyVisuals>();
            visuals.Configure(
                visualObject.transform,
                renderer,
                light,
                trail,
                particles);

            return visuals;
        }

        private readonly struct DemoFixture
        {
            public DemoFixture(
                GameObject root,
                Transform target,
                StateEnemyController enemy,
                StateEnemyVisuals visuals,
                ParticleSystem particles)
            {
                Root = root;
                Target = target;
                Enemy = enemy;
                Visuals = visuals;
                Particles = particles;
            }

            public GameObject Root { get; }

            public Transform Target { get; }

            public StateEnemyController Enemy { get; }

            public StateEnemyVisuals Visuals { get; }

            public ParticleSystem Particles { get; }
        }
    }
}
