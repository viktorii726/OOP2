using System;

namespace Lab9
{
    public class Program
    {
        static Point FindClosestToOrigin(PointArray a)
        {
            if (a.Length == 0)
                return null;                     


            Point best = a[0];                   
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i].DistanceToOrigin() < best.DistanceToOrigin())
                    best = a[i];
            }
            return best;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1
            ConsoleUI.Print("ЧАСТЬ 1 ");
            Point p1 = new Point(3, 4);
            Point p2 = new Point(6, 8);
            ConsoleUI.Print("p1 = " + p1);
            ConsoleUI.Print("p2 = " + p2);

            ConsoleUI.Print("Расстояние p1 до начала координат (статическая функция): "
                + Point.DistanceToOriginStatic(p1));
            ConsoleUI.Print("Расстояние p1 до начала координат (метод класса): "
                + p1.DistanceToOrigin());
            ConsoleUI.Print("Создано точек: " + Point.Count);

            // 2
            ConsoleUI.Print("\n ЧАСТЬ 2");
            Point a = new Point(5.5, 2);
            ConsoleUI.Print("a = " + a);

            Point b = -a;                          // меняем x и y местами
            ConsoleUI.Print("-a (поменять x и y) = " + b);

            Point c = new Point(5.5, 2);
            Point d = --c;                         // уменьшаем x и y на 1
            ConsoleUI.Print("--c (x и y минус 1) = " + d);

            int ix = a;                            // неявное приведение к int
            ConsoleUI.Print("int (целая часть x) = " + ix);

            double dy = (double)a;                 // явное приведение к double
            ConsoleUI.Print("double (координата y) = " + dy);

            ConsoleUI.Print("a - 3 (x уменьшается на 3) = " + (a - 3));
            ConsoleUI.Print("3 - a (y уменьшается на 3) = " + (3 - a));
            ConsoleUI.Print("p2 - p1 (расстояние между точками) = " + (p2 - p1));
            ConsoleUI.Print("Создано точек: " + Point.Count);

            // 3
            ConsoleUI.Print("\n ЧАСТЬ 3");

            PointArray arr1 = new PointArray();
            ConsoleUI.Print("Массив 1 (без параметров):");
            ConsoleUI.Print(arr1.GetInfo());

            int n = ConsoleUI.ReadPositiveInt("Сколько случайных точек создать? ");
            PointArray arr2 = new PointArray(n);
            ConsoleUI.Print("Массив 2 (случайные точки):");
            ConsoleUI.Print(arr2.GetInfo());

            int m = ConsoleUI.ReadPositiveInt("Сколько точек ввести с клавиатуры? ");
            PointArray arr3 = new PointArray(ConsoleUI.ReadPoints(m));
            ConsoleUI.Print("Массив 3:");
            ConsoleUI.Print(arr3.GetInfo());

            Point closest2 = FindClosestToOrigin(arr2);
            ConsoleUI.Print("Ближайшая к началу координат в массиве 2: " + closest2
                + ", расстояние = " + closest2.DistanceToOrigin());

            Point closest3 = FindClosestToOrigin(arr3);
            ConsoleUI.Print("Ближайшая к началу координат в массиве 3: " + closest3
                + ", расстояние = " + closest3.DistanceToOrigin());

            try
            {
                ConsoleUI.Print("Пробуем взять arr2[100]...");
                Point bad = arr2[100];
            }
            catch (ArgumentException ex)
            {
                ConsoleUI.Print("Ошибка: " + ex.Message);
            }

            ConsoleUI.Print("\nВсего создано точек: " + Point.Count);
            ConsoleUI.Print("Всего создано массивов: " + PointArray.Count);

            Console.ReadKey();
        }
    }
}
