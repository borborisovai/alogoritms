using Heap;

int[] numbers = { 42, 15, 88, 7, 23, 4, 61 };
Console.WriteLine(string.Join(", ", numbers));

MinHeap<int> minHeap = MinHeap<int>.GetHeap(numbers);
MaxHeap<int> maxHeap = MaxHeap<int>.GetHeap(numbers);

minHeap.Insert(10);
maxHeap.Insert(10);

Console.WriteLine($"MinHeap Peak: {minHeap.Peak()}");
Console.WriteLine($"MaxHeap Peak: {maxHeap.Peak()}");

Console.Write("MinHeap Pop: ");
while (minHeap.Count > 0)
    Console.Write(minHeap.Pop() + " ");
Console.WriteLine();

Console.Write("MaxHeap Pop: ");
while (maxHeap.Count > 0)
    Console.Write(maxHeap.Pop() + " ");
Console.WriteLine("\n");

HeapPriorityQueue<string, int> queue = new();
queue.Enqueue("Попить чай", 3);
queue.Enqueue("Починить прод", 1);
queue.Enqueue("Сдать КТ", 2);
queue.Enqueue("Потушить сервер", 1);

Console.WriteLine("Очередь:");
while (queue.Count > 0)
{
    Console.WriteLine("> " + queue.Dequeue());
}
