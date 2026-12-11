using System.Collections;
using System.Diagnostics;
using ProductionLib;

namespace Lab11;

// Задания 1 и 2. Очередь и стек хранят независимые копии объектов.
public class WorkCollections
{
    public Queue Queue { get; private set; } = new Queue();
    public Stack<Production> Stack { get; private set; } = new();
    public void AddQueue(Production item) => Queue.Enqueue((Production)item.Clone());
    public void AddStack(Production item) => Stack.Push((Production)item.Clone());
    public bool RemoveQueue(string name)
    {
        bool removed = false;
        int count = Queue.Count;
        for (int i = 0; i < count; i++)
        {
            var item = (Production)Queue.Dequeue();
            if (!removed && string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)) removed = true;
            else Queue.Enqueue(item);
        }
        return removed;
    }
    public bool RemoveStack(string name)
    {
        var items = Stack.ToList();
        int index = items.FindIndex(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        if (index < 0) return false;
        items.RemoveAt(index); items.Reverse(); Stack = new Stack<Production>(items); return true;
    }
    public Queue CloneQueue() => new Queue(Queue.Cast<Production>().Select(x => (Production)x.Clone()).ToArray());
    public Stack<Production> CloneStack() => new Stack<Production>(Stack.Reverse().Select(x => (Production)x.Clone()));
    public void SortQueue() => Queue = new Queue(Queue.Cast<Production>().OrderBy(x => x.Workers).ToArray());
    public void SortStack() => Stack = new Stack<Production>(Stack.OrderByDescending(x => x.Workers));
    public Production FindQueue(string name) => Queue.Cast<Production>().FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
    public Production FindStack(string name) => Stack.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
    public static int CountFactories(IEnumerable<Production> items) => items.OfType<Factory>().Count();
    public static IEnumerable<Shop> Shops(IEnumerable<Production> items) => items.OfType<Shop>();
    public static double TotalOutput(IEnumerable<Production> items) => items.Sum(x => x.Output);
}

// Задание 3. Содержимое ключа берётся из отдельного базового объекта.
public class TestCollections
{
    private Queue<Shop> shops = new();
    private Queue<string> strings = new();
    private Dictionary<Production, Shop> byProduction = new();
    private Dictionary<string, Shop> byString = new();
    public int Count => shops.Count;
    public int[] Counts => new[] { shops.Count, strings.Count, byProduction.Count, byString.Count };
    public static Shop Generate(int i) => new Shop($"Цех {i}", i % 10000 + 1, i, "Иванов", i % 99 + 1, i + 1);
    public TestCollections(int count = 1000)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
        for (int i = 0; i < count; i++) Add(Generate(i));
    }
    public void Add(Shop item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var copy = new Shop(item); Production key = copy.BaseProduction; string keyText = key.ToString();
        if (byProduction.ContainsKey(key) || byString.ContainsKey(keyText)) throw new ArgumentException("Такой ключ уже есть в коллекции");
        shops.Enqueue(copy); strings.Enqueue(copy.ToString()); byProduction.Add(key, copy); byString.Add(keyText, copy);
    }
    private static void RemoveFirst<T>(Queue<T> queue, T target)
    {
        bool removed = false; int count = queue.Count;
        for (int i = 0; i < count; i++) { var current = queue.Dequeue(); if (!removed && EqualityComparer<T>.Default.Equals(current, target)) removed = true; else queue.Enqueue(current); }
    }
    public bool Remove(Shop item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Production key = item.BaseProduction; string keyText = key.ToString();
        if (!byProduction.TryGetValue(key, out Shop existing) || !existing.Equals(item)) return false;
        RemoveFirst(shops, existing); RemoveFirst(strings, existing.ToString()); byProduction.Remove(key); byString.Remove(keyText); return true;
    }
    public bool[] Search(Shop item)
    {
        Production key = item.BaseProduction;
        return new[] { shops.Contains(item), strings.Contains(item.ToString()), byProduction.ContainsKey(key), byString.ContainsKey(key.ToString()), byProduction.ContainsValue(item) };
    }
    public (string Name, bool Found, long Ticks, int Repetitions)[] Measure(Shop item, int repetitions = 1000)
    {
        var key = item.BaseProduction; string keyText = key.ToString(), valueText = item.ToString();
        var checks = new (string Name, Func<bool> Search)[] {
            ("Queue<Shop>.Contains", () => shops.Contains(item)),
            ("Queue<string>.Contains", () => strings.Contains(valueText)),
            ("Dictionary<Production, Shop>.ContainsKey", () => byProduction.ContainsKey(key)),
            ("Dictionary<string, Shop>.ContainsKey", () => byString.ContainsKey(keyText)),
            ("Dictionary<Production, Shop>.ContainsValue", () => byProduction.ContainsValue(item)) };
        return checks.Select(c => { c.Search(); bool found = false; var timer = Stopwatch.StartNew(); for (int i = 0; i < repetitions; i++) found = c.Search(); timer.Stop(); return (c.Name, found, timer.ElapsedTicks, repetitions); }).ToArray();
    }
}
