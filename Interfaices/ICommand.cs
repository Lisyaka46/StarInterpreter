using StarInterpreter.Commands;
using StarInterpreter.Enums;
using StarInterpreter.Parameters;

namespace StarInterpreter.Interfaices
{
    public interface ICommand<TViewer> where TViewer : ICommandViewer
    {
        /// <summary>
        /// Данные команды
        /// </summary>
        public CommandData Data { get; }

        /// <summary>
        /// Уровень доступа к команде
        /// </summary>
        internal EnumCommandAccessLevel Level { get; }

        /// <summary>
        /// Действие которое выполняет команда
        /// </summary>
        internal ExecuteCom<TViewer> Execute { get; }

        /// <summary>
        /// Создать выполнение команды без параметров
        /// </summary>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public Task<CommandStateResult> ExecuteCommand(TViewer? CommandViewer);

        /// <summary>
        /// Создать выполнение команды учитывая параметры
        /// </summary>
        /// <param name="Param">Параметры команды</param>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public Task<CommandStateResult> ExecuteCommand(object[] Param, TViewer? CommandViewer);

        /// <summary>
        /// Конвертировать параметры относительно данных команды
        /// </summary>
        /// <param name="SourceParameters">Введённые параметры</param>
        /// <exception cref="InvalidOperationException"/>
        public object[]? ConvertParameters(string[] SourceParameters)
        {
            if (Data.Parameters is null) return null;
            //else if (!Data.CheckRequiredParameters(SourceParameters))
            //    throw new InvalidOperationException("Невозможно преобразовать параметры не имея все обязательные");
            object[] MainParameters = new object[SourceParameters.Length > Data.Parameters.Length ? SourceParameters.Length : Data.Parameters.Length];
            for (int i = 0; i < MainParameters.Length; i++)
            {
                try
                {
                    if (Data.Parameters[i].TypeP == typeof(int))
                    {
                        MainParameters[i] = Convert.ToInt32(SourceParameters[i]);
                    }
                    else if (Data.Parameters[i].TypeP == typeof(bool))
                    {
                        MainParameters[i] =
                            SourceParameters[i].Equals("true", StringComparison.InvariantCultureIgnoreCase) || SourceParameters[i].Equals("1");
                    }
                    else MainParameters[i] = SourceParameters[i];
                }
                catch (IndexOutOfRangeException)
                {
                    if (Data.Parameters[i].GetType() == typeof(Parameter))
                        MainParameters[i] = ((Parameter)Data.Parameters[i]).DefValue ?? string.Empty;
                    else if (i == 0) return [];
                    else return MainParameters[..i];
                }
            }
            return MainParameters;
        }
    }
}
