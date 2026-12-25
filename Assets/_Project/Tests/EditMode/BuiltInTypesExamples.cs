using System;
using NUnit.Framework;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class BuiltInTypesExamples
    {
        [Test]
        public void IntegerExamples_ShowSizesSignsAndSuffixes()
        {
            byte opacity = 255;
            sbyte offset = -10;
            short temperature = -200;
            ushort itemId = 60000;
            int lives = 3;
            uint population = 4_000_000_000U;
            long distance = -5_000_000_000L;
            ulong total = 12_000_000_000UL;
            nint nativeOffset = -1;
            nuint nativeCount = 8;

            Assert.That(opacity, Is.EqualTo(byte.MaxValue));
            Assert.That(offset, Is.LessThan(0));
            Assert.That(temperature, Is.GreaterThan(short.MinValue));
            Assert.That(itemId, Is.GreaterThan(ushort.MinValue));
            Assert.That(lives, Is.EqualTo(3));
            Assert.That(population, Is.GreaterThan(3_000_000_000U));
            Assert.That(distance, Is.LessThan(0L));
            Assert.That(total, Is.GreaterThan(10_000_000_000UL));
            Assert.That((long)nativeOffset, Is.EqualTo(-1L));
            Assert.That((ulong)nativeCount, Is.EqualTo(8UL));
            Assert.That(IntPtr.Size, Is.EqualTo(4).Or.EqualTo(8));
            Assert.That(UIntPtr.Size, Is.EqualTo(IntPtr.Size));
            Assert.That(sizeof(byte) + sizeof(sbyte), Is.EqualTo(2));
            Assert.That(sizeof(short) + sizeof(ushort), Is.EqualTo(4));
            Assert.That(sizeof(int) + sizeof(uint), Is.EqualTo(8));
            Assert.That(sizeof(long) + sizeof(ulong), Is.EqualTo(16));
        }

        [Test]
        public void FractionalExamples_CompareSignificantDigits()
        {
            float speed = 2.5f;
            double preciseSpeed = 2.75D;
            decimal price = 0.10M;

            Assert.That(speed, Is.EqualTo(2.5f));
            Assert.That(preciseSpeed, Is.EqualTo(2.75));
            Assert.That(price + 0.20M, Is.EqualTo(0.30M));
            Assert.That(16_777_217f, Is.EqualTo(16_777_216f));
            Assert.That(16_777_217d, Is.GreaterThan(16_777_216d));
            Assert.That(sizeof(float), Is.EqualTo(4));
            Assert.That(sizeof(double), Is.EqualTo(8));
            Assert.That(sizeof(decimal), Is.EqualTo(16));
        }

        [Test]
        public void TextAndBooleanExamples_CountUtf16CodeUnits()
        {
            bool hasKey = false;
            char initial = 'A';
            string characterName = "Arthur";
            string keySymbol = "\U0001F511";

            Assert.That(hasKey, Is.False);
            Assert.That(initial, Is.EqualTo(characterName[0]));
            Assert.That(sizeof(bool), Is.EqualTo(1));
            Assert.That(sizeof(char), Is.EqualTo(2));
            Assert.That(characterName.Length, Is.EqualTo(6));
            Assert.That(keySymbol.Length, Is.EqualTo(2));
        }

        [Test]
        public void InferenceExamples_DistinguishStaticTypesAndRuntimeBinding()
        {
            var speed = 2.5f;
            var preciseSpeed = 2.5;
            object boxed = 3;
            dynamic label = "Arthur";

            speed = 2.75f;
            int length = label.Length;
            Assert.That(speed, Is.TypeOf<float>());
            Assert.That(preciseSpeed, Is.TypeOf<double>());
            Assert.That((int)boxed, Is.EqualTo(3));
            Assert.That(length, Is.EqualTo(6));
        }
    }
}
