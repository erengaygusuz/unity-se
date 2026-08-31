using System.Collections;
using Fotbiler.UnityDesignPatterns.CommandPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.CommandPattern
{
    public sealed class CommandPatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator Presenter_ApplyPoseMovesRobotToGridCell()
        {
            var root = new GameObject("Presenter Test");
            var presenter =
                root.AddComponent<CommandRobotPresenter>();

            presenter.Configure(
                root.transform,
                Vector3.zero,
                1f);

            presenter.ApplyPose(
                new RobotPose(
                    2,
                    3,
                    GridDirection.East));

            Assert.That(
                root.transform.position,
                Is.EqualTo(new Vector3(2f, 0f, 3f)));

            Assert.That(
                root.transform.eulerAngles.y,
                Is.EqualTo(90f).Within(0.1f));

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator GridVisualizer_HighlightsCurrentCell()
        {
            var root = new GameObject("Grid Test");
            var tiles = new Renderer[4];

            for (int i = 0; i < 4; i++)
            {
                GameObject tile =
                    GameObject.CreatePrimitive(PrimitiveType.Cube);

                tile.transform.SetParent(root.transform);
                tiles[i] = tile.GetComponent<Renderer>();
            }

            var grid =
                root.AddComponent<CommandGridVisualizer>();

            grid.Configure(tiles, 2, 2);

            yield return null;

            grid.Highlight(
                new RobotPose(
                    1,
                    1,
                    GridDirection.North));

            Assert.That(grid.HighlightedIndex, Is.EqualTo(3));

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator PathRenderer_AppendsPoints()
        {
            var root = new GameObject("Path Test");
            LineRenderer line = root.AddComponent<LineRenderer>();
            var path = root.AddComponent<CommandPathRenderer>();
            path.Configure(line);

            yield return null;

            path.Append(Vector3.zero);
            path.Append(Vector3.forward);

            Assert.That(path.PointCount, Is.EqualTo(2));

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator ToolPresenter_ReflectsToolState()
        {
            var root = new GameObject("Tool Presenter Test");
            Light light = root.AddComponent<Light>();
            ParticleSystem particles =
                root.AddComponent<ParticleSystem>();

            var presenter =
                root.AddComponent<CommandToolPresenter>();

            presenter.Configure(light, particles);

            presenter.Apply(true, true);

            Assert.That(presenter.IsVisuallyActive, Is.True);
            Assert.That(particles.particleCount, Is.GreaterThan(0));

            presenter.Apply(false, false);

            Assert.That(presenter.IsVisuallyActive, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator DemoController_ExecuteUndoRedoUpdatesPose()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            RobotPose initial = fixture.Controller.CurrentPose;

            Assert.That(
                fixture.Controller.ExecuteForward(),
                Is.True);

            Assert.That(
                fixture.Controller.CurrentPose.Y,
                Is.EqualTo(initial.Y + 1));

            Assert.That(fixture.Controller.Undo(), Is.True);
            Assert.That(
                fixture.Controller.CurrentPose,
                Is.EqualTo(initial));

            Assert.That(fixture.Controller.Redo(), Is.True);
            Assert.That(
                fixture.Controller.CurrentPose.Y,
                Is.EqualTo(initial.Y + 1));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator DemoController_CommandUpdatesPath()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            int before = fixture.Path.PointCount;

            fixture.Controller.ExecuteForward();

            Assert.That(
                fixture.Path.PointCount,
                Is.EqualTo(before + 1));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator Replay_ExecutesRecordedCommandsInOrder()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Replay.SetTimings(0f, 0.01f, 0f);

            fixture.Controller.ExecuteForward();
            fixture.Controller.ExecuteTurnRight();
            fixture.Controller.ExecuteForward();

            RobotPose expected =
                fixture.Controller.CurrentPose;

            Assert.That(
                fixture.Controller.StartReplay(),
                Is.True);

            while (fixture.Controller.IsReplaying)
            {
                yield return null;
            }

            Assert.That(
                fixture.Controller.ReplayCompletedCommandCount,
                Is.EqualTo(3));

            Assert.That(
                fixture.Controller.CurrentPose,
                Is.EqualTo(expected));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator Replay_BlocksManualCommandsWhileRunning()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Replay.SetTimings(0.04f, 0.04f, 0f);

            fixture.Controller.ExecuteForward();
            fixture.Controller.ExecuteTurnRight();

            Assert.That(
                fixture.Controller.StartReplay(),
                Is.True);

            yield return null;

            Assert.That(
                fixture.Controller.CanAcceptCommands,
                Is.False);

            Assert.That(
                fixture.Controller.ExecuteForward(),
                Is.False);

            fixture.Controller.CancelReplay();

            while (fixture.Controller.IsReplaying)
            {
                yield return null;
            }

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator CancelReplay_RestoresPreReplayPose()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Replay.SetTimings(0.08f, 0.08f, 0f);

            fixture.Controller.ExecuteForward();
            fixture.Controller.ExecuteForward();
            fixture.Controller.ExecuteTurnRight();

            RobotPose beforeReplay =
                fixture.Controller.CurrentPose;

            fixture.Controller.StartReplay();

            yield return null;

            Assert.That(
                fixture.Controller.CancelReplay(),
                Is.True);

            while (fixture.Controller.IsReplaying)
            {
                yield return null;
            }

            Assert.That(
                fixture.Controller.CurrentPose,
                Is.EqualTo(beforeReplay));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator ReplayCamera_EntersAndLeavesReplayMode()
        {
            DemoFixture fixture = CreateFixture();

            yield return null;

            fixture.Replay.SetTimings(0.03f, 0.03f, 0.01f);

            fixture.Controller.ExecuteForward();
            fixture.Controller.ExecuteTurnRight();

            fixture.Controller.StartReplay();

            bool enteredReplayMode = false;

            while (fixture.Controller.IsReplaying)
            {
                if (fixture.Replay.IsCameraInReplayMode)
                {
                    enteredReplayMode = true;
                }

                yield return null;
            }

            Assert.That(enteredReplayMode, Is.True);
            Assert.That(
                fixture.Replay.IsCameraInReplayMode,
                Is.False);

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator ReplayRunner_MissingCameraLogsErrorAndDisables()
        {
            var root = new GameObject("Invalid Replay Test");
            var runner = root.AddComponent<CommandReplayRunner>();

            LogAssert.Expect(
                LogType.Error,
                "[CommandReplayRunner] A replay Camera is required.");

            yield return null;

            Assert.That(runner.enabled, Is.False);

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator DemoController_MissingDependenciesLogsErrorAndDisables()
        {
            var root = new GameObject("Invalid Command Demo Test");
            var controller =
                root.AddComponent<CommandDemoController>();

            LogAssert.Expect(
                LogType.Error,
                "[CommandDemoController] Demo dependencies are incomplete.");

            yield return null;

            Assert.That(controller.enabled, Is.False);

            Object.Destroy(root);
        }

        private static DemoFixture CreateFixture()
        {
            var root =
                new GameObject("Command Pattern Fixture");

            var robotObject =
                new GameObject("Robot");

            robotObject.transform.SetParent(root.transform);

            var presenter =
                robotObject.AddComponent<CommandRobotPresenter>();

            presenter.Configure(
                robotObject.transform,
                Vector3.zero,
                1f);

            var gridObject = new GameObject("Grid");
            gridObject.transform.SetParent(root.transform);

            var tiles = new Renderer[49];

            for (int i = 0; i < tiles.Length; i++)
            {
                GameObject tile =
                    GameObject.CreatePrimitive(PrimitiveType.Cube);

                tile.transform.SetParent(gridObject.transform);
                tile.transform.localScale =
                    new Vector3(0.9f, 0.05f, 0.9f);

                tiles[i] = tile.GetComponent<Renderer>();
            }

            var grid =
                gridObject.AddComponent<CommandGridVisualizer>();

            grid.Configure(tiles, 7, 7);

            var pathObject =
                new GameObject("Path");

            pathObject.transform.SetParent(root.transform);

            LineRenderer line =
                pathObject.AddComponent<LineRenderer>();

            var path =
                pathObject.AddComponent<CommandPathRenderer>();

            path.Configure(line);

            var toolObject =
                new GameObject("Tool");

            toolObject.transform.SetParent(root.transform);

            Light light = toolObject.AddComponent<Light>();
            ParticleSystem particles =
                toolObject.AddComponent<ParticleSystem>();

            var toolPresenter =
                toolObject.AddComponent<CommandToolPresenter>();

            toolPresenter.Configure(light, particles);

            var cameraObject =
                new GameObject("Replay Camera");

            cameraObject.transform.SetParent(root.transform);

            Camera camera =
                cameraObject.AddComponent<Camera>();

            cameraObject.AddComponent<AudioListener>();

            cameraObject.transform.position =
                new Vector3(4f, 6f, -6f);

            var anchorObject =
                new GameObject("Replay Anchor");

            anchorObject.transform.SetParent(root.transform);
            anchorObject.transform.position =
                new Vector3(3f, 9f, 3f);

            anchorObject.transform.rotation =
                Quaternion.Euler(90f, 0f, 0f);

            var replayObject =
                new GameObject("Replay");

            replayObject.transform.SetParent(root.transform);

            var replay =
                replayObject.AddComponent<CommandReplayRunner>();

            replay.Configure(
                camera,
                anchorObject.transform,
                presenter,
                grid,
                path,
                toolPresenter);

            var controllerObject =
                new GameObject("Controller");

            controllerObject.transform.SetParent(root.transform);

            AudioSource source =
                controllerObject.AddComponent<AudioSource>();

            var audio =
                controllerObject.AddComponent<CommandAudioFeedback>();

            audio.Configure(source);

            var controller =
                controllerObject.AddComponent<CommandDemoController>();

            controller.Configure(
                presenter,
                grid,
                path,
                toolPresenter,
                replay,
                audio);

            return new DemoFixture(
                root,
                controller,
                replay,
                path);
        }

        private readonly struct DemoFixture
        {
            public DemoFixture(
                GameObject root,
                CommandDemoController controller,
                CommandReplayRunner replay,
                CommandPathRenderer path)
            {
                Root = root;
                Controller = controller;
                Replay = replay;
                Path = path;
            }

            public GameObject Root { get; }

            public CommandDemoController Controller { get; }

            public CommandReplayRunner Replay { get; }

            public CommandPathRenderer Path { get; }
        }
    }
}
