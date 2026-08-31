using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    public sealed class CommandReplayRunner : MonoBehaviour
    {
        [SerializeField]
        private Camera replayCamera;

        [SerializeField]
        private Transform replayCameraAnchor;

        [SerializeField]
        private CommandRobotPresenter robotPresenter;

        [SerializeField]
        private CommandGridVisualizer gridVisualizer;

        [SerializeField]
        private CommandPathRenderer pathRenderer;

        [SerializeField]
        private CommandToolPresenter toolPresenter;

        [SerializeField, Min(0f)]
        private float commandAnimationDuration = 0.18f;

        [SerializeField, Min(0f)]
        private float pauseBetweenCommands = 0.12f;

        [SerializeField, Min(0f)]
        private float cameraTransitionDuration = 0.3f;

        private RobotSimulation robot;
        private ToolSimulation tool;
        private CancellationTokenSource replayCancellation;
        private Vector3 cameraHomePosition;
        private Quaternion cameraHomeRotation;

        public bool IsReplaying { get; private set; }

        public int CompletedCommandCount { get; private set; }

        public bool IsCameraInReplayMode { get; private set; }

        public void Configure(
            Camera camera,
            Transform cameraAnchor,
            CommandRobotPresenter presenter,
            CommandGridVisualizer grid,
            CommandPathRenderer path,
            CommandToolPresenter toolVisuals)
        {
            replayCamera = camera;
            replayCameraAnchor = cameraAnchor;
            robotPresenter = presenter;
            gridVisualizer = grid;
            pathRenderer = path;
            toolPresenter = toolVisuals;
        }

        public void ConfigureDomain(
            RobotSimulation robotSimulation,
            ToolSimulation toolSimulation)
        {
            robot = robotSimulation;
            tool = toolSimulation;
        }

        public void SetTimings(
            float commandDuration,
            float commandPause,
            float cameraDuration)
        {
            if (commandDuration < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(commandDuration));
            }

            if (commandPause < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(commandPause));
            }

            if (cameraDuration < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(cameraDuration));
            }

            commandAnimationDuration = commandDuration;
            pauseBetweenCommands = commandPause;
            cameraTransitionDuration = cameraDuration;
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            cameraHomePosition = replayCamera.transform.position;
            cameraHomeRotation = replayCamera.transform.rotation;
        }

        public bool StartReplay(
            ICommand[] commands,
            Action<bool> finished = null)
        {
            if (!enabled ||
                IsReplaying ||
                robot == null ||
                tool == null)
            {
                return false;
            }

            if (commands == null)
            {
                throw new ArgumentNullException(nameof(commands));
            }

            if (commands.Length == 0)
            {
                return false;
            }

            replayCancellation =
                CancellationTokenSource.CreateLinkedTokenSource(
                    this.GetCancellationTokenOnDestroy());

            ReplayAsync(
                    commands,
                    finished,
                    replayCancellation.Token)
                .Forget();

            return true;
        }

        public bool CancelReplay()
        {
            if (!IsReplaying ||
                replayCancellation == null)
            {
                return false;
            }

            replayCancellation.Cancel();
            return true;
        }

        private async UniTask ReplayAsync(
            ICommand[] commands,
            Action<bool> finished,
            CancellationToken cancellationToken)
        {
            RobotPose restorePose = robot.Pose;
            bool restoreTool = tool.IsActive;
            bool completed = false;

            IsReplaying = true;
            CompletedCommandCount = 0;

            try
            {
                await MoveCameraAsync(
                    replayCameraAnchor.position,
                    replayCameraAnchor.rotation,
                    cancellationToken);

                IsCameraInReplayMode = true;

                robot.Reset();
                tool.Reset();

                robotPresenter.ApplyPose(robot.Pose);
                gridVisualizer.Highlight(robot.Pose);
                toolPresenter.Apply(tool.IsActive, false);

                pathRenderer.Clear();
                pathRenderer.Append(
                    robotPresenter.GetWorldPosition(robot.Pose) +
                    Vector3.up * 0.08f);

                for (int i = 0; i < commands.Length; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    ICommand command = commands[i];

                    if (command == null)
                    {
                        throw new InvalidOperationException(
                            $"Replay command at index {i} is null.");
                    }

                    bool toolBefore = tool.IsActive;

                    if (!command.Execute())
                    {
                        throw new InvalidOperationException(
                            $"Recorded command '{command.Name}' could not be replayed.");
                    }

                    await robotPresenter.AnimateToPoseAsync(
                        robot.Pose,
                        commandAnimationDuration,
                        cancellationToken);

                    gridVisualizer.Highlight(robot.Pose);

                    bool toolChanged =
                        toolBefore != tool.IsActive;

                    toolPresenter.Apply(
                        tool.IsActive,
                        toolChanged && tool.IsActive);

                    pathRenderer.Append(
                        robotPresenter.GetWorldPosition(robot.Pose) +
                        Vector3.up * 0.08f);

                    CompletedCommandCount++;

                    if (pauseBetweenCommands > 0f)
                    {
                        await UniTask.Delay(
                            TimeSpan.FromSeconds(pauseBetweenCommands),
                            cancellationToken: cancellationToken);
                    }
                }

                await MoveCameraAsync(
                    cameraHomePosition,
                    cameraHomeRotation,
                    cancellationToken);

                IsCameraInReplayMode = false;
                completed = true;
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                RestoreState(restorePose, restoreTool);
            }
            catch (Exception exception)
            {
                RestoreState(restorePose, restoreTool);

                Debug.LogError(
                    $"[{nameof(CommandReplayRunner)}] Replay failed: {exception.Message}",
                    this);
            }
            finally
            {
                if (!completed)
                {
                    replayCamera.transform.position =
                        cameraHomePosition;

                    replayCamera.transform.rotation =
                        cameraHomeRotation;

                    IsCameraInReplayMode = false;
                }

                IsReplaying = false;

                replayCancellation?.Dispose();
                replayCancellation = null;

                finished?.Invoke(completed);
            }
        }

        private void RestoreState(
            RobotPose pose,
            bool toolActive)
        {
            robot.SetPose(pose);
            tool.SetActive(toolActive);

            robotPresenter.ApplyPose(robot.Pose);
            gridVisualizer.Highlight(robot.Pose);
            toolPresenter.Apply(tool.IsActive, false);
        }

        private async UniTask MoveCameraAsync(
            Vector3 destination,
            Quaternion rotation,
            CancellationToken cancellationToken)
        {
            Transform cameraTransform = replayCamera.transform;

            if (cameraTransitionDuration <= 0f)
            {
                cameraTransform.position = destination;
                cameraTransform.rotation = rotation;
                return;
            }

            Vector3 startPosition = cameraTransform.position;
            Quaternion startRotation = cameraTransform.rotation;
            float elapsed = 0f;

            while (elapsed < cameraTransitionDuration)
            {
                cancellationToken.ThrowIfCancellationRequested();

                elapsed += Time.deltaTime;
                float t =
                    Mathf.Clamp01(
                        elapsed / cameraTransitionDuration);

                float smooth = t * t * (3f - 2f * t);

                cameraTransform.position =
                    Vector3.Lerp(
                        startPosition,
                        destination,
                        smooth);

                cameraTransform.rotation =
                    Quaternion.Slerp(
                        startRotation,
                        rotation,
                        smooth);

                await UniTask.Yield(
                    PlayerLoopTiming.Update,
                    cancellationToken);
            }

            cameraTransform.position = destination;
            cameraTransform.rotation = rotation;
        }

        private bool ValidateConfiguration()
        {
            if (replayCamera == null)
            {
                Debug.LogError(
                    $"[{nameof(CommandReplayRunner)}] A replay Camera is required.",
                    this);
                return false;
            }

            if (replayCameraAnchor == null)
            {
                Debug.LogError(
                    $"[{nameof(CommandReplayRunner)}] A replay camera anchor is required.",
                    this);
                return false;
            }

            if (robotPresenter == null ||
                gridVisualizer == null ||
                pathRenderer == null ||
                toolPresenter == null)
            {
                Debug.LogError(
                    $"[{nameof(CommandReplayRunner)}] Replay presentation dependencies are incomplete.",
                    this);
                return false;
            }

            return true;
        }

        private void OnDestroy()
        {
            replayCancellation?.Cancel();
        }
    }
}
