using System;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class TurnLeftCommand : ICommand
    {
        private readonly RobotSimulation simulation;
        private RobotPose previousPose;

        public TurnLeftCommand(RobotSimulation simulation)
        {
            this.simulation =
                simulation ??
                throw new ArgumentNullException(nameof(simulation));
        }

        public string Name => "Turn Left";

        public bool Execute()
        {
            previousPose = simulation.Pose;
            simulation.TurnLeft();
            return true;
        }

        public void Undo()
        {
            simulation.SetPose(previousPose);
        }
    }
}
