using NotificationUI;
using SymbX.Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace SymbX.WPF
{
    public partial class MainWindow : Window
    {
        private ListView _activeListView;
        private Notifier _notifier;
        private bool _bShown = false;

        public MainWindow()
        {
            InitializeComponent();
            _notifier = new Notifier();

            mnuShowLog.IsChecked = Properties.Settings.Default.ShowLog;
            mnuShowTarget.IsChecked = Properties.Settings.Default.ShowTarget;

            // 根据 ShowTarget 设置目标面板可见性
            colDst.Width = mnuShowTarget.IsChecked ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            colSplitter.Width = mnuShowTarget.IsChecked ? new GridLength(5) : new GridLength(0);

            mnuShowLog.Click += (s, e) => mnuShowLog.IsChecked = !mnuShowLog.IsChecked;
            mnuShowTarget.Click += (s, e) =>
            {
                mnuShowTarget.IsChecked = !mnuShowTarget.IsChecked;
                colDst.Width = mnuShowTarget.IsChecked ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
                colSplitter.Width = mnuShowTarget.IsChecked ? new GridLength(5) : new GridLength(0);
            };
            mnuFileExit.Click += (s, e) => Close();
            mnuHelpAbout.Click += (s, e) => ShowHelp();

            lvwSrc.SelectionChanged += (s, e) => lblSrcSelCount.Text = $"Selected {lvwSrc.SelectedItems.Count} items";
            lvwDst.SelectionChanged += (s, e) => lblDstSelCount.Text = $"Selected {lvwDst.SelectedItems.Count} items";

            AddHandler(TreeViewItem.ExpandedEvent, new RoutedEventHandler(Tvw_Expanded));
        }

        #region Window

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            btnSrcTree.IsChecked = true;
            btnDstTree.IsChecked = true;
            LoadDrives(tvwSrc, lvwSrc, txtSrcPath, lblSrcCount);
            LoadDrives(tvwDst, lvwDst, txtDstPath, lblDstCount);

            var s = Properties.Settings.Default;
            if (s.LastSize.Width > 0 && s.LastSize.Height > 0)
            {
                Left = s.LastLocation.X;
                Top = s.LastLocation.Y;
                Width = s.LastSize.Width;
                Height = s.LastSize.Height;
            }
            if (s.SrcSplitterDistance > 0) gridSrc.ColumnDefinitions[0].Width = new GridLength(s.SrcSplitterDistance);
            if (s.DstSplitterDistance > 0) gridDst.ColumnDefinitions[0].Width = new GridLength(s.DstSplitterDistance);
            _bShown = true;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Properties.Settings.Default.ShowLog = mnuShowLog.IsChecked;
            Properties.Settings.Default.ShowTarget = mnuShowTarget.IsChecked;
            Properties.Settings.Default.Save();
        }

        private void Window_Closed(object sender, EventArgs e) => ExplorerHelper.KillProcessCore();

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            _notifier.WorkingArea = GetBounds();
            if (_bShown)
            {
                var wa = SystemParameters.WorkArea;
                Properties.Settings.Default.LastSize = new System.Drawing.Size(
                    Math.Min((int)Width, (int)wa.Width),
                    Math.Min((int)Height, (int)wa.Height));
                Properties.Settings.Default.Save();
            }
        }

        private void Window_LocationChanged(object sender, EventArgs e)
        {
            _notifier.WorkingArea = GetBounds();
            if (_bShown)
            {
                Properties.Settings.Default.LastLocation = new System.Drawing.Point(
                    Math.Max(0, (int)Left), Math.Max(0, (int)Top));
                Properties.Settings.Default.Save();
            }
        }

        private System.Drawing.Rectangle GetBounds()
            => new System.Drawing.Rectangle((int)Left, (int)Top, (int)Width, (int)Height);

        #endregion

        #region Keyboard

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.SystemKey == Key.LeftAlt || e.SystemKey == Key.RightAlt)
            {
                menuMain.Visibility = menuMain.Visibility == Visibility.Visible
                    ? Visibility.Collapsed : Visibility.Visible;
                e.Handled = true;
            }
            else if (e.Key == Key.F1) ShowHelp();
            else if (e.Key == Key.F5) ReloadActiveTree();
            else if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control && _activeListView != null)
                _activeListView.SelectAll();
            else if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
                PasteFromClipboard();
        }

        private void ReloadActiveTree()
        {
            var (tvw, lvw, txt, lbl) = _activeListView == lvwSrc
                ? (tvwSrc, lvwSrc, txtSrcPath, lblSrcCount)
                : (tvwDst, lvwDst, txtDstPath, lblDstCount);
            LoadFolderFromNode(tvw, lvw, txt, lbl, tvw.SelectedItem as TreeNode, true);
        }

        #endregion

        #region TreeView Events

        private void Tvw_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            var tvw = (TreeView)sender;
            var node = tvw.SelectedItem as TreeNode;
            if (node == null) return;
            var (lvw, txt, lbl) = tvw == tvwSrc
                ? (lvwSrc, txtSrcPath, lblSrcCount)
                : (lvwDst, txtDstPath, lblDstCount);
            LoadFolderFromNode(tvw, lvw, txt, lbl, node, false);
        }

        private void Tvw_Expanded(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is TreeViewItem tvi)
            {
                if (tvi.DataContext is TreeNode node && node.Children.Count == 1 && node.Children[0].Name == "Loading...")
                {
                    node.Children.Clear();
                    AddSubNodes(node);
                }
            }
        }

        #endregion

        #region ListView Events

        private void Lvw_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var lvw = (ListView)sender;
            var (tvw, txt) = lvw == lvwSrc ? (tvwSrc, txtSrcPath) : (tvwDst, txtDstPath);
            var item = lvw.SelectedItem as FileItem;
            if (item == null) return;

            if (item.IsFile)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(item.FullPath) { UseShellExecute = true });
                }
                catch (Exception ex) { _notifier.ShowWarning(ex.Message); }
            }
            else
            {
                NavigateToFolder(tvw, lvw, txt, item.FullPath);
            }
        }

        private void Lvw_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var lvw = (ListView)sender;
            var item = lvw.SelectedItem as FileItem;
            if (item == null) return;

            if (e.Key == Key.F3) { ExplorerSelectItem(); e.Handled = true; }
            else if (e.Key == Key.Delete && lvw == lvwDst) { DeleteSelectedItems(); e.Handled = true; }
            else if (e.Key == Key.C && Keyboard.Modifiers == ModifierKeys.Control)
            { CopySelectedItems(lvw); e.Handled = true; }
            else if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
            { PasteFromClipboard(); e.Handled = true; }
            else if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control)
            { lvw.SelectAll(); e.Handled = true; }
            else if (e.Key == Key.R && Keyboard.Modifiers == ModifierKeys.Control)
            { InvertSelection(lvw); e.Handled = true; }
        }

        private void Lvw_GotFocus(object sender, RoutedEventArgs e) => _activeListView = (ListView)sender;
        private void Lvw_LostFocus(object sender, RoutedEventArgs e) { if (_activeListView == sender) _activeListView = null; }

        #endregion

        #region Drag & Drop

        private void LvwSrc_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                var lvw = (ListView)sender;
                var items = lvw.SelectedItems.Cast<FileItem>()
                    .Where(i => i.IsFile && !i.FullPath.StartsWith("Drive"))
                    .Select(i => i.FullPath).ToList();
                if (items.Count > 0)
                    DragDrop.DoDragDrop(lvw, new DataObject(DataFormats.FileDrop, items.ToArray()), DragDropEffects.Copy);
            }
        }

        private void LvwDst_DragEnter(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) || e.Data.GetDataPresent(typeof(List<string>))
                ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private void LvwDst_Drop(object sender, DragEventArgs e)
        {
            var node = tvwDst.SelectedItem as TreeNode;
            if (node == null) return;
            string path = node.FullPath;
            if (string.IsNullOrEmpty(path)) return;

            var items = new List<SymbXItem>();
            if (e.Data.GetDataPresent(typeof(List<string>)))
            {
                foreach (var f in (List<string>)e.Data.GetData(typeof(List<string>)))
                    items.Add(new SymbXItem { Link = Path.Combine(path, Path.GetFileName(f)), SourcePath = f });
            }
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                foreach (var f in (string[])e.Data.GetData(DataFormats.FileDrop))
                    items.Add(new SymbXItem { Link = Path.Combine(path, Path.GetFileName(f)), SourcePath = f });
            }

            if (items.Count > 0 && ExplorerHelper.TryMakeLinkByCore(items, mnuShowLog.IsChecked))
            {
                LoadFolderFromNode(tvwDst, lvwDst, txtDstPath, lblDstCount, node, true);
                _notifier.ShowSucess("Create symbolic link success");
            }
        }

        #endregion

        #region Path Input

        private void TxtPath_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Return) return;
            var txt = (TextBox)sender;
            var (tvw, lvw, lbl) = txt == txtSrcPath
                ? (tvwSrc, lvwSrc, lblSrcCount)
                : (tvwDst, lvwDst, lblDstCount);

            if (Directory.Exists(txt.Text))
            {
                // 查找对应节点并导航
                NavigateByPath(tvw, lvw, txt, lbl, txt.Text);
            }
            else
            {
                SystemSounds.Beep.Play();
            }
            e.Handled = true;
        }

        private void TxtPath_GotFocus(object sender, RoutedEventArgs e) => ((TextBox)sender).SelectAll();

        #endregion

        #region TreeView Panel Toggle

        private void BtnSrcTree_Changed(object sender, RoutedEventArgs e)
        {
            gridSrc.ColumnDefinitions[0].Width = ((ToggleButton)sender).IsChecked == true ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        }

        private void BtnDstTree_Changed(object sender, RoutedEventArgs e)
        {
            gridDst.ColumnDefinitions[0].Width = ((ToggleButton)sender).IsChecked == true ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        }

        #endregion

        #region Core Logic

        private void LoadDrives(TreeView tvw, ListView lvw, TextBox txt, TextBlock lbl)
        {
            tvw.Items.Clear();

            // 特殊文件夹
            foreach (var (name, path) in ExplorerHelper.GetSpecialFolders())
            {
                var node = new TreeNode 
                { 
                    Name = name, 
                    FullPath = path, 
                    Icon = ExplorerHelper.GetFolderIcon(),
                    HasSubItems = true 
                };
                node.Children.Add(new TreeNode { Name = "Loading..." });
                tvw.Items.Add(node);
            }

            // 磁盘驱动器
            foreach (var (name, path, _) in ExplorerHelper.GetDrives())
            {
                var node = new TreeNode
                {
                    Name = name,
                    FullPath = path,
                    Icon = ExplorerHelper.GetFileIcon(path, false),
                    HasSubItems = true
                };
                node.Children.Add(new TreeNode { Name = "Loading..." });
                tvw.Items.Add(node);
            }

            // 显示根目录列表
            ShowRootLevelFromNode(tvw, lvw, txt, lbl);
        }

        private void AddSubNodes(TreeNode node)
        {
            string path = node.FullPath;
            if (string.IsNullOrEmpty(path)) return;

            foreach (var (name, subPath) in ExplorerHelper.GetSubDirectories(path))
            {
                var sub = new TreeNode
                {
                    Name = name,
                    FullPath = subPath,
                    Icon = ExplorerHelper.GetFolderIcon(),
                    HasSubItems = ExplorerHelper.HasSubDirectories(subPath)
                };
                if (sub.HasSubItems)
                    sub.Children.Add(new TreeNode { Name = "Loading..." });
                node.Children.Add(sub);
            }
        }

        private void LoadFolderFromNode(TreeView tvw, ListView lvw, TextBox txt, TextBlock lbl, TreeNode node, bool reload)
        {
            if (node == null) return;
            string path = node.FullPath;
            if (string.IsNullOrEmpty(path))
            {
                ShowRootLevelFromNode(tvw, lvw, txt, lbl);
                return;
            }

            if (reload) { node.Children.Clear(); AddSubNodes(node); }

            lvw.Items.Clear();
            txt.Text = path;

            // 上级目录
            var nodes = FindParentNode(tvw, node);
            if (nodes != null)
            {
                lvw.Items.Add(new FileItem
                {
                    Name = "..",
                    IsFile = false,
                    FullPath = nodes.FullPath ?? "",
                    Icon = ExplorerHelper.GetFolderIcon()
                });
            }

            // 子文件夹
            foreach (var sub in node.Children.OfType<TreeNode>().Where(n => n.Name != "Loading..."))
            {
                string subPath = sub.FullPath;
                if (string.IsNullOrEmpty(subPath)) continue;

                var item = new FileItem
                {
                    Name = sub.Name,
                    IsFile = false,
                    FullPath = subPath,
                    Icon = sub.Icon
                };

                if (ExplorerHelper.IsSymbolicLink(subPath, out string target))
                {
                    item.IsSymbolicLink = true;
                    item.SymbolicTarget = target;
                }
                try { item.Modified = new DirectoryInfo(subPath).LastWriteTime.ToString("G"); } catch { }
                lvw.Items.Add(item);
            }

            // 文件
            foreach (var file in ExplorerHelper.GetFiles(path))
                lvw.Items.Add(file);

            var count = nodes != null ? lvw.Items.Count - 1 : lvw.Items.Count;
            lbl.Text = $"Total {count} items";
        }

        private TreeNode FindParentNode(TreeView tvw, TreeNode node)
        {
            foreach (TreeNode n in tvw.Items)
            {
                var found = FindParentNodeRecursive(n, node);
                if (found != null) return found;
            }
            return null;
        }

        private TreeNode FindParentNodeRecursive(TreeNode parent, TreeNode target)
        {
            if (parent.Children.Contains(target))
                return parent;
            foreach (TreeNode child in parent.Children)
            {
                var found = FindParentNodeRecursive(child, target);
                if (found != null) return found;
            }
            return null;
        }

        private void ShowRootLevelFromNode(TreeView tvw, ListView lvw, TextBox txt, TextBlock lbl)
        {
            lvw.Items.Clear();
            txt.Text = "";

            foreach (TreeNode node in tvw.Items)
            {
                if (node.Name == "Loading...") continue;
                var item = new FileItem
                {
                    Name = node.Name,
                    IsFile = false,
                    FullPath = node.FullPath,
                    Icon = node.Icon
                };

                if (node.Name.StartsWith("Drive"))
                {
                    item.Icon = ExplorerHelper.GetFileIcon(node.FullPath, false);
                    var di = ExplorerHelper.GetDriveInfo(node.FullPath);
                    if (di != null)
                    {
                        item.Size = ExplorerHelper.ConvertBytes(di.TotalSize);
                        item.Modified = ExplorerHelper.ConvertBytes(di.AvailableFreeSpace);
                    }
                }
                lvw.Items.Add(item);
            }
            lbl.Text = $"Total {lvw.Items.Count} items";
        }

private void NavigateToFolder(TreeView tvw, ListView lvw, TextBox txt, string path)
        {
            var node = FindTreeNode(tvw, path);
            if (node != null)
            {
                var container = FindTreeViewItemContainer(tvw, node);
                if (container != null)
                {
                    container.IsSelected = true;
                    container.BringIntoView();
                }
            }
        }

        private TreeViewItem FindTreeViewItemContainer(ItemsControl parent, object dataContext)
        {
            if (parent.ItemContainerGenerator.ContainerFromItem(dataContext) is TreeViewItem tvi)
                return tvi;
            foreach (var item in parent.Items)
            {
                var container = parent.ItemContainerGenerator.ContainerFromItem(item) as TreeViewItem;
                if (container == null) continue;
                var found = FindTreeViewItemContainer(container, dataContext);
                if (found != null) return found;
            }
            return null;
        }

        private TreeNode FindTreeNode(TreeView tvw, string path)
        {
            foreach (TreeNode node in tvw.Items)
            {
                if (string.Equals(node.FullPath, path, StringComparison.OrdinalIgnoreCase)) return node;
                var found = FindTreeNodeRecursive(node, path);
                if (found != null) return found;
            }
            return null;
        }

        private TreeNode FindTreeNodeRecursive(TreeNode parent, string path)
        {
            foreach (var child in parent.Children)
            {
                if (string.Equals(child.FullPath, path, StringComparison.OrdinalIgnoreCase)) return child;
                var found = FindTreeNodeRecursive(child, path);
                if (found != null) return found;
            }
            return null;
        }

        private void NavigateByPath(TreeView tvw, ListView lvw, TextBox txt, TextBlock lbl, string path)
        {
            var parts = path.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            TreeNode match = null;

            foreach (TreeNode node in tvw.Items)
            {
                string np = node.FullPath;
                if (!string.IsNullOrEmpty(np) && np.StartsWith(parts[0], StringComparison.OrdinalIgnoreCase))
                {
                    match = node;
                    break;
                }
            }

            if (match != null)
            {
                AddSubNodes(match);
                for (int i = 1; i < parts.Length; i++)
                {
                    var child = FindChildByName(match, parts[i]);
                    if (child == null) break;
                    AddSubNodes(child);
                    match = child;
                }
                var container = FindTreeViewItemContainer(tvw, match);
                if (container != null)
                {
                    container.IsSelected = true;
                    container.BringIntoView();
                }
            }
            else
            {
                SystemSounds.Beep.Play();
            }
        }

        private TreeNode FindChildByName(TreeNode parent, string name)
        {
            foreach (TreeNode child in parent.Children)
                if (child.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return child;
            return null;
        }

        #endregion

        #region Actions

        private void CopySelectedItems(ListView lvw)
        {
            var sb = new StringBuilder();
            foreach (FileItem item in lvw.SelectedItems)
                sb.AppendLine(item.FullPath);
            Clipboard.SetText(sb.ToString());
        }

        private void PasteFromClipboard()
        {
            var node = tvwDst.SelectedItem as TreeNode;
            if (node == null) return;
            string path = node.FullPath;
            if (string.IsNullOrEmpty(path)) return;

            var items = new List<SymbXItem>();

            if (Clipboard.ContainsText())
            {
                foreach (var line in Clipboard.GetText().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (File.Exists(line) || Directory.Exists(line))
                        items.Add(new SymbXItem { Link = Path.Combine(path, Path.GetFileName(line)), SourcePath = line });
                }
            }
            else if (Clipboard.ContainsFileDropList())
            {
                foreach (string f in Clipboard.GetFileDropList())
                {
                    if (File.Exists(f) || Directory.Exists(f))
                        items.Add(new SymbXItem { Link = Path.Combine(path, Path.GetFileName(f)), SourcePath = f });
                }
            }

            if (items.Count > 0 && ExplorerHelper.TryMakeLinkByCore(items, mnuShowLog.IsChecked))
            {
                LoadFolderFromNode(tvwDst, lvwDst, txtDstPath, lblDstCount, node, true);
                _notifier.ShowSucess("Create symbolic link success");
            }
        }

        private void DeleteSelectedItems()
        {
            var items = lvwDst.SelectedItems.Cast<FileItem>().ToList();
            if (items.Count == 0) return;

            bool allSym = items.All(i => { ExplorerHelper.IsSymbolicLink(i.FullPath, out _); return true; });
            if (!allSym) { SystemSounds.Beep.Play(); return; }

            var msg = items.Count > 1
                ? $"Delete {items.Count} selected items?"
                : $"Delete '{items[0].Name}'?";

            if (MessageBox.Show(msg, Title, MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                foreach (var item in items)
                {
                    if (ExplorerHelper.MoveToRecycle(item.FullPath))
                        lvwDst.Items.Remove(item);
                }
            }
        }

        private void ExplorerSelectItem()
        {
            var item = lvwDst.SelectedItem as FileItem;
            if (item == null) return;
            if (File.Exists(item.FullPath) || Directory.Exists(item.FullPath))
            {
                if (ExplorerHelper.IsSymbolicLink(item.FullPath, out string target) &&
                    (File.Exists(target) || Directory.Exists(target)))
                    Process.Start("explorer.exe", $"/select, {target}");
                else
                    Process.Start("explorer.exe", $"/select, {item.FullPath}");
            }
        }

        private void InvertSelection(ListView lvw)
        {
            foreach (FileItem item in lvw.Items)
                if (item.Name != "..") item.IsSelected = !item.IsSelected;
        }

        private void ShowHelp()
        {
            MessageBox.Show(@"Just drag the target file or folder and drop it to where you like to create a symbolic link.

Shortcut keys:
=============
F1     to show this help,
F3     to open in Explorer,
F5     to refresh,
Del    to delete,
Ctrl+C to copy,
Ctrl+V to paste as symbolic link,
Ctrl+A to select all,
Ctrl+R to select inverse.",
                $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name} v{System.Reflection.Assembly.GetExecutingAssembly().GetName().Version}",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #endregion
    }
}
