using System;
using System.Collections.Generic;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    public sealed class GameEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> subscribers =
            new Dictionary<Type, List<Delegate>>();

        public bool Subscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            Type eventType = typeof(TEvent);

            if (!subscribers.TryGetValue(eventType, out List<Delegate> handlers))
            {
                handlers = new List<Delegate>();
                subscribers.Add(eventType, handlers);
            }

            if (handlers.Contains(handler))
            {
                return false;
            }

            handlers.Add(handler);
            return true;
        }

        public bool Unsubscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            Type eventType = typeof(TEvent);

            if (!subscribers.TryGetValue(eventType, out List<Delegate> handlers))
            {
                return false;
            }

            bool removed = handlers.Remove(handler);

            if (handlers.Count == 0)
            {
                subscribers.Remove(eventType);
            }

            return removed;
        }

        public int Publish<TEvent>(TEvent eventData)
        {
            if (ReferenceEquals(eventData, null))
            {
                throw new ArgumentNullException(nameof(eventData));
            }

            Type eventType = typeof(TEvent);

            if (!subscribers.TryGetValue(eventType, out List<Delegate> handlers))
            {
                return 0;
            }

            Delegate[] snapshot = handlers.ToArray();

            for (int i = 0; i < snapshot.Length; i++)
            {
                ((Action<TEvent>)snapshot[i]).Invoke(eventData);
            }

            return snapshot.Length;
        }

        public int SubscriberCount<TEvent>()
        {
            return subscribers.TryGetValue(
                typeof(TEvent),
                out List<Delegate> handlers)
                ? handlers.Count
                : 0;
        }

        public void Clear()
        {
            subscribers.Clear();
        }
    }
}
