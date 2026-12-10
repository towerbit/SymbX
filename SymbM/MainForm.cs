using Mufiy;
using System.Drawing;

namespace SymbM;

public partial class MainForm : Window
{
    private readonly AppSettings _settings;
    private readonly PaneView _source;
    private readonly PaneView _target;
    private PaneView _activePane;
    private PointF? _sourceDragOrigin;
    private bool _showLog;
    private bool _layoutApplied;
    private long _lastAltToggle;

    public MainForm()
    {
        InitializeComponent();

        _settings = AppSettings.Load();
        Text = "SymbM - 软连接管理器";
        StartPosition = WindowStartPosition.Manual;
        Location = new Point(_settings.WindowLeft, _settings.WindowTop);
        ClientSize = new Size(_settings.WindowWidth, _settings.WindowHeight);

        _source = new PaneView
        {
            Root = sourceRoot,
            PathBox = sourcePathBox,
            Tree = sourceTree,
            Grid = sourceGrid,
            Status = sourceStatusLabel,
            Split = sourceSplit
        };
        _target = new PaneView
        {
            Root = targetRoot,
            PathBox = targetPathBox,
            Tree = targetTree,
            Grid = targetGrid,
            Status = targetStatusLabel,
            Split = targetSplit
        };
        _activePane = _source;

        showTargetItem.Checked = _settings.ShowTarget;
        ApplyTargetColumnVisibility();
        SetMenuVisible(_settings.MenuVisible, false);
        SetLogVisible(_settings.ShowLog, false);

        Rendered += (_, _) =>
        {
            if (_layoutApplied)
                return;
            _layoutApplied = true;
            ApplySplitterDistances();
        };
    }

    private void ApplySplitterDistances()
    {
        int mainMax = Math.Max(mainSplit.Panel1MinSize, mainSplit.Width - mainSplit.Panel2MinSize - 5);
        mainSplit.SplitterDistance = Math.Clamp(_settings.SplitterDistance, mainSplit.Panel1MinSize, mainMax);

        int treeMax = Math.Max(sourceSplit.Panel1MinSize, sourceSplit.Width - sourceSplit.Panel2MinSize - 5);
        int treeDistance = Math.Clamp(_settings.TreeDistance, sourceSplit.Panel1MinSize, treeMax);
        sourceSplit.SplitterDistance = treeDistance;
        targetSplit.SplitterDistance = treeDistance;
    }

    // Mufiy 中修改停靠控件的 Visible/Height 不会触发布局重排，
    // 必须通过 Controls 的移除/插入并 PerformLayout 才能真正显示或隐藏。
    private void SetMenuVisible(bool visible, bool relayout = true)
    {
        if (visible)
        {
            if (!Controls.Contains(menuMain))
                Controls.Insert(0, menuMain);
        }
        else if (Controls.Contains(menuMain))
        {
            Controls.Remove(menuMain);
        }

        _settings.MenuVisible = visible;
        if (relayout)
            PerformLayout();
    }

    private void SetLogVisible(bool visible, bool relayout = true)
    {
        if (visible)
        {
            if (!Controls.Contains(logPanel))
                Controls.Insert(2, logPanel);
        }
        else if (Controls.Contains(logPanel))
        {
            Controls.Remove(logPanel);
        }

        _showLog = visible;
        showLogItem.Checked = visible;
        _settings.ShowLog = visible;
        if (relayout)
            PerformLayout();
    }

    private void ApplyTargetColumnVisibility()
    {
        bool visible = showTargetItem.Checked;
        sourceTargetColumn.Visible = visible;
        targetTargetColumn.Visible = visible;
        sourceGrid.RefreshView();
        targetGrid.RefreshView();
        sourceGrid.Refresh();
        targetGrid.Refresh();
    }

    private void Log(string message)
    {
        logBox.Text += $"{DateTime.Now:HH:mm:ss}  {message}\n";
    }

    #region 设计器绑定的事件处理

    private void MainForm_Loaded(object? sender, EventArgs e)
    {
        LoadRoots(_source);
        LoadRoots(_target);

        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (!string.IsNullOrEmpty(home))
        {
            NavigateToPath(_source, home);
            NavigateToPath(_target, home);
        }

        SetStatus("就绪：拖拽左侧条目到右侧，或 Ctrl+C / Ctrl+V 创建软连接");
        Log("SymbM 已启动");
    }

    private void MainForm_Closed(object? sender, EventArgs e)
    {
        try
        {
            _settings.WindowLeft = Left;
            _settings.WindowTop = Top;
            _settings.WindowWidth = Width;
            _settings.WindowHeight = Height;
            _settings.SplitterDistance = mainSplit.SplitterDistance;
            _settings.TreeDistance = _source.Split.SplitterDistance;
            _settings.ShowLog = _showLog;
            _settings.ShowTarget = showTargetItem.Checked;
            _settings.MenuVisible = Controls.Contains(menuMain);
            _settings.Save();
        }
        catch
        {
            // 忽略关闭时的配置写入失败
        }
    }

    private void MainForm_KeyDown(object? sender, KeyboardEventArgs e)
    {
        if (e.Key == KeyboardKey.LeftAlt || e.Key == KeyboardKey.RightAlt || e.Alt)
        {
            // 某些目标一次物理按键会收到多次 KeyDown，用时间窗去重；
            // 不依赖 KeyUp，避免窗口管理器吞掉 Alt 释放事件后无法再次切换。
            long now = Environment.TickCount64;
            if (now - _lastAltToggle > 350)
            {
                _lastAltToggle = now;
                SetMenuVisible(!Controls.Contains(menuMain));
            }
            e.Handled = true;
        }
        else if (e.Key == KeyboardKey.F1)
        {
            ShowHelp();
            e.Handled = true;
        }
        else if (e.Key == KeyboardKey.F3)
        {
            OpenSelectedLocation(_activePane);
            e.Handled = true;
        }
        else if (e.Key == KeyboardKey.F5)
        {
            RefreshPane(_activePane);
            e.Handled = true;
        }
    }

    private void MenuToggleButton_Click(object? sender, MouseEventArgs e) => SetMenuVisible(!Controls.Contains(menuMain));

    private void ShowLogItem_Click(object? sender, EventArgs e) => SetLogVisible(showLogItem.Checked);

    private void ShowTargetItem_Click(object? sender, EventArgs e)
    {
        _settings.ShowTarget = showTargetItem.Checked;
        ApplyTargetColumnVisibility();
    }

    private void ExitItem_Click(object? sender, EventArgs e) => Close();

    private void AboutItem_Click(object? sender, EventArgs e) => ShowHelp();

    private void SourcePathBox_KeyDown(object? sender, KeyboardEventArgs e) => HandlePathBoxKeyDown(_source, e);
    private void TargetPathBox_KeyDown(object? sender, KeyboardEventArgs e) => HandlePathBoxKeyDown(_target, e);
    private void SourcePathBox_GotFocus(object? sender, EventArgs e) => _activePane = _source;
    private void TargetPathBox_GotFocus(object? sender, EventArgs e) => _activePane = _target;

    private void SourceUpButton_Click(object? sender, MouseEventArgs e) => NavigateToPath(_source, ParentOf(_source.PathBox.Text));
    private void TargetUpButton_Click(object? sender, MouseEventArgs e) => NavigateToPath(_target, ParentOf(_target.PathBox.Text));
    private void SourceRefreshButton_Click(object? sender, MouseEventArgs e) => RefreshPane(_source);
    private void TargetRefreshButton_Click(object? sender, MouseEventArgs e) => RefreshPane(_target);

    private void SourceTree_AfterSelect(object? sender, TreeNodeEventArgs e) => OnTreeSelected(_source, e);
    private void TargetTree_AfterSelect(object? sender, TreeNodeEventArgs e) => OnTreeSelected(_target, e);
    private void SourceTree_NodeExpandedChanged(object? sender, TreeNodeEventArgs e) => ExpandNode(e.Node);
    private void TargetTree_NodeExpandedChanged(object? sender, TreeNodeEventArgs e) => ExpandNode(e.Node);
    private void SourceTree_GotFocus(object? sender, EventArgs e) => _activePane = _source;
    private void TargetTree_GotFocus(object? sender, EventArgs e) => _activePane = _target;

    private void SourceGrid_GotFocus(object? sender, EventArgs e) => _activePane = _source;
    private void TargetGrid_GotFocus(object? sender, EventArgs e) => _activePane = _target;

    private void SourceGrid_CellMouseDoubleClick(object? sender, DataGridViewCellMouseEventArgs e) => OnGridDoubleClick(_source, e);
    private void TargetGrid_CellMouseDoubleClick(object? sender, DataGridViewCellMouseEventArgs e) => OnGridDoubleClick(_target, e);
    private void SourceGrid_KeyDown(object? sender, KeyboardEventArgs e) => OnGridKeyDown(_source, e);
    private void TargetGrid_KeyDown(object? sender, KeyboardEventArgs e) => OnGridKeyDown(_target, e);

    private void SourceGrid_PointerPressed(object? sender, PointerEventArgs e)
    {
        if (e.Button == MouseButton.Left)
            _sourceDragOrigin = e.Position;
    }

    private void SourceGrid_PointerMoved(object? sender, PointerEventArgs e)
    {
        if (_sourceDragOrigin is null)
            return;

        float dx = e.Position.X - _sourceDragOrigin.Value.X;
        float dy = e.Position.Y - _sourceDragOrigin.Value.Y;
        if (dx * dx + dy * dy < 36)
            return;

        _sourceDragOrigin = null;
        string[] paths = SelectedEntries(_source).Select(entry => entry.FullPath).ToArray();
        if (paths.Length > 0)
            sourceGrid.DoDragDrop(string.Join("\n", paths), DragDropDataFormat.Text, DragEffect.Copy);
    }

    private void SourceGrid_PointerReleased(object? sender, PointerEventArgs e) => _sourceDragOrigin = null;

    private void TargetGrid_DragEnter(object? sender, EventArgs e) => targetStatusLabel.Text = "松开鼠标以创建软连接";

    private void TargetGrid_DragLeave(object? sender, EventArgs e) => targetStatusLabel.Text = string.Empty;

    private void TargetGrid_DragDrop(object? sender, DragDropEventArgs e)
    {
        targetStatusLabel.Text = string.Empty;
        string[] sources = (e.Data ?? string.Empty)
            .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        CreateLinks(_target, sources);
    }

    #endregion

    private static void HandlePathBoxKeyDown(PaneView pane, KeyboardEventArgs e)
    {
        if (e.Key != KeyboardKey.Enter)
            return;
        NavigateToPath(pane, pane.PathBox.Text);
        e.Handled = true;
    }

    private static void LoadRoots(PaneView pane)
    {
        pane.Tree.Nodes.Clear();
        foreach (var (name, path) in ExplorerService.GetRoots())
        {
            var node = new TreeNode(name) { Tag = path };
            if (ExplorerService.HasSubDirectories(path))
                node.Nodes.Add(new TreeNode("Loading..."));
            pane.Tree.Nodes.Add(node);
        }
    }

    private static void ExpandNode(TreeNode? node)
    {
        if (node is null || node.Nodes.Count != 1 || node.Nodes[0].Text != "Loading...")
            return;
        if (node.Tag is not string path || string.IsNullOrEmpty(path))
            return;

        node.Nodes.Clear();
        foreach (string childPath in ExplorerService.GetDirectories(path))
        {
            var child = new TreeNode(Path.GetFileName(childPath)) { Tag = childPath };
            if (ExplorerService.HasSubDirectories(childPath))
                child.Nodes.Add(new TreeNode("Loading..."));
            node.Nodes.Add(child);
        }
    }

    private static void OnTreeSelected(PaneView pane, TreeNodeEventArgs e)
    {
        if (e.Node?.Tag is string path)
            NavigateToPath(pane, path);
    }

    private static void NavigateToPath(PaneView pane, string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            pane.PathBox.Text = string.Empty;
            pane.Grid.Rows.Clear();
            pane.Status.Text = string.Empty;
            return;
        }

        string fullPath;
        try { fullPath = Path.GetFullPath(path); }
        catch { fullPath = path; }

        if (!Directory.Exists(fullPath))
        {
            pane.Status.Text = $"目录不存在: {fullPath}";
            return;
        }

        pane.PathBox.Text = fullPath;
        PopulateGrid(pane, fullPath);
    }

    private static void PopulateGrid(PaneView pane, string path)
    {
        pane.Grid.Rows.Clear();
        foreach (FileEntry entry in ExplorerService.GetChildren(path))
        {
            var row = new DataGridViewRow { Tag = entry };
            row.Cells.Add(entry.Name + (entry.IsSymbolicLink ? "  [链接]" : ""));
            row.Cells.Add(entry.IsDirectory ? "<目录>" : entry.Size);
            row.Cells.Add(entry.Modified);
            row.Cells.Add(entry.IsSymbolicLink ? entry.LinkTarget ?? string.Empty : string.Empty);
            if (entry.IsSymbolicLink)
            {
                row.Cells[0].Style = new DataGridViewCellStyle
                {
                    ForeColor = Color.FromArgb(25, 105, 190),
                    FontBold = true
                };
            }
            pane.Grid.Rows.Add(row);
        }
        pane.Status.Text = $"共 {pane.Grid.Rows.Count} 项";
    }

    private static void RefreshPane(PaneView pane)
    {
        string path = pane.PathBox.Text;
        if (Directory.Exists(path))
            PopulateGrid(pane, path);
    }

    private static string ParentOf(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return OperatingSystem.IsWindows() ? "C:\\" : "/";

        string trimmed = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (string.IsNullOrEmpty(trimmed))
            return "/";

        try
        {
            return Directory.GetParent(trimmed)?.FullName
                   ?? Path.GetPathRoot(trimmed)
                   ?? (OperatingSystem.IsWindows() ? "C:\\" : "/");
        }
        catch
        {
            return OperatingSystem.IsWindows() ? "C:\\" : "/";
        }
    }

    private static IReadOnlyList<FileEntry> SelectedEntries(PaneView pane)
        => pane.Grid.SelectedRows
            .Where(row => row.Tag is FileEntry)
            .Select(row => (FileEntry)row.Tag!)
            .ToList();

    private void OnGridDoubleClick(PaneView pane, DataGridViewCellMouseEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= pane.Grid.Rows.Count)
            return;
        if (pane.Grid.Rows[e.RowIndex].Tag is not FileEntry entry)
            return;

        if (entry.IsDirectory)
        {
            NavigateToPath(pane, entry.FullPath);
        }
        else if (!ExplorerService.OpenWithDefaultApp(entry.FullPath))
        {
            SetStatus($"无法打开文件（需要系统默认打开方式）: {entry.FullPath}");
        }
    }

    private void OnGridKeyDown(PaneView pane, KeyboardEventArgs e)
    {
        if (e.Key == KeyboardKey.F5)
        {
            RefreshPane(pane);
            e.Handled = true;
        }
        else if (e.Key == KeyboardKey.Delete)
        {
            if (pane == _target)
                DeleteSelected(pane);
            e.Handled = true;
        }
        else if (e.Ctrl && e.Key == KeyboardKey.C)
        {
            CopySelected(pane);
            e.Handled = true;
        }
        else if (e.Ctrl && e.Key == KeyboardKey.V)
        {
            PasteFromClipboard();
            e.Handled = true;
        }
        else if (e.Ctrl && e.Key == KeyboardKey.A)
        {
            pane.Grid.SelectAll();
            e.Handled = true;
        }
    }

    private static void CopySelected(PaneView pane)
    {
        string[] paths = SelectedEntries(pane).Select(entry => entry.FullPath).ToArray();
        if (paths.Length > 0)
            Clipboard.SetText(string.Join("\n", paths));
    }

    private void PasteFromClipboard()
    {
        if (!Clipboard.ContainsText())
        {
            SetStatus("剪贴板中没有路径");
            return;
        }
        string[] sources = (Clipboard.GetText() ?? string.Empty)
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        CreateLinks(_target, sources);
    }

    private void CreateLinks(PaneView pane, IEnumerable<string> sources)
    {
        string targetDirectory = pane.PathBox.Text.Trim();
        if (!Directory.Exists(targetDirectory))
        {
            SetStatus("请先在目标栏选择一个存在的目录");
            return;
        }

        var requests = new List<SymlinkRequest>();
        foreach (string raw in sources)
        {
            string source = raw.Trim();
            if (source.Length == 0)
                continue;
            string name = Path.GetFileName(source.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            if (string.IsNullOrWhiteSpace(name))
                continue;
            string link = Path.Combine(targetDirectory, name);
            if (string.Equals(Path.GetFullPath(source), Path.GetFullPath(link), StringComparison.Ordinal))
                continue;
            requests.Add(new SymlinkRequest(link, source));
        }

        if (requests.Count == 0)
        {
            SetStatus("没有可创建的软连接");
            return;
        }

        SymlinkBatchResult result = SymlinkService.CreateBatch(requests);
        foreach (string error in result.Errors)
            Log($"失败: {error}");

        if (result.Errors.Count > 0)
        {
            MessageBox.Show(
                this,
                $"成功 {result.Created} 个，失败 {result.Errors.Count} 个。详情见日志面板（File > Show Log）。",
                "创建软连接",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        Log($"创建完成：成功 {result.Created} 个，失败 {result.Errors.Count} 个");
        SetStatus($"创建完成：成功 {result.Created} 个，失败 {result.Errors.Count} 个");
        RefreshPane(pane);
    }

    private void DeleteSelected(PaneView pane)
    {
        var links = SelectedEntries(pane).Where(entry => entry.IsSymbolicLink).ToList();
        if (links.Count == 0)
        {
            SetStatus("只能删除软连接，请先选择软连接");
            return;
        }

        if (MessageBox.Show(
                this,
                $"确定删除选中的 {links.Count} 个软连接？\n不会删除源文件。",
                "删除软连接",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        int deleted = links.Count(entry => ExplorerService.DeleteSymbolicLink(entry.FullPath));
        Log($"已删除 {deleted} 个软连接");
        SetStatus($"已删除 {deleted} 个软连接");
        RefreshPane(pane);
    }

    private void OpenSelectedLocation(PaneView pane)
    {
        FileEntry? entry = SelectedEntries(pane).FirstOrDefault();
        if (entry is null)
            return;
        if (!ExplorerService.OpenInFileManager(entry.FullPath))
            SetStatus("无法打开文件管理器");
    }

    private void ShowHelp() => ShowInfo(
        "帮助",
        "SymbM - 软连接管理器\n\n" +
        "拖拽：把左侧文件/目录拖到右侧目录创建软连接\n" +
        "Ctrl+C / Ctrl+V：复制路径并粘贴为软连接\n" +
        "Delete：仅删除选中的软连接（不删除源文件）\n" +
        "双击：打开文件或进入目录\n" +
        "F3：在文件管理器中定位选中项\n" +
        "F5：刷新当前栏\n" +
        "F1：显示帮助\n" +
        "Alt 或工具栏 ≡：显示/隐藏菜单栏\n" +
        "File > Show Log：显示/隐藏日志面板\n" +
        "File > Show Target：显示/隐藏目标列\n\n" +
        "Linux/macOS：ln -s -n <目标> <链接>\n" +
        "Windows：cmd.exe /c mklink [/D] <链接> <目标>\n" +
        "（Windows 需要管理员权限或启用开发者模式）");

    private static void ShowInfo(string title, string message)
        => new InfoForm(title, message).ShowDialog();

    private void SetStatus(string text) => globalStatusLabel.Text = text;
}
