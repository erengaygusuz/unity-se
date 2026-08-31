using System;
using Fotbiler.UnityDesignPatterns.StrategyPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.StrategyPattern
{
    public sealed class FiringStrategyTests
    {
        [Test]
        public void Precision_CreatesOneCenteredImmediateShot()
        {
            var strategy = new PrecisionFiringStrategy();

            FiringPlan plan = strategy.CreatePlan();

            Assert.That(plan.Count, Is.EqualTo(1));
            Assert.That(plan[0].AngleOffset, Is.Zero);
            Assert.That(plan[0].Delay, Is.Zero);
        }

        [Test]
        public void Spread_CreatesSymmetricAnglesWithCenterShot()
        {
            var strategy =
                new SpreadFiringStrategy(5, 40f);

            FiringPlan plan = strategy.CreatePlan();

            Assert.That(plan.Count, Is.EqualTo(5));

            Assert.That(plan[0].AngleOffset, Is.EqualTo(-20f).Within(0.001f));
            Assert.That(plan[1].AngleOffset, Is.EqualTo(-10f).Within(0.001f));
            Assert.That(plan[2].AngleOffset, Is.Zero.Within(0.001f));
            Assert.That(plan[3].AngleOffset, Is.EqualTo(10f).Within(0.001f));
            Assert.That(plan[4].AngleOffset, Is.EqualTo(20f).Within(0.001f));

            for (int i = 0; i < plan.Count; i++)
            {
                Assert.That(plan[i].Delay, Is.Zero);
            }
        }

        [TestCase(0)]
        [TestCase(2)]
        [TestCase(4)]
        public void Spread_WithInvalidProjectileCount_Throws(int count)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SpreadFiringStrategy(count, 30f));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(181f)]
        public void Spread_WithInvalidAngle_Throws(float angle)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SpreadFiringStrategy(5, angle));
        }

        [Test]
        public void Burst_CreatesSequentialDelays()
        {
            var strategy =
                new BurstFiringStrategy(3, 0.1f);

            FiringPlan plan = strategy.CreatePlan();

            Assert.That(plan.Count, Is.EqualTo(3));
            Assert.That(plan[0].Delay, Is.EqualTo(0f).Within(0.001f));
            Assert.That(plan[1].Delay, Is.EqualTo(0.1f).Within(0.001f));
            Assert.That(plan[2].Delay, Is.EqualTo(0.2f).Within(0.001f));

            for (int i = 0; i < plan.Count; i++)
            {
                Assert.That(plan[i].AngleOffset, Is.Zero);
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void Burst_WithInvalidShotCount_Throws(int count)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new BurstFiringStrategy(count, 0.1f));
        }

        [TestCase(0f)]
        [TestCase(-0.1f)]
        public void Burst_WithInvalidInterval_Throws(float interval)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new BurstFiringStrategy(3, interval));
        }

        [Test]
        public void Context_UsesInitialStrategy()
        {
            var context =
                new FiringStrategyContext(
                    new PrecisionFiringStrategy());

            Assert.That(
                context.CurrentStrategyId,
                Is.EqualTo(FiringStrategyId.Precision));

            Assert.That(context.CreatePlan().Count, Is.EqualTo(1));
        }

        [Test]
        public void Context_CanSwitchStrategyAtRuntime()
        {
            var precision = new PrecisionFiringStrategy();
            var spread = new SpreadFiringStrategy(5, 40f);

            var context =
                new FiringStrategyContext(precision);

            bool changed = context.SetStrategy(spread);

            Assert.That(changed, Is.True);
            Assert.That(
                context.CurrentStrategyId,
                Is.EqualTo(FiringStrategyId.Spread));

            Assert.That(context.CreatePlan().Count, Is.EqualTo(5));
        }

        [Test]
        public void Context_WithNullInitialStrategy_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new FiringStrategyContext(null));
        }

        [Test]
        public void Context_SetNullStrategy_Throws()
        {
            var context =
                new FiringStrategyContext(
                    new PrecisionFiringStrategy());

            Assert.Throws<ArgumentNullException>(
                () => context.SetStrategy(null));
        }

        [Test]
        public void Context_SetSameStrategy_ReturnsFalse()
        {
            var precision = new PrecisionFiringStrategy();
            var context = new FiringStrategyContext(precision);

            Assert.That(
                context.SetStrategy(precision),
                Is.False);
        }

        [Test]
        public void ShotInstruction_WithNegativeDelay_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new ShotInstruction(0f, -0.01f));
        }

        [Test]
        public void FiringPlan_WithEmptyInstructions_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new FiringPlan(Array.Empty<ShotInstruction>()));
        }

        [Test]
        public void FiringPlan_ReturnedArrayDoesNotMutatePlan()
        {
            var plan =
                new FiringPlan(
                    new ShotInstruction(10f, 0f));

            ShotInstruction[] copy = plan.ToArray();
            copy[0] = new ShotInstruction(50f, 0f);

            Assert.That(plan[0].AngleOffset, Is.EqualTo(10f));
        }
    }
}
