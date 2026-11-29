using StarInterpreter.Commands;
using StarInterpreter.Data.Tries;
using StarInterpreter.Enums;
using StarInterpreter.Interfaices;
using StarInterpreter.Interpreters.Base;
using StarInterpreter.Parameters;

namespace StarInterpreter.Interpreters
{
    public class COMInterpreter<TViewer> : COMInterpreterBase where TViewer : ICommandViewer
    {
        /// <summary>
        /// Словарь команд доступных для использования интерпретатором
        /// </summary>
        private Dictionary<string, ICommand<TViewer>> Commands;

        /// <summary>
        /// Префиксное дерево данных команд и алиасов
        /// </summary>
        private PrefixTrie<CommandData> PrefixTrieCommandData;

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
        /// Получить префикс отображения уровня доступа к команде
        /// </summary>
        public string PrefixAccesLevel => AccessLevel switch
        {
            EnumCommandAccessLevel.LowLevel => "_>",
            EnumCommandAccessLevel.Basic => ">",
            EnumCommandAccessLevel.Master => "!>",
            _ => "?>"
        };

        /// <summary>
        /// Создать пустой объект интерпретатора
        /// </summary>
        public COMInterpreter()
        {
            Commands = [];
            PrefixTrieCommandData = new();

            Commands.TryAdd("version", new Command<TViewer>("version", COM_Version,
                SourceLevel: EnumCommandAccessLevel.LowLevel,
                SourceDescription: "Отображает установленную версию интерпретатора"));

            Commands.TryAdd("master", new Command<TViewer>("master", COM_Master,
                SourceLevel: EnumCommandAccessLevel.Basic,
                SourceDescription: "Повышает уровень доступа текущего интерпретатора"));

            Commands.TryAdd("basic", new Command<TViewer>("basic", COM_Basic,
                SourceLevel: EnumCommandAccessLevel.Master,
                SourceDescription: "Понижает уровень доступа текущего интерпретатора"));

            Commands.TryAdd("alias_add", new Command<TViewer>("alias_add", COM_AliasAdd,
                SourceParameters:
                [
                    new AbsolutlyParameter("AliasName", typeof(string)),
                    new AbsolutlyParameter("AliasPattern", typeof(string)),
                    new Parameter("AliasDescription", typeof(string), string.Empty),
                ],
                SourceLevel: EnumCommandAccessLevel.LowLevel,
                SourceDescription: "Добавляет алиас на команду"));

            Commands.TryAdd("alias_del", new Command<TViewer>("alias_del", COM_AliasDel,
                SourceParameters:
                [
                    new AbsolutlyParameter("AliasName", typeof(string)),
                ],
                SourceLevel: EnumCommandAccessLevel.LowLevel,
                SourceDescription: "Удаляет созданный алиас на команду"));

            AccessLevel = EnumCommandAccessLevel.Basic;
        }

        #region InstallCommands
        /// <summary>
        /// Функция исполнения встроенной команды <c>version*</c>
        /// </summary>
        private static async Task<CommandStateResult> COM_Version(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
        {
            return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name, COMInterpreterBase.Version));
        }

        /// <summary>
        /// Функция исполнения встроенной команды <c>alias_add*</c>
        /// </summary>
        private async Task<CommandStateResult> COM_AliasAdd(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
        {
            string? Pattern = (string?)Parameters[1];
            if (Pattern is null)
                return await Task.FromResult(CommandStateResult.Failed(Command.Data.Name,
                    "Паттерн команды для алиаса не соответствует ожидаемому формату!"));
            ICommand<TViewer>? FoundCommand = SearchCommand(Pattern);
            if (FoundCommand is null)
                return await Task.FromResult(CommandStateResult.Failed(Command.Data.Name,
                    "Команда для алиаса, по паттерну, не найдена!"));
            if (await AddAliasCommand((string)Parameters[0], Pattern, (string)Parameters[2], FoundCommand))
                return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name, "Алиас добавлен успешно!"));
            else
                return await Task.FromResult(CommandStateResult.Failed(Command.Data.Name, "Не удалось добавить алиас - Такой алиас уже существует!"));
        }

        /// <summary>
        /// Функция исполнения встроенной команды <c>alias_del*</c>
        /// </summary>
        private async Task<CommandStateResult> COM_AliasDel(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
        {
            string AliasName = (string)Parameters[0];
            if (await DeleteAliasCommand(AliasName))
            {
                return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name, $"Алиас \"{AliasName}\" удалён успешно!"));
            }
            else
                return await Task.FromResult(CommandStateResult.Failed(Command.Data.Name, "Не удалось удалить алиас - Алиас не найден!"));
        }

        /// <summary>
        /// Функция исполнения встроенной команды <c>master*</c>
        /// </summary>
        private async Task<CommandStateResult> COM_Master(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
        {
            AccessLevel = EnumCommandAccessLevel.Master;
            return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name));
        }

        /// <summary>
        /// Функция исполнения встроенной команды <c>basic*</c>
        /// </summary>
        private async Task<CommandStateResult> COM_Basic(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
        {
            AccessLevel = EnumCommandAccessLevel.Basic;
            return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name));
        }
        #endregion

        /// <summary>
        /// Получить команду по её имени
        /// </summary>
        /// <param name="NameCommand">Имя команды</param>
        /// <param name="SourceLevel">Уровень доступа</param>
        /// <returns>Возможно найденная команда</returns>
        public ICommand<TViewer>? GetCommandFindName(string NameCommand, EnumCommandAccessLevel SourceLevel) =>
            Commands.TryGetValue(NameCommand, out ICommand<TViewer>? value) && SourceLevel <= value.Level ? value : null;

        /// <summary>
        /// Перевести все элементы данных команд интерпретатора по определённому префиксу
        /// </summary>
        /// <param name="Prefix">Префикс команды</param>
        /// <returns></returns>
        public IEnumerable<CommandData> CommandWhereFromPrefix(string Prefix)
        {
            if (Prefix.Length == 0 || Prefix.Contains('*')) return [];
            return PrefixTrieCommandData.Search(Prefix);
        }

        /// <summary>
        /// Добавить команду для использования интерпретатором
        /// </summary>
        /// <param name="Command">Добавляемая команда</param>
        /// <returns>Состояние, добавилась или нет команда</returns>
        public bool AddCommand(Command<TViewer> Command)
        {
            if (Commands.TryAdd(Command.Data.Name, Command))
            {
                PrefixTrieCommandData.Insert(Command.Data);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Добавить алиас на команду
        /// </summary>
        /// <param name="Name">Имя алиаса</param>
        /// <param name="PatternCommand">Исполняемая команда алиаса</param>
        /// <param name="Description">Описание алиаса</param>
        /// <returns>Состояние, добавилась или нет команда</returns>
        public async Task<bool> AddAliasCommand(string Name, string PatternCommand, string Description, ICommand<TViewer> SourceCommand)
        {
            AliasCommand<ICommand<TViewer>, TViewer> SourceAlias = new(Name, PatternCommand, SourceCommand, Description);
            if (Commands.TryAdd(SourceAlias.Data.Name, SourceAlias))
            {
                PrefixTrieCommandData.Insert(SourceAlias.Data);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Добавить алиас на команду
        /// </summary>
        /// <param name="Name">Имя алиаса</param>
        /// <param name="PatternCommand">Исполняемая команда алиаса</param>
        /// <param name="Description">Описание алиаса</param>
        /// <returns>Состояние, добавилась или нет команда</returns>
        public async Task<bool> DeleteAliasCommand(string Name)
        {
            IEnumerable<CommandData> SearchingCommands = PrefixTrieCommandData.Search(Name);
            if (SearchingCommands.Count() == 1)
            {
                CommandData Current = SearchingCommands.GetEnumerator().Current;
                if (Current.IsAlias)
                {
                    if (Commands.Remove(Name))
                    {
                        PrefixTrieCommandData.Remove(Name);
                        return true;
                    }
                }
                else
                    throw new InvalidOperationException("Невозможно удалить управляемую команду из интерпретатора");
            }
            return false;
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
            return AccessLevel >= MainCommandIntepreter?.Level ? MainCommandIntepreter : null;
        }

        /// <summary>
        /// Прочитать и выполнить команду
        /// </summary>
        /// <param name="TextCommand">Читаемая команда</param>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public async Task<CommandStateResult> ReadAndExecuteCommand(string TextCommand, TViewer? CommandViewer)
        {
            string NameCommand = ReadNameCommand(TextCommand);
            BufferCommand?.Add(NameCommand);
            if (Commands.TryGetValue(NameCommand, out ICommand<TViewer>? Command))
            {
                if (Command.Level > AccessLevel) return CommandStateResult.FaledAccessCommand(NameCommand);
                object[]? Parameters = Command.ConvertParameters(ReadParametersCommand(TextCommand));
                if (Parameters is not null)
                    return await Command.ExecuteCommand(Parameters, CommandViewer);
                else
                    return await Command.ExecuteCommand(CommandViewer);
            }
            return CommandStateResult.FaledCommand(NameCommand);
        }
    }
}
