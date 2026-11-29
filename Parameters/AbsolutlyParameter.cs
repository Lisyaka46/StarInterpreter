using StarInterpreter.Parameters.Base;

namespace StarInterpreter.Parameters
{
    /// <summary>
    /// <b>ОБЯЗАТЕЛЬНЫЙ</b> параметр
    /// </summary>
    /// <remarks>
    /// Создать структуру <b>ОБЯЗАТЕЛЬНОГО</b> параметра
    /// </remarks>
    /// <param name="SourceName">Имя параметра</param>
    /// <param name="SourceTypeP">Тип параметра</param>
    public sealed class AbsolutlyParameter(string SourceName, Type SourceTypeP) : ParameterBase(SourceName, SourceTypeP)
    {
        /// <summary>
        /// Значение параметра команды
        /// </summary>
        public override bool Absolutly => true;
    }
}
