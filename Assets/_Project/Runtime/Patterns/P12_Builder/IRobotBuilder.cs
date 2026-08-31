namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public interface IRobotBuilder
    {
        void Reset();

        void SetName(string displayName);

        void BuildChassis(RobotChassis chassis);

        void BuildLocomotion(RobotLocomotion locomotion);

        void BuildTool(RobotTool tool);

        void BuildSensor(RobotSensor sensor);

        void BuildBattery(int capacity);

        RobotBlueprint GetResult();
    }
}
