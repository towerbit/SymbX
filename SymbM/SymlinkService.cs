using System.Diagnostics;

namespace SymbM;

internal sealed record SymlinkRequest(string Link, string SourcePath);

internal sealed record SymlinkBatchResult(int Created, IReadOnlyList<string> Errors);

/// <summary>
/// 直接在 SymbM 进程内创建符号链接：
/// Linux/macOS 调用 ln -s，Windows 调用 cmd.exe /c mklink。
/// 不再启动提权的 SymbX.Core.exe，也不再使用命名管道。
/// </summary>
internal static class SymlinkService
{
    public static SymlinkBatchResult CreateBatch(IEnumerable<SymlinkRequest> requests)
    {
        var errors = new List<string>();
        int created = 0;

        foreach (var request in requests)
        {
            var (ok, error) = CreateOne(request);
            if (ok)
                created++;
            else
                errors.Add($"{Path.GetFileName(request.Link)}: {error}");
        }

        return new SymlinkBatchResult(created, errors);
    }

    private static (bool Ok, string Error) CreateOne(SymlinkRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SourcePath) || string.IsNullOrWhiteSpace(request.Link))
            return (false, "源路径或链接路径为空");

        string source = Path.GetFullPath(request.SourcePath);
        string link = Path.GetFullPath(request.Link);

        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (string.Equals(source, link, comparison))
            return (false, "链接与目标相同");

        if (!File.Exists(source) && !Directory.Exists(source))
            return (false, $"目标不存在: {source}");

        if (File.Exists(link) || Directory.Exists(link) || new FileInfo(link).LinkTarget is not null)
            return (false, "链接位置已存在");

        try
        {
            string? directory = Path.GetDirectoryName(link);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            return OperatingSystem.IsWindows()
                ? CreateWindowsLink(source, link)
                : CreateUnixLink(source, link);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    private static (bool Ok, string Error) CreateWindowsLink(string source, string link)
    {
        // mklink 是 cmd.exe 内置命令，目录链接需要 /D；路径本身不能包含引号。
        string arguments = $"/c mklink {(Directory.Exists(source) ? "/D " : string.Empty)}\"{link}\" \"{source}\"";
        var startInfo = new ProcessStartInfo("cmd.exe")
        {
            Arguments = arguments,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        var (ok, error) = Run(startInfo, "mklink");
        if (!ok && IsPrivilegeError(error))
            error += "\nWindows 创建符号链接需要管理员权限，或启用“开发者模式”后以普通用户运行。";
        return (ok, error);
    }

    private static (bool Ok, string Error) CreateUnixLink(string source, string link)
    {
        // Linux 与 macOS 的 ln 均支持 -s / -n；路径已由 GetFullPath 转为绝对路径，
        // 因此不需要 --（BSD ln 对 -- 的支持不一致）。
        var startInfo = new ProcessStartInfo("ln")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        startInfo.ArgumentList.Add("-s");
        startInfo.ArgumentList.Add("-n");
        startInfo.ArgumentList.Add(source);
        startInfo.ArgumentList.Add(link);

        return Run(startInfo, "ln");
    }

    private static (bool Ok, string Error) Run(ProcessStartInfo startInfo, string toolName)
    {
        using var process = Process.Start(startInfo);
        if (process is null)
            return (false, $"无法启动 {toolName} 进程");

        string standardError = process.StandardError.ReadToEnd();
        string standardOutput = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode == 0)
            return (true, string.Empty);

        string message = string.IsNullOrWhiteSpace(standardError) ? standardOutput : standardError;
        return (false, string.IsNullOrWhiteSpace(message) ? $"{toolName} 退出码 {process.ExitCode}" : message.Trim());
    }

    private static bool IsPrivilegeError(string message)
        => message.Contains("privilege", StringComparison.OrdinalIgnoreCase)
           || message.Contains("administrator", StringComparison.OrdinalIgnoreCase)
           || message.Contains("developer mode", StringComparison.OrdinalIgnoreCase)
           || message.Contains("权限", StringComparison.Ordinal)
           || message.Contains("管理员", StringComparison.Ordinal)
           || message.Contains("开发者", StringComparison.Ordinal);
}
