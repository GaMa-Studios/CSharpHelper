using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.VisualStudio.Shell;
using Task = System.Threading.Tasks.Task;

namespace CSharpHelper
{
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [InstalledProductRegistration("C# Developer Helper", "Справка по билетам C#", "1.0")]
    [ProvideMenuResource("Menus.ctmenu", 1)]
    [ProvideToolWindow(typeof(StudyToolWindow))]
    [Guid("6C6E2F31-0F22-4F8E-8D5A-7B7D52B5A101")]
    // Загружаем пакет как только открывается любое решение
    [ProvideAutoLoad(Microsoft.VisualStudio.Shell.Interop.UIContextGuids80.SolutionExists, PackageAutoLoadFlags.BackgroundLoad)]
    public sealed class CSharpHelperPackage : AsyncPackage
    {
        protected override async Task InitializeAsync(CancellationToken token, IProgress<ServiceProgressData> progress)
        {
            await base.InitializeAsync(token, progress);
            await JoinableTaskFactory.SwitchToMainThreadAsync(token);
            await ShowWindowCommand.InitializeAsync(this);
        }
    }
}
