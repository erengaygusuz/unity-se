using System;
using Fotbiler.UnityDesignPatterns.AbstractFactoryPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.AbstractFactoryPattern
{
    public sealed class AbstractFactoryPatternTests
    {
        [Test]
        public void FantasyFactory_CreatesFantasyProductFamily()
        {
            var factory =
                new FantasyCombatKitFactory();

            Assert.That(
                factory.CreateUnit(CombatKitRole.Frontline),
                Is.TypeOf<FantasyUnitProduct>());

            Assert.That(
                factory.CreateWeapon(CombatKitRole.Frontline),
                Is.TypeOf<FantasyWeaponProduct>());

            Assert.That(
                factory.CreateAbility(CombatKitRole.Frontline),
                Is.TypeOf<FantasyAbilityProduct>());
        }

        [Test]
        public void SciFiFactory_CreatesSciFiProductFamily()
        {
            var factory =
                new SciFiCombatKitFactory();

            Assert.That(
                factory.CreateUnit(CombatKitRole.Ranged),
                Is.TypeOf<SciFiUnitProduct>());

            Assert.That(
                factory.CreateWeapon(CombatKitRole.Ranged),
                Is.TypeOf<SciFiWeaponProduct>());

            Assert.That(
                factory.CreateAbility(CombatKitRole.Ranged),
                Is.TypeOf<SciFiAbilityProduct>());
        }

        [TestCase(CombatKitRole.Frontline)]
        [TestCase(CombatKitRole.Ranged)]
        [TestCase(CombatKitRole.Support)]
        public void Assembler_WithFantasyFactory_ReturnsCompatibleFantasyKit(
            CombatKitRole role)
        {
            var assembler =
                new CombatKitAssembler(
                    new FantasyCombatKitFactory());

            CombatKitReceipt receipt =
                assembler.Assemble(role, 1);

            Assert.That(
                receipt.Theme,
                Is.EqualTo(CombatKitTheme.Fantasy));

            Assert.That(
                receipt.Role,
                Is.EqualTo(role));

            Assert.That(
                receipt.Unit.Theme,
                Is.EqualTo(receipt.Weapon.Theme));

            Assert.That(
                receipt.Unit.Theme,
                Is.EqualTo(receipt.Ability.Theme));

            Assert.That(
                receipt.Unit.Role,
                Is.EqualTo(receipt.Weapon.Role));

            Assert.That(
                receipt.Unit.Role,
                Is.EqualTo(receipt.Ability.Role));
        }

        [TestCase(CombatKitRole.Frontline)]
        [TestCase(CombatKitRole.Ranged)]
        [TestCase(CombatKitRole.Support)]
        public void Assembler_WithSciFiFactory_ReturnsCompatibleSciFiKit(
            CombatKitRole role)
        {
            var assembler =
                new CombatKitAssembler(
                    new SciFiCombatKitFactory());

            CombatKitReceipt receipt =
                assembler.Assemble(role, 2);

            Assert.That(
                receipt.Theme,
                Is.EqualTo(CombatKitTheme.SciFi));

            Assert.That(
                receipt.FactoryName,
                Is.EqualTo("Sci-Fi Lab"));

            Assert.That(
                receipt.Role,
                Is.EqualTo(role));
        }

        [Test]
        public void Constructor_NullFactory_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CombatKitAssembler(null));
        }

        [Test]
        public void Assemble_InvalidRole_Throws()
        {
            var assembler =
                new CombatKitAssembler(
                    new FantasyCombatKitFactory());

            Assert.Throws<ArgumentOutOfRangeException>(
                () => assembler.Assemble(
                    (CombatKitRole)999,
                    1));
        }

        [Test]
        public void Assemble_InvalidSequence_Throws()
        {
            var assembler =
                new CombatKitAssembler(
                    new FantasyCombatKitFactory());

            Assert.Throws<ArgumentOutOfRangeException>(
                () => assembler.Assemble(
                    CombatKitRole.Frontline,
                    0));
        }

        [Test]
        public void Assemble_ProductsDoNotMatchDeclaredFactoryTheme_Throws()
        {
            var assembler =
                new CombatKitAssembler(
                    new MislabeledFantasyFactory());

            Assert.Throws<InvalidOperationException>(
                () => assembler.Assemble(
                    CombatKitRole.Frontline,
                    1));
        }

        [Test]
        public void Receipt_WithMixedTheme_Throws()
        {
            Assert.Throws<InvalidOperationException>(
                () => new CombatKitReceipt(
                    1,
                    "Broken Factory",
                    new FantasyUnitProduct(CombatKitRole.Frontline),
                    new SciFiWeaponProduct(CombatKitRole.Frontline),
                    new FantasyAbilityProduct(CombatKitRole.Frontline)));
        }

        [Test]
        public void Receipt_WithMixedRole_Throws()
        {
            Assert.Throws<InvalidOperationException>(
                () => new CombatKitReceipt(
                    1,
                    "Broken Factory",
                    new FantasyUnitProduct(CombatKitRole.Frontline),
                    new FantasyWeaponProduct(CombatKitRole.Ranged),
                    new FantasyAbilityProduct(CombatKitRole.Frontline)));
        }

        [Test]
        public void Receipt_NullProduct_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CombatKitReceipt(
                    1,
                    "Broken Factory",
                    null,
                    new FantasyWeaponProduct(CombatKitRole.Frontline),
                    new FantasyAbilityProduct(CombatKitRole.Frontline)));
        }

        private sealed class MislabeledFantasyFactory : ICombatKitFactory
        {
            public string FamilyName => "Mislabeled Fantasy Factory";

            public CombatKitTheme Theme => CombatKitTheme.SciFi;

            public IUnitProduct CreateUnit(CombatKitRole role)
            {
                return new FantasyUnitProduct(role);
            }

            public IWeaponProduct CreateWeapon(CombatKitRole role)
            {
                return new FantasyWeaponProduct(role);
            }

            public IAbilityProduct CreateAbility(CombatKitRole role)
            {
                return new FantasyAbilityProduct(role);
            }
        }
    }
}
