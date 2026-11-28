namespace Interpreter.Enums
{
    /// <summary>
    /// Уровень доступа выполнения команды
    /// </summary>
    public enum EnumCommandAccessLevel
    {
        /// <summary>
        /// Нижний уровень
        /// </summary>
        LowLevel = -1,

        /// <summary>
        /// Базовый уровень
        /// </summary>
        Basic = 1,

        /// <summary>
        /// Верхний уровень
        /// </summary>
        Managed = 2,
    }
}
