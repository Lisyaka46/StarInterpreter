namespace StarInterpreter.Enums
{
    /// <summary>
    /// Перечисление вариаций команд
    /// </summary>
    public enum EnumCommandVariable : byte
    {
        /// <summary>
        /// Обычная команда
        /// </summary>
        Command = 0,

        /// <summary>
        /// Алиас на команду
        /// </summary>
        Alias = 1,
    }
}
