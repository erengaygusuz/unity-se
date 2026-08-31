using System;

namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public sealed class RobotAssemblyDirector
    {
        private readonly IRobotBuilder builder;

        public RobotAssemblyDirector(IRobotBuilder builder)
        {
            this.builder =
                builder ??
                throw new ArgumentNullException(nameof(builder));
        }

        public RobotBlueprint Construct(RobotRecipe recipe)
        {
            if (!Enum.IsDefined(typeof(RobotRecipe), recipe))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(recipe),
                    recipe,
                    "Unsupported robot recipe.");
            }

            builder.Reset();

            switch (recipe)
            {
                case RobotRecipe.Scout:
                    ConstructScout();
                    break;

                case RobotRecipe.Worker:
                    ConstructWorker();
                    break;

                case RobotRecipe.Guardian:
                    ConstructGuardian();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(recipe),
                        recipe,
                        "Unsupported robot recipe.");
            }

            return builder.GetResult();
        }

        private void ConstructScout()
        {
            builder.SetName("Swift Recon");
            builder.BuildChassis(RobotChassis.Light);
            builder.BuildLocomotion(RobotLocomotion.Legs);
            builder.BuildTool(RobotTool.PulseBlaster);
            builder.BuildSensor(RobotSensor.LongRange);
            builder.BuildBattery(70);
        }

        private void ConstructWorker()
        {
            builder.SetName("Field Mechanic");
            builder.BuildChassis(RobotChassis.Utility);
            builder.BuildLocomotion(RobotLocomotion.Wheels);
            builder.BuildTool(RobotTool.RepairArm);
            builder.BuildBattery(110);
        }

        private void ConstructGuardian()
        {
            builder.SetName("Bulwark Guard");
            builder.BuildChassis(RobotChassis.Heavy);
            builder.BuildLocomotion(RobotLocomotion.Tracks);
            builder.BuildTool(RobotTool.ShieldEmitter);
            builder.BuildSensor(RobotSensor.Proximity);
            builder.BuildBattery(180);
        }
    }
}
