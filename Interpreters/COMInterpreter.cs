using Interpreter.Commands;
using Interpreter.Commands.Base;
using Interpreter.Enums;
using Interpreter.Interfaices;
using InterpreterCommand.Classes;
using InterpreterCommand.Interfaices;

namespace Interpreter.Interpreters
{
    public class COMInterpreter<TViewer> : COMInterpreterBase where TViewer : ICommandViewer
    {
        /// <summary>
        /// Словарь команд доступных для использования интерпретатором
        /// </summary>
        private Dictionary<string, ICommand<TViewer>> Commands;

        /// <summary>
        /// Количество команд
        /// </summary>
        public int CommandCount => Commands.Count;

        /// <summary>
        /// Буфер команд интерпретатора
        /// </summary>
        public Buffer? BufferCommand { get; private set; }

        /// <summary>
        /// Текущий уровень доступа к командам
        /// </summary>
        private EnumCommandAccessLevel AccessLevel;

        /// <summary>
        /// Создать пустой объект интерпретатора
        /// </summary>
        public COMInterpreter()
        {
            Commands = [];
            AccessLevel = EnumCommandAccessLevel.Basic;
        }

        #region Operation on the list commands
        /// <summary>
        /// Получить команду по её имени
        /// </summary>
        /// <param name="NameCommand">Имя команды</param>
        /// <param name="SourceLevel">Уровень доступа</param>
        /// <returns>Возможно найденная команда</returns>
        public ICommand<TViewer>? GetCommandFindName(string NameCommand, EnumCommandAccessLevel SourceLevel) =>
            Commands.TryGetValue(NameCommand, out ICommand<TViewer>? value) && SourceLevel <= value.Level ? value : null;

        /// <summary>
        /// Перевести все элементы команд интерпретатора по определённому условному выделению элементов
        /// </summary>
        /// <param name="Selector">Функция выделения</param>
        /// <returns></returns>
        public IEnumerable<CommandData> CommandWhere(Func<CommandData, bool> Selector) =>
            Commands.Values.Select(i => i.Data).Where(Selector);
        #endregion

        /// <summary>
        /// Добавить команду для использования интерпретатором
        /// </summary>
        /// <param name="Command">Добавляемая команда</param>
        /// <returns>Состояние, добавилась или нет команда</returns>
        public bool AddCommand(Command<TViewer> Command)
        {
            return Commands.TryAdd(Command.Data.Name, Command);
        }

        /// <summary>
        /// Добавить алиас на команду
        /// </summary>
        /// <param name="Name">Имя алиаса</param>
        /// <param name="PatternCommand">Исполняемая команда алиаса</param>
        /// <param name="Description">Описание алиаса</param>
        /// <param name="SourceLevel">Уровень доступа к исполняемой команде и алиасу</param>
        /// <returns>Состояние, добавилась или нет команда</returns>
        public bool AddAliasCommand(string Name, string PatternCommand, string Description, EnumCommandAccessLevel SourceLevel)
        {
            ICommand<TViewer> SourceAliasCommand = SearchCommand<ICommand<TViewer>>(PatternCommand, SourceLevel) ??
                throw new ArgumentException("Внутренняя команда для алиаса не найдена в текущем интерпретаторе");
            AliasCommand<ICommand<TViewer>, TViewer> SourceAlias = new(Name, PatternCommand, SourceAliasCommand, Description);
            return Commands.TryAdd(SourceAlias.Data.Name, SourceAlias);
        }

        /// <summary>
        /// Найти команду в интерпретаторе
        /// </summary>
        /// <remarks>
        /// Учитывается уровень доступа<br/>
        /// Если он не совпадает, команда не будет найдена!
        /// </remarks>
        /// <param name="TextCommand">Читаемая команда. Может быть полной</param>
        public ICommand<TViewer>? SearchCommand(string TextCommand)
        {
            string Command = ReadNameCommand(TextCommand);
            if (Command.Length == 0) return null;
            else if (Command[^1] == '*') Command = Command[..^1];
            Commands.TryGetValue(Command, out ICommand<TViewer>? MainCommandIntepreter);
            return AccessLevel <= MainCommandIntepreter?.Level ? MainCommandIntepreter : null;
        }

        /// <summary>
        /// Найти команду определённого типа<br/>
        /// </summary>
        /// <param name="TextCommand">Читаемая команда</param>
        /// <param name="SourceLevel"></param>
        private T? SearchCommand<T>(string TextCommand, EnumCommandAccessLevel SourceLevel) where T : ICommand<TViewer>
        {
            Commands.TryGetValue(ReadNameCommand(TextCommand), out ICommand<TViewer>? CommandIntepreter);
            return CommandIntepreter?.GetType() == typeof(T) && SourceLevel <= CommandIntepreter.Level ? (T)CommandIntepreter : default;
        }

        /// <summary>
        /// Прочитать и выполнить команду
        /// </summary>
        /// <param name="BufferCommand">Класс буфера команд</param>
        /// <param name="TextCommand">Читаемая команда</param>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public async Task<CommandStateResult> ReadAndExecuteCommand(string TextCommand, TViewer? CommandViewer)
        {
            string NameCommand = ReadNameCommand(TextCommand);
            BufferCommand?.Add(NameCommand);
            bool CompleteSearch = Commands.TryGetValue(NameCommand, out ICommand<TViewer>? Command);
            if (!CompleteSearch || Command is null) return CommandStateResult.FaledCommand(NameCommand);
            else if (AccessLevel > Command.Level) return CommandStateResult.FaledAccessCommand(NameCommand);
            string[] Parameters = ReadParametersCommand(TextCommand);
            try
            {
                return await Command.ExecuteCommand(Parameters, CommandViewer);
            }
            catch
            {
                return await Command.ExecuteCommand(CommandViewer);
            }
        }
    }
}
