using System;
using Fotbiler.UnityDesignPatterns.ObserverPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.ObserverPattern
{
    public sealed class ObservableHealthTests
    {
        private sealed class RecordingObserver : IHealthObserver
        {
            public int NotificationCount { get; private set; }
            public HealthSnapshot LastSnapshot { get; private set; }

            public void OnHealthChanged(HealthSnapshot snapshot)
            {
                NotificationCount++;
                LastSnapshot = snapshot;
            }
        }

        [Test]
        public void Constructor_WithPositiveMaximum_StartsAtMaximum()
        {
            var health = new ObservableHealth(100);

            Assert.That(health.Current, Is.EqualTo(100));
            Assert.That(health.Maximum, Is.EqualTo(100));
            Assert.That(health.ObserverCount, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_WithNonPositiveMaximum_Throws(int maximum)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new ObservableHealth(maximum));
        }

        [Test]
        public void Subscribe_WithObserver_AddsObserver()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();

            bool added = health.Subscribe(observer);

            Assert.That(added, Is.True);
            Assert.That(health.ObserverCount, Is.EqualTo(1));
        }

        [Test]
        public void Subscribe_WithNull_Throws()
        {
            var health = new ObservableHealth(100);

            Assert.Throws<ArgumentNullException>(
                () => health.Subscribe(null));
        }

        [Test]
        public void Subscribe_SameObserverTwice_DoesNotDuplicateRegistration()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();

            bool first = health.Subscribe(observer);
            bool second = health.Subscribe(observer);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(health.ObserverCount, Is.EqualTo(1));
        }

        [Test]
        public void TakeDamage_WithSubscribedObserver_NotifiesObserver()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();
            health.Subscribe(observer);

            health.TakeDamage(20);

            Assert.That(observer.NotificationCount, Is.EqualTo(1));
            Assert.That(observer.LastSnapshot.Current, Is.EqualTo(80));
        }

        [Test]
        public void TakeDamage_WithMultipleObservers_NotifiesAllObservers()
        {
            var health = new ObservableHealth(100);
            var first = new RecordingObserver();
            var second = new RecordingObserver();

            health.Subscribe(first);
            health.Subscribe(second);
            health.TakeDamage(25);

            Assert.That(first.NotificationCount, Is.EqualTo(1));
            Assert.That(second.NotificationCount, Is.EqualTo(1));
            Assert.That(first.LastSnapshot.Current, Is.EqualTo(75));
            Assert.That(second.LastSnapshot.Current, Is.EqualTo(75));
        }

        [Test]
        public void Unsubscribe_RemovesObserverAndStopsNotifications()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();

            health.Subscribe(observer);
            bool removed = health.Unsubscribe(observer);
            health.TakeDamage(20);

            Assert.That(removed, Is.True);
            Assert.That(health.ObserverCount, Is.Zero);
            Assert.That(observer.NotificationCount, Is.Zero);
        }

        [Test]
        public void Unsubscribe_UnknownObserver_ReturnsFalse()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();

            Assert.That(health.Unsubscribe(observer), Is.False);
        }

        [Test]
        public void Unsubscribe_WithNull_Throws()
        {
            var health = new ObservableHealth(100);

            Assert.Throws<ArgumentNullException>(
                () => health.Unsubscribe(null));
        }

        [Test]
        public void TakeDamage_WithZero_DoesNotNotify()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();
            health.Subscribe(observer);

            health.TakeDamage(0);

            Assert.That(observer.NotificationCount, Is.Zero);
        }

        [Test]
        public void TakeDamage_WithNegativeAmount_Throws()
        {
            var health = new ObservableHealth(100);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => health.TakeDamage(-1));
        }

        [Test]
        public void TakeDamage_Overkill_ClampsToZeroAndNotifiesOnce()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();
            health.Subscribe(observer);

            health.TakeDamage(500);

            Assert.That(health.Current, Is.Zero);
            Assert.That(observer.NotificationCount, Is.EqualTo(1));
            Assert.That(observer.LastSnapshot.IsDepleted, Is.True);
        }

        [Test]
        public void Heal_AfterDamage_NotifiesWithNewHealth()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();

            health.TakeDamage(50);
            health.Subscribe(observer);
            health.Heal(20);

            Assert.That(health.Current, Is.EqualTo(70));
            Assert.That(observer.NotificationCount, Is.EqualTo(1));
            Assert.That(observer.LastSnapshot.Current, Is.EqualTo(70));
        }

        [Test]
        public void Heal_AboveMaximum_ClampsToMaximum()
        {
            var health = new ObservableHealth(100);
            health.TakeDamage(10);

            health.Heal(500);

            Assert.That(health.Current, Is.EqualTo(100));
        }

        [Test]
        public void Heal_WithNegativeAmount_Throws()
        {
            var health = new ObservableHealth(100);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => health.Heal(-1));
        }

        [Test]
        public void ResetToMaximum_AfterDamage_NotifiesObserver()
        {
            var health = new ObservableHealth(100);
            var observer = new RecordingObserver();

            health.TakeDamage(50);
            health.Subscribe(observer);
            health.ResetToMaximum();

            Assert.That(health.Current, Is.EqualTo(100));
            Assert.That(observer.NotificationCount, Is.EqualTo(1));
        }
    }
}
