using System;
using Fotbiler.UnityDesignPatterns.PrototypePattern;
using NUnit.Framework;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.Tests.PrototypePattern
{
    public sealed class PrototypePatternTests
    {
        [Test]
        public void Clone_CopiesConfiguredValues()
        {
            CombatDronePrototype source = CreatePrototype();

            CombatDronePrototype clone = source.Clone();

            Assert.That(clone, Is.Not.SameAs(source));
            Assert.That(clone.ModelName, Is.EqualTo(source.ModelName));
            Assert.That(clone.FrameStyle, Is.EqualTo(source.FrameStyle));
            Assert.That(clone.VisualScale, Is.EqualTo(source.VisualScale));
            Assert.That(
                clone.MaximumIntegrity,
                Is.EqualTo(source.MaximumIntegrity));
        }

        [Test]
        public void Clone_DeepCopiesNestedModules()
        {
            CombatDronePrototype source = CreatePrototype();

            CombatDronePrototype clone = source.Clone();

            Assert.That(clone.Modules, Has.Count.EqualTo(2));
            Assert.That(
                clone.Modules[0],
                Is.Not.SameAs(source.Modules[0]));
            Assert.That(
                clone.Modules[1],
                Is.Not.SameAs(source.Modules[1]));
        }

        [Test]
        public void UpgradeClone_DoesNotChangeSourceModule()
        {
            CombatDronePrototype source = CreatePrototype();
            CombatDronePrototype clone = source.Clone();

            clone.UpgradeModule(0, 5);

            Assert.That(clone.Modules[0].Power, Is.EqualTo(23));
            Assert.That(source.Modules[0].Power, Is.EqualTo(18));
        }

        [Test]
        public void RenameClone_DoesNotChangeSourceName()
        {
            CombatDronePrototype source = CreatePrototype();
            CombatDronePrototype clone = source.Clone();

            clone.Rename("Independent Clone");

            Assert.That(clone.ModelName, Is.EqualTo("Independent Clone"));
            Assert.That(source.ModelName, Is.EqualTo("Swift Scout"));
        }

        [Test]
        public void Constructor_CopiesCallerOwnedModules()
        {
            var module = new PrototypeModule("Pulse Drive", 18);

            var prototype = new CombatDronePrototype(
                "Swift Scout",
                PrototypeFrameStyle.Capsule,
                0.82f,
                70,
                new[] { module });

            module.Upgrade(5);

            Assert.That(prototype.Modules[0].Power, Is.EqualTo(18));
        }

        [Test]
        public void Constructor_EmptyModelName_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new CombatDronePrototype(
                    " ",
                    PrototypeFrameStyle.Capsule,
                    1f,
                    100,
                    new[] { new PrototypeModule("Module", 1) }));
        }

        [Test]
        public void Constructor_InvalidFrameStyle_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CombatDronePrototype(
                    "Invalid",
                    (PrototypeFrameStyle)999,
                    1f,
                    100,
                    new[] { new PrototypeModule("Module", 1) }));
        }

        [TestCase(0f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void Constructor_InvalidVisualScale_Throws(float scale)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CombatDronePrototype(
                    "Invalid",
                    PrototypeFrameStyle.Cube,
                    scale,
                    100,
                    new[] { new PrototypeModule("Module", 1) }));
        }

        [Test]
        public void Constructor_EmptyModules_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new CombatDronePrototype(
                    "Invalid",
                    PrototypeFrameStyle.Cube,
                    1f,
                    100,
                    Array.Empty<PrototypeModule>()));
        }

        [Test]
        public void Constructor_NullModules_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CombatDronePrototype(
                    "Invalid",
                    PrototypeFrameStyle.Cube,
                    1f,
                    100,
                    null));
        }

        [Test]
        public void Constructor_NullModuleEntry_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new CombatDronePrototype(
                    "Invalid",
                    PrototypeFrameStyle.Cube,
                    1f,
                    100,
                    new PrototypeModule[] { null }));
        }

        [Test]
        public void UpgradeModule_InvalidIndex_Throws()
        {
            CombatDronePrototype source = CreatePrototype();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => source.UpgradeModule(5, 1));
        }

        [Test]
        public void PrototypeModule_InvalidUpgrade_Throws()
        {
            var module = new PrototypeModule("Pulse Drive", 18);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => module.Upgrade(0));
        }

        [Test]
        public void PrototypeModule_OverflowingUpgrade_Throws()
        {
            var module =
                new PrototypeModule(
                    "Maximum Module",
                    int.MaxValue);

            Assert.Throws<OverflowException>(
                () => module.Upgrade(1));
        }

        [Test]
        public void ScriptableObjectAsset_CreatesIndependentRuntimePrototypes()
        {
            DronePrototypeAsset asset = CreateAsset();

            try
            {
                CombatDronePrototype first =
                    asset.CreateRuntimePrototype();
                CombatDronePrototype second =
                    asset.CreateRuntimePrototype();

                first.UpgradeModule(0, 5);

                Assert.That(first, Is.Not.SameAs(second));
                Assert.That(first.Modules[0], Is.Not.SameAs(second.Modules[0]));
                Assert.That(first.Modules[0].Power, Is.EqualTo(23));
                Assert.That(second.Modules[0].Power, Is.EqualTo(18));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(asset);
            }
        }

        private static CombatDronePrototype CreatePrototype()
        {
            return new CombatDronePrototype(
                "Swift Scout",
                PrototypeFrameStyle.Capsule,
                0.82f,
                70,
                new[]
                {
                    new PrototypeModule("Pulse Drive", 18),
                    new PrototypeModule("Recon Lens", 12)
                });
        }

        private static DronePrototypeAsset CreateAsset()
        {
            DronePrototypeAsset asset =
                ScriptableObject.CreateInstance<DronePrototypeAsset>();

            asset.Configure(
                "Swift Scout",
                PrototypeFrameStyle.Capsule,
                0.82f,
                70,
                new[]
                {
                    new PrototypeModuleConfiguration("Pulse Drive", 18),
                    new PrototypeModuleConfiguration("Recon Lens", 12)
                });

            return asset;
        }
    }
}
