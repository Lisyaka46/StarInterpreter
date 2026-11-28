using Interpreter.Enums;
using Interpreter.Interfaices;
using InterpreterCommand.Interfaices;

namespace Interpreter.Commands.Base
{
    /// <summary>
    /// <b>БАЗОВЫЙ</b> объект команды
    /// </summary>
    public abstract class BaseCommand<TViewer> : ICommand<TViewer> where TViewer : ICommandViewer
    {
        /// <summary>
        /// Данные команды
        /// </summary>
        public CommandData Data { get; private set; }

        /// <summary>
        /// Уровень доступа к команде
        /// </summary>
        public EnumCommandAccessLevel Level { get; protected set; }

        /// <summary>
        /// Действие которое выполняет команда
        /// </summary>
        public ExecuteCom<TViewer> Execute { get; }

        /// <summary>
        /// Инициализировать обычную команду
        /// </summary>
        /// <param name="SourceName">Имя команды <i>"Записывается в нижнем регистре без пробелов ( _ )"</i></param>
        /// <param name="SourceExecute">Действие, которое должна совершать команда</param>
        protected BaseCommand(CommandData SourceData, ExecuteCom<TViewer> SourceExecute)
        {
            Data = SourceData;
            Execute = (ExecuteCom<TViewer>)SourceExecute.Clone();
        }

        /// <summary>
        /// Создать выполнение команды без параметров
        /// </summary>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public abstract Task<CommandStateResult> ExecuteCommand(TViewer? CommandViewer);

        /// <summary>
        /// Создать выполнение команды учитывая параметры
        /// </summary>
        /// <param name="Param">Параметры команды</param>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public abstract Task<CommandStateResult> ExecuteCommand(object[] Param, TViewer? CommandViewer);
    }
}
