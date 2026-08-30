using System;
using Fotbiler.UnityDesignPatterns.ComponentPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.ComponentPattern
{
    public sealed class HealthTests
    {
        [Test]
        public void Constructor_WithPositiveMaximum_StartsAtMaximum()
        {
            var health = new Health(100);

            Assert.That(health.Maximum, Is.EqualTo(100));
            Assert.That(health.Current, Is.EqualTo(100));
            Assert.That(health.Normalized, Is.EqualTo(1f));
            Assert.That(health.IsDepleted, Is.False);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-100)]
        public void Constructor_WithNonPositiveMaximum_Throws(int maximum)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Health(maximum));
        }

        [Test]
        public void TakeDamage_WithPositiveAmount_ReducesCurrentHealth()
        {
            var health = new Health(100);

            health.TakeDamage(25);

            Assert.That(health.Current, Is.EqualTo(75));
        }

        [Test]
        public void TakeDamage_WithExactRemainingAmount_ReachesZero()
        {
            var health = new Health(40);

            health.TakeDamage(40);

            Assert.That(health.Current, Is.Zero);
            Assert.That(health.IsDepleted, Is.True);
            Assert.That(health.Normalized, Is.Zero);
        }

        [Test]
        public void TakeDamage_WhenAmountExceedsCurrentHealth_ClampsToZero()
        {
            var health = new Health(50);

            health.TakeDamage(500);

            Assert.That(health.Current, Is.Zero);
        }

        [Test]
        public void TakeDamage_WithZero_DoesNotChangeHealth()
        {
            var health = new Health(100);

            health.TakeDamage(0);

            Assert.That(health.Current, Is.EqualTo(100));
        }

        [Test]
        public void TakeDamage_WithNegativeAmount_Throws()
        {
            var health = new Health(100);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => health.TakeDamage(-1));
        }

        [Test]
        public void RestoreToMaximum_AfterDamage_RestoresMaximumHealth()
        {
            var health = new Health(100);
            health.TakeDamage(60);

            health.RestoreToMaximum();

            Assert.That(health.Current, Is.EqualTo(100));
            Assert.That(health.Normalized, Is.EqualTo(1f));
        }

        [Test]
        public void RestoreToMaximum_WhenAlreadyFull_RemainsAtMaximum()
        {
            var health = new Health(100);

            health.RestoreToMaximum();

            Assert.That(health.Current, Is.EqualTo(100));
        }
    }
}
