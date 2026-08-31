using System;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class MoveForwardCommand : ICommand
    {
        private readonly RobotSimulation simulation;
        private RobotPose previousPose;

        public MoveForwardCommand(RobotSimulation simulation)
        {
            this.simulation =
                simulation ??
                throw new ArgumentNullException(nameof(simulation));
        }

        public string Name => "Move Forward";

        public bool Execute()
        {
            previousPose = simulation.Pose;
            return simulation.TryMoveForward();
        }

        public void Undo()
        {
            simulation.SetPose(previousPose);
        }
    }
}
