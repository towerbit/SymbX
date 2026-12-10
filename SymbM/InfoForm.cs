using System.Drawing;
using Mufiy;

namespace SymbM;

/// <summary>
/// 固定宽度、自动换行的信息窗口。
/// Mufiy 自带 MessageBox 按整段文本测量宽度，多行文本会被撑得很宽，
/// 因此 About / Help 改用本窗口显示。
/// </summary>
internal sealed class InfoForm : Window
{
    public InfoForm(string title, string message)
    {
        Text = title;
        ClientSize = new Size(460, 300);
        MinimumSize = new Size(360, 220);
        StartPosition = WindowStartPosition.CenterScreen;
        ControlBoxStyle = Mufiy.ControlBoxStyle.CloseOnly;
        WindowBorderStyle = Mufiy.WindowBorderStyle.FixedSingle;
        BackgroundColor = Color.FromArgb(250, 250, 252);

        var label = new Label
        {
            AutoWrap = true,
            Text = message,
            Location = new Point(20, 18),
            Size = new Size(420, 220),
            TextColor = Color.FromArgb(40, 50, 65)
        };

        var okButton = new Button
        {
            Text = "OK",
            Location = new Point(376, 250),
            Size = new Size(64, 28)
        };
        okButton.Click += (_, _) => Close();

        Controls.Add(label);
        Controls.Add(okButton);
    }
}
