using NotificationUI;
using SymbX.Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Windows.Forms;

namespace SymbX
{
    public partial class frmMain : Form
    {
        private const int SPRING_BORDER = 48;
        private int SpringBorder => ExplorerHelper.ScaleForDpi(SPRING_BORDER, this);
        private ListView _activeListView;
        private Notifier _notifier;
        private ContextMenuStrip _cmsLeft;
        private ContextMenuStrip _cmsRightTree;
        private ContextMenuStrip _cmsRightList;
        private ToolStripMenuItem _mnuLeftOpen;
        private ToolStripMenuItem _mnuLeftCopy;
        private ToolStripMenuItem _mnuRightTreeOpen;
        private ToolStripMenuItem _mnuRightTreeCopy;
        private ToolStripMenuItem _mnuRightTreePaste;
        private ToolStripMenuItem _mnuRightListOpen;
        private ToolStripMenuItem _mnuRightListCopy;
        private ToolStripMenuItem _mnuRightListPaste;
        private ToolStripMenuItem _mnuRightListDelete;
        private ToolStripMenuItem _mnuRightListRename;

        public frmMain()
        {
            InitializeComponent();
            _notifier = new Notifier();
            this.Text = Application.ProductName;
            this.Icon = Properties.Resources.form;
            this.KeyPreview = true;

            // 设计器里 Dock = Fill 会显示错乱
            tscSrc.Dock = DockStyle.Fill;
            tscDst.Dock = DockStyle.Fill;

            #region 主面板
            spcMain.SplitterDistance = spcMain.Width / 2;
            spcMain.Panel1MinSize = spcMain.Width / 3;
            spcMain.Panel2MinSize = spcMain.Width / 3;
            spcMain.SplitterMoved += (s, e) =>
            {
                //Debug.Print("【spcMain.SplitterMoved】");
                spcMain.SuspendLayout();
                updatePathTextWidths();
                ExplorerHelper.ResizeListViewColumns(lvwSrc);
                ExplorerHelper.ResizeListViewColumns(lvwDst);
                spcMain.ResumeLayout();
            };
            
            spcMain.Resize += (s, e) =>
            {
                //Debug.Print("【spcMain.Resize】");
                spcMain.SuspendLayout();
                ExplorerHelper.ResizeListViewColumns(lvwSrc);
                ExplorerHelper.ResizeListViewColumns(lvwDst);
                spcMain.ResumeLayout();
            };
            // 是否折叠目标列表界面
            spcMain.Panel1Collapsed = !Properties.Settings.Default.ShowTarget;
            #endregion

            #region 左面板
            spcSrc.SplitterDistance = spcSrc.Width / 3;
            spcSrc.FixedPanel = FixedPanel.Panel1;
            spcSrc.Panel1MinSize = 100;
            spcSrc.Panel2MinSize = 100;
            spcSrc.SplitterMoved += (s, e) =>
            {
                ExplorerHelper.ResizeListViewColumns(lvwSrc);
                Properties.Settings.Default.SrcSplitterDistance = spcSrc.SplitterDistance;
                Properties.Settings.Default.Save();
            };
            btnSrc.Image = Properties.Resources.treeview.ToBitmap();
            btnSrc.CheckedChanged += (s, e) =>
            {
                spcSrc.Panel1Collapsed = !btnSrc.Checked;
                ExplorerHelper.ResizeListViewColumns(lvwSrc);
            };

            txtSrcPath.KeyPress += txtDirKeyPressEventHandler;
            txtSrcPath.GotFocus += txtDirGotFocusEventHandler;
            tsSrc.Resize += (s, e) => updatePathTextWidths();

            //tvwSrc.HideSelection = false;
            tvwSrc.BackColor = SystemColors.ControlLight;
            tvwSrc.AfterSelect += tvwAfterSelectEventHandler;
            tvwSrc.BeforeExpand += tvwBeforeExpandEventHandler;

            //lvwSrc.FullRowSelect = true;
            lvwSrc.MultiSelect = true;
            lvwSrc.View = View.Details;
            lvwSrc.BackColor = SystemColors.ControlLight;
            lvwSrc.DoubleClick += lvwDoubleClickEventHandler;
            lvwSrc.ItemDrag += lvwSrcItemDragEventHandler;
            lvwSrc.SelectedIndexChanged += lvwSelectedIndexChangedEventHandler;
            lvwSrc.KeyDown += lvwSrcKeyDownEventHandler;
            lvwSrc.GotFocus += (s, e) => _activeListView = lvwSrc;
            lvwSrc.LostFocus += (s, e) => { if (_activeListView == lvwSrc) _activeListView = null; };
            //lvwSrc.LabelEdit = true;
            //lvwSrc.AfterLabelEdit += lvwAfterLabelEditEventHandler;
            #endregion

            #region 右面板
            spcDst.SplitterDistance = spcSrc.Width / 3;
            spcDst.FixedPanel = FixedPanel.Panel1;
            spcDst.Panel1MinSize = 100;
            spcDst.Panel2MinSize = 100;
            spcDst.SplitterMoved += (s, e) =>
            {
                ExplorerHelper.ResizeListViewColumns(lvwDst);
                Properties.Settings.Default.DstSplitterDistance = spcDst.SplitterDistance;
                Properties.Settings.Default.Save();
            };
            btnDst.Image = Properties.Resources.treeview.ToBitmap();
            btnDst.CheckedChanged += (s, e) =>
            {
                spcDst.Panel1Collapsed = !btnDst.Checked;
                ExplorerHelper.ResizeListViewColumns(lvwDst);
            };

            txtDstPath.KeyPress += txtDirKeyPressEventHandler;
            txtDstPath.GotFocus += txtDirGotFocusEventHandler;
            tsDst.Resize += (s, e) => updatePathTextWidths();

            //tvwDst.HideSelection = false;
            tvwDst.AfterSelect += tvwAfterSelectEventHandler;
            //tvwDst.NodeMouseDoubleClick += tvwNodeMouseDoubleClickEventHnadler;
            tvwDst.BeforeExpand += tvwBeforeExpandEventHandler;

            //lvwDst.AllowDrop = false;
            lvwDst.AllowDrop = true;
            //lvwDst.FullRowSelect = true;
            lvwDst.MultiSelect = true;
            lvwDst.View = View.Details;
            lvwDst.DoubleClick += lvwDoubleClickEventHandler;
            lvwDst.DragEnter += lvwDstDragEnterEventHandler;
            //lvwDst.DragOver += lvwDestDragOverEventHandler;
            lvwDst.DragDrop += lvwDstDragDropEventHandler;
            lvwDst.KeyDown += lvwDstKeyDownEventHandler;
            //lvwDst.ItemSelectionChanged += (s, e) => 
            //{
            //    var lvw = (ListView)s;
            //    var item = e.Item;
            //    //lblDstPath.Text = item.ToolTipText;
            //};
            lvwDst.SelectedIndexChanged += lvwSelectedIndexChangedEventHandler;
            lvwDst.GotFocus += (s, e) => _activeListView = lvwDst;
            lvwDst.LostFocus += (s, e) => { if (_activeListView == lvwDst) _activeListView = null; };
            lvwDst.LabelEdit = true;
            lvwDst.BeforeLabelEdit += lvwDstBeforeLabelEditEventHandler;
            lvwDst.AfterLabelEdit += lvwDstAfterLabelEditEventHandler;
            #endregion

            #region 主菜单
            mnuShowLog.Checked = Properties.Settings.Default.ShowLog;
            mnuShowLog.Click += (s, e) =>
            {
                mnuShowLog.Checked = !mnuShowLog.Checked;
            };
            mnuShowTarget.Checked = Properties.Settings.Default.ShowTarget;
            mnuShowTarget.Click += (s, e) =>
            {
                mnuShowTarget.Checked = !mnuShowTarget.Checked;
                spcMain.Panel1Collapsed = !mnuShowTarget.Checked;
                updatePathTextWidths();
                tsDst.Update();
            };
            mnuFileExit.Click += (s, e) => this.Close();
            mnuHelpAbout.Click += (s, e) => showHelp();
            mnuLanguageEnglish.Click += (s, e) => changeLanguage(I18n.English);
            mnuLanguageChinese.Click += (s, e) => changeLanguage(I18n.ChineseSimplified);
            msMain.Visible = false;
            #endregion

            initializeContextMenus();
            applyLanguage();
        }

        private void initializeContextMenus()
        {
            _cmsLeft = new ContextMenuStrip();
            _mnuLeftOpen = new ToolStripMenuItem(I18n.Get("ContextExplorer"));
            //mnuLeftOpen.ShortcutKeys = Keys.Control | Keys.E;
            _mnuLeftCopy = new ToolStripMenuItem(I18n.Get("ContextCopy"));
            _mnuLeftCopy.ShortcutKeys = Keys.Control | Keys.C;
            _mnuLeftOpen.Click += (s, e) => openCurrentSelection(tvwSrc, lvwSrc);
            _mnuLeftCopy.Click += (s, e) => copyCurrentSelection(tvwSrc, lvwSrc);
            _cmsLeft.Items.AddRange(new ToolStripItem[] 
            { 
                _mnuLeftOpen,
                new ToolStripSeparator(),
                _mnuLeftCopy
            });
            _cmsLeft.Opening += (s, e) =>
            {
                var canOperate = hasSelectionOrNode(tvwSrc, lvwSrc);
                _mnuLeftOpen.Enabled = canOperate;
                _mnuLeftCopy.Enabled = canOperate;
            };

            _cmsRightTree = new ContextMenuStrip();
            _mnuRightTreeOpen = new ToolStripMenuItem(I18n.Get("ContextExplorer"));
            //mnuRightTreeOpen.ShortcutKeys = Keys.Control | Keys.E;
            _mnuRightTreeCopy = new ToolStripMenuItem(I18n.Get("ContextCopy"));
            _mnuRightTreeCopy.ShortcutKeys = Keys.Control | Keys.C;
            _mnuRightTreePaste = new ToolStripMenuItem(I18n.Get("ContextPaste"));
            _mnuRightTreePaste.ShortcutKeys = Keys.Control | Keys.V;
            _mnuRightTreeOpen.Click += (s, e) => openCurrentSelection(tvwDst, lvwDst);
            _mnuRightTreeCopy.Click += (s, e) => copyCurrentSelection(tvwDst, lvwDst);
            _mnuRightTreePaste.Click += (s, e) => pasteFromClipboard();
            _cmsRightTree.Items.AddRange(new ToolStripItem[] 
            { 
                _mnuRightTreeOpen,
                new ToolStripSeparator(),
                _mnuRightTreeCopy,
                _mnuRightTreePaste
            });
            _cmsRightTree.Opening += (s, e) =>
            {
                var canOperate = hasSelectionOrNode(tvwDst, lvwDst);
                _mnuRightTreeOpen.Enabled = canOperate;
                _mnuRightTreeCopy.Enabled = canOperate;
                _mnuRightTreePaste.Enabled = canPasteToCurrentNode();
            };

            _cmsRightList = new ContextMenuStrip();
            _mnuRightListOpen = new ToolStripMenuItem(I18n.Get("ContextExplorer"));
            //mnuRightListOpen.ShortcutKeys = Keys.Control | Keys.E;
            _mnuRightListCopy = new ToolStripMenuItem(I18n.Get("ContextCopy"));
            _mnuRightListCopy.ShortcutKeys = Keys.Control | Keys.C;
            _mnuRightListPaste = new ToolStripMenuItem(I18n.Get("ContextPaste"));
            _mnuRightListPaste.ShortcutKeys = Keys.Control | Keys.V;
            _mnuRightListDelete = new ToolStripMenuItem(I18n.Get("ContextDelete"));
            //mnuRightListDelete.ShortcutKeys = Keys.Delete;
            _mnuRightListRename = new ToolStripMenuItem(I18n.Get("ContextRename"));
            _mnuRightListRename.ShortcutKeys = Keys.F2;
            _mnuRightListOpen.Click += (s, e) => openCurrentSelection(tvwDst, lvwDst);
            _mnuRightListCopy.Click += (s, e) => copyCurrentSelection(tvwDst, lvwDst);
            _mnuRightListPaste.Click += (s, e) => pasteFromClipboard();
            _mnuRightListDelete.Click += (s, e) => deleteSelectItems();
            _mnuRightListRename.Click += (s, e) =>
            {
                if (lvwDst.SelectedItems.Count > 0)
                    lvwDst.SelectedItems[0].BeginEdit();
                else
                    SystemSounds.Beep.Play();
            };
            _cmsRightList.Items.AddRange(new ToolStripItem[]
            {
                _mnuRightListOpen,
                new ToolStripSeparator(),
                _mnuRightListCopy,
                _mnuRightListPaste,
                _mnuRightListDelete,
                new ToolStripSeparator(),
                _mnuRightListRename
            });
            _cmsRightList.Opening += (s, e) =>
            {
                var hasAnySelection = hasSelectionOrNode(tvwDst, lvwDst);
                var hasListSelection = lvwDst.SelectedItems.Count > 0;
                var allSymbolicLink = hasListSelection && areAllSelectedItemsSymbolicLink();
                _mnuRightListOpen.Enabled = hasAnySelection;
                _mnuRightListCopy.Enabled = hasAnySelection;
                _mnuRightListPaste.Enabled = canPasteToCurrentNode();
                _mnuRightListDelete.Enabled = allSymbolicLink;
                _mnuRightListRename.Enabled = hasListSelection && allSymbolicLink;
            };

            tvwSrc.ContextMenuStrip = _cmsLeft;
            lvwSrc.ContextMenuStrip = _cmsLeft;
            tvwDst.ContextMenuStrip = _cmsRightTree;
            lvwDst.ContextMenuStrip = _cmsRightList;
        }

        #region EVENTHANDLER

        private void lvwDstBeforeLabelEditEventHandler(object sender, LabelEditEventArgs e)
        {
            var lvw = (ListView)sender;
            var selectItem = lvw.Items[e.Item];
            var path = selectItem.Tag.ToString();
            if (ExplorerHelper.IsSymbolicLink(path, out _))
                e.CancelEdit = false;
            else
            {
                e.CancelEdit = true;
                SystemSounds.Beep.Play();
            }
        }

        private void lvwDstAfterLabelEditEventHandler(object sender, LabelEditEventArgs e)
        {
            e.CancelEdit = true; // 默认取消编辑
            // 验证编辑结果
            if (string.IsNullOrEmpty(e.Label))
                return;

            var lvw = (ListView)sender;
            var selectItem = lvw.Items[e.Item];
            var path = selectItem.Tag.ToString();
            //if (ExplorerHelper.IsSymbolicLink(path, out _))
            //{
            // 仅限符号链接可以改名
            if (ExplorerHelper.IsInvalidFileName(e.Label))
            {
                // 文件名包含非法字符
                MessageBox.Show(I18n.Get("InvalidFileName"), this.Text,
                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                // 保存修改
                try
                {
                    var newPath = Path.Combine(Path.GetDirectoryName(path), e.Label);
                    ExplorerHelper.MoveSymbolicLink(path, newPath);
                    Debug.Print($"Item {e.Item} text changed to: {e.Label}");
                    selectItem.Tag = newPath;
                    if (selectItem.Name.StartsWith("Folder"))
                    {
                        // 同步更新目录树中对应的节点
                        var node = tvwDst.Nodes.Find(selectItem.Name, true).FirstOrDefault();
                        if (node != null)
                        {
                            node.Text = e.Label;
                            node.Tag = newPath;
                        }
                    }
                    e.CancelEdit = false; // 确认修改

                    //new frmToast(this, "Rename symbolic link file success", 3000);
                    _notifier.ShowSucess(I18n.Get("RenameSuccess"));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(I18n.Format("ExceptionFormat", ex.Message), this.Text,
                                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            //}
            //else
            //{
            //    MessageBox.Show("Support rename a symbolic link file only", this.Text,
            //                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //}
        }


        private void txtDirGotFocusEventHandler(object sender, EventArgs e)
        {
            var txt = (ToolStripTextBox)sender;
            txt.SelectionStart = 0;
            txt.SelectionLength = txt.TextLength;
        }

        private void txtDirKeyPressEventHandler(object sender, KeyPressEventArgs e)
        {
            var txt = (ToolStripTextBox)sender;
            if (e.KeyChar == '\r')
            {
                var tvw = txt.Name.Contains("Src") ? tvwSrc : tvwDst;
                var lvw = txt.Name.Contains("Src") ? lvwSrc : lvwDst;
                //var lblCount = txt.Name.Contains("Src") ? lblSrcCount : lblDstCount;
                //var lblSelCount = txt.Name.Contains("Src") ? lblSrcSelCount : lblDstSelCount;
                ExplorerHelper.AddFolder(txt.Text, tvw, lvw);
                lvwItemCountUpdate(lvw);
                if (tvw == tvwDst)
                    lvw.AllowDrop = tvw.SelectedNode != null 
                                    && tvw.SelectedNode.Parent != null;
                e.Handled = true;
            }
        }

        private void lvwSrcKeyDownEventHandler(object sender, KeyEventArgs e)
        {
            var lvw = (ListView)sender;
            if (e.Control && e.KeyCode == Keys.C)
            {
                copySelectedItems(lvw);
            }
        }

        private void lvwSrcItemDragEventHandler(object sender, ItemDragEventArgs e)
        {
            var lvw = (ListView)sender;

            // 支持多选拖拽
            if (lvw.SelectedItems[0].Name.StartsWith("Drive"))
            {
                SystemSounds.Beep.Play();
                Debug.Print("磁盘不支持创建软连接");
            }
            else
                lvw.DoDragDrop(lvw.SelectedItems, DragDropEffects.Copy);
        }

        private void lvwDstKeyDownEventHandler(object sender, KeyEventArgs e)
        {
            if (lvwDst.SelectedItems.Count > 0)
            {
                if (e.KeyCode == Keys.F2)
                    lvwDst.SelectedItems[0].BeginEdit();
                else if (e.KeyCode == Keys.F3)
                    explorerSelectItem();
                else if (e.KeyCode == Keys.F5)
                    loadTreeNodes(tvwDst.SelectedNode, true);
                else if (e.KeyCode == Keys.Enter)
                    lvwDoubleClickEventHandler(sender, e);
                else if (e.KeyCode == Keys.Delete)
                    deleteSelectItems();
                else if (e.Control)
                {
                    if (e.KeyCode == Keys.C)
                        copySelectedItems(lvwDst); // 复制
                    // 无选中项时，不会触发 KeyDown 事件，
                    // 所以以下按键要在 OnKeyDown 中也处理一下
                    else if (e.KeyCode == Keys.V)
                        pasteFromClipboard(); // 粘贴
                    else if (e.KeyCode == Keys.A)
                        foreach (ListViewItem item in lvwDst.Items)
                            item.Selected = !"..".Equals(item.Text);
                    else if (e.KeyCode == Keys.R)
                        foreach (ListViewItem item in lvwDst.Items)
                            item.Selected = !"..".Equals(item.Text) && !item.Selected;
                }
            }
        }

        private void lvwDstDragDropEventHandler(object sender, DragEventArgs e)
        {
            var lvw = (ListView)sender;
            var tvw = tvwDst;

            if (null == tvw.SelectedNode
               || null == tvw.SelectedNode.Parent)
            {
                Debug.Print("无法在当前位置拖放创建软连接");
                return;
            }

            bool needReload = false;
            var items = new List<SymbXItem>();
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection)))
            {
                // 拖入的是内部的 ListViewItem，支持多选拖放
                var draggedItems = (ListView.SelectedListViewItemCollection)e.Data.GetData(typeof(ListView.SelectedListViewItemCollection));
                foreach (ListViewItem draggedItem in draggedItems)
                {
                    //var link = Path.Combine(txtDstPath.Text, Path.GetFileName(draggedItem.Tag.ToString()));
                    var currPath = tvw.SelectedNode.Tag.ToString();
                    var link = Path.Combine(currPath, Path.GetFileName(draggedItem.Tag.ToString()));
                    var target = draggedItem.Tag.ToString();
                    //if (ExplorerHelper.TryMakeLinkByCore(link, target, mnuShowLog.Checked))
                    //    needReload = true;
                    items.Add(new SymbXItem() { Link = link, SourcePath = target });
                }
            }
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // 直接从资源管理器拖入文件
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                {
                    // 在这里可以处理拖放的文件
                    foreach (string file in files)
                    {
                        var currPath = tvw.SelectedNode.Tag.ToString();
                        var link = Path.Combine(currPath, Path.GetFileName(file));
                        var target = file;
                        //if (ExplorerHelper.TryMakeLinkByCore(link, target, mnuShowLog.Checked))
                        //    needReload = true;
                        items.Add(new SymbXItem() { Link = link, SourcePath = target });
                    }
                }
            }

            needReload = items.Count > 0 && 
                ExplorerHelper.TryMakeLinkByCore(items, mnuShowLog.Checked);
            if (needReload)
            {
                //ExplorerHelper.AddSubForlders(tvw.SelectedNode, true);
                //ExplorerHelper.ReloadListView(tvw.SelectedNode, lvw);
                //lblDstCount.Text = $"Total {lvw.Items.Count - 1} items";
                //lblDstSelCount.Text = "";
                loadTreeNodes(tvw.SelectedNode, true);
                //new frmToast(this, "Create symbolic link file success", 3000);
                _notifier.ShowSucess(I18n.Get("CreateLinkSuccess"));
            }
        }

        //private void lvwDestDragOverEventHandler(object sender, DragEventArgs e)
        //{
        //    if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection))
        //        || e.Data.GetDataPresent(DataFormats.FileDrop))
        //        e.Effect = DragDropEffects.Copy; // 在拖拽过程中持续显示移动效果
        //}

        private void lvwDstDragEnterEventHandler(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection))
                || e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy; // 设置拖拽效果为移动
            else
                e.Effect = DragDropEffects.None; // 不允许拖放
        }

        private void lvwSelectedIndexChangedEventHandler(object sender, EventArgs e)
        {
            var lvw = (ListView)sender;
            var lbl = lvw.Name.Contains("Src") ? lblSrcSelCount : lblDstSelCount;
            lbl.Text = I18n.Format("StatusSelectedItems", lvw.SelectedItems.Count);
        }

        private void lvwDoubleClickEventHandler(object sender, EventArgs e)
        {
            var lvw = (ListView)sender;
            var tvw = lvw.Name.Contains("Src") ? tvwSrc: tvwDst;
            var txt = lvw.Name.Contains("Src") ? txtSrcPath : txtDstPath;
            //var lblCount = lvw.Name.Contains("Src") ? lblSrcCount : lblDstCount;
            //var lblSelCount = lvw.Name.Contains("Src") ? lblSrcSelCount : lblDstSelCount;
            var selectItem = lvw.SelectedItems[0];
            if (null != selectItem)
                if (selectItem.Name.StartsWith("File"))
                {
                    try
                    {
                        var process = new Process();
                        process.StartInfo.FileName = selectItem.Tag.ToString();
                        process.StartInfo.UseShellExecute = true;
                        process.Start();
                    }
                    catch (Exception ex)
                    {
                        _notifier.ShowWarning(ex.Message);
                    }
                }
                else
                {
                    var node = tvw.Nodes.Find(selectItem.Name, true).First();
                    if (node != null)
                    {
                        tvw.SelectedNode = node;
                        ExplorerHelper.AddSubFolders(node);
                        ExplorerHelper.ReloadFolderFiles(node, lvw);
                        lvwItemCountUpdate(lvw);
                        if (tvw == tvwDst)
                            lvw.AllowDrop = node.Parent != null;
                        txt.Text = node.Tag.ToString();
                    }
                }
            else
                SystemSounds.Beep.Play();
        }

        private void tvwAfterSelectEventHandler(object sender, TreeViewEventArgs e)
        {
            loadTreeNodes(e.Node, !e.Node.IsExpanded);
        }

        private void tvwNodeMouseDoubleClickEventHnadler(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // 这里不能用 e.Node， 因为测试发现 e.Node 为双击结束后鼠标停留位置的节点
                var currNode = e.Node.TreeView.SelectedNode;
                Debug.Print(currNode.FullPath);
                loadTreeNodes(currNode, !currNode.IsExpanded);
            }
        }

        private void tvwBeforeExpandEventHandler(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && 
                e.Node.Nodes[0].Text == I18n.Get("NodeLoading"))
            {
                e.Node.Nodes.Clear();
                ExplorerHelper.AddSubFolders(e.Node);
            }
        }
        #endregion

        private void lvwItemCountUpdate(ListView lvw)
        {
            updateItemCountText(lvw);
            var lblSel = lvw.Name.Contains("Src") ? lblSrcSelCount : lblDstSelCount;
            lblSel.Text = "";
            //lblDstPath.Text = "";
        }

        private void updateItemCountText(ListView lvw)
        {
            var lbl = lvw.Name.Contains("Src") ? lblSrcCount : lblDstCount;
            int count = 0;
            if (lvw.Items.Count > 0)
                count = lvw.Items[0].Text == ".." ? lvw.Items.Count - 1 : lvw.Items.Count;
            lbl.Text = I18n.Format("StatusTotalItems", count);
        }

        private void updateSelectedCountText(ListView lvw)
        {
            var lblSel = lvw.Name.Contains("Src") ? lblSrcSelCount : lblDstSelCount;
            lblSel.Text = lvw.SelectedItems.Count > 0
                ? I18n.Format("StatusSelectedItems", lvw.SelectedItems.Count)
                : "";
        }

        private void changeLanguage(string language)
        {
            I18n.SetLanguage(language);
            Properties.Settings.Default.Language = I18n.CurrentLanguage;
            Properties.Settings.Default.Save();
            applyLanguage();
        }

        private void applyLanguage()
        {
            mnuFile.Text = I18n.Get("MenuFile");
            mnuShowLog.Text = I18n.Get("MenuShowLog");
            mnuShowTarget.Text = I18n.Get("MenuShowTarget");
            mnuFileExit.Text = I18n.Get("MenuExit");
            mnuLanguage.Text = I18n.Get("MenuLanguage");
            mnuLanguageEnglish.Text = I18n.Get("MenuLanguageEnglish");
            mnuLanguageChinese.Text = I18n.Get("MenuLanguageChinese");
            mnuHelp.Text = I18n.Get("MenuHelp");
            mnuHelpAbout.Text = I18n.Get("MenuHelpAbout");

            var isChinese = I18n.CurrentLanguage == I18n.ChineseSimplified;
            mnuLanguageEnglish.Checked = !isChinese;
            mnuLanguageChinese.Checked = isChinese;

            btnSrc.Text = I18n.Get("ToolTreeview");
            btnDst.Text = I18n.Get("ToolTreeview");
            lblSrcPath.Text = I18n.Get("ToolTarget");
            lblDstPath.Text = I18n.Get("ToolLocation");

            _mnuLeftOpen.Text = I18n.Get("ContextExplorer");
            _mnuLeftCopy.Text = I18n.Get("ContextCopy");
            _mnuRightTreeOpen.Text = I18n.Get("ContextExplorer");
            _mnuRightTreeCopy.Text = I18n.Get("ContextCopy");
            _mnuRightTreePaste.Text = I18n.Get("ContextPaste");
            _mnuRightListOpen.Text = I18n.Get("ContextExplorer");
            _mnuRightListCopy.Text = I18n.Get("ContextCopy");
            _mnuRightListPaste.Text = I18n.Get("ContextPaste");
            _mnuRightListDelete.Text = I18n.Get("ContextDelete");
            _mnuRightListRename.Text = I18n.Get("ContextRename");

            colSrcName.Text = I18n.Get("ColumnName");
            colSrcSize.Text = I18n.Get("ColumnSize");
            colDstName.Text = I18n.Get("ColumnName");
            colDstSize.Text = I18n.Get("ColumnSize");
            colSrcMemo.Text = I18n.Get(string.IsNullOrEmpty(lvwSrc.Tag as string) ? "ColumnAvailable" : "ColumnModified");
            colDtsMemo.Text = I18n.Get(string.IsNullOrEmpty(lvwDst.Tag as string) ? "ColumnAvailable" : "ColumnModified");

            applyTreeText(tvwSrc);
            applyTreeText(tvwDst);

            updateItemCountText(lvwSrc);
            updateItemCountText(lvwDst);
            updateSelectedCountText(lvwSrc);
            updateSelectedCountText(lvwDst);

            updatePathTextWidths();
            ExplorerHelper.ResizeListViewColumns(lvwSrc);
            ExplorerHelper.ResizeListViewColumns(lvwDst);
        }

        private void applyTreeText(TreeView tvw)
        {
            if (tvw.Nodes.Count == 0)
                return;

            var root = tvw.Nodes[0];
            root.Text = I18n.Get("NodeThisPC");
            foreach (TreeNode node in root.Nodes)
            {
                if (!node.Name.StartsWith("Drive"))
                    continue;
                var path = node.Tag as string;
                if (string.IsNullOrEmpty(path))
                    continue;
                try
                {
                    var driveInfo = new DriveInfo(path);
                    if (string.IsNullOrWhiteSpace(driveInfo.VolumeLabel))
                        node.Text = $"{I18n.Get("NodeLocalDrive")}({path.Substring(0, 2)})";
                }
                catch (Exception)
                {
                    // 驱动器可能已被移除
                }
            }
        }

        private void updatePathTextWidths()
        {
            updatePathTextWidth(txtSrcPath, tsSrc, btnSrc, lblSrcPath);
            updatePathTextWidth(txtDstPath, tsDst, btnDst, lblDstPath);
        }

        private void updatePathTextWidth(ToolStripTextBox txt, ToolStrip ts, ToolStripItem btn, ToolStripItem lbl)
        {
            if (ts.Width <= 0)
                return;
            var width = ts.Width - btn.Width - lbl.Width - SpringBorder;
            if (width < 0)
                width = 0;
            if (txt.Width != width)
                txt.Width = width;
        }

        private void loadTreeNodes(TreeNode currNode, bool clearall)
        {
            var tvw = currNode.TreeView;
            var lvw = tvw.Name.Contains("Src") ? lvwSrc : lvwDst;
            var txt = tvw.Name.Contains("Src") ? txtSrcPath : txtDstPath;
            //var lblCount = tvw.Name.Contains("Src") ? lblSrcCount : lblDstCount;
            //var lblSelCount = tvw.Name.Contains("Src") ? lblSrcSelCount : lblDstSelCount;

            if (currNode.Parent != null)
            {
                ExplorerHelper.AddSubFolders(currNode, clearall);
                ExplorerHelper.ReloadFolderFiles(currNode, lvw);
                lvwItemCountUpdate(lvw);
                txt.Text = currNode.Tag.ToString();
            }
            else
            {
                //ExplorerHelper.AddDrives(tvw);
                ExplorerHelper.ReloadFolderFiles(currNode, lvw);
                lvwItemCountUpdate(lvw);
                txt.Text = "";
            }

            //lvwDst.AllowDrop = (null != tvwDst.SelectedNode
            //                    && null != tvwDst.SelectedNode.Parent);
            //Debug.Print($"lvwDst.AllowDrop={lvwDst.AllowDrop}");
        }

        /// <summary>
        /// 通过资源管理器打开路径, 符号文件定位源路径
        /// </summary>
        private void explorerSelectItem()
        {
            var path = lvwDst.SelectedItems[0].Tag.ToString();
            if ((File.Exists(path) || Directory.Exists(path)))
            {
                if (ExplorerHelper.IsSymbolicLink(path, out string targetPath))
                {
                    if(File.Exists(targetPath)|| Directory.Exists(targetPath))
                        Process.Start("explorer.exe", $"/select, {targetPath}");
                    else
                        SystemSounds.Beep.Play();
                }
                else
                    // 非符号链接文件，直接打开
                    Process.Start("explorer.exe", $"/select, {path}");
            }
            else
                SystemSounds.Beep.Play();
        }

        private void deleteSelectItems()
        {
            bool allSymbolicLink = true;
            foreach(ListViewItem selectItem in lvwDst.SelectedItems)
                if (!ExplorerHelper.IsSymbolicLink(selectItem.Tag.ToString(), out _))
                {
                    allSymbolicLink = false;
                    break;
                }

            if (allSymbolicLink)
            {
                var msg = lvwDst.SelectedItems.Count > 1
                   ? I18n.Format("DeleteConfirmMulti", lvwDst.SelectedItems.Count, lvwDst.SelectedItems[0].Text)
                   : I18n.Format("DeleteConfirmSingle", lvwDst.SelectedItems[0].Text);

                if (MessageBox.Show(msg, this.Text,
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Question) == DialogResult.OK)
                {
                    TreeNode pNode = null;
                    foreach (ListViewItem selectItem in lvwDst.SelectedItems)
                    {
                        var path = selectItem.Tag.ToString();
                        if(ExplorerHelper.MoveToRecycle(path))
                        {
                            Debug.Print($"{path} 已删除");
                            lvwDst.Items.Remove(selectItem);
                            if (selectItem.Name.StartsWith("Folder"))
                                if (null == pNode)
                                {
                                    var fNode = tvwDst.Nodes.Find(selectItem.Name, true)
                                                            .First();
                                    if (fNode != null)
                                        pNode = fNode.Parent;
                                }
                        }
                        else
                            Debug.Print($"{path} 删除失败");
                    }
                    if (null != pNode)
                        ExplorerHelper.AddSubFolders(pNode, true);
                }
            }
            else
            {
                Debug.Print("选中项目中存在非符号链接文件，不支持删除操作");
                SystemSounds.Beep.Play();
            }
        }

        private void copySelectedItems(ListView lvw)
        {
            // 检查是否有选中的项
            if (lvw.SelectedItems.Count > 0)
            {
                var sb = new StringBuilder();
                foreach (ListViewItem item in lvw.SelectedItems)
                    sb.AppendLine(item.Tag.ToString());
                Clipboard.SetText(sb.ToString());
                Debug.Print($"已复制到剪切板: {lvw.SelectedItems.Count}项");
            }
        }

        private void pasteFromClipboard()
        {
            if (tvwDst.SelectedNode == null || tvwDst.SelectedNode.Parent == null)
            {
                Debug.Print("当前位置无法粘贴创建软连接");
                return;
            }

            var currPath = tvwDst.SelectedNode.Tag as string;
            if (string.IsNullOrEmpty(currPath))
                return;

            bool needReload = pasteFromClipboard(lvwDst, currPath, mnuShowLog.Checked);
            if (needReload)
            {
                Clipboard.Clear();
                loadTreeNodes(tvwDst.SelectedNode, true);
                _notifier.ShowSucess(I18n.Get("CreateLinkSuccess"));
            }
        }

        private bool pasteFromClipboard(ListView lvw, string path, bool showLog)
        {
            // 获取剪切板数据对象
            IDataObject dataObject = Clipboard.GetDataObject();
            bool ret = false;

            var items = new List<SymbXItem>();
            if (dataObject.GetDataPresent(DataFormats.Text))
            {
                var clipboardText = (string)dataObject.GetData(DataFormats.Text);
                var paths = clipboardText.Split(new[] { "\r\n", "\n" },
                                                StringSplitOptions.RemoveEmptyEntries);
                
                foreach (var fileOrFolder in paths)
                {
                    if (Directory.Exists(fileOrFolder) || File.Exists(fileOrFolder))
                    {
                        var link = Path.Combine(path, Path.GetFileName(fileOrFolder));
                        //ExplorerHelper.TryMakeLinkByCore(link, fileOrFolder, showLog);
                        items.Add(new SymbXItem() { Link = link, SourcePath = fileOrFolder });
                        //ret = true;
                    }
                    else
                        Debug.Print($"路径或文件不存在: {fileOrFolder}");
                }
            }
            else if (dataObject.GetDataPresent(DataFormats.FileDrop))
            {
                // 获取剪切板中的文件路径
                string[] paths = (string[])dataObject.GetData(DataFormats.FileDrop);


                // 将每个文件路径添加为 ListViewItem
                foreach (string fileOrFolder in paths)
                {
                    // 检查路径是否存在
                    if (Directory.Exists(fileOrFolder) || File.Exists(fileOrFolder))
                    {
                        var link = Path.Combine(path, Path.GetFileName(fileOrFolder));
                        //ExplorerHelper.TryMakeLinkByCore(link, fileOrFolder, showLog);
                        items.Add(new SymbXItem() { Link = link, SourcePath = fileOrFolder });
                        //ret = true;
                    }
                    else
                        Debug.Print($"路径或文件不存在: {fileOrFolder}");
                }
            }

            ret = items.Count > 0 && ExplorerHelper.TryMakeLinkByCore(items, showLog);
            return ret;
        }

        private bool hasSelectionOrNode(TreeView tvw, ListView lvw)
        {
            return (lvw.Focused && lvw.SelectedItems.Count > 0)
                || (!lvw.Focused && tvw.SelectedNode != null && tvw.SelectedNode.Tag != null);
        }

        private bool canPasteToCurrentNode()
        {
            if (tvwDst.SelectedNode == null || tvwDst.SelectedNode.Parent == null)
                return false;

            if (Clipboard.ContainsText())
            {
                var text = Clipboard.GetText();
                var paths = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in paths)
                    if (File.Exists(p) || Directory.Exists(p))
                        return true;
            }
            if (Clipboard.ContainsFileDropList())
            {
                foreach (string p in Clipboard.GetFileDropList())
                    if (File.Exists(p) || Directory.Exists(p))
                        return true;
            }
            return false;
        }

        private bool areAllSelectedItemsSymbolicLink()
        {
            if (lvwDst.SelectedItems.Count == 0) return false;
            foreach (ListViewItem item in lvwDst.SelectedItems)
                if (!ExplorerHelper.IsSymbolicLink(item.Tag.ToString(), out _))
                    return false;
            return true;
        }

        private void openCurrentSelection(TreeView tvw, ListView lvw)
        {
            string path = null;
            if (lvw.Focused && lvw.SelectedItems.Count > 0)
                path = lvw.SelectedItems[0].Tag?.ToString();
            else if (tvw.SelectedNode != null)
                path = tvw.SelectedNode.Tag?.ToString();

            if (!string.IsNullOrEmpty(path) && (File.Exists(path) || Directory.Exists(path)))
                Process.Start("explorer.exe", $"/select, {path}");
            else
                SystemSounds.Beep.Play();
        }

        private void copyCurrentSelection(TreeView tvw, ListView lvw)
        {
            if (lvw.Focused && lvw.SelectedItems.Count > 0)
            {
                copySelectedItems(lvw);
                return;
            }
            if (tvw.SelectedNode != null && tvw.SelectedNode.Tag != null)
            {
                Clipboard.SetText(tvw.SelectedNode.Tag.ToString());
                Debug.Print("已复制节点路径到剪切板");
                return;
            }
            SystemSounds.Beep.Play();
        }

        private void showHelp() =>
            MessageBox.Show(I18n.Get("HelpText"),
                                $"{Application.ProductName} v{Application.ProductVersion}",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

        #region FORM OVERRIDE

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ExplorerHelper.SetupAeroStyle(lvwSrc);
            ExplorerHelper.SetupAeroStyle(lvwDst);
            ExplorerHelper.SetupAeroStyle(tvwSrc);
            ExplorerHelper.SetupAeroStyle(tvwDst);

            ExplorerHelper.AddDrives(tvwSrc);
            ExplorerHelper.ReloadFolderFiles(tvwSrc.Nodes[0], lvwSrc);
            updatePathTextWidths();
            updateItemCountText(lvwSrc);
            lblSrcSelCount.Text = "";

            ExplorerHelper.AddDrives(tvwDst);
            ExplorerHelper.ReloadFolderFiles(tvwDst.Nodes[0], lvwDst);
            updatePathTextWidths();
            updateItemCountText(lvwDst);
            lblDstSelCount.Text = "";
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);

            ExplorerHelper.UpdateTreeViewDpi(tvwSrc);
            ExplorerHelper.UpdateTreeViewDpi(tvwDst);

            if (tvwSrc.SelectedNode != null)
            {
                ExplorerHelper.ReloadFolderFiles(tvwSrc.SelectedNode, lvwSrc);
                lvwItemCountUpdate(lvwSrc);
            }
            if (tvwDst.SelectedNode != null)
            {
                ExplorerHelper.ReloadFolderFiles(tvwDst.SelectedNode, lvwDst);
                lvwItemCountUpdate(lvwDst);
            }
            updatePathTextWidths();
        }


        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Alt)
                msMain.Visible = !msMain.Visible;
            if (e.KeyCode == Keys.F1)
                showHelp();
            else if (e.KeyCode == Keys.F5)
            {
                if (_activeListView == lvwSrc)
                    loadTreeNodes(tvwSrc.SelectedNode, true);
                else
                    loadTreeNodes(tvwDst.SelectedNode, true);
            }
            else if (e.Control && _activeListView != null)
            {
                if (e.KeyCode == Keys.A)
                {
                    foreach (ListViewItem item in _activeListView.Items)
                        item.Selected = !item.Text.Equals("..");
                }
                else if (e.KeyCode == Keys.V)
                    pasteFromClipboard();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Properties.Settings.Default.ShowLog = mnuShowLog.Checked;
            Properties.Settings.Default.ShowTarget = mnuShowTarget.Checked;
            Properties.Settings.Default.Save();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            ExplorerHelper.KillProcessCore();
        }

        private bool _bShown = false;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // 有 MinimizeSize 限制
            this.SetBounds(Properties.Settings.Default.LastLocation.X,
                           Properties.Settings.Default.LastLocation.Y,
                           Properties.Settings.Default.LastSize.Width,
                           Properties.Settings.Default.LastSize.Height);
            // 有 Panel1MinSize 限制
            spcSrc.SplitterDistance = Properties.Settings.Default.SrcSplitterDistance;
            spcDst.SplitterDistance = Properties.Settings.Default.DstSplitterDistance;
            _bShown = true;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            spcMain.Dock = DockStyle.Fill;
            // 地址栏宽度随 ToolStrip 自身尺寸调整，避免最大化/还原时读取到尚未更新的布局尺寸
            updatePathTextWidths();
            if (_notifier != null)
                _notifier.WorkingArea = this.Bounds;
            if (_bShown)
            {
                var sz = this.Size;
                if (sz.Width > Screen.PrimaryScreen.WorkingArea.Width)
                    sz.Width = Screen.PrimaryScreen.WorkingArea.Width;
                if (sz.Height > Screen.PrimaryScreen.WorkingArea.Height)
                    sz.Height = Screen.PrimaryScreen.WorkingArea.Height;
                Properties.Settings.Default.LastSize = sz;
                Properties.Settings.Default.Save();
            }
        }

        protected override void OnMove(EventArgs e)
        {
            base.OnMove(e);
            if (_notifier != null)
                _notifier.WorkingArea = this.Bounds;
            if(_bShown)
            {
                var loc = this.Location;
                if (loc.X < 0) loc.X = 0;
                if (loc.Y < 0) loc.Y = 0;
                if (loc.X > Screen.PrimaryScreen.WorkingArea.Width - this.Width)
                    loc.X = Screen.PrimaryScreen.WorkingArea.Width - this.Width;
                if (loc.Y > Screen.PrimaryScreen.WorkingArea.Height - this.Height)
                    loc.Y = Screen.PrimaryScreen.WorkingArea.Height - this.Height;
                Properties.Settings.Default.LastLocation = loc;
                Properties.Settings.Default.Save();
            }
        }
        #endregion
    }
}
