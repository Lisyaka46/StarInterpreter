using StarInterpreter.Commands.Base;
using StarInterpreter.Enums;
using StarInterpreter.Parameters.Base;
using StarInterpreter.Interfaices;

namespace StarInterpreter.Commands
{
    /// <summary>
    /// Консольная команда
    /// </summary>
    public sealed class Command<TViewer> : BaseCommand<TViewer> where TViewer : ICommandViewer
    {
        /// <summary>
        /// Объект токена управления асинхронным процессом
        /// </summary>
        private CancellationTokenSource? SourceTokenWhileProcess { get; set; } = null;

        /// <summary>
        /// Состояние активного токена управления асинхронным процессом
        /// </summary>
        public bool IsAsyncTokenWhileProcessEnabled => (SourceTokenWhileProcess?.Token.CanBeCanceled) ?? false;

        /// <summary>
        /// Активное состояние исполнения команды (true, если исполняется; иначе false)
        /// </summary>
        private bool IsExecutableCommand = false;

        /// <summary>
        /// Инициализировать объект консольной команды с параметрами
        /// </summary>
        /// <param name="SourceName">Имя команды</param>
        /// <param name="SourceExecute">Исполняемое действие команды</param>
        /// <param name="SourceParameters">Параметры для исполнения команды</param>
        /// <param name="SourceLevel">Уровень доступа к команде</param>
        /// <param name="SourceDescription">Описание команды</param>
        public Command(string SourceName, ExecuteCom<TViewer> SourceExecute,
            ParameterBase[]? SourceParameters = null, EnumCommandAccessLevel SourceLevel = EnumCommandAccessLevel.Basic, string? SourceDescription = null) :
            base(new(SourceName, SourceDescription, SourceParameters), SourceExecute)
        {
            Level = SourceLevel;
        }

        #region ExecuteCommand
        /// <summary>
        /// Создать выполнение команды
        /// </summary>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public override async Task<CommandStateResult> ExecuteCommand(TViewer? CommandViewer)
        {
            if (IsExecutableCommand)
                throw new InvalidOperationException("Невозможно рекурсивно исполнить команду");
            else if (Data.Parameters is null)
            {
                IsExecutableCommand = true;
                CommandStateResult Result = await Execute.Invoke(Data, [], CommandViewer);
                CloseAsyncOperation();
                IsExecutableCommand = false;
                return Result;
            }
            return CommandStateResult.FaledParameteres(Data.Name);
        }

        /// <summary>
        /// Создать выполнение команды
        /// </summary>
        /// <param name="Param">Параметры команды</param>
        /// <param name="CommandViewer">Объект визуализирующий команду</param>
        public override async Task<CommandStateResult> ExecuteCommand(object[] Param, TViewer? CommandViewer)
        {
            if (IsExecutableCommand)
                throw new InvalidOperationException("Невозможно рекурсивно исполнить команду");
            else if (!Data.CheckRequiredParameters(Param)) return CommandStateResult.FaledParameteres(Data.Name);
            
            IsExecutableCommand = true;
            CommandStateResult Result = await Execute.Invoke(Data, Param, CommandViewer);
            CloseAsyncOperation();
            IsExecutableCommand = false;
            return Result;
        }
        #endregion

        ///// <summary>
        ///// Асинхронно ожидать исполнения команды
        ///// </summary>
        ///// <param name="Source">Операция исполнения</param>
        ///// <param name="WhileProcess">Непрерывный повторяющийся процесс операции, до закрытия процесса токеном</param>
        ///// <exception cref="InvalidOperationException"/>
        //public async Task WaitAsyncToken(Action Source, bool WhileProcess = false)
        //{
        //    if (!IsExecutableCommand)
        //        throw new InvalidOperationException("Невозможно зарегестрировать асинхронный токен команды вне исполнения операции текущей команды.");
        //    SourceTokenWhileProcess = new();
        //    if (!WhileProcess)
        //    {
        //        await Task.Run(Execute).WaitAsync(SourceTokenWhileProcess.Token);
        //        if (SourceTokenWhileProcess != null)
        //        {
        //            SourceTokenWhileProcess.Dispose();
        //            GC.Collect();
        //            SourceTokenWhileProcess = null;
        //        }
        //    }
        //    else
        //    {
        //        try
        //        {
        //            await Task.Run(() =>
        //            {
        //                while (!SourceTokenWhileProcess.IsCancellationRequested)
        //                {
        //                    Source.Invoke();
        //                }
        //            }).WaitAsync(SourceTokenWhileProcess.Token);
        //        }
        //        catch { return; }
        //    }
        //}

        /// <summary>
        /// Закрыть асинхронную операцию исполнения команды
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void CloseAsyncOperation()
        {
            if (SourceTokenWhileProcess != null)
            {
                if (!SourceTokenWhileProcess.IsCancellationRequested)
                    throw new Exception("Исполнение асинхронного процесса команды не закончено.");
                SourceTokenWhileProcess.Dispose();
                GC.Collect();
                SourceTokenWhileProcess = null;
            }
        }

        /// <summary>
        /// Прервать исполнение асинхронного исполнения команды
        /// </summary>
        public void CloseAsyncToken()
        {
            if (!IsExecutableCommand || SourceTokenWhileProcess == null)
                throw new InvalidOperationException("Невозможно закрыть асинхронный токен команды вне исполнения операции текущей команды.");
            SourceTokenWhileProcess.Cancel(false);
            IsExecutableCommand = false;
        }
    }
}
