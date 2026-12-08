using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;

namespace SymbX.WPF
{
    public partial class App : Application
    {
        private static Mutex mutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            bool createdNew;
            mutex = new Mutex(true, System.Reflection.Assembly.GetExecutingAssembly().FullName, out createdNew);

            if (!createdNew)
            {
                MessageBox.Show("应用程序已经在运行。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                Shutdown();
                return;
            }

            try
            {
                ExplorerHelper.KillProcessCore();
                System.IO.File.Delete("SlgCore.exe");
            }
            catch (Exception ex)
            {
                Debug.Print($"当前目录下的 SlgCore.exe 未删除, {ex.Message}");
            }

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            mutex?.ReleaseMutex();
            base.OnExit(e);
        }
    }
}
