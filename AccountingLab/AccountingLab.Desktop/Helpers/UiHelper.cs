using System.Globalization;

namespace AccountingLab.Desktop.Helpers;

/// <summary>
/// تنسيقات مرئية مشتركة لكل الشاشات: النموذج · الجداول · الأزرار.
/// </summary>
public static class UiHelper
{
    /// <summary>
    /// يضبط اتجاه النموذج (من اليمين لليسار) والخط والخلفية العامة.
    /// </summary>
    public static void ApplyForm(Form form)
    {
        if (form is null)
            return;

        form.RightToLeft = RightToLeft.Yes;
        form.RightToLeftLayout = true;
        form.Font = new Font("Tahoma", 10F);
        form.BackColor = Color.FromArgb(245, 247, 250);
    }

    /// <summary>
    /// تنسيق بصري لجدول البيانات فقط (لا يغيّر الإدخال ولا التحديد).
    /// </summary>
    public static void StyleGrid(DataGridView grid)
    {
        if (grid is null)
            return;

        grid.EnableHeadersVisualStyles = false;
        grid.RowHeadersVisible = false;

        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 34;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(14, 110, 90);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 255, 180);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
        grid.DefaultCellStyle.Font = new Font("Tahoma", 10F);

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 247);

        grid.GridColor = Color.FromArgb(210, 220, 216);
        grid.BackgroundColor = Color.White;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AllowUserToResizeRows = false;
    }

    /// <summary>
    /// الزر الرئيسي: أخضر داكن بنص أبيض.
    /// </summary>
    public static void StylePrimaryButton(Button button)
        => StyleButton(button, Color.FromArgb(14, 110, 90), Color.White, Color.FromArgb(17, 92, 76));

    /// <summary>
    /// الزر الثانوي: رمادي فاتح بنص داكن.
    /// </summary>
    public static void StyleSecondaryButton(Button button)
        => StyleButton(button, Color.FromArgb(230, 234, 238), Color.FromArgb(33, 37, 41), Color.FromArgb(214, 220, 226));

    /// <summary>
    /// زر الخطر: أحمر بنص أبيض.
    /// </summary>
    public static void StyleDangerButton(Button button)
        => StyleButton(button, Color.FromArgb(200, 50, 50), Color.White, Color.FromArgb(170, 42, 42));

    /// <summary>
    /// تنسيق موحّد لعرض المبالغ المالية بخانتين عشريتين.
    /// </summary>
    public static string FormatAmount(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);

    private static void StyleButton(Button button, Color backColor, Color foreColor, Color hoverColor)
    {
        if (button is null)
            return;

        button.BackColor = backColor;
        button.ForeColor = foreColor;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = hoverColor;
        button.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        button.Height = 36;
        button.Cursor = Cursors.Hand;
    }
}
