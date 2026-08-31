using System;
using Fotbiler.UnityDesignPatterns.EventBusPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.EventBusPattern
{
    public sealed class GameEventBusTests
    {
        private sealed class ReferenceEvent
        {
        }

        [Test]
        public void Subscribe_WithHandler_AddsSubscriber()
        {
            var bus = new GameEventBus();
            Action<EnemyDefeatedEvent> handler = eventData => { };

            bool added = bus.Subscribe(handler);

            Assert.That(added, Is.True);
            Assert.That(bus.SubscriberCount<EnemyDefeatedEvent>(), Is.EqualTo(1));
        }

        [Test]
        public void Subscribe_WithNull_Throws()
        {
            var bus = new GameEventBus();

            Assert.Throws<ArgumentNullException>(
                () => bus.Subscribe<EnemyDefeatedEvent>(null));
        }

        [Test]
        public void Subscribe_SameHandlerTwice_DoesNotDuplicate()
        {
            var bus = new GameEventBus();
            Action<EnemyDefeatedEvent> handler = eventData => { };

            bool first = bus.Subscribe(handler);
            bool second = bus.Subscribe(handler);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(bus.SubscriberCount<EnemyDefeatedEvent>(), Is.EqualTo(1));
        }

        [Test]
        public void Publish_WithSubscriber_InvokesSubscriber()
        {
            var bus = new GameEventBus();
            int receivedPoints = 0;
            bus.Subscribe<EnemyDefeatedEvent>(eventData => receivedPoints = eventData.Points);

            int delivered = bus.Publish(new EnemyDefeatedEvent(10));

            Assert.That(delivered, Is.EqualTo(1));
            Assert.That(receivedPoints, Is.EqualTo(10));
        }

        [Test]
        public void Publish_WithMultipleSubscribers_InvokesAll()
        {
            var bus = new GameEventBus();
            int firstCount = 0;
            int secondCount = 0;

            bus.Subscribe<EnemyDefeatedEvent>(eventData => firstCount++);
            bus.Subscribe<EnemyDefeatedEvent>(eventData => secondCount++);

            int delivered = bus.Publish(new EnemyDefeatedEvent(10));

            Assert.That(delivered, Is.EqualTo(2));
            Assert.That(firstCount, Is.EqualTo(1));
            Assert.That(secondCount, Is.EqualTo(1));
        }

        [Test]
        public void Publish_WithDifferentEventType_DoesNotNotifyOtherSubscribers()
        {
            var bus = new GameEventBus();
            int enemyNotifications = 0;
            int damageNotifications = 0;

            bus.Subscribe<EnemyDefeatedEvent>(eventData => enemyNotifications++);
            bus.Subscribe<PlayerDamagedEvent>(eventData => damageNotifications++);

            bus.Publish(new EnemyDefeatedEvent(10));

            Assert.That(enemyNotifications, Is.EqualTo(1));
            Assert.That(damageNotifications, Is.Zero);
        }

        [Test]
        public void Publish_WithNoSubscribers_ReturnsZero()
        {
            var bus = new GameEventBus();

            int delivered = bus.Publish(new EnemyDefeatedEvent(10));

            Assert.That(delivered, Is.Zero);
        }

        [Test]
        public void Publish_WithNullReferenceEvent_Throws()
        {
            var bus = new GameEventBus();

            Assert.Throws<ArgumentNullException>(
                () => bus.Publish<ReferenceEvent>(null));
        }

        [Test]
        public void Unsubscribe_RemovesHandlerAndStopsDelivery()
        {
            var bus = new GameEventBus();
            int notificationCount = 0;
            Action<EnemyDefeatedEvent> handler = eventData => notificationCount++;

            bus.Subscribe(handler);
            bool removed = bus.Unsubscribe(handler);
            int delivered = bus.Publish(new EnemyDefeatedEvent(10));

            Assert.That(removed, Is.True);
            Assert.That(delivered, Is.Zero);
            Assert.That(notificationCount, Is.Zero);
        }

        [Test]
        public void Unsubscribe_UnknownHandler_ReturnsFalse()
        {
            var bus = new GameEventBus();
            Action<EnemyDefeatedEvent> handler = eventData => { };

            Assert.That(bus.Unsubscribe(handler), Is.False);
        }

        [Test]
        public void Unsubscribe_WithNull_Throws()
        {
            var bus = new GameEventBus();

            Assert.Throws<ArgumentNullException>(
                () => bus.Unsubscribe<EnemyDefeatedEvent>(null));
        }

        [Test]
        public void Publish_WhenHandlerUnsubscribesDuringDispatch_UsesStableSnapshot()
        {
            var bus = new GameEventBus();
            int firstCount = 0;
            int secondCount = 0;

            Action<EnemyDefeatedEvent> first = null;
            first = eventData =>
            {
                firstCount++;
                bus.Unsubscribe(first);
            };

            Action<EnemyDefeatedEvent> second = eventData => secondCount++;

            bus.Subscribe(first);
            bus.Subscribe(second);

            int firstDelivery = bus.Publish(new EnemyDefeatedEvent(10));
            int secondDelivery = bus.Publish(new EnemyDefeatedEvent(10));

            Assert.That(firstDelivery, Is.EqualTo(2));
            Assert.That(secondDelivery, Is.EqualTo(1));
            Assert.That(firstCount, Is.EqualTo(1));
            Assert.That(secondCount, Is.EqualTo(2));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void EnemyDefeatedEvent_WithNonPositivePoints_Throws(int points)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new EnemyDefeatedEvent(points));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void PlayerDamagedEvent_WithNonPositiveAmount_Throws(int amount)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new PlayerDamagedEvent(amount));
        }

        [Test]
        public void Clear_RemovesEverySubscriber()
        {
            var bus = new GameEventBus();
            bus.Subscribe<EnemyDefeatedEvent>(eventData => { });
            bus.Subscribe<PlayerDamagedEvent>(eventData => { });

            bus.Clear();

            Assert.That(bus.SubscriberCount<EnemyDefeatedEvent>(), Is.Zero);
            Assert.That(bus.SubscriberCount<PlayerDamagedEvent>(), Is.Zero);
        }
    }
}
