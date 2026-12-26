using System;
using NUnit.Framework;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class ArithmeticOperatorsExamples
    {
        [Test]
        public void WholeNumbers_AddSubtractAndMultiply()
        {
            int attack = 8;
            int bonus = 2;
            int armor = 3;

            Assert.That(attack + bonus, Is.EqualTo(10));
            Assert.That(attack - armor, Is.EqualTo(5));
            Assert.That(attack * bonus, Is.EqualTo(16));
        }

        [Test]
        public void SameInputs_ChangeTheGrouping_ProduceThirteenAndTen()
        {
            int attack = 8;
            int multiplier = 2;
            int armor = 3;

            int damageA = attack * multiplier - armor;
            int damageB = (attack - armor) * multiplier;

            Assert.That(damageA, Is.EqualTo(13));
            Assert.That(damageB, Is.EqualTo(10));
            Assert.That(attack, Is.EqualTo(8));
        }

        [Test]
        public void MixedOperators_UsePrecedenceThenLeftAssociativity()
        {
            Assert.That(8 - 3 * 2, Is.EqualTo(2));
            Assert.That((8 - 3) * 2, Is.EqualTo(10));
            Assert.That(12 / 3 * 2, Is.EqualTo(8));
            Assert.That(12 / (3 * 2), Is.EqualTo(2));
            Assert.That(10 - 3 - 2, Is.EqualTo(5));
        }

        [Test]
        public void Division_UsesTheTypesOfTheOperands()
        {
            int amount = 7;
            float alreadyTruncated = amount / 2;

            Assert.That(amount / 2, Is.EqualTo(3));
            Assert.That(-amount / 2, Is.EqualTo(-3));
            Assert.That(alreadyTruncated, Is.EqualTo(3f));
            Assert.That(amount / 2f, Is.EqualTo(3.5f));
        }

        [Test]
        public void Remainder_WhenNonzero_FollowsTheDividendSign()
        {
            Assert.That(7 % 3, Is.EqualTo(1));
            Assert.That(-7 % 3, Is.EqualTo(-1));
            Assert.That(7 % -3, Is.EqualTo(1));
            Assert.That(-7 % -3, Is.EqualTo(-1));
            Assert.That(6 % 3, Is.Zero);
        }

        [Test]
        public void PrefixAndPostfix_ReturnDifferentValues()
        {
            int value = 3;
            int a = value++;
            Assert.That(a, Is.EqualTo(3));
            Assert.That(value, Is.EqualTo(4));

            int b = ++value;
            Assert.That(b, Is.EqualTo(5));
            Assert.That(value, Is.EqualTo(5));

            int c = value--;
            Assert.That(c, Is.EqualTo(5));
            Assert.That(value, Is.EqualTo(4));

            int d = --value;
            Assert.That(d, Is.EqualTo(3));
            Assert.That(value, Is.EqualTo(3));
        }

        [Test]
        public void ZeroDivisor_DistinguishesExceptionsInfinityAndNaN()
        {
            int zero = 0;
            decimal decimalZero = 0m;
            float floatZero = 0f;

            Assert.Throws<DivideByZeroException>(() => { _ = 7 / zero; });
            Assert.Throws<DivideByZeroException>(() => { _ = 7 % zero; });
            Assert.Throws<DivideByZeroException>(() => { _ = 7m / decimalZero; });
            Assert.That(float.IsPositiveInfinity(7f / floatZero), Is.True);
            Assert.That(float.IsNegativeInfinity(-7f / floatZero), Is.True);
            Assert.That(float.IsNaN(0f / floatZero), Is.True);
            Assert.That(float.IsNaN(7f % floatZero), Is.True);
        }
    }
}
