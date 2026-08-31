using System;

namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public sealed class RobotBlueprint
    {
        public RobotBlueprint(
            string displayName,
            RobotChassis chassis,
            RobotLocomotion locomotion,
            RobotTool tool,
            RobotSensor sensor,
            int batteryCapacity)
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException(
                    "Robot display name is required.",
                    nameof(displayName));
            }

            if (!Enum.IsDefined(typeof(RobotChassis), chassis))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(chassis),
                    chassis,
                    "Unsupported robot chassis.");
            }

            if (!Enum.IsDefined(typeof(RobotLocomotion), locomotion))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(locomotion),
                    locomotion,
                    "Unsupported robot locomotion.");
            }

            if (!Enum.IsDefined(typeof(RobotTool), tool))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(tool),
                    tool,
                    "Unsupported robot tool.");
            }

            if (!Enum.IsDefined(typeof(RobotSensor), sensor))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(sensor),
                    sensor,
                    "Unsupported robot sensor.");
            }

            if (batteryCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(batteryCapacity),
                    batteryCapacity,
                    "Battery capacity must be greater than zero.");
            }

            DisplayName = displayName;
            Chassis = chassis;
            Locomotion = locomotion;
            Tool = tool;
            Sensor = sensor;
            BatteryCapacity = batteryCapacity;
        }

        public string DisplayName { get; }

        public RobotChassis Chassis { get; }

        public RobotLocomotion Locomotion { get; }

        public RobotTool Tool { get; }

        public RobotSensor Sensor { get; }

        public int BatteryCapacity { get; }
    }
}
