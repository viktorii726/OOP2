using System.Collections;
using System.Diagnostics;
using System.Text;
using Lab11;
using ProductionLib;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
var data = new WorkCollections();
foreach (Production item in new Production[] { new Production("Производство", 30, 200, "Иванов"), new Shop("Цех", 40, 350, "Петров", 1, 150), new Workroom("Мастерская", 12, 100, "Сидоров", "слесарная"), new Factory("Фабрика", 90, 800, "Кузнецов", "текстиль", 3) }) { data.AddQueue(item); data.AddStack(item); }
while (true)
{
    Console.WriteLine("1 — очередь (задание 1)\n2 — стек (задание 2)\n3 — измерение поиска (задание 3)\n0 — выход");
    string choice = Console.ReadLine(); if (choice == null || choice == "0") break;
    if (choice == "3")
    {
        var c = new TestCollections();
        foreach (var (title, i) in new[] { ("Первый", 0), ("Средний", 500), ("Последний", 999), ("Отсутствующий", 1001) })
        {
            Console.WriteLine($"\n{title} элемент:");
            foreach (var row in c.Measure(TestCollections.Generate(i))) Console.WriteLine($"{row.Name}: найден = {row.Found}; {row.Ticks} тиков за {row.Repetitions} поисков; {(double)row.Ticks / Stopwatch.Frequency * 1_000_000_000 / row.Repetitions:F1} нс/поиск");
        }
        continue;
    }
    if (choice != "1" && choice != "2") { Console.WriteLine("Неизвестный пункт"); continue; }
    bool useQueue = choice == "1";
    while (true)
    {
        Console.WriteLine("\n1 — вывести; 2 — добавить; 3 — удалить; 4 — запросы; 5 — клонировать; 6 — сортировать; 7 — поиск; 0 — назад");
        string cmd = Console.ReadLine(); if (cmd == null || cmd == "0") break;
        IEnumerable<Production> items = useQueue ? data.Queue.Cast<Production>() : data.Stack;
        switch (cmd)
        {
            case "1": foreach (Production item in items) item.Show(); break;
            case "2":
                Console.WriteLine("Тип: 1 — производство, 2 — цех, 3 — мастерская, 4 — фабрика");
                Production added = Console.ReadLine() switch { "2" => new Shop(), "3" => new Workroom(), "4" => new Factory(), _ => new Production() };
                try { added.Init(); if (useQueue) data.AddQueue(added); else data.AddStack(added); Console.WriteLine("Добавлено"); }
                catch (FormatException) { Console.WriteLine("Ошибка: необходимо ввести число"); }
                catch (OverflowException) { Console.WriteLine("Число вне допустимого диапазона"); }
                break;
            case "3": Console.Write("Название: "); string name = Console.ReadLine() ?? ""; Console.WriteLine((useQueue ? data.RemoveQueue(name) : data.RemoveStack(name)) ? "Удалено" : "Не найдено"); break;
            case "4": Console.WriteLine($"Количество фабрик: {WorkCollections.CountFactories(items)}"); Console.WriteLine("Все цеха:"); foreach (var shop in WorkCollections.Shops(items)) shop.Show(); Console.WriteLine($"Суммарный выпуск: {WorkCollections.TotalOutput(items)} тыс. руб."); break;
            case "5": if (useQueue) { Queue clone = data.CloneQueue(); Console.WriteLine($"Создана глубокая копия очереди: {clone.Count} элементов"); } else { var clone = data.CloneStack(); Console.WriteLine($"Создана глубокая копия стека: {clone.Count} элементов"); } break;
            case "6": if (useQueue) data.SortQueue(); else data.SortStack(); Console.WriteLine("Отсортировано по числу рабочих, от меньшего к большему при переборе"); break;
            case "7": Console.Write("Название: "); string search = Console.ReadLine() ?? ""; var result = useQueue ? data.FindQueue(search) : data.FindStack(search); if (result == null) Console.WriteLine("Не найдено"); else result.Show(); break;
            default: Console.WriteLine("Неизвестный пункт"); break;
        }
    }
}
