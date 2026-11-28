using Interpreter.Commands.Base;
using Interpreter.Enums;
using Interpreter.Interfaices;
using InterpreterCommand.Classes;
using InterpreterCommand.Interfaices;

namespace Interpreter.Commands
{
    /// <summary>
    /// Класс алиаса команды<br/>
    /// <see href="TCommand" cref=" Тип хранящейся команды в алиасе"/><br/>
    /// <see href="TViewer" cref=" Тип визуального объекта команды"/>
    /// </summary>
    public sealed class AliasCommand<TCommand, TViewer> : BaseCommand<TViewer>
        where TCommand : ICommand<TViewer>
        where TViewer : ICommandViewer
    {
        /// <summary>
        /// Параметры записанные в команду
        /// </summary>
        private readonly object[] ParametersCommand;

        /// <summary>
        /// Команда на которую ссылается алиас
        /// </summary>
        internal TCommand MagniteCommand { get; private set; }

        ///// <summary>
        ///// Уровень доступа к команде
        ///// </summary>
        //internal override EnumCommandLevel Level => MagniteCommand.Level;

        /// <summary>
        /// Инициализировать объект алиаса, с привязкой к конкретной команде
        /// </summary>
        /// <param name="SourceName">Имя команды</param>
        /// <param name="PatternCommand">Исполняемая строка команды</param>
        /// <param name="SourceMagniteCommand">Команда, на которую ссылается алиас</param>
        /// <param name="SourceLevel">Уровень доступа к команде</param>
        /// <param name="SourceDescription">Описание команды</param>
        public AliasCommand(string SourceName, string PatternCommand, TCommand SourceMagniteCommand, string? SourceDescription = null) :
            base(CommandData.InicializeFromAlias(SourceName, PatternCommand, SourceMagniteCommand, out object[] WritedParameters, SourceDescription),
                SourceMagniteCommand.Execute)
        {
            if (!COMInterpreterBase.ReadNameCommand(PatternCommand).Equals(SourceMagniteCommand.Data.Name))
                throw new ArgumentException("Имена считываемой строки команды и передоваемой ссылки на команду, не совпадают");
            Level = SourceMagniteCommand.Level;
            MagniteCommand = SourceMagniteCommand;
            ParametersCommand = WritedParameters;
        }

        ///// <summary>
        ///// Изменить команду на которую ссылается алиас
        ///// </summary>
        ///// <param name="TextCommand">Текст новой ссылки на команду</param>
        ///// <returns></returns>
        //public CommandStateResult ChangeSourceCommand(TCommand? Command, string TextCommand, string? description)
        //{
        //    string name = COMInterpreterBase.ReadNameCommand(TextCommand);
        //    if (Command == null) return CommandStateResult.FaledCommand(name);
        //    NameCommand = name;
        //    MagniteCommand = Command;
        //    ParametersCommand = COMInterpreterBase.ReadParametersCommand(TextCommand);
        //    ChangeAbsolutlyParam(Command);
        //    if (description != null) Description = description;
        //    return CommandStateResult.Completed(NameCommand);
        //}

        //private void ChangeAbsolutlyParam(TCommand? CommandMagnite)
        //{
        //    Parameter[] AbsolutlyParamCommand = CommandMagnite?.Parameters ?? [];
        //    if (ParametersCommand.Length == 0) Parameters = AbsolutlyParamCommand;
        //    else Parameters = ParametersCommand.Length < AbsolutlyParamCommand.Length ? AbsolutlyParamCommand[ParametersCommand.Length..] : [];
        //}

        #region ExecuteCommand
        /// <summary>
        /// Выполнить действие алиаса
        /// </summary>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        /// <returns>Результат выполнения</returns>
        public override async Task<CommandStateResult> ExecuteCommand(TViewer? CommandViewer) =>
            await MagniteCommand.ExecuteCommand(CommandViewer);

        /// <summary>
        /// Выполнить действие алиаса
        /// </summary>
        /// <param name="Param">Параметры команды</param>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        /// <returns>Результат выполнения</returns>
        public override async Task<CommandStateResult> ExecuteCommand(object[] Param, TViewer? CommandViewer)
        {
            string[] MainParam = new string[Param.Length + ParametersCommand.Length];
            if (ParametersCommand.Length > 0) ParametersCommand.CopyTo(MainParam, 0);
            if (Param.Length > 0) Param.CopyTo(MainParam, ParametersCommand.Length);
            return await MagniteCommand.ExecuteCommand(MainParam, CommandViewer);
        }
        #endregion
    }
}
