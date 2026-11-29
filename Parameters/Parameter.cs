using StarInterpreter.Parameters.Base;

namespace StarInterpreter.Parameters
{
    /// <summary>
    /// <b>НЕ ОБЯЗАТЕЛЬНЫЙ</b> параметр
    /// </summary>
    public sealed class Parameter : ParameterBase
    {
        /// <summary>
        /// Значение параметра команды
        /// </summary>
        public override bool Absolutly => false;

        /// <summary>
        /// Значение по умолчанию для параметра
        /// </summary>
        public readonly object DefValue;

        /// <summary>
        /// Создать структуру <b>НЕ ОБЯЗАТЕЛЬНОГО</b> параметра
        /// </summary>
        /// <param name="SourceName">Имя параметра</param>
        /// <param name="DefaultValue">Значение по умолчанию</param>
        public Parameter(string SourceName, Type SourceTypeP, object DefaultValue) :
            base(SourceName, SourceTypeP)
        {
            if (!SourceTypeP.IsInstanceOfType(DefaultValue))
                throw new ArgumentException("Значение по умолчанию не совпадает с типом создаваемого параметра");
            DefValue = DefaultValue;
        }
    }
}
