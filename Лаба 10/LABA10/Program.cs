using System;
using ProductionLib;

namespace LABA10
{
    class Program
    {
        static Random rnd = new Random();

        // Создает массив из n объектов. Первые четыре - по одному каждого типа,
        // остальные случайного типа
        static Production[] CreateArray(int n)
        {
            Production[] arr = new Production[n];
            for (int i = 0; i < n; i++)
            {
                int type = i < 4 ? i : rnd.Next(4);
                if (type == 0) arr[i] = new Production();
                else if (type == 1) arr[i] = new Shop();
                else if (type == 2) arr[i] = new Workroom();
                else arr[i] = new Factory();
                arr[i].RandomInit();
            }
            return arr;
        }

        static void ShowArray(Production[] arr)
        {
            foreach (Production p in arr)
                p.Show();
        }

        // Часть 1 
        static void Part1()
        {
            Console.WriteLine("ЧАСТЬ 1. Иерархия классов");

            Console.WriteLine("Ввод цеха с клавиатуры:");
            Shop shop = new Shop();
            shop.Init();
            shop.Show();

            Production[] arr = CreateArray(8);

            Console.WriteLine("\nПросмотр массива виртуальным методом Show():");
            foreach (Production p in arr)
                p.Show();

            Console.WriteLine("\nПросмотр массива обычным методом ShowInfo():");
            foreach (Production p in arr)
                p.ShowInfo();

            Console.WriteLine("\nПроверка конструктора копирования и Equals:");
            Shop copy = new Shop(shop);
            Console.WriteLine("Копия равна оригиналу: " + shop.Equals(copy));
            copy.ShopNumber = copy.ShopNumber % 99 + 1;
            Console.WriteLine("После изменения номера цеха: " + shop.Equals(copy));
            Console.WriteLine("Цех равен фабрике: " + shop.Equals(arr[3]));
        }

        // Часть 2 
        static void Part2()
        {
            Console.WriteLine("\nЧАСТЬ 2. Запросы ");
            Production[] arr = CreateArray(12);
            ShowArray(arr);

            Console.Write("\nЗапрос 1. Минимальное число рабочих в цехе: ");
            int min = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Цехи:");
            foreach (string s in Queries.ShopNames(arr, min))
                Console.WriteLine("  " + s);

            Console.WriteLine("\nЗапрос 2. Специализации: " +
                              string.Join(", ", Workroom.Specializations));
            Console.Write("Введите специализацию: ");
            string spec = Console.ReadLine();
            Console.WriteLine("Количество мастерских: " + Queries.CountWorkrooms(arr, spec));

            Console.WriteLine("\nЗапрос 3. Отрасли: " +
                              string.Join(", ", Factory.Industries));
            Console.Write("Введите отрасль: ");
            string industry = Console.ReadLine();
            Console.WriteLine("Средний выпуск фабрик: " + Queries.AverageOutput(arr, industry));

            int[] counts = Queries.CountTypes(arr);
            Console.WriteLine("\nЗапрос 4. Объектов в массиве:");
            Console.WriteLine("  Production: " + counts[0]);
            Console.WriteLine("  Shop: " + counts[1]);
            Console.WriteLine("  Workroom: " + counts[2]);
            Console.WriteLine("  Factory: " + counts[3]);
        }

        // Часть 3 
        static void Part3()
        {
            Console.WriteLine("\n ЧАСТЬ 3. Интерфейсы");
            Production[] arr = CreateArray(10);
            Console.WriteLine("Исходный массив:");
            ShowArray(arr);

            // сортировка через IComparable (по числу рабочих)
            Array.Sort(arr);
            Console.WriteLine("\nСортировка по числу рабочих (IComparable):");
            ShowArray(arr);

            // бинарный поиск по числу рабочих
            int w = arr[3].Workers;
            Console.WriteLine("\nБинарный поиск, рабочих " + w + ": индекс " +
                              Queries.BinarySearch(arr, w));
            Console.WriteLine("Бинарный поиск, рабочих 0: индекс " +
                              Queries.BinarySearch(arr, 0));

            // сортировка через IComparer (по объему выпуска)
            Array.Sort(arr, new SortByOutput());
            Console.WriteLine("\nСортировка по объему выпуска (IComparer):");
            ShowArray(arr);

            // сортировка по названию и поиск по названию
            Array.Sort(arr, new SortByName());
            Console.WriteLine("\nСортировка по названию (IComparer):");
            ShowArray(arr);

            Console.Write("\nВведите название для поиска: ");
            Production key = new Production();
            key.Name = Console.ReadLine();
            int index = Array.BinarySearch(arr, key, new SortByName());
            if (index >= 0)
            {
                Console.WriteLine("Найден элемент с индексом " + index + ":");
                arr[index].Show();
            }
            else
                Console.WriteLine("Элемент не найден");

            // массив типа IInit
            Console.WriteLine("\nМассив элементов типа IInit:");
            IInit[] items = new IInit[5];
            items[0] = new Production();
            items[1] = new Shop();
            items[2] = new Workroom();
            items[3] = new Factory();
            items[4] = new Equipment();
            foreach (IInit x in items)
            {
                x.RandomInit();
                ShowItem(x);
            }

            Console.WriteLine("\nВвод станка с клавиатуры (метод Init):");
            items[4].Init();
            ShowItem(items[4]);

            // клонирование и поверхностное копирование
            Console.WriteLine("\nКлонирование и копирование:");
            Shop original = new Shop();
            original.RandomInit();
            Production shallow = original.ShallowCopy();
            Production clone = (Production)original.Clone();
            Production link = original;     // просто вторая ссылка

            original.Head.Name = "Изменен";
            original.Name = "Изменено";

            Console.Write("Оригинал:            "); original.Show();
            Console.Write("Присваивание:        "); link.Show();
            Console.Write("Поверхностная копия: "); shallow.Show();
            Console.Write("Клон:                "); clone.Show();
        }

        static void ShowItem(IInit x)
        {
            Production p = x as Production;
            if (p != null) p.Show();
            else ((Equipment)x).Show();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Part1();
            Part2();
            Part3();
            Console.WriteLine("\nНажмите Enter для выхода");
            Console.ReadLine();
        }
    }
}
