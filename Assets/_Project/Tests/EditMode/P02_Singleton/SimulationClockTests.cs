using System;
using Fotbiler.UnityDesignPatterns.SingletonPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.SingletonPattern
{
    public sealed class SimulationClockTests
    {
        [Test]
        public void Constructor_WithDefaultTimeScale_StartsAtZero()
        {
            var clock = new SimulationClock();

            Assert.That(clock.ElapsedSeconds, Is.Zero);
            Assert.That(clock.TimeScale, Is.EqualTo(1f));
        }

        [TestCase(-0.01f)]
        [TestCase(-1f)]
        [TestCase(-100f)]
        public void Constructor_WithNegativeTimeScale_Throws(float timeScale)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SimulationClock(timeScale));
        }

        [Test]
        public void Tick_WithPositiveDeltaTime_AdvancesClock()
        {
            var clock = new SimulationClock();

            clock.Tick(0.5f);
            clock.Tick(0.25f);

            Assert.That(clock.ElapsedSeconds, Is.EqualTo(0.75f).Within(0.0001f));
        }

        [Test]
        public void Tick_WithTimeScale_AppliesScale()
        {
            var clock = new SimulationClock(2f);

            clock.Tick(0.5f);

            Assert.That(clock.ElapsedSeconds, Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void Tick_WithZeroDeltaTime_DoesNotAdvance()
        {
            var clock = new SimulationClock();

            clock.Tick(0f);

            Assert.That(clock.ElapsedSeconds, Is.Zero);
        }

        [Test]
        public void Tick_WithNegativeDeltaTime_Throws()
        {
            var clock = new SimulationClock();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => clock.Tick(-0.01f));
        }

        [Test]
        public void SetTimeScale_ToZero_PausesClock()
        {
            var clock = new SimulationClock();

            clock.SetTimeScale(0f);
            clock.Tick(10f);

            Assert.That(clock.ElapsedSeconds, Is.Zero);
            Assert.That(clock.TimeScale, Is.Zero);
        }

        [Test]
        public void SetTimeScale_WithNegativeValue_Throws()
        {
            var clock = new SimulationClock();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => clock.SetTimeScale(-1f));
        }

        [Test]
        public void Reset_AfterTicks_ReturnsElapsedTimeToZero()
        {
            var clock = new SimulationClock();
            clock.Tick(5f);

            clock.Reset();

            Assert.That(clock.ElapsedSeconds, Is.Zero);
        }
    }
}
