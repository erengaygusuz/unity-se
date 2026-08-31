using System;
using Fotbiler.UnityDesignPatterns.FactoryMethodPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.FactoryMethodPattern
{
    public sealed class FactoryMethodPatternTests
    {
        [Test]
        public void ScoutCreator_Deploy_CreatesScoutProduct()
        {
            var creator =
                new ScoutDeploymentCreator();

            DeploymentReceipt receipt =
                creator.Deploy(1);

            Assert.That(
                receipt.Product,
                Is.TypeOf<ScoutEnemy>());

            Assert.That(
                receipt.CreatorName,
                Is.EqualTo("Scout Creator"));

            Assert.That(
                receipt.Sequence,
                Is.EqualTo(1));
        }

        [Test]
        public void BruteCreator_Deploy_CreatesBruteProduct()
        {
            var creator =
                new BruteDeploymentCreator();

            DeploymentReceipt receipt =
                creator.Deploy(2);

            Assert.That(
                receipt.Product,
                Is.TypeOf<BruteEnemy>());

            Assert.That(
                receipt.Product.MaximumHealth,
                Is.EqualTo(140));
        }

        [Test]
        public void DroneCreator_Deploy_CreatesDroneProduct()
        {
            var creator =
                new DroneDeploymentCreator();

            DeploymentReceipt receipt =
                creator.Deploy(3);

            Assert.That(
                receipt.Product,
                Is.TypeOf<DroneEnemy>());

            Assert.That(
                receipt.Product.VisualStyle,
                Is.EqualTo(EnemyVisualStyle.Sphere));
        }

        [Test]
        public void Deploy_Twice_ReturnsIndependentProducts()
        {
            var creator =
                new ScoutDeploymentCreator();

            IEnemyProduct first =
                creator.Deploy(1).Product;

            IEnemyProduct second =
                creator.Deploy(2).Product;

            Assert.That(
                first,
                Is.Not.SameAs(second));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Deploy_InvalidSequence_Throws(
            int sequence)
        {
            var creator =
                new ScoutDeploymentCreator();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => creator.Deploy(sequence));
        }

        [Test]
        public void Deploy_WhenFactoryMethodReturnsNull_Throws()
        {
            var creator =
                new NullEnemyCreator();

            Assert.Throws<InvalidOperationException>(
                () => creator.Deploy(1));
        }

        [Test]
        public void DeploymentReceipt_NullProduct_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new DeploymentReceipt(
                    1,
                    "Test Creator",
                    null));
        }

        [Test]
        public void DeploymentReceipt_EmptyCreatorName_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new DeploymentReceipt(
                    1,
                    " ",
                    new ScoutEnemy()));
        }

        private sealed class NullEnemyCreator :
            EnemyDeploymentCreator
        {
            public override string CreatorName =>
                "Broken Creator";

            protected override IEnemyProduct CreateEnemy()
            {
                return null;
            }
        }
    }
}
