namespace Heap;

public class PriorityItem<TValue, TPriority> : IComparable<PriorityItem<TValue, TPriority>>
    where TPriority : IComparable<TPriority>
    {
        public TValue Value { get; set; }
        public TPriority Priority { get; set; }
        public long Order { get; set; }

        public PriorityItem(TValue value, TPriority priority, long order)
        {
            Value = value;
            Priority = priority;
            Order = order;
        }

        public int CompareTo(PriorityItem<TValue, TPriority>? other)
        {
            if (other is null) return 1;
            int cmp = Priority.CompareTo(other.Priority);
            return cmp != 0 ? cmp : Order.CompareTo(other.Order);
        }
    }

    public class HeapPriorityQueue<TValue, TPriority> where TPriority : IComparable<TPriority>
    {
        private MinHeap<PriorityItem<TValue, TPriority>> heap = new();
        private long counter = 0;

        public int Count => heap.Count;

        public void Enqueue(TValue value, TPriority priority)
        {
            heap.Insert(new PriorityItem<TValue, TPriority>(value, priority, counter++));
        }

        public TValue Dequeue()
        {
            return heap.Pop().Value;
        }

        public TValue Peak()
        {
            return heap.Peak().Value;
        }
    }
