namespace ProductionLib
{
    // Интерфейс, который определяет возможность создания объекта
    public interface IInit
    {
        void Init();        // ввод с клавиатуры
        void RandomInit();  // заполнение случайными значениями
    }
}
