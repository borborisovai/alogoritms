namespace Heap;

public class MinHeap<T> where T : IComparable<T>
{
    private List<T> items = new();

    public int Count => items.Count;

    public void Insert(T value)
    {
        items.Add(value);
        SiftUp(items.Count - 1);
    }

    public T Peak()
    {
        if (items.Count == 0) throw new Exception("Куча пуста");
        return items[0];
    }

    public T Pop()
    {
        if (items.Count == 0) throw new Exception("Куча пуста");

        T min = items[0];
        int last = items.Count - 1;
        items[0] = items[last];
        items.RemoveAt(last);

        if (items.Count > 0) SiftDown(0);
        return min;
    }

    public static MinHeap<T> GetHeap(T[] array)
    {
        MinHeap<T> heap = new();
        heap.items = new List<T>(array);

        for (int i = heap.items.Count / 2 - 1; i >= 0; i--)
        {
            heap.SiftDown(i);
        }

        return heap;
    }

    private void SiftUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (items[i].CompareTo(items[parent]) >= 0) break;

            (items[i], items[parent]) = (items[parent], items[i]);
            i = parent;
        }
    }

    private void SiftDown(int i)
    {
        while (true)
        {
            int smallest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < items.Count && items[left].CompareTo(items[smallest]) < 0)
                smallest = left;
            if (right < items.Count && items[right].CompareTo(items[smallest]) < 0)
                smallest = right;

            if (smallest == i) break;

            (items[i], items[smallest]) = (items[smallest], items[i]);
            i = smallest;
        }
    }
}

public class MaxHeap<T> where T : IComparable<T>
{
    private List<T> items = new();

    public int Count => items.Count;

    public void Insert(T value)
    {
        items.Add(value);
        SiftUp(items.Count - 1);
    }

    public T Peak()
    {
        if (items.Count == 0) throw new Exception("Куча пуста");
        return items[0];
    }

    public T Pop()
    {
        if (items.Count == 0) throw new Exception("Куча пуста");

        T max = items[0];
        int last = items.Count - 1;
        items[0] = items[last];
        items.RemoveAt(last);

        if (items.Count > 0) SiftDown(0);
        return max;
    }

    public static MaxHeap<T> GetHeap(T[] array)
    {
        MaxHeap<T> heap = new();
        heap.items = new List<T>(array);

        for (int i = heap.items.Count / 2 - 1; i >= 0; i--)
        {
            heap.SiftDown(i);
        }

        return heap;
    }

    private void SiftUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (items[i].CompareTo(items[parent]) <= 0) break;

            (items[i], items[parent]) = (items[parent], items[i]);
            i = parent;
        }
    }

    private void SiftDown(int i)
    {
        while (true)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < items.Count && items[left].CompareTo(items[largest]) > 0)
                largest = left;
            if (right < items.Count && items[right].CompareTo(items[largest]) > 0)
                largest = right;

            if (largest == i) break;

            (items[i], items[largest]) = (items[largest], items[i]);
            i = largest;
        }
    }
}
