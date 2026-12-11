using System;
using System.Collections;

namespace ProductionLib
{
    // Сортировка по названию
    public class SortByName : IComparer
    {
        public int Compare(object x, object y)
        {
            Production a = (Production)x;
            Production b = (Production)y;
            return string.Compare(a.Name, b.Name);
        }
    }

    // Сортировка по объему выпуска
    public class SortByOutput : IComparer
    {
        public int Compare(object x, object y)
        {
            Production a = (Production)x;
            Production b = (Production)y;
            if (a.Output > b.Output) return 1;
            if (a.Output < b.Output) return -1;
            return 0;
        }
    }
}
