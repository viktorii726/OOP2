using System;
using System.Collections.Generic;

namespace ProductionLib
{
    // Запросы к массиву объектов (часть 2) и бинарный поиск (часть 3)
    public static class Queries
    {
        // Запрос 1. Названия всех цехов, где рабочих не меньше заданного числа
        public static List<string> ShopNames(Production[] arr, int minWorkers)
        {
            List<string> result = new List<string>();
            foreach (Production p in arr)
            {
                Shop s = p as Shop;     // as: приведение без исключения
                if (s != null && s.Workers >= minWorkers)
                    result.Add(s.Name + " (цех №" + s.ShopNumber + ")");
            }
            return result;
        }

        // Запрос 2. Количество мастерских заданной специализации
        public static int CountWorkrooms(Production[] arr, string spec)
        {
            int count = 0;
            foreach (Production p in arr)
            {
                if (p is Workroom)      // is: проверка типа
                {
                    Workroom m = (Workroom)p;
                    if (m.Specialization == spec) count++;
                }
            }
            return count;
        }

        // Запрос 3. Средний объем выпуска фабрик заданной отрасли
        public static double AverageOutput(Production[] arr, string industry)
        {
            double sum = 0;
            int count = 0;
            foreach (Production p in arr)
            {
                Factory f = p as Factory;
                if (f != null && f.Industry == industry)
                {
                    sum += f.Output;
                    count++;
                }
            }
            if (count == 0) return 0;
            return sum / count;
        }

        // Запрос 4. Сколько объектов каждого типа в массиве
        // Порядок: Production, Shop, Workroom, Factory
        public static int[] CountTypes(Production[] arr)
        {
            int[] counts = new int[4];
            foreach (Production p in arr)
            {
                if (p.GetType() == typeof(Production)) counts[0]++;
                else if (p.GetType() == typeof(Shop)) counts[1]++;
                else if (p.GetType() == typeof(Workroom)) counts[2]++;
                else if (p.GetType() == typeof(Factory)) counts[3]++;
            }
            return counts;
        }

        // Бинарный поиск по числу рабочих.
        // Массив должен быть отсортирован по возрастанию числа рабочих.
        // Возвращает индекс элемента или -1, если не найден
        public static int BinarySearch(Production[] arr, int workers)
        {
            int left = 0;
            int right = arr.Length - 1;
            while (left <= right)
            {
                int middle = (left + right) / 2;
                if (arr[middle].Workers == workers) return middle;
                if (arr[middle].Workers < workers) left = middle + 1;
                else right = middle - 1;
            }
            return -1;
        }
    }
}
