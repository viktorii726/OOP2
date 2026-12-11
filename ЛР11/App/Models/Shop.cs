using System;

namespace ProductionLib
{
    // Цех
    public class Shop : Production
    {
        protected int shopNumber;   // номер цеха
        protected double area;      // площадь, кв. м

        public int ShopNumber
        {
            get { return shopNumber; }
            set
            {
                if (value >= 1 && value <= 99) shopNumber = value;
                else shopNumber = 1;
            }
        }

        public double Area
        {
            get { return area; }
            set
            {
                if (value > 0) area = value;
                else area = 1;
            }
        }

        public Shop() : base()
        {
            shopNumber = 1;
            area = 1;
        }

        public Shop(string n, int w, double o, string chiefName, int num, double a)
            : base(n, w, o, chiefName)
        {
            ShopNumber = num;
            Area = a;
        }

        public Shop(Shop s) : base(s)
        {
            shopNumber = s.shopNumber;
            area = s.area;
        }

        public override void Show()
        {
            Console.WriteLine("Цех №" + shopNumber + ", площадь " + area +
                              " кв. м, " + BaseInfo());
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Номер цеха (1-99): ");
            ShopNumber = Convert.ToInt32(Console.ReadLine());
            Console.Write("Площадь (кв. м): ");
            Area = Convert.ToDouble(Console.ReadLine());
        }

        public override void RandomInit()
        {
            base.RandomInit();
            ShopNumber = rnd.Next(1, 21);
            Area = rnd.Next(100, 5000);
        }

        // скрывает метод базового класса (не виртуальный!)
        public new void ShowInfo()
        {
            Console.WriteLine("[обычный метод] Цех №" + shopNumber);
        }

        public Production BaseProduction => new Production(this);
        public override string ToString() => base.ToString() + $";{shopNumber};{area.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}";

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            Shop s = (Shop)obj;
            return shopNumber == s.shopNumber && area == s.area;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ shopNumber;
        }

        public override object Clone()
        {
            return new Shop(this);
        }
    }
}

