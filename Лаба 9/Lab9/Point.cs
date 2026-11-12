using System;

namespace Lab9
{
    // Класс Точка
    class Point
    {
        private double x;
        private double y;
        private static int count = 0;

        //Свойства 
        public double X
        {
            get { return x; }
            set { x = value; }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }

        public static int Count
        {
            get { return count; }
        }
        // Конструкторы
        public Point()
        {
            X = 0;   
            Y = 0;
            count++;
        }
        public Point(double x, double y)
        {
            X = x;
            Y = y;
            count++;
        }

        public override string ToString()
        {
            return "(" + x + "; " + y + ")";
        }

        public static double DistanceToOriginStatic(Point p)
        {
            return Math.Sqrt(p.x * p.x + p.y * p.y);
        }
        public double DistanceToOrigin()
        {
            return Math.Sqrt(x * x + y * y);
        }

        public static Point operator --(Point p)
        {
            return new Point(p.x - 1, p.y - 1);
        }

        public static Point operator -(Point p)
        {
            return new Point(p.y, p.x);
        }

        public static implicit operator int(Point p)
        {
            return (int)p.x;
        }

        public static explicit operator double(Point p)
        {
            return p.y;
        }

        public static Point operator -(Point p, int n)
        {
            return new Point(p.x - n, p.y);
        }

        public static Point operator -(int n, Point p)
        {
            return new Point(p.x, p.y - n);
        }

        public static double operator -(Point a, Point b)
        {
            double dx = a.x - b.x;
            double dy = a.y - b.y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
