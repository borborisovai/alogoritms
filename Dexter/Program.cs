using System;
using System.Collections.Generic;

var graph = new Graph(6);
graph.AddEdge(0, 1, 7);
graph.AddEdge(0, 2, 9);
graph.AddEdge(0, 5, 14);
graph.AddEdge(1, 2, 10);
graph.AddEdge(1, 3, 15);
graph.AddEdge(2, 3, 11);
graph.AddEdge(2, 5, 2);
graph.AddEdge(3, 4, 6);
graph.AddEdge(4, 5, 9);

var (dist, prev) = graph.Dijkstra(source: 0);

for (int v = 0; v < graph.VertexCount; v++)
{
    if (dist[v] == long.MaxValue)
    {
        Console.WriteLine($"0 -> {v}: пути нет");
        continue;
    }

    var path = Graph.RestorePath(prev, v);
    Console.WriteLine($"0 -> {v}: расстояние = {dist[v]}, путь: {string.Join(" -> ", path)}");
}

public class Graph
{
    private readonly List<(int To, int Weight)>[] _adj;

    public Graph(int vertexCount)
    {
        _adj = new List<(int To, int Weight)>[vertexCount];
        for (int i = 0; i < vertexCount; i++)
            _adj[i] = new List<(int To, int Weight)>();
    }

    public int VertexCount => _adj.Length;

    public void AddEdge(int from, int to, int weight, bool bidirectional = true)
    {
        if (weight < 0)
            throw new ArgumentException("Алгоритм Дейкстры не работает с отрицательными весами.");

        _adj[from].Add((to, weight));
        if (bidirectional)
            _adj[to].Add((from, weight));
    }

    public (long[] Dist, int[] Prev) Dijkstra(int source)
    {
        int n = VertexCount;
        var dist = new long[n];
        var prev = new int[n];
        Array.Fill(dist, long.MaxValue);
        Array.Fill(prev, -1);

        dist[source] = 0;

        var pq = new PriorityQueue<int, long>();
        pq.Enqueue(source, 0);

        while (pq.TryDequeue(out int u, out long d))
        {
            // Устаревшая запись: для u уже найден более короткий путь
            if (d > dist[u])
                continue;

            foreach (var (v, w) in _adj[u])
            {
                long newDist = dist[u] + w;
                if (newDist < dist[v])
                {
                    dist[v] = newDist;
                    prev[v] = u;
                    pq.Enqueue(v, newDist);
                }
            }
        }

        return (dist, prev);
    }

    public static List<int> RestorePath(int[] prev, int target)
    {
        var path = new List<int>();
        for (int v = target; v != -1; v = prev[v])
            path.Add(v);

        path.Reverse();
        return path;
    }
}
