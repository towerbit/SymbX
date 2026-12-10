using Mufiy;
using Mufiy.Platform.Desktop.Provider;

namespace SymbM;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Mutex? mutex = null;
        bool createdNew = true;
        try
        {
            mutex = new Mutex(true, "SymbM_SingleInstance", out createdNew);
        }
        catch (PlatformNotSupportedException)
        {
            // 个别平台不支持命名 Mutex 时退化为允许多实例
        }

        if (!createdNew)
        {
            MessageBox.Show("SymbM 已在运行。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            MufiyApp.Create()
                .AppConfiguration(option => option.GpuBackend = GpuBackendType.OpenGL)
                .UseDesktopPlatform()
                .RegisterTheme<Win10Theme>()
                .UseMainWindow<MainForm>()
                .Build();

            MufiyApp.Run();
        }
        finally
        {
            mutex?.ReleaseMutex();
            mutex?.Dispose();
        }
    }
}
