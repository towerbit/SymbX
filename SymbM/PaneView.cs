namespace SymbM
{
    internal sealed class PaneView
    {
        public Panel Root { get; set; } = null!;
        public TextBox PathBox { get; set; } = null!;
        public TreeView Tree { get; set; } = null!;
        public DataGridView Grid { get; set; } = null!;
        public Label Status { get; set; } = null!;
        public SplitContainer Split { get; set; } = null!;
    }
}
