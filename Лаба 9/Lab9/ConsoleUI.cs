using System;
using System.Globalization;

namespace Lab9
{
    class ConsoleUI
    {
        public static void Print(string text)
        {
            Console.WriteLine(text);
        }

        public static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string s = Console.ReadLine().Replace(',', '.');
                double value;
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    return value;
                Console.WriteLine("Нужно ввести число, попробуйте ещё раз.");
            }
        }

        public static int ReadPositiveInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                int value;
                if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                    return value;
                Console.WriteLine("Нужно ввести целое число больше 0.");
            }
        }

        public static Point ReadPoint()
        {
            double x = ReadDouble("  x = ");
            double y = ReadDouble("  y = ");
            return new Point(x, y);
        }

        public static Point[] ReadPoints(int n)
        {
            Point[] points = new Point[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Точка №" + (i + 1) + ":");
                points[i] = ReadPoint();
            }
            return points;
        }
    }
}
