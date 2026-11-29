using StarInterpreter.Commands;
using StarInterpreter.Interfaices;

namespace StarInterpreter
{
    /// <summary>
    /// Делегат события выполнения команды
    /// </summary>
    /// <param name="MainCommand">Выполняющаяся команда</param>
    /// <param name="ParametersValue">Параметры команды</param>
    /// <param name="CommandViewer">Объект визуализирующий команду</param>
    /// <returns>Итог выполнения команды</returns>
    public delegate Task<CommandStateResult> ExecuteCom<TViewer>(ICommand<TViewer> MainCommand, object[] ParametersValue, TViewer? CommandViewer)
        where TViewer : ICommandViewer;
}
