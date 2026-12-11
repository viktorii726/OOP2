using System;

namespace ProductionLib
{
    // Станок. Класс не входит в иерархию Production, но реализует IInit
    public class Equipment : IInit
    {
        private static Random rnd = new Random();
        private string title;
        private double power;   // мощность, кВт

        public string Title
        {
            get { return title; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) title = value;
                else title = "Станок";
            }
        }

        public double Power
        {
            get { return power; }
            set
            {
                if (value > 0) power = value;
                else power = 1;
            }
        }

        public Equipment()
        {
            title = "Станок";
            power = 1;
        }

        public Equipment(string t, double p)
        {
            Title = t;
            Power = p;
        }

        public void Show()
        {
            Console.WriteLine("Станок: " + title + ", мощность: " + power + " кВт");
        }

        public void Init()
        {
            Console.Write("Название станка: ");
            Title = Console.ReadLine();
            Console.Write("Мощность (кВт): ");
            Power = Convert.ToDouble(Console.ReadLine());
        }

        public void RandomInit()
        {
            string[] titles = { "Токарный", "Фрезерный", "Сверлильный", "Шлифовальный" };
            Title = titles[rnd.Next(titles.Length)];
            Power = rnd.Next(1, 50);
        }
    }
}
