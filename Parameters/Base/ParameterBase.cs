namespace StarInterpreter.Parameters.Base
{
    /// <summary>
    /// Интерфейс общего параметра
    /// </summary>
    public abstract class ParameterBase
    {
        /// <summary>
        /// Имя параметра команды
        /// </summary>
        public string Name { get; protected set; }

        /// <summary>
        /// Значение параметра команды
        /// </summary>
        public abstract bool Absolutly { get; }

        /// <summary>
        /// Тип параметра команды
        /// </summary>
        public Type TypeP { get; }

        /// <summary>
        /// Инициализировать обзий класс параметра
        /// </summary>
        /// <param name="SourceName">Имя параметра</param>
        /// <param name="SourceTypeP">Тип параметра</param>
        internal ParameterBase(string SourceName, Type SourceTypeP)
        {
            Name = SourceName;
            TypeP = SourceTypeP;
        }
    }
}
