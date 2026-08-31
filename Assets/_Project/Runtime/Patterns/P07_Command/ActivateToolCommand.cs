using System;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class ActivateToolCommand : ICommand
    {
        private readonly RobotSimulation robot;
        private readonly ToolSimulation tool;
        private readonly int requiredX;
        private readonly int requiredY;
        private bool previousState;

        public ActivateToolCommand(
            RobotSimulation robot,
            ToolSimulation tool,
            int requiredX,
            int requiredY)
        {
            this.robot =
                robot ??
                throw new ArgumentNullException(nameof(robot));

            this.tool =
                tool ??
                throw new ArgumentNullException(nameof(tool));

            if (requiredX < 0 || requiredX >= robot.Width)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(requiredX),
                    requiredX,
                    "Tool X position must be inside the robot grid.");
            }

            if (requiredY < 0 || requiredY >= robot.Height)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(requiredY),
                    requiredY,
                    "Tool Y position must be inside the robot grid.");
            }

            this.requiredX = requiredX;
            this.requiredY = requiredY;
        }

        public string Name => "Activate Tool";

        public bool Execute()
        {
            RobotPose pose = robot.Pose;

            if (pose.X != requiredX ||
                pose.Y != requiredY)
            {
                return false;
            }

            previousState = tool.IsActive;
            return tool.SetActive(true);
        }

        public void Undo()
        {
            tool.SetActive(previousState);
        }
    }
}
