using System;

namespace ProductionLib
{
    // Базовый класс иерархии - производство
    public class Production : IInit, IComparable, ICloneable
    {
        protected static Random rnd = new Random();

        protected string name;      // название
        protected int workers;      // количество рабочих
        protected double output;    // объем выпуска, тыс. руб.
        protected Chief head;       // начальник

        public static string[] Names =
            { "Прогресс", "Заря", "Урал", "Электрон", "Металлург", "Восток" };
        public static string[] Surnames =
            { "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов", "Попов" };

        // ----- свойства с проверкой ограничений -----
        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) name = value;
                else name = "Без названия";
            }
        }

        public int Workers
        {
            get { return workers; }
            set
            {
                if (value >= 1 && value <= 10000) workers = value;
                else workers = 1;
            }
        }

        public double Output
        {
            get { return output; }
            set
            {
                if (value >= 0) output = value;
                else output = 0;
            }
        }

        public Chief Head
        {
            get { return head; }
        }

        // ----- конструкторы -----
        public Production()
        {
            name = "Без названия";
            workers = 1;
            output = 0;
            head = new Chief();
        }

        public Production(string n, int w, double o, string chiefName)
        {
            Name = n;
            Workers = w;
            Output = o;
            head = new Chief(chiefName);
        }

        // конструктор копирования
        public Production(Production p)
        {
            name = p.name;
            workers = p.workers;
            output = p.output;
            head = new Chief(p.head);
        }

        // ----- виртуальные методы -----
        public virtual void Show()
        {
            Console.WriteLine("Производство: " + BaseInfo());
        }

        public virtual void Init()
        {
            Console.Write("Название: ");
            Name = Console.ReadLine();
            Console.Write("Количество рабочих: ");
            Workers = Convert.ToInt32(Console.ReadLine());
            Console.Write("Объем выпуска (тыс. руб.): ");
            Output = Convert.ToDouble(Console.ReadLine());
            Console.Write("Начальник (фамилия): ");
            head.Name = Console.ReadLine();
        }

        public virtual void RandomInit()
        {
            Name = Names[rnd.Next(Names.Length)];
            Workers = rnd.Next(1, 501);
            Output = Math.Round(rnd.NextDouble() * 1000, 1);
            head.Name = Surnames[rnd.Next(Surnames.Length)];
        }

        // ----- невиртуальный метод (для сравнения с виртуальными) -----
        public void ShowInfo()
        {
            Console.WriteLine("[обычный метод] Производство: " + name);
        }

        // строка с общей информацией, ее используют Show() всех классов
        protected string BaseInfo()
        {
            return name + ", рабочих: " + workers + ", выпуск: " + output +
                   " тыс. руб., начальник: " + head.Name;
        }

        public override string ToString() => $"{name.Length}:{name};{workers};{output.ToString("R", System.Globalization.CultureInfo.InvariantCulture)};{head.Name.Length}:{head.Name}";

        // ----- сравнение -----
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Production p = (Production)obj;
            return name == p.name && workers == p.workers &&
                   output == p.output && head.Name == p.head.Name;
        }

        public override int GetHashCode()
        {
            return name.GetHashCode() ^ workers;
        }

        // ----- интерфейс IComparable (сравнение по числу рабочих) -----
        public int CompareTo(object obj)
        {
            Production p = obj as Production;
            if (p == null) throw new ArgumentException("Объект не является производством");
            if (workers > p.workers) return 1;
            if (workers < p.workers) return -1;
            return 0;
        }

        // ----- интерфейс ICloneable (глубокое клонирование) -----
        public virtual object Clone()
        {
            return new Production(this);
        }

        // поверхностное копирование: поле head не копируется, а остается тем же
        public Production ShallowCopy()
        {
            return (Production)MemberwiseClone();
        }
    }
}

