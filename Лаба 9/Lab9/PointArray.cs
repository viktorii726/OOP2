using System;

namespace Lab9
{
    class PointArray
    {
        private Point[] arr;   
        private static int count = 0;

        public static int Count
        {
            get { return count; }
        }

        public int Length
        {
            get { return arr.Length; }
        }

        public PointArray()
        {
            arr = new Point[0];
            count++;
        }

        public PointArray(int n)
        {
            arr = new Point[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                // координаты от -10 до 10, округлены до 1 знака
                double x = Math.Round(rnd.NextDouble() * 20 - 10, 1);
                double y = Math.Round(rnd.NextDouble() * 20 - 10, 1);
                arr[i] = new Point(x, y);
            }
            count++;
        }
        public PointArray(Point[] points)
        {
            arr = new Point[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                arr[i] = points[i];
            }
            count++;
        }

        public Point this[int index]
        {
            get
            {
                if (index < 0 || index >= arr.Length)
                    throw new ArgumentException("Индекс " + index + " выходит за пределы массива");
                return arr[index];
            }
            set
            {
                if (index < 0 || index >= arr.Length)
                    throw new ArgumentException("Индекс " + index + " выходит за пределы массива");
                arr[index] = value;
            }
        }

        public string GetInfo()
        {
            if (arr.Length == 0)
                return "Массив пуст";

            string result = "";
            for (int i = 0; i < arr.Length; i++)
            {
                result += "[" + i + "] " + arr[i] + "\n";
            }
            return result;
        }
    }
}
