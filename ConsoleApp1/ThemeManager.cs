using DrawingColor = System.Drawing.Color;

namespace ConsoleApp1;

internal sealed class ThemeManager
{
    public void Apply(Control root, DataGridView participantsGrid, Button customThemeButton,
        string themeName, DrawingColor background, DrawingColor accent)
    {
        customThemeButton.Visible = themeName == "Özel";
        var isDark = themeName == "Koyu";
        var textColor = isDark ? DrawingColor.FromArgb(248, 250, 252) : DrawingColor.FromArgb(30, 41, 59);
        root.BackColor = background;

        ApplyThemeToControls(root, background, accent, textColor);
        participantsGrid.BackgroundColor = background;
        participantsGrid.EnableHeadersVisualStyles = false;
        participantsGrid.ColumnHeadersDefaultCellStyle.BackColor = accent;
        participantsGrid.ColumnHeadersDefaultCellStyle.ForeColor = DrawingColor.White;
        participantsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = accent;
        participantsGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = DrawingColor.White;
        participantsGrid.DefaultCellStyle.BackColor = isDark ? DrawingColor.FromArgb(51, 65, 85) : DrawingColor.White;
        participantsGrid.DefaultCellStyle.ForeColor = textColor;
        participantsGrid.RowsDefaultCellStyle = participantsGrid.DefaultCellStyle;
        participantsGrid.AlternatingRowsDefaultCellStyle.BackColor = isDark
            ? DrawingColor.FromArgb(71, 85, 105)
            : ControlPaint.Light(background);
        participantsGrid.AlternatingRowsDefaultCellStyle.ForeColor = textColor;
    }

    private static void ApplyThemeToControls(Control control, DrawingColor background, DrawingColor accent, DrawingColor textColor)
    {
        foreach (Control child in control.Controls)
        {
            if (child is Button button)
            {
                button.BackColor = accent;
                button.ForeColor = DrawingColor.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }
            else if (child is TextBoxBase textBox)
            {
                textBox.BackColor = textColor == DrawingColor.FromArgb(248, 250, 252)
                    ? DrawingColor.FromArgb(51, 65, 85)
                    : DrawingColor.White;
                textBox.ForeColor = textColor;
            }
            else if (child is ComboBox comboBox)
            {
                comboBox.BackColor = textColor == DrawingColor.FromArgb(248, 250, 252)
                    ? DrawingColor.FromArgb(51, 65, 85)
                    : DrawingColor.White;
                comboBox.ForeColor = textColor;
            }
            else if (child is DataGridView)
            {
                child.BackColor = background;
                child.ForeColor = textColor;
            }
            else
            {
                child.BackColor = background;
                child.ForeColor = textColor;
            }

            ApplyThemeToControls(child, background, accent, textColor);
        }
    }
}
