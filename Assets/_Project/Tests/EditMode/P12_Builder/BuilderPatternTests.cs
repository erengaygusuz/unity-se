using System;
using Fotbiler.UnityDesignPatterns.BuilderPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.BuilderPattern
{
    public sealed class BuilderPatternTests
    {
        [Test]
        public void Director_ConstructScout_ReturnsExpectedBlueprint()
        {
            var director =
                new RobotAssemblyDirector(
                    new RobotBlueprintBuilder());

            RobotBlueprint result =
                director.Construct(RobotRecipe.Scout);

            Assert.That(result.DisplayName, Is.EqualTo("Swift Recon"));
            Assert.That(result.Chassis, Is.EqualTo(RobotChassis.Light));
            Assert.That(result.Locomotion, Is.EqualTo(RobotLocomotion.Legs));
            Assert.That(result.Tool, Is.EqualTo(RobotTool.PulseBlaster));
            Assert.That(result.Sensor, Is.EqualTo(RobotSensor.LongRange));
            Assert.That(result.BatteryCapacity, Is.EqualTo(70));
        }

        [Test]
        public void Director_ConstructWorker_UsesOptionalNoSensor()
        {
            var director =
                new RobotAssemblyDirector(
                    new RobotBlueprintBuilder());

            RobotBlueprint result =
                director.Construct(RobotRecipe.Worker);

            Assert.That(result.DisplayName, Is.EqualTo("Field Mechanic"));
            Assert.That(result.Sensor, Is.EqualTo(RobotSensor.None));
            Assert.That(result.Tool, Is.EqualTo(RobotTool.RepairArm));
        }

        [Test]
        public void Director_ConstructGuardian_ReturnsHeavyBlueprint()
        {
            var director =
                new RobotAssemblyDirector(
                    new RobotBlueprintBuilder());

            RobotBlueprint result =
                director.Construct(RobotRecipe.Guardian);

            Assert.That(result.Chassis, Is.EqualTo(RobotChassis.Heavy));
            Assert.That(result.Locomotion, Is.EqualTo(RobotLocomotion.Tracks));
            Assert.That(result.Tool, Is.EqualTo(RobotTool.ShieldEmitter));
            Assert.That(result.BatteryCapacity, Is.EqualTo(180));
        }

        [Test]
        public void Builder_CanConstructCustomRobotWithoutDirector()
        {
            var builder = new RobotBlueprintBuilder();

            builder.SetName("Custom Unit");
            builder.BuildChassis(RobotChassis.Utility);
            builder.BuildLocomotion(RobotLocomotion.Legs);
            builder.BuildTool(RobotTool.RepairArm);
            builder.BuildSensor(RobotSensor.Proximity);
            builder.BuildBattery(95);

            RobotBlueprint result = builder.GetResult();

            Assert.That(result.DisplayName, Is.EqualTo("Custom Unit"));
            Assert.That(result.Sensor, Is.EqualTo(RobotSensor.Proximity));
            Assert.That(result.BatteryCapacity, Is.EqualTo(95));
        }

        [Test]
        public void Director_ResetsBuilderBetweenRecipes()
        {
            var builder = new RobotBlueprintBuilder();
            var director = new RobotAssemblyDirector(builder);

            RobotBlueprint first =
                director.Construct(RobotRecipe.Scout);

            RobotBlueprint second =
                director.Construct(RobotRecipe.Worker);

            Assert.That(first.Sensor, Is.EqualTo(RobotSensor.LongRange));
            Assert.That(second.Sensor, Is.EqualTo(RobotSensor.None));
        }

        [Test]
        public void GetResult_MissingRequiredPart_Throws()
        {
            var builder = new RobotBlueprintBuilder();

            builder.SetName("Incomplete");
            builder.BuildChassis(RobotChassis.Light);

            Assert.Throws<InvalidOperationException>(
                () => builder.GetResult());
        }

        [Test]
        public void Director_NullBuilder_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new RobotAssemblyDirector(null));
        }

        [Test]
        public void Director_InvalidRecipe_Throws()
        {
            var director =
                new RobotAssemblyDirector(
                    new RobotBlueprintBuilder());

            Assert.Throws<ArgumentOutOfRangeException>(
                () => director.Construct((RobotRecipe)999));
        }

        [Test]
        public void BuildBattery_NonPositiveCapacity_Throws()
        {
            var builder = new RobotBlueprintBuilder();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => builder.BuildBattery(0));
        }
    }
}
