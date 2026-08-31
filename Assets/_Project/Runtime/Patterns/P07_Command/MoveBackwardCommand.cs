using System;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class MoveBackwardCommand : ICommand
    {
        private readonly RobotSimulation simulation;
        private RobotPose previousPose;

        public MoveBackwardCommand(RobotSimulation simulation)
        {
            this.simulation =
                simulation ??
                throw new ArgumentNullException(nameof(simulation));
        }

        public string Name => "Move Backward";

        public bool Execute()
        {
            previousPose = simulation.Pose;
            return simulation.TryMoveBackward();
        }

        public void Undo()
        {
            simulation.SetPose(previousPose);
        }
    }
}
