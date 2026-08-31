using System;
using Fotbiler.UnityDesignPatterns.ObjectPoolPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.ObjectPoolPattern
{
    public sealed class ObjectPoolPatternTests
    {
        [Test]
        public void Constructor_PrewarmsEntireCapacity()
        {
            int created = 0;

            var pool =
                new FixedObjectPool<Token>(
                    4,
                    () =>
                    {
                        created++;
                        return new Token();
                    });

            Assert.That(created, Is.EqualTo(4));
            Assert.That(pool.Capacity, Is.EqualTo(4));
            Assert.That(pool.AvailableCount, Is.EqualTo(4));
            Assert.That(pool.ActiveCount, Is.Zero);
        }

        [Test]
        public void AcquireAndRelease_ReusesSameObject()
        {
            var pool =
                new FixedObjectPool<Token>(
                    1,
                    () => new Token());

            Assert.That(
                pool.TryAcquire(out Token first),
                Is.True);

            pool.Release(first);

            Assert.That(
                pool.TryAcquire(out Token second),
                Is.True);

            Assert.That(second, Is.SameAs(first));
            Assert.That(pool.AcquireCount, Is.EqualTo(2));
            Assert.That(pool.ReleaseCount, Is.EqualTo(1));
        }

        [Test]
        public void Acquire_WhenExhausted_ReturnsFalse()
        {
            var pool =
                new FixedObjectPool<Token>(
                    1,
                    () => new Token());

            Assert.That(pool.TryAcquire(out _), Is.True);
            Assert.That(pool.TryAcquire(out Token result), Is.False);
            Assert.That(result, Is.Null);
        }

        [Test]
        public void Release_ForeignObject_Throws()
        {
            var pool =
                new FixedObjectPool<Token>(
                    1,
                    () => new Token());

            Assert.Throws<InvalidOperationException>(
                () => pool.Release(new Token()));
        }

        [Test]
        public void Release_SameObjectTwice_Throws()
        {
            var pool =
                new FixedObjectPool<Token>(
                    1,
                    () => new Token());

            pool.TryAcquire(out Token token);
            pool.Release(token);

            Assert.Throws<InvalidOperationException>(
                () => pool.Release(token));
        }

        [Test]
        public void Constructor_InvalidCapacity_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new FixedObjectPool<Token>(
                    0,
                    () => new Token()));
        }

        [Test]
        public void Constructor_NullFactory_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new FixedObjectPool<Token>(
                    1,
                    null));
        }

        [Test]
        public void Constructor_FactoryReturnsNull_Throws()
        {
            Assert.Throws<InvalidOperationException>(
                () => new FixedObjectPool<Token>(
                    1,
                    () => null));
        }

        [Test]
        public void Constructor_FactoryReturnsSameInstanceTwice_Throws()
        {
            var shared = new Token();

            Assert.Throws<InvalidOperationException>(
                () => new FixedObjectPool<Token>(
                    2,
                    () => shared));
        }

        [Test]
        public void PeakActiveCount_TracksHighWaterMark()
        {
            var pool =
                new FixedObjectPool<Token>(
                    3,
                    () => new Token());

            pool.TryAcquire(out Token first);
            pool.TryAcquire(out Token second);

            Assert.That(pool.PeakActiveCount, Is.EqualTo(2));

            pool.Release(first);
            pool.Release(second);

            Assert.That(pool.PeakActiveCount, Is.EqualTo(2));
        }

        private sealed class Token
        {
        }
    }
}
