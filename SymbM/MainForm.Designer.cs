#nullable enable

using System.Drawing;

namespace SymbM
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuMain = new MenuStrip();
            this.fileRootItem = new MenuStripItem();
            this.fileMenu = new Mufiy.Controls.ContextMenuStrip();
            this.helpMenu = new Mufiy.Controls.ContextMenuStrip();
            this.helpRootItem = new MenuStripItem();
#if CLASS_WINFORM
            // 设计器目标下 ContextMenuStrip.Items 是 WinForms 的 ToolStripItemCollection
            this.showLogItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showTargetItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileSeparator = new System.Windows.Forms.ToolStripMenuItem();
            this.exitItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutItem = new System.Windows.Forms.ToolStripMenuItem();
#else
            this.showLogItem = new MenuItemCore();
            this.showTargetItem = new MenuItemCore();
            this.fileSeparator = new MenuItemCore();
            this.exitItem = new MenuItemCore();
            this.aboutItem = new MenuItemCore();
#endif
            this.mainSplit = new SplitContainer();
            this.logPanel = new Panel();
            this.logBox = new TextBox();
            this.menuToggleButton = new Button();
            this.sourceRoot = new Panel();
            this.sourceHeader = new Panel();
            this.sourceTitleLabel = new Label();
            this.sourcePathBox = new TextBox();
            this.sourceUpButton = new Button();
            this.sourceRefreshButton = new Button();
            this.sourceFooter = new Panel();
            this.sourceStatusLabel = new Label();
            this.sourceSplit = new SplitContainer();
            this.sourceTree = new TreeView();
            this.sourceGrid = new DataGridView();
            this.sourceNameColumn = new DataGridViewTextBoxColumn();
            this.sourceSizeColumn = new DataGridViewTextBoxColumn();
            this.sourceModifiedColumn = new DataGridViewTextBoxColumn();
            this.sourceTargetColumn = new DataGridViewTextBoxColumn();
            this.targetRoot = new Panel();
            this.targetHeader = new Panel();
            this.targetTitleLabel = new Label();
            this.targetPathBox = new TextBox();
            this.targetUpButton = new Button();
            this.targetRefreshButton = new Button();
            this.targetFooter = new Panel();
            this.targetStatusLabel = new Label();
            this.targetSplit = new SplitContainer();
            this.targetTree = new TreeView();
            this.targetGrid = new DataGridView();
            this.targetNameColumn = new DataGridViewTextBoxColumn();
            this.targetSizeColumn = new DataGridViewTextBoxColumn();
            this.targetModifiedColumn = new DataGridViewTextBoxColumn();
            this.targetTargetColumn = new DataGridViewTextBoxColumn();
            this.globalStatusLabel = new Label();
            this.SuspendLayout();
            // 
            // mainSplit
            // 
            this.mainSplit.Dock = DockStyle.Fill;
            this.mainSplit.Orientation = SplitterOrientation.Vertical;
            this.mainSplit.Panel1MinSize = 320;
            this.mainSplit.Panel2MinSize = 320;
            this.mainSplit.SplitterDistance = 320;
            // 
            // logPanel
            // 
            this.logPanel.BackgroundColor = Color.FromArgb(250, 250, 252);
            this.logPanel.Dock = DockStyle.Bottom;
            this.logPanel.Height = 130;
            // 
            // logBox
            // 
            this.logBox.Dock = DockStyle.Fill;
            this.logBox.Multiline = true;
            this.logBox.ReadOnly = true;
            this.logBox.ScrollBars = ScrollBars.Vertical;
            this.logPanel.Controls.Add(this.logBox);
            // 
            // menuToggleButton
            // 
            this.menuToggleButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.menuToggleButton.Location = new Point(574, 8);
            this.menuToggleButton.Size = new Size(24, 26);
            this.menuToggleButton.Text = "≡";
            this.menuToggleButton.ToolTip = "显示/隐藏菜单 (Alt)";
            // 
            // sourceRoot
            // 
            this.sourceRoot.BackgroundColor = Color.FromArgb(245, 247, 250);
            this.sourceRoot.Dock = DockStyle.Fill;
            // 
            // sourceHeader
            // 
            this.sourceHeader.Dock = DockStyle.Top;
            this.sourceHeader.Height = 44;
            // 
            // sourceTitleLabel
            // 
            this.sourceTitleLabel.Location = new Point(10, 12);
            this.sourceTitleLabel.Size = new Size(44, 22);
            this.sourceTitleLabel.Text = "源";
            this.sourceTitleLabel.TextColor = Color.FromArgb(40, 50, 65);
            // 
            // sourcePathBox
            // 
            this.sourcePathBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.sourcePathBox.Location = new Point(58, 9);
            this.sourcePathBox.Size = new Size(440, 26);
            // 
            // sourceUpButton
            // 
            this.sourceUpButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.sourceUpButton.Location = new Point(506, 8);
            this.sourceUpButton.Size = new Size(28, 26);
            this.sourceUpButton.Text = "↑";
            this.sourceUpButton.ToolTip = "上一级目录";
            // 
            // sourceRefreshButton
            // 
            this.sourceRefreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.sourceRefreshButton.Location = new Point(540, 8);
            this.sourceRefreshButton.Size = new Size(28, 26);
            this.sourceRefreshButton.Text = "⟳";
            this.sourceRefreshButton.ToolTip = "刷新 (F5)";
            // 
            // sourceFooter
            // 
            this.sourceFooter.BackgroundColor = Color.FromArgb(238, 242, 247);
            this.sourceFooter.Dock = DockStyle.Bottom;
            this.sourceFooter.Height = 26;
            // 
            // sourceStatusLabel
            // 
            this.sourceStatusLabel.Dock = DockStyle.Fill;
            this.sourceStatusLabel.TextColor = Color.FromArgb(90, 100, 115);
            // 
            // sourceSplit
            // 
            this.sourceSplit.Dock = DockStyle.Fill;
            this.sourceSplit.Orientation = SplitterOrientation.Vertical;
            this.sourceSplit.Panel1MinSize = 120;
            this.sourceSplit.Panel2MinSize = 260;
            this.sourceSplit.SplitterDistance = 220;
            // 
            // sourceTree
            // 
            this.sourceTree.Dock = DockStyle.Fill;
            // 
            // sourceGrid
            // 
            this.sourceGrid.AllowUserToAddRows = false;
            this.sourceGrid.AllowUserToDeleteRows = false;
            this.sourceGrid.ColumnHeadersVisible = true;
            this.sourceGrid.Dock = DockStyle.Fill;
            this.sourceGrid.MultiSelect = true;
            this.sourceGrid.ReadOnly = true;
            this.sourceGrid.RowHeadersVisible = false;
            this.sourceGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.sourceGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.sourceNameColumn,
                this.sourceSizeColumn,
                this.sourceModifiedColumn,
                this.sourceTargetColumn
            });
            // 
            // sourceNameColumn
            // 
            this.sourceNameColumn.HeaderText = "名称";
            this.sourceNameColumn.SizeMode = ColumnSizeMode.Manual;
            this.sourceNameColumn.Width = 230;
            // 
            // sourceSizeColumn
            // 
            this.sourceSizeColumn.HeaderText = "大小";
            this.sourceSizeColumn.SizeMode = ColumnSizeMode.Manual;
            this.sourceSizeColumn.Width = 90;
            // 
            // sourceModifiedColumn
            // 
            this.sourceModifiedColumn.HeaderText = "修改时间";
            this.sourceModifiedColumn.SizeMode = ColumnSizeMode.Manual;
            this.sourceModifiedColumn.Width = 140;
            // 
            // sourceTargetColumn
            // 
            this.sourceTargetColumn.HeaderText = "链接目标";
            this.sourceTargetColumn.SizeMode = ColumnSizeMode.Manual;
            this.sourceTargetColumn.Width = 260;
            // 
            // targetRoot
            // 
            this.targetRoot.BackgroundColor = Color.FromArgb(245, 247, 250);
            this.targetRoot.Dock = DockStyle.Fill;
            // 
            // targetHeader
            // 
            this.targetHeader.Dock = DockStyle.Top;
            this.targetHeader.Height = 44;
            // 
            // targetTitleLabel
            // 
            this.targetTitleLabel.Location = new Point(10, 12);
            this.targetTitleLabel.Size = new Size(44, 22);
            this.targetTitleLabel.Text = "目标";
            this.targetTitleLabel.TextColor = Color.FromArgb(40, 50, 65);
            // 
            // targetPathBox
            // 
            this.targetPathBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.targetPathBox.Location = new Point(58, 9);
            this.targetPathBox.Size = new Size(440, 26);
            // 
            // targetUpButton
            // 
            this.targetUpButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.targetUpButton.Location = new Point(506, 8);
            this.targetUpButton.Size = new Size(28, 26);
            this.targetUpButton.Text = "↑";
            this.targetUpButton.ToolTip = "上一级目录";
            // 
            // targetRefreshButton
            // 
            this.targetRefreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.targetRefreshButton.Location = new Point(540, 8);
            this.targetRefreshButton.Size = new Size(28, 26);
            this.targetRefreshButton.Text = "⟳";
            this.targetRefreshButton.ToolTip = "刷新 (F5)";
            // 
            // targetFooter
            // 
            this.targetFooter.BackgroundColor = Color.FromArgb(238, 242, 247);
            this.targetFooter.Dock = DockStyle.Bottom;
            this.targetFooter.Height = 26;
            // 
            // targetStatusLabel
            // 
            this.targetStatusLabel.Dock = DockStyle.Fill;
            this.targetStatusLabel.TextColor = Color.FromArgb(90, 100, 115);
            // 
            // targetSplit
            // 
            this.targetSplit.Dock = DockStyle.Fill;
            this.targetSplit.Orientation = SplitterOrientation.Vertical;
            this.targetSplit.Panel1MinSize = 120;
            this.targetSplit.Panel2MinSize = 260;
            this.targetSplit.SplitterDistance = 220;
            // 
            // targetTree
            // 
            this.targetTree.Dock = DockStyle.Fill;
            // 
            // targetGrid
            // 
            this.targetGrid.AllowUserToAddRows = false;
            this.targetGrid.AllowUserToDeleteRows = false;
            this.targetGrid.ColumnHeadersVisible = true;
            this.targetGrid.Dock = DockStyle.Fill;
            this.targetGrid.MultiSelect = true;
            this.targetGrid.ReadOnly = true;
            this.targetGrid.RowHeadersVisible = false;
            this.targetGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.targetGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.targetNameColumn,
                this.targetSizeColumn,
                this.targetModifiedColumn,
                this.targetTargetColumn
            });
            // 
            // targetNameColumn
            // 
            this.targetNameColumn.HeaderText = "名称";
            this.targetNameColumn.SizeMode = ColumnSizeMode.Manual;
            this.targetNameColumn.Width = 230;
            // 
            // targetSizeColumn
            // 
            this.targetSizeColumn.HeaderText = "大小";
            this.targetSizeColumn.SizeMode = ColumnSizeMode.Manual;
            this.targetSizeColumn.Width = 90;
            // 
            // targetModifiedColumn
            // 
            this.targetModifiedColumn.HeaderText = "修改时间";
            this.targetModifiedColumn.SizeMode = ColumnSizeMode.Manual;
            this.targetModifiedColumn.Width = 140;
            // 
            // targetTargetColumn
            // 
            this.targetTargetColumn.HeaderText = "链接目标";
            this.targetTargetColumn.SizeMode = ColumnSizeMode.Manual;
            this.targetTargetColumn.Width = 260;
            // 
            // globalStatusLabel
            // 
            this.globalStatusLabel.BackgroundColor = Color.FromArgb(231, 237, 244);
            this.globalStatusLabel.Dock = DockStyle.Bottom;
            this.globalStatusLabel.Height = 30;
            this.globalStatusLabel.Text = "就绪";
            this.globalStatusLabel.TextColor = Color.FromArgb(65, 75, 90);
            // 
            // menuMain
            // 
            this.menuMain.Dock = DockStyle.Top;
            this.menuMain.Name = "menuMain";
            this.menuMain.Visible = true;
            // 
            // fileRootItem
            // 
            this.fileRootItem.ContextMenuStrip = this.fileMenu;
            this.fileRootItem.Text = "File";
            // 
            // fileMenu
            // 
            this.fileMenu.Name = "fileMenu";
            // 
            // showLogItem
            // 
            this.showLogItem.CheckOnClick = true;
            this.showLogItem.Text = "Show Log";
            // 
            // showTargetItem
            // 
            this.showTargetItem.CheckOnClick = true;
            this.showTargetItem.Checked = true;
            this.showTargetItem.Text = "Show Target";
            // 
            // fileSeparator
            // 
            this.fileSeparator.Text = "──────────";
            this.fileSeparator.Enabled = false;
            // 
            // exitItem
            // 
            this.exitItem.Text = "Exit";
            // 
            // helpRootItem
            // 
            this.helpRootItem.ContextMenuStrip = this.helpMenu;
            this.helpRootItem.Text = "Help";
            // 
            // helpMenu
            // 
            this.helpMenu.Name = "helpMenu";
            // 
            // aboutItem
            // 
            this.aboutItem.Text = "About";
            this.menuMain.Items.Add(this.fileRootItem);
            this.menuMain.Items.Add(this.helpRootItem);
            this.fileMenu.Items.Add(this.showLogItem);
            this.fileMenu.Items.Add(this.showTargetItem);
            this.fileMenu.Items.Add(this.fileSeparator);
            this.fileMenu.Items.Add(this.exitItem);
            this.helpMenu.Items.Add(this.aboutItem);
            // 
            // MainForm
            // 
            this.ClientSize = new Size(1200, 760);
            this.MinimumSize = new Size(900, 560);
            this.Name = "MainForm";
            this.Text = "SymbM";
            this.Loaded += new EventHandler(this.MainForm_Loaded);
            this.Closed += new EventHandler(this.MainForm_Closed);
            this.KeyDown += new EventHandler<KeyboardEventArgs>(this.MainForm_KeyDown);
            this.menuToggleButton.Click += new EventHandler<MouseEventArgs>(this.MenuToggleButton_Click);
            this.showLogItem.Click += new EventHandler(this.ShowLogItem_Click);
            this.showTargetItem.Click += new EventHandler(this.ShowTargetItem_Click);
            this.exitItem.Click += new EventHandler(this.ExitItem_Click);
            this.aboutItem.Click += new EventHandler(this.AboutItem_Click);
            this.sourcePathBox.KeyDown += new EventHandler<KeyboardEventArgs>(this.SourcePathBox_KeyDown);
            this.sourcePathBox.GotFocus += new EventHandler(this.SourcePathBox_GotFocus);
            this.sourceUpButton.Click += new EventHandler<MouseEventArgs>(this.SourceUpButton_Click);
            this.sourceRefreshButton.Click += new EventHandler<MouseEventArgs>(this.SourceRefreshButton_Click);
            this.sourceTree.AfterSelect += new EventHandler<TreeNodeEventArgs>(this.SourceTree_AfterSelect);
            this.sourceTree.NodeExpandedChanged += new EventHandler<TreeNodeEventArgs>(this.SourceTree_NodeExpandedChanged);
            this.sourceTree.GotFocus += new EventHandler(this.SourceTree_GotFocus);
            this.sourceGrid.CellMouseDoubleClick += new EventHandler<DataGridViewCellMouseEventArgs>(this.SourceGrid_CellMouseDoubleClick);
            this.sourceGrid.KeyDown += new EventHandler<KeyboardEventArgs>(this.SourceGrid_KeyDown);
            this.sourceGrid.GotFocus += new EventHandler(this.SourceGrid_GotFocus);
            this.sourceGrid.PointerPressed += new EventHandler<PointerEventArgs>(this.SourceGrid_PointerPressed);
            this.sourceGrid.PointerMoved += new EventHandler<PointerEventArgs>(this.SourceGrid_PointerMoved);
            this.sourceGrid.PointerReleased += new EventHandler<PointerEventArgs>(this.SourceGrid_PointerReleased);
            this.targetPathBox.KeyDown += new EventHandler<KeyboardEventArgs>(this.TargetPathBox_KeyDown);
            this.targetPathBox.GotFocus += new EventHandler(this.TargetPathBox_GotFocus);
            this.targetUpButton.Click += new EventHandler<MouseEventArgs>(this.TargetUpButton_Click);
            this.targetRefreshButton.Click += new EventHandler<MouseEventArgs>(this.TargetRefreshButton_Click);
            this.targetTree.AfterSelect += new EventHandler<TreeNodeEventArgs>(this.TargetTree_AfterSelect);
            this.targetTree.NodeExpandedChanged += new EventHandler<TreeNodeEventArgs>(this.TargetTree_NodeExpandedChanged);
            this.targetTree.GotFocus += new EventHandler(this.TargetTree_GotFocus);
            this.targetGrid.CellMouseDoubleClick += new EventHandler<DataGridViewCellMouseEventArgs>(this.TargetGrid_CellMouseDoubleClick);
            this.targetGrid.KeyDown += new EventHandler<KeyboardEventArgs>(this.TargetGrid_KeyDown);
            this.targetGrid.GotFocus += new EventHandler(this.TargetGrid_GotFocus);
            this.targetGrid.DragEnter += new EventHandler(this.TargetGrid_DragEnter);
            this.targetGrid.DragLeave += new EventHandler(this.TargetGrid_DragLeave);
            this.targetGrid.DragDrop += new EventHandler<DragDropEventArgs>(this.TargetGrid_DragDrop);
            this.sourceHeader.Controls.Add(this.sourceTitleLabel);
            this.sourceHeader.Controls.Add(this.sourcePathBox);
            this.sourceHeader.Controls.Add(this.sourceUpButton);
            this.sourceHeader.Controls.Add(this.sourceRefreshButton);
            this.sourceHeader.Controls.Add(this.menuToggleButton);
            this.sourceFooter.Controls.Add(this.sourceStatusLabel);
            this.sourceSplit.Panel1.Controls.Add(this.sourceTree);
            this.sourceSplit.Panel2.Controls.Add(this.sourceGrid);
            this.targetHeader.Controls.Add(this.targetTitleLabel);
            this.targetHeader.Controls.Add(this.targetPathBox);
            this.targetHeader.Controls.Add(this.targetUpButton);
            this.targetHeader.Controls.Add(this.targetRefreshButton);
            this.targetFooter.Controls.Add(this.targetStatusLabel);
            this.targetSplit.Panel1.Controls.Add(this.targetTree);
            this.targetSplit.Panel2.Controls.Add(this.targetGrid);

            // Mufiy 的 Dock 规则：先添加的控件优先级更高，Fill 必须最后添加。
            this.sourceRoot.Controls.Add(this.sourceHeader);
            this.sourceRoot.Controls.Add(this.sourceFooter);
            this.sourceRoot.Controls.Add(this.sourceSplit);

            this.targetRoot.Controls.Add(this.targetHeader);
            this.targetRoot.Controls.Add(this.targetFooter);
            this.targetRoot.Controls.Add(this.targetSplit);

            this.mainSplit.Panel1.Controls.Add(this.sourceRoot);
            this.mainSplit.Panel2.Controls.Add(this.targetRoot);

            this.Controls.Add(this.menuMain);
            this.Controls.Add(this.globalStatusLabel);
            this.Controls.Add(this.logPanel);
            this.Controls.Add(this.mainSplit);
            this.ResumeLayout(false);
        }

        #endregion

        private MenuStrip menuMain = null!;
        private MenuStripItem fileRootItem = null!;
        private Mufiy.Controls.ContextMenuStrip fileMenu = null!;
#if CLASS_WINFORM
        private System.Windows.Forms.ToolStripMenuItem showLogItem = null!;
        private System.Windows.Forms.ToolStripMenuItem showTargetItem = null!;
        private System.Windows.Forms.ToolStripMenuItem fileSeparator = null!;
        private System.Windows.Forms.ToolStripMenuItem exitItem = null!;
        private MenuStripItem helpRootItem = null!;
        private Mufiy.Controls.ContextMenuStrip helpMenu = null!;
        private System.Windows.Forms.ToolStripMenuItem aboutItem = null!;
#else
        private MenuItemCore showLogItem = null!;
        private MenuItemCore showTargetItem = null!;
        private MenuItemCore fileSeparator = null!;
        private MenuItemCore exitItem = null!;
        private MenuStripItem helpRootItem = null!;
        private Mufiy.Controls.ContextMenuStrip helpMenu = null!;
        private MenuItemCore aboutItem = null!;
#endif
        private SplitContainer mainSplit = null!;
        private Panel logPanel = null!;
        private TextBox logBox = null!;
        private Button menuToggleButton = null!;
        private Panel sourceRoot = null!;
        private Panel sourceHeader = null!;
        private Label sourceTitleLabel = null!;
        private TextBox sourcePathBox = null!;
        private Button sourceUpButton = null!;
        private Button sourceRefreshButton = null!;
        private Panel sourceFooter = null!;
        private Label sourceStatusLabel = null!;
        private SplitContainer sourceSplit = null!;
        private TreeView sourceTree = null!;
        private DataGridView sourceGrid = null!;
        private DataGridViewTextBoxColumn sourceNameColumn = null!;
        private DataGridViewTextBoxColumn sourceSizeColumn = null!;
        private DataGridViewTextBoxColumn sourceModifiedColumn = null!;
        private DataGridViewTextBoxColumn sourceTargetColumn = null!;
        private Panel targetRoot = null!;
        private Panel targetHeader = null!;
        private Label targetTitleLabel = null!;
        private TextBox targetPathBox = null!;
        private Button targetUpButton = null!;
        private Button targetRefreshButton = null!;
        private Panel targetFooter = null!;
        private Label targetStatusLabel = null!;
        private SplitContainer targetSplit = null!;
        private TreeView targetTree = null!;
        private DataGridView targetGrid = null!;
        private DataGridViewTextBoxColumn targetNameColumn = null!;
        private DataGridViewTextBoxColumn targetSizeColumn = null!;
        private DataGridViewTextBoxColumn targetModifiedColumn = null!;
        private DataGridViewTextBoxColumn targetTargetColumn = null!;
        private Label globalStatusLabel = null!;
    }
}
