using SymbX.Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SymbX.WPF
{
    public class FileItem
    {
        public string Name { get; set; }
        public string Size { get; set; }
        public string Modified { get; set; }
        public string FullPath { get; set; }
        public string NodeKey { get; set; }
        public bool IsFile { get; set; }
        public bool IsSymbolicLink { get; set; }
        public string SymbolicTarget { get; set; }
        public bool IsSelected { get; set; }
        public ImageSource Icon { get; set; }

        public override string ToString() => Name;
    }

    public class TreeNode
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public ImageSource Icon { get; set; }
        public bool HasSubItems { get; set; }
        public ObservableCollection<TreeNode> Children { get; set; } = new ObservableCollection<TreeNode>();
    }

    internal static class ExplorerHelper
    {
        private static readonly Dictionary<string, ImageSource> _iconCache = new Dictionary<string, ImageSource>();
        public static bool IsSymbolicLink(string path, out string targetPath)
        {
            if (!File.Exists(path) && !Directory.Exists(path))
                throw new FileNotFoundException("The specified path does not exist.", path);

            var info = new FileInfo(path);
            bool ret = info.Attributes.HasFlag(FileAttributes.ReparsePoint);
            targetPath = ret ? GetTargetPath(path) : string.Empty;
            return ret;
        }

        public static string GetTargetPath(string linkPath)
        {
            var sb = new StringBuilder(260);
            const uint FILE_SHARE_READ = 1;
            const uint OPEN_EXISTING = 3;
            const uint FILE_FLAG_BACKUP_SEMANTICS = 0x02000000;
            IntPtr handle = CreateFile(linkPath, 0, FILE_SHARE_READ, IntPtr.Zero,
                                       OPEN_EXISTING, FILE_FLAG_BACKUP_SEMANTICS, IntPtr.Zero);
            if (handle == IntPtr.Zero)
                return string.Empty;

            try
            {
                int result = GetFinalPathNameByHandle(handle, sb, sb.Capacity, 0);
                return result == 0 ? string.Empty : sb.ToString();
            }
            finally
            {
                CloseHandle(handle);
            }
        }

        public static List<(string Name, string Path, bool IsDrive)> GetDrives()
        {
            var result = new List<(string Name, string Path, bool IsDrive)>();
            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
            {
                var label = string.IsNullOrWhiteSpace(drive.VolumeLabel) ? "Local Drive" : drive.VolumeLabel;
                result.Add(($"{label}({drive.Name.Substring(0, 2)})", drive.Name, true));
            }
            return result;
        }

        public static List<(string Name, string Path)> GetSpecialFolders()
        {
            return new[]
            {
                Environment.SpecialFolder.Desktop,
                Environment.SpecialFolder.MyDocuments,
                Environment.SpecialFolder.MyMusic,
                Environment.SpecialFolder.MyPictures,
                Environment.SpecialFolder.MyVideos,
            }
            .Select(f => Environment.GetFolderPath(f))
            .Where(p => !string.IsNullOrEmpty(p))
            .Select(p => (Path.GetFileName(p), p))
            .ToList();
        }

        public static List<(string Name, string Path)> GetSubDirectories(string path)
        {
            var result = new List<(string Name, string Path)>();
            try
            {
                foreach (var dir in new DirectoryInfo(path).GetDirectories())
                {
                    try { result.Add((dir.Name, dir.FullName)); }
                    catch (UnauthorizedAccessException) { }
                }
            }
            catch { }
            return result;
        }

        #region 系统图标
        private const uint SHGFI_ICON = 0x100;
        private const uint SHGFI_SMALLICON = 0x1;
        private const uint SHGFI_USEFILEATTRIBUTES = 0x10;
        private const uint FILE_ATTRIBUTE_DIRECTORY = 0x10;
        private const uint FILE_ATTRIBUTE_NORMAL = 0x80;

        [StructLayout(LayoutKind.Sequential)]
        private struct SHFILEINFO
        {
            public IntPtr hIcon;
            public IntPtr iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        [DllImport("shell32.dll")]
        private static extern IntPtr SHGetFileInfo(
            string pszPath,
            uint dwFileAttributes,
            ref SHFILEINFO psfi,
            uint cbSizeFileInfo,
            uint uFlags);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateFile(
            string lpFileName, uint dwDesiredAccess, uint dwShareMode,
            IntPtr lpSecurityAttributes, uint dwCreationDisposition,
            uint dwFlagsAndAttributes, IntPtr hTemplateFile);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int GetFinalPathNameByHandle(IntPtr hFile, StringBuilder lpszFilePath, int cchFilePath, int dwFlags);

        #endregion

        public static bool HasSubDirectories(string path)
        {
            try { return new DirectoryInfo(path).GetDirectories().Length > 0; }
            catch { return false; }
        }

        public static List<FileItem> GetFiles(string path)
        {
            var result = new List<FileItem>();
            try
            {
                foreach (var file in new DirectoryInfo(path).GetFiles())
                {
                    if ((file.Attributes & FileAttributes.Hidden) != 0) continue;
                    var item = new FileItem
                    {
                        Name = file.Name,
                        IsFile = true,
                        FullPath = file.FullName,
                        Size = ConvertBytes(file.Length),
                        Modified = file.LastWriteTime.ToString("G"),
                        Icon = GetFileIcon(file.FullName, false)
                    };
                    if (file.Attributes.HasFlag(FileAttributes.ReparsePoint))
                        item.IsSymbolicLink = true;
                    result.Add(item);
                }
            }
            catch { }
            return result;
        }

        public static ImageSource GetFolderIcon()
        {
            if (_iconCache.TryGetValue("folder:", out var cached)) return cached;
            var shinfo = new SHFILEINFO();
            SHGetFileInfo("C:\\", FILE_ATTRIBUTE_DIRECTORY, ref shinfo, (uint)Marshal.SizeOf(shinfo),
                SHGFI_ICON | SHGFI_SMALLICON | SHGFI_USEFILEATTRIBUTES);
            var image = Imaging.CreateBitmapSourceFromHIcon(shinfo.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            _iconCache["folder:"] = image;
            return image;
        }

        public static ImageSource GetFileIcon(string path, bool isLargeIcon = false)
        {
            string ext = Path.GetExtension(path);
            if (string.IsNullOrEmpty(ext)) ext = ".txt";
            string cacheKey = "ext:" + ext;
            if (_iconCache.TryGetValue(cacheKey, out var cached)) return cached;
            var shinfo = new SHFILEINFO();
            SHGetFileInfo(ext, FILE_ATTRIBUTE_NORMAL, ref shinfo, (uint)Marshal.SizeOf(shinfo),
                SHGFI_ICON | SHGFI_SMALLICON | SHGFI_USEFILEATTRIBUTES);
            var image = Imaging.CreateBitmapSourceFromHIcon(shinfo.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            _iconCache[cacheKey] = image;
            return image;
        }

        public static DriveInfo GetDriveInfo(string path)
        {
            try { return new DriveInfo(Path.GetPathRoot(path)); }
            catch { return null; }
        }

        public static string ConvertBytes(long bytes)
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

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHFileOperation(ref SHFILEOPSTRUCT lpFileOp);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd;
            public uint wFunc;
            public string pFrom;
            public string pTo;
            public ushort fFlags;
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        private const uint FO_DELETE = 0x0003;
        private const ushort FOF_ALLOWUNDO = 0x0040;
        private const ushort FOF_NOCONFIRMATION = 0x0010;

        public static bool MoveToRecycle(string path)
        {
            try
            {
                if (!File.Exists(path) && !Directory.Exists(path)) return false;
                var shf = new SHFILEOPSTRUCT
                {
                    wFunc = FO_DELETE,
                    pFrom = path + "\0\0",
                    fFlags = FOF_ALLOWUNDO | FOF_NOCONFIRMATION
                };
                return SHFileOperation(ref shf) == 0;
            }
            catch { return false; }
        }

        public static bool TryMakeLinkByCore(List<SymbXItem> items, bool showLog)
        {
            try
            {
                foreach (var item in items)
                {
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(item.Link));
                    System.Diagnostics.Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c mklink \"{item.Link}\" \"{item.SourcePath}\"",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });
                }
                return true;
            }
            catch { return false; }
        }

        public static void KillProcessCore() { }
    }
}
