using System.Diagnostics;

namespace SymbM;

internal sealed class FileEntry
{
    public string Name { get; init; } = string.Empty;
    public string FullPath { get; init; } = string.Empty;
    public bool IsDirectory { get; init; }
    public bool IsSymbolicLink { get; init; }
    public string? LinkTarget { get; init; }
    public string Size { get; init; } = string.Empty;
    public string Modified { get; init; } = string.Empty;
}

internal static class ExplorerService
{
    public static bool IsSymbolicLink(string path, out string? target)
    {
        target = null;
        if (string.IsNullOrWhiteSpace(path))
            return false;

        try
        {
            target = new FileInfo(path).LinkTarget ?? new DirectoryInfo(path).LinkTarget;
            return target is not null;
        }
        catch
        {
            return false;
        }
    }

    public static IReadOnlyList<(string Name, string Path)> GetRoots()
    {
        var result = new List<(string Name, string Path)>();
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        if (!string.IsNullOrEmpty(home))
        {
            result.Add(("Home", home));
            foreach (string name in new[] { "Desktop", "Documents", "Downloads", "Music", "Pictures", "Videos" })
            {
                string path = Path.Combine(home, name);
                if (Directory.Exists(path))
                    result.Add((name, path));
            }
        }

        try
        {
            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
            {
                if (OperatingSystem.IsWindows())
                {
                    result.Add(($"{drive.Name} {drive.VolumeLabel}".Trim(), drive.Name));
                }
                else if (drive.Name != "/")
                {
                    result.Add((drive.Name.TrimEnd(Path.DirectorySeparatorChar), drive.Name));
                }
            }
        }
        catch
        {
            // 某些环境不支持枚举驱动器
        }

        if (!OperatingSystem.IsWindows())
            result.Add(("/ (Root)", "/"));

        return result.GroupBy(item => item.Path).Select(group => group.First()).ToList();
    }

    public static IReadOnlyList<string> GetDirectories(string path)
    {
        var result = new List<string>();
        try
        {
            result.AddRange(Directory.EnumerateDirectories(path).Where(p => !IsHidden(p)));
        }
        catch
        {
            // 无权限或目录已失效时返回空列表
        }
        result.Sort(StringComparer.OrdinalIgnoreCase);
        return result;
    }

    public static bool HasSubDirectories(string path)
    {
        try { return Directory.EnumerateDirectories(path).Any(); }
        catch { return false; }
    }

    public static IReadOnlyList<FileEntry> GetChildren(string path)
    {
        var result = new List<FileEntry>();
        try
        {
            foreach (string directory in Directory.EnumerateDirectories(path))
            {
                if (!IsHidden(directory))
                    result.Add(CreateEntry(directory, true));
            }

            foreach (string file in Directory.EnumerateFiles(path))
            {
                if (!IsHidden(file))
                    result.Add(CreateEntry(file, false));
            }
        }
        catch
        {
            // 忽略无法枚举的目录
        }

        return result
            .OrderBy(entry => entry.IsDirectory ? 0 : 1)
            .ThenBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool IsHidden(string path)
    {
        string name = Path.GetFileName(path);
        if (!OperatingSystem.IsWindows())
            return name.StartsWith('.');

        try { return (File.GetAttributes(path) & FileAttributes.Hidden) != 0; }
        catch { return name.StartsWith('.'); }
    }

    private static FileEntry CreateEntry(string path, bool isDirectory)
    {
        bool isLink = IsSymbolicLink(path, out string? target);
        string size = string.Empty;
        if (!isDirectory)
        {
            try { size = FormatSize(new FileInfo(path).Length); }
            catch { size = string.Empty; }
        }

        string modified;
        try { modified = File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm"); }
        catch { modified = string.Empty; }

        string name = Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        return new FileEntry
        {
            Name = string.IsNullOrEmpty(name) ? path : name,
            FullPath = path,
            IsDirectory = isDirectory,
            IsSymbolicLink = isLink,
            LinkTarget = target,
            Size = size,
            Modified = modified
        };
    }

    public static string FormatSize(long bytes)
    {
        string[] units = { "B", "KB", "MB", "GB", "TB" };
        int unit = 0;
        double size = bytes;
        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }
        return $"{size:0.##} {units[unit]}";
    }

    public static bool OpenWithDefaultApp(string path) => StartExternal(DefaultOpenCommand, path);

    public static bool OpenInFileManager(string path)
    {
        string directory = Directory.Exists(path)
            ? path
            : Path.GetDirectoryName(path) ?? Path.GetPathRoot(path) ?? DefaultRoot;
        return StartExternal(DefaultOpenCommand, directory);
    }

    private static string DefaultOpenCommand =>
        OperatingSystem.IsWindows() ? "explorer.exe" : OperatingSystem.IsMacOS() ? "open" : "xdg-open";

    private static string DefaultRoot => OperatingSystem.IsWindows() ? "C:\\" : "/";

    public static bool DeleteSymbolicLink(string path)
    {
        if (!IsSymbolicLink(path, out _))
            return false;

        bool targetIsDirectory = Directory.Exists(path);
        if (targetIsDirectory)
        {
            try { Directory.Delete(path, false); return true; }
            catch { try { File.Delete(path); return true; } catch { return false; } }
        }

        try { File.Delete(path); return true; }
        catch { try { Directory.Delete(path, false); return true; } catch { return false; } }
    }

    private static bool StartExternal(string fileName, string argument)
    {
        try
        {
            var startInfo = new ProcessStartInfo(fileName)
            {
                UseShellExecute = false,
                CreateNoWindow = true
            };
            startInfo.ArgumentList.Add(argument);
            using var process = Process.Start(startInfo);
            return process is not null;
        }
        catch
        {
            return false;
        }
    }
}
