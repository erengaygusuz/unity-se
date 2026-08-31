using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Fotbiler.UnityDesignPatterns.ObjectPoolPattern
{
    public sealed class FixedObjectPool<T>
        where T : class
    {
        private readonly Queue<T> available;
        private readonly HashSet<T> allItems;
        private readonly HashSet<T> activeItems;

        public FixedObjectPool(
            int capacity,
            Func<T> factory)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(capacity),
                    capacity,
                    "Pool capacity must be greater than zero.");
            }

            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            Capacity = capacity;

            var comparer =
                ReferenceComparer<T>.Instance;

            available =
                new Queue<T>(capacity);

            allItems =
                new HashSet<T>(comparer);

            activeItems =
                new HashSet<T>(comparer);

            for (int i = 0; i < capacity; i++)
            {
                T item = factory();

                if (item == null)
                {
                    throw new InvalidOperationException(
                        "Pool factory returned null.");
                }

                if (!allItems.Add(item))
                {
                    throw new InvalidOperationException(
                        "Pool factory must return a unique instance for every slot.");
                }

                available.Enqueue(item);
            }
        }

        public int Capacity { get; }

        public int AvailableCount => available.Count;

        public int ActiveCount => activeItems.Count;

        public int AcquireCount { get; private set; }

        public int ReleaseCount { get; private set; }

        public int PeakActiveCount { get; private set; }

        public bool TryAcquire(out T item)
        {
            if (available.Count == 0)
            {
                item = null;
                return false;
            }

            item = available.Dequeue();

            if (!activeItems.Add(item))
            {
                throw new InvalidOperationException(
                    "Pool attempted to activate an already active item.");
            }

            AcquireCount++;

            if (activeItems.Count > PeakActiveCount)
            {
                PeakActiveCount = activeItems.Count;
            }

            return true;
        }

        public void Release(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (!allItems.Contains(item))
            {
                throw new InvalidOperationException(
                    "Cannot release an object that does not belong to this pool.");
            }

            if (!activeItems.Remove(item))
            {
                throw new InvalidOperationException(
                    "Cannot release an object that is not currently active.");
            }

            available.Enqueue(item);
            ReleaseCount++;
        }

        private sealed class ReferenceComparer<TItem> :
            IEqualityComparer<TItem>
            where TItem : class
        {
            public static readonly ReferenceComparer<TItem> Instance =
                new ReferenceComparer<TItem>();

            public bool Equals(TItem x, TItem y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(TItem obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
