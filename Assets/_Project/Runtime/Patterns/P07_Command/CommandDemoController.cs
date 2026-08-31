using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    public sealed class CommandDemoController : MonoBehaviour
    {
        [SerializeField]
        private CommandRobotPresenter robotPresenter;

        [SerializeField]
        private CommandGridVisualizer gridVisualizer;

        [SerializeField]
        private CommandPathRenderer pathRenderer;

        [SerializeField]
        private CommandToolPresenter toolPresenter;

        [SerializeField]
        private CommandReplayRunner replayRunner;

        [SerializeField]
        private CommandAudioFeedback audioFeedback;

        [Header("Grid")]
        [SerializeField, Min(1)]
        private int gridWidth = 7;

        [SerializeField, Min(1)]
        private int gridHeight = 7;

        [SerializeField]
        private int startX = 3;

        [SerializeField]
        private int startY = 1;

        [SerializeField]
        private int toolX = 3;

        [SerializeField]
        private int toolY = 5;

        private RobotSimulation robot;
        private ToolSimulation tool;
        private CommandInvoker invoker;
        private readonly List<RobotPose> trace = new();
        private bool initialized;

        public RobotPose CurrentPose =>
            robot == null ? default : robot.Pose;

        public bool IsToolActive =>
            tool != null && tool.IsActive;

        public int HistoryCount =>
            invoker == null ? 0 : invoker.HistoryCount;

        public int RedoCount =>
            invoker == null ? 0 : invoker.RedoCount;

        public string LastCommandName =>
            invoker == null ? string.Empty : invoker.LastCommandName;

        public bool IsReplaying =>
            replayRunner != null && replayRunner.IsReplaying;

        public int ReplayCompletedCommandCount =>
            replayRunner == null
                ? 0
                : replayRunner.CompletedCommandCount;

        public bool CanAcceptCommands =>
            initialized && !IsReplaying;

        public void Configure(
            CommandRobotPresenter presenter,
            CommandGridVisualizer grid,
            CommandPathRenderer path,
            CommandToolPresenter toolVisuals,
            CommandReplayRunner replay,
            CommandAudioFeedback audio)
        {
            robotPresenter = presenter;
            gridVisualizer = grid;
            pathRenderer = path;
            toolPresenter = toolVisuals;
            replayRunner = replay;
            audioFeedback = audio;
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            try
            {
                var initialPose =
                    new RobotPose(
                        startX,
                        startY,
                        GridDirection.North);

                robot =
                    new RobotSimulation(
                        gridWidth,
                        gridHeight,
                        initialPose);

                tool = new ToolSimulation();
                invoker = new CommandInvoker();

                replayRunner.ConfigureDomain(robot, tool);

                initialized = true;

                RefreshPresentation();
                ResetTrace();
            }
            catch (System.Exception exception)
            {
                Debug.LogError(
                    $"[{nameof(CommandDemoController)}] Command demo configuration is invalid: {exception.Message}",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            if (!initialized || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CancelReplay();
                return;
            }

            if (!CanAcceptCommands)
            {
                return;
            }

            if (Keyboard.current.wKey.wasPressedThisFrame)
            {
                ExecuteForward();
            }

            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                ExecuteBackward();
            }

            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                ExecuteTurnLeft();
            }

            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                ExecuteTurnRight();
            }

            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                ExecuteTool();
            }

            if (Keyboard.current.zKey.wasPressedThisFrame)
            {
                Undo();
            }

            if (Keyboard.current.yKey.wasPressedThisFrame)
            {
                Redo();
            }

            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                StartReplay();
            }

            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                ClearHistory();
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                ResetDemo();
            }
        }

        public bool ExecuteForward()
        {
            return Execute(
                new MoveForwardCommand(robot));
        }

        public bool ExecuteBackward()
        {
            return Execute(
                new MoveBackwardCommand(robot));
        }

        public bool ExecuteTurnLeft()
        {
            return Execute(
                new TurnLeftCommand(robot));
        }

        public bool ExecuteTurnRight()
        {
            return Execute(
                new TurnRightCommand(robot));
        }

        public bool ExecuteTool()
        {
            return Execute(
                new ActivateToolCommand(
                    robot,
                    tool,
                    toolX,
                    toolY));
        }

        public bool Undo()
        {
            if (!CanAcceptCommands ||
                !invoker.Undo())
            {
                return false;
            }

            RefreshPresentation();
            RemoveTracePoint();
            audioFeedback.PlayUndo();
            return true;
        }

        public bool Redo()
        {
            if (!CanAcceptCommands ||
                !invoker.Redo())
            {
                return false;
            }

            RefreshPresentation();
            AppendTracePoint();
            audioFeedback.PlayExecute();
            return true;
        }

        public bool StartReplay()
        {
            if (!CanAcceptCommands)
            {
                return false;
            }

            ICommand[] commands =
                invoker.SnapshotHistory();

            if (commands.Length == 0)
            {
                return false;
            }

            Vector3[] traceSnapshot =
                BuildTraceWorldPoints();

            return replayRunner.StartReplay(
                commands,
                completed =>
                {
                    if (!completed)
                    {
                        pathRenderer.SetPath(traceSnapshot);
                    }

                    RefreshPresentation();
                });
        }

        public bool CancelReplay()
        {
            return replayRunner != null &&
                   replayRunner.CancelReplay();
        }

        public void ClearHistory()
        {
            if (!CanAcceptCommands)
            {
                return;
            }

            invoker.ClearHistory();
            ResetTrace();
        }

        public void ResetDemo()
        {
            if (!initialized)
            {
                return;
            }

            replayRunner.CancelReplay();

            robot.Reset();
            tool.Reset();
            invoker.ClearHistory();

            RefreshPresentation();
            ResetTrace();
        }

        private bool Execute(ICommand command)
        {
            if (!CanAcceptCommands)
            {
                return false;
            }

            if (!invoker.ExecuteCommand(command))
            {
                return false;
            }

            bool toolCommand =
                command is ActivateToolCommand;

            RefreshPresentation(
                playToolEffect: toolCommand);

            AppendTracePoint();

            if (toolCommand)
            {
                audioFeedback.PlayTool();
            }
            else
            {
                audioFeedback.PlayExecute();
            }

            return true;
        }

        private void RefreshPresentation(
            bool playToolEffect = false)
        {
            robotPresenter.ApplyPose(robot.Pose);
            gridVisualizer.Highlight(robot.Pose);

            toolPresenter.Apply(
                tool.IsActive,
                playToolEffect);
        }

        private void ResetTrace()
        {
            trace.Clear();
            trace.Add(robot.Pose);
            pathRenderer.SetPath(BuildTraceWorldPoints());
        }

        private void AppendTracePoint()
        {
            trace.Add(robot.Pose);
            pathRenderer.SetPath(BuildTraceWorldPoints());
        }

        private void RemoveTracePoint()
        {
            if (trace.Count > 1)
            {
                trace.RemoveAt(trace.Count - 1);
            }

            pathRenderer.SetPath(BuildTraceWorldPoints());
        }

        private Vector3[] BuildTraceWorldPoints()
        {
            var points = new Vector3[trace.Count];

            for (int i = 0; i < trace.Count; i++)
            {
                points[i] =
                    robotPresenter.GetWorldPosition(trace[i]) +
                    Vector3.up * 0.08f;
            }

            return points;
        }

        private bool ValidateConfiguration()
        {
            if (robotPresenter == null ||
                gridVisualizer == null ||
                pathRenderer == null ||
                toolPresenter == null ||
                replayRunner == null ||
                audioFeedback == null)
            {
                Debug.LogError(
                    $"[{nameof(CommandDemoController)}] Demo dependencies are incomplete.",
                    this);

                return false;
            }

            return true;
        }
    }
}
