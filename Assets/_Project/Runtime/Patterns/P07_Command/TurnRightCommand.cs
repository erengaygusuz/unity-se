using System;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class TurnRightCommand : ICommand
    {
        private readonly RobotSimulation simulation;
        private RobotPose previousPose;

        public TurnRightCommand(RobotSimulation simulation)
        {
            this.simulation =
                simulation ??
                throw new ArgumentNullException(nameof(simulation));
        }

        public string Name => "Turn Right";

        public bool Execute()
        {
            previousPose = simulation.Pose;
            simulation.TurnRight();
            return true;
        }

        public void Undo()
        {
            simulation.SetPose(previousPose);
        }
    }
}
