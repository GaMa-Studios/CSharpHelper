using System;
using System.ComponentModel.Design;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Task = System.Threading.Tasks.Task;

namespace CSharpHelper
{
    internal sealed class ShowWindowCommand
    {
        public const int CommandId = 0x0100;
        public static readonly Guid CommandSet = new Guid("4A44B4B1-BC52-4B91-8C7A-2E35B0FAD102");
        private readonly AsyncPackage package;

        private ShowWindowCommand(AsyncPackage p, OleMenuCommandService s)
        {
            package = p;
            var commandID = new CommandID(CommandSet, CommandId);
            var menuItem = new MenuCommand(this.Execute, commandID);
            s.AddCommand(menuItem);
        }

        public static async Task InitializeAsync(AsyncPackage p)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
            var s = await p.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            if (s != null)
            {
                new ShowWindowCommand(p, s);
            }
        }

        private void Execute(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            
            // Добавили _ = чтобы убрать предупреждение VSTHRD110
            _ = package.JoinableTaskFactory.RunAsync(async () =>
            {
                var w = await package.ShowToolWindowAsync(typeof(StudyToolWindow), 0, true, package.DisposalToken);
                if (w == null || w.Frame == null)
                {
                    throw new InvalidOperationException("Не удалось открыть окно справки.");
                }
            });
        }
    }
}
