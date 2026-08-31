using System;
using Fotbiler.UnityDesignPatterns.SimpleFactoryPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.SimpleFactoryPattern
{
    public sealed class EnemyFactoryTests
    {
        [Test]
        public void Create_Scout_ReturnsScoutEnemy()
        {
            var factory = new EnemyFactory();

            IEnemyProduct product =
                factory.Create(EnemyType.Scout);

            Assert.That(product, Is.TypeOf<ScoutEnemy>());
            Assert.That(product.Type, Is.EqualTo(EnemyType.Scout));
            Assert.That(product.DisplayName, Is.EqualTo("Scout"));
            Assert.That(product.MaximumHealth, Is.EqualTo(40));
            Assert.That(product.MoveSpeed, Is.EqualTo(5.5f));
            Assert.That(
                product.VisualStyle,
                Is.EqualTo(EnemyVisualStyle.Capsule));
        }

        [Test]
        public void Create_Brute_ReturnsBruteEnemy()
        {
            var factory = new EnemyFactory();

            IEnemyProduct product =
                factory.Create(EnemyType.Brute);

            Assert.That(product, Is.TypeOf<BruteEnemy>());
            Assert.That(product.Type, Is.EqualTo(EnemyType.Brute));
            Assert.That(product.MaximumHealth, Is.EqualTo(140));
            Assert.That(
                product.VisualStyle,
                Is.EqualTo(EnemyVisualStyle.Cube));
        }

        [Test]
        public void Create_Drone_ReturnsDroneEnemy()
        {
            var factory = new EnemyFactory();

            IEnemyProduct product =
                factory.Create(EnemyType.Drone);

            Assert.That(product, Is.TypeOf<DroneEnemy>());
            Assert.That(product.Type, Is.EqualTo(EnemyType.Drone));
            Assert.That(product.MaximumHealth, Is.EqualTo(70));
            Assert.That(
                product.VisualStyle,
                Is.EqualTo(EnemyVisualStyle.Sphere));
        }

        [Test]
        public void Create_SameTypeTwice_ReturnsIndependentInstances()
        {
            var factory = new EnemyFactory();

            IEnemyProduct first =
                factory.Create(EnemyType.Scout);

            IEnemyProduct second =
                factory.Create(EnemyType.Scout);

            Assert.That(first, Is.Not.SameAs(second));
        }

        [Test]
        public void Create_InvalidType_Throws()
        {
            var factory = new EnemyFactory();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => factory.Create((EnemyType)999));
        }
    }
}
