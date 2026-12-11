using System;

namespace ProductionLib
{
    // Начальник. Нужен как ссылочное поле в классе Production,
    // чтобы показать разницу между клонированием и поверхностным копированием
    public class Chief
    {
        private string name;

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) name = value;
                else name = "Не назначен";
            }
        }

        public Chief()
        {
            name = "Не назначен";
        }

        public Chief(string n)
        {
            Name = n;
        }

        public Chief(Chief c)
        {
            name = c.name;
        }
    }
}
