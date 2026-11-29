namespace StarInterpreter.Enums
{
    /// <summary>
    /// Уровни доступа выполнения команды
    /// </summary>
    public enum EnumCommandAccessLevel
    {
        /// <summary>
        /// Нижний уровень
        /// </summary>
        /// <remarks>
        /// Такие команды могут исполнится всегда
        /// </remarks>
        LowLevel = -1,

        /// <summary>
        /// Базовый уровень
        /// </summary>
        /// <remarks>
        /// Такие команды исполняются когда интерпретатор находится на базовом и верхнем уровне доступа
        /// </remarks>
        Basic = 1,

        /// <summary>
        /// Верхний уровень
        /// </summary>
        /// <remarks>
        /// Такие команды исполняются только когда интерпретатор находится на этом уровне доступа
        /// </remarks>
        Master = 2,
    }
}
