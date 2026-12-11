using System;

namespace ProductionLib
{
    // Фабрика
    public class Factory : Production
    {
        protected string industry;      // отрасль
        protected int shopsCount;       // количество цехов

        public static string[] Industries =
            { "машиностроение", "текстиль", "пищевая", "химическая" };

        public string Industry
        {
            get { return industry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) industry = value;
                else industry = "не указана";
            }
        }

        public int ShopsCount
        {
            get { return shopsCount; }
            set
            {
                if (value >= 1 && value <= 50) shopsCount = value;
                else shopsCount = 1;
            }
        }

        public Factory() : base()
        {
            industry = "не указана";
            shopsCount = 1;
        }

        public Factory(string n, int w, double o, string chiefName, string ind, int count)
            : base(n, w, o, chiefName)
        {
            Industry = ind;
            ShopsCount = count;
        }

        public Factory(Factory f) : base(f)
        {
            industry = f.industry;
            shopsCount = f.shopsCount;
        }

        public override void Show()
        {
            Console.WriteLine("Фабрика (" + industry + "), цехов: " + shopsCount +
                              ", " + BaseInfo());
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Отрасль: ");
            Industry = Console.ReadLine();
            Console.Write("Количество цехов (1-50): ");
            ShopsCount = Convert.ToInt32(Console.ReadLine());
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Industry = Industries[rnd.Next(Industries.Length)];
            ShopsCount = rnd.Next(1, 11);
        }

        public new void ShowInfo()
        {
            Console.WriteLine("[обычный метод] Фабрика: " + industry);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            Factory f = (Factory)obj;
            return industry == f.industry && shopsCount == f.shopsCount;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ shopsCount;
        }

        public override object Clone()
        {
            return new Factory(this);
        }
    }
}
