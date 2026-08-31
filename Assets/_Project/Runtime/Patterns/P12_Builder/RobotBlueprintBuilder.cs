using System;

namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public sealed class RobotBlueprintBuilder : IRobotBuilder
    {
        private string displayName;
        private RobotChassis? chassis;
        private RobotLocomotion? locomotion;
        private RobotTool? tool;
        private RobotSensor sensor;
        private int? batteryCapacity;

        public RobotBlueprintBuilder()
        {
            Reset();
        }

        public void Reset()
        {
            displayName = null;
            chassis = null;
            locomotion = null;
            tool = null;
            sensor = RobotSensor.None;
            batteryCapacity = null;
        }

        public void SetName(string configuredDisplayName)
        {
            if (string.IsNullOrWhiteSpace(configuredDisplayName))
            {
                throw new ArgumentException(
                    "Robot display name is required.",
                    nameof(configuredDisplayName));
            }

            displayName = configuredDisplayName;
        }

        public void BuildChassis(RobotChassis configuredChassis)
        {
            ValidateEnum(configuredChassis, nameof(configuredChassis));
            chassis = configuredChassis;
        }

        public void BuildLocomotion(RobotLocomotion configuredLocomotion)
        {
            ValidateEnum(configuredLocomotion, nameof(configuredLocomotion));
            locomotion = configuredLocomotion;
        }

        public void BuildTool(RobotTool configuredTool)
        {
            ValidateEnum(configuredTool, nameof(configuredTool));
            tool = configuredTool;
        }

        public void BuildSensor(RobotSensor configuredSensor)
        {
            ValidateEnum(configuredSensor, nameof(configuredSensor));
            sensor = configuredSensor;
        }

        public void BuildBattery(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(capacity),
                    capacity,
                    "Battery capacity must be greater than zero.");
            }

            batteryCapacity = capacity;
        }

        public RobotBlueprint GetResult()
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new InvalidOperationException(
                    "Builder requires a robot name before GetResult.");
            }

            if (!chassis.HasValue)
            {
                throw new InvalidOperationException(
                    "Builder requires a chassis before GetResult.");
            }

            if (!locomotion.HasValue)
            {
                throw new InvalidOperationException(
                    "Builder requires locomotion before GetResult.");
            }

            if (!tool.HasValue)
            {
                throw new InvalidOperationException(
                    "Builder requires a tool before GetResult.");
            }

            if (!batteryCapacity.HasValue)
            {
                throw new InvalidOperationException(
                    "Builder requires a battery before GetResult.");
            }

            return new RobotBlueprint(
                displayName,
                chassis.Value,
                locomotion.Value,
                tool.Value,
                sensor,
                batteryCapacity.Value);
        }

        private static void ValidateEnum<TEnum>(
            TEnum value,
            string parameterName)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(typeof(TEnum), value))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    value,
                    $"Unsupported {typeof(TEnum).Name} value.");
            }
        }
    }
}
