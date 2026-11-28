using Interpreter.Interfaices;
using Interpreter.Parameters;
using Interpreter.Parameters.Base;
using InterpreterCommand.Classes;
using InterpreterCommand.Interfaices;

namespace Interpreter.Commands
{
    /// <summary>
    /// Структура данных команды
    /// </summary>
    public struct CommandData
    {
        /// <summary>
        /// Имя команды
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Описание консольной команды
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Параметры команды
        /// </summary>
        /// <remarks>
        /// Параметры всегда сортируются: <b>Сначала обязательные, затем нет</b><br/>
        /// Даже если при инициализации был указан свой порядок параметров
        /// </remarks>
        public ParameterBase[]? Parameters { get; }

        private bool SourceIsAlias;
        /// <summary>
        /// Состояние данной команды от алиаса
        /// </summary>
        public readonly bool IsAlias => SourceIsAlias;

        /// <summary>
        /// Инициализировать данные о команде
        /// </summary>
        /// <param name="SourceName">Имя команды</param>
        /// <param name="SourceDescription">Описание команды</param>
        /// <param name="SourceParameters">Параметры содержащиеся в команде</param>
        /// <remarks>
        /// При передаче null в <see href="SourceParameters"/> параметры не будут созданы
        /// </remarks>
        public CommandData(string SourceName, string? SourceDescription = null,
            params ParameterBase[]? SourceParameters)
        {
            Name = SourceName.ToLower().Replace(' ', '_');
            Description = SourceDescription ?? string.Empty;
            if (SourceParameters is null) Parameters = null;
            else
            {
                Parameters = (ParameterBase[])SourceParameters.Clone();
                Parameters.Sort((x, y) => y.Absolutly.CompareTo(x.Absolutly));
            }
            SourceIsAlias = false;
        }

        /// <summary>
        /// Фабричный метод создания данных о алиасе по зависимости от входящей команды
        /// </summary>
        /// <typeparam name="TViewer">Тип визуального элемента для команды</typeparam>
        /// <param name="SourceName">Имя алиаса</param>
        /// <param name="Pattern">Паттерн исполнения внутренней команды</param>
        /// <param name="SourceCommand">Исполняемая команда паттерном</param>
        /// <param name="SourceDescription">Описание алиаса</param>
        /// <param name="WritedParameters">Уже известные, написанные параметры</param>
        /// <returns>Данные команды в зависимости от исполняемой</returns>
        internal static CommandData InicializeFromAlias<TViewer>(string SourceName, string Pattern, ICommand<TViewer> SourceCommand,
            out object[] WritedParameters, string? SourceDescription = null) where TViewer : ICommandViewer
        {
            WritedParameters = SourceCommand.ConvertParameters(COMInterpreterBase.ReadParametersCommand(Pattern)) ?? [];
            return new(SourceName, SourceDescription,
                SourceCommand.Data.Parameters is null || SourceCommand.Data.Parameters.Length == WritedParameters.Length ?
                [] : SourceCommand.Data.Parameters[WritedParameters.Length..])
            {
                SourceIsAlias = true
            };
        }

        /// <summary>
        /// Узнать написаны ли обязательные параметры команды
        /// </summary>
        /// <param name="WritingParameters">Все написанные параметры</param>
        /// <returns>Совпадает правилу или нет</returns>
        public readonly bool CheckRequiredParameters(object[] WritingParameters)
        {
            if (Parameters is null) return true;
            int CountAbsolutlyParameters = Parameters.Count(i => i.Absolutly);
            if (CountAbsolutlyParameters is 0) return true;
            else if (WritingParameters.Length < CountAbsolutlyParameters) return false;
            for (int i = 0; i < CountAbsolutlyParameters; i++)
                if (!Parameters[i].TypeP.IsInstanceOfType(WritingParameters[i])) return false;
            return true;
        }
    }
}
