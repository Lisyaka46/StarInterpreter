namespace StarInterpreter.Interfaices
{
    /// <summary>
    /// Интерфейс объекта визуализирования команды
    /// </summary>
    public interface ICommandViewer
    {
        /// <summary>
        /// Вывести текст через визуализационный объект
        /// </summary>
        /// <param name="Source">Добавляемый текст</param>
        public void AddString(string Source);

        /// <summary>
        /// Добавить новый текст исходя из входящего объекта
        /// </summary>
        /// <param name="Array">Массив зависимых объектов</param>
        /// <param name="Function">Преобразование данных объекта в строку</param>
        public void AddString<TSource>(TSource[] Array, Func<TSource, string?> Function);
    }
}
