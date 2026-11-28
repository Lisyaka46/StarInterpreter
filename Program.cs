using Interpreter.Commands;
using Interpreter.Commands.Base;
using Interpreter.Enums;
using Interpreter.Interfaices;
using Interpreter.Interpreters;
using InterpreterCommand.Interfaices;
using System.Diagnostics;
using Interpreter.Parameters;
using System.Runtime.CompilerServices;

namespace Interpreter
{
    internal class Program
    {
        /// <summary>
        /// Исполняемый интерпретатор команд
        /// </summary>
        private static COMInterpreter<ICommandViewer> Interpreter = new();

        static void Main()
        {
            Interpreter.AddCommand(new("Reboot", COM_Reboot, SourceDescription: "Перезагружает программу"));
            Interpreter.AddCommand(new("Print", COM_Print, SourceParameters: [new AbsolutlyParameter("Text", typeof(string))],
                SourceDescription: "Выводит текст"));
            Interpreter.AddCommand(new("Close", COM_Close, SourceDescription: "Закрывает программу"));

            CommandStateResult Result;
            string Command;
            while (true)
            {
                Console.Write("> ");
                Command = Console.ReadLine() ?? string.Empty;
                Task<CommandStateResult> TaskExecute = Interpreter.ReadAndExecuteCommand(Command, null);
                TaskExecute.Wait();
                Result = TaskExecute.Result;
                Console.WriteLine($"\"{Result.NameCommand}\" | State: {Result.State} | Message: \"{Result.Message}\"");
            }
        }

        #region Executes command
        private static async Task<CommandStateResult> COM_Reboot<TViewer>(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
            where TViewer : ICommandViewer
        {
            Process.Start(Process.GetCurrentProcess().ProcessName, Environment.GetCommandLineArgs());
            Process.GetCurrentProcess().Kill();
            return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name));
        }

        private static async Task<CommandStateResult> COM_Print<TViewer>(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
            where TViewer : ICommandViewer
        {
            Console.WriteLine(Parameters[0].ToString());
            return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name));
        }

        private static async Task<CommandStateResult> COM_Close<TViewer>(ICommand<TViewer> Command, object[] Parameters, TViewer? CommandViewer)
            where TViewer : ICommandViewer
        {
            Process.GetCurrentProcess().Kill();
            return await Task.FromResult(CommandStateResult.Completed(Command.Data.Name));
        }
        #endregion
    }
}
