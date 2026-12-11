using System;

namespace ProductionLib
{
    // Мастерская
    public class Workroom : Production
    {
        protected string specialization;    // специализация

        public static string[] Specializations =
            { "слесарная", "столярная", "швейная", "сварочная" };

        public string Specialization
        {
            get { return specialization; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) specialization = value;
                else specialization = "не указана";
            }
        }

        public Workroom() : base()
        {
            specialization = "не указана";
        }

        public Workroom(string n, int w, double o, string chiefName, string spec)
            : base(n, w, o, chiefName)
        {
            Specialization = spec;
        }

        public Workroom(Workroom m) : base(m)
        {
            specialization = m.specialization;
        }

        public override void Show()
        {
            Console.WriteLine("Мастерская (" + specialization + "), " + BaseInfo());
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Специализация: ");
            Specialization = Console.ReadLine();
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Specialization = Specializations[rnd.Next(Specializations.Length)];
        }

        public new void ShowInfo()
        {
            Console.WriteLine("[обычный метод] Мастерская: " + specialization);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            Workroom m = (Workroom)obj;
            return specialization == m.specialization;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ specialization.GetHashCode();
        }

        public override object Clone()
        {
            return new Workroom(this);
        }
    }
}
