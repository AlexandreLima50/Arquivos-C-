using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Crisflex.App.Services;

/// <summary>
/// Gerencia os temas visuais do sistema Crisflex ERP.
/// Fornece três temas: Claro, Escuro e Personalizado (Azul Petróleo).
/// Aplica padrão FLAT moderno: bordas simples, sem relevo 3D,
/// DataGridView com grid suave e cores pastéis.
/// Tema Escuro: inputs com fundo contrastante (não camuflado).
/// </summary>
public static class ThemeManager
{
    private static readonly Dictionary<Form, ThemeType> HookedForms = new();
    private static readonly HashSet<Control> DarkGroupBoxes = [];
    private static readonly HashSet<Control> DarkTabControls = [];
    private static readonly HashSet<Control> DarkStatusStrips = [];
    private static readonly HashSet<Control> DarkMdiClients = [];

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref bool attrValue, int attrSize);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern nint GetWindowLongPtr(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern nint SetWindowLongPtr(IntPtr hWnd, int nIndex, nint dwNewLong);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

    private const int GWL_STYLE = -16;
    private const int GWL_EXSTYLE = -20;
    private const long WS_BORDER = 0x00800000L;
    private const long WS_EX_CLIENTEDGE = 0x00000200L;
    private const long WS_EX_WINDOWEDGE = 0x00000100L;
    private const long WS_EX_STATICEDGE = 0x00020000L;
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_FRAMECHANGED = 0x0020;

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_CAPTION_COLOR = 35;
    private const int DWMWA_BORDER_COLOR = 34;
    private const int DWMWA_TEXT_COLOR = 36;

    private static void ApplyDwmTitleBar(Form form, ThemeColors theme)
    {
        if (form is null) return;
        try
        {
            var hwnd = form.Handle;
            if (hwnd == IntPtr.Zero) return;
            bool darkMode = theme != Light;
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(bool));
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref darkMode, sizeof(bool));

            int captionColor = ColorTranslator.ToWin32(theme.BackColor);
            DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(int));
            int borderColor = ColorTranslator.ToWin32(theme.MenuBorderColor);
            DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
            int textColor = ColorTranslator.ToWin32(theme.ForeColor);
            DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref textColor, sizeof(int));
        }
        catch { }
    }

    private static void ApplyDwmTitleBarLater(Form form, ThemeColors theme)
    {
        if (form.IsDisposed) return;
        try
        {
            form.BeginInvoke(new Action(() =>
            {
                if (!form.IsDisposed)
                {
                    ApplyDwmTitleBar(form, theme);
                    form.Invalidate(true);
                }
            }));
        }
        catch { }
    }

    private static void EnsureTitleBarHooks(Form form)
    {
        if (HookedForms.ContainsKey(form)) return;

        HookedForms[form] = LoadTheme();

        form.HandleCreated += (_, _) =>
        {
            if (HookedForms.TryGetValue(form, out var themeType))
                ApplyDwmTitleBarLater(form, GetTheme(themeType));
        };

        form.Shown += (_, _) =>
        {
            if (HookedForms.TryGetValue(form, out var themeType))
                ApplyDwmTitleBarLater(form, GetTheme(themeType));
        };

        form.SizeChanged += (_, _) =>
        {
            if (HookedForms.TryGetValue(form, out var themeType))
                ApplyDwmTitleBarLater(form, GetTheme(themeType));
        };

        form.FormClosed += (_, _) => HookedForms.Remove(form);
    }

    public enum ThemeType { Light, Dark, Custom }

    public static readonly ThemeColors Light = new()
    {
        Name = "Claro",
        BackColor = Color.FromArgb(235, 238, 242),
        ForeColor = Color.FromArgb(45, 52, 59),
        MenuBackColor = Color.FromArgb(225, 229, 235),
        MenuForeColor = Color.FromArgb(45, 52, 59),
        MenuHighlightColor = Color.FromArgb(70, 115, 180),
        MenuBorderColor = Color.FromArgb(190, 195, 205),
        StatusBackColor = Color.FromArgb(215, 220, 228),
        StatusForeColor = Color.FromArgb(60, 68, 78),
        MdiClientBackColor = Color.FromArgb(210, 214, 221),
        SelectionColor = Color.FromArgb(70, 115, 180),
        SelectionForeColor = Color.White,
        DropDownBackColor = Color.FromArgb(242, 245, 248),
        DropDownBorderColor = Color.FromArgb(180, 188, 200),
        SeparatorColor = Color.FromArgb(175, 183, 195),
        TextBoxBackColor = Color.White,
        TextBoxForeColor = Color.FromArgb(45, 52, 59),
        ComboBoxBackColor = Color.White,
        ComboBoxForeColor = Color.FromArgb(45, 52, 59),
        DataGridBackColor = Color.White,
        DataGridForeColor = Color.FromArgb(45, 52, 59),
        DataGridGridColor = Color.FromArgb(210, 215, 225),
        DataGridHeaderBackColor = Color.FromArgb(220, 226, 234),
        DataGridHeaderForeColor = Color.FromArgb(45, 52, 59),
        DataGridSelectionBackColor = Color.FromArgb(70, 115, 180),
        DataGridSelectionForeColor = Color.White,
        DataGridAlternatingRowColor = Color.FromArgb(245, 247, 250),
        ReadOnlyBackColor = Color.FromArgb(240, 243, 247),
        ReadOnlyForeColor = Color.FromArgb(45, 52, 59)
    };

    public static readonly ThemeColors Dark = new()
    {
        Name = "Escuro",
        BackColor = Color.FromArgb(38, 42, 48),
        ForeColor = Color.FromArgb(210, 215, 222),
        MenuBackColor = Color.FromArgb(32, 36, 42),
        MenuForeColor = Color.FromArgb(210, 215, 222),
        MenuHighlightColor = Color.FromArgb(85, 150, 220),
        MenuBorderColor = Color.FromArgb(55, 60, 68),
        StatusBackColor = Color.FromArgb(28, 32, 38),
        StatusForeColor = Color.FromArgb(180, 188, 198),
        MdiClientBackColor = Color.FromArgb(45, 50, 58),
        SelectionColor = Color.FromArgb(85, 150, 220),
        SelectionForeColor = Color.FromArgb(28, 32, 38),
        DropDownBackColor = Color.FromArgb(48, 53, 61),
        DropDownBorderColor = Color.FromArgb(70, 78, 88),
        SeparatorColor = Color.FromArgb(68, 75, 85),
        // ── CONTRASTANTE para inputs ──
        TextBoxBackColor = Color.FromArgb(72, 78, 88),
        TextBoxForeColor = Color.FromArgb(230, 235, 242),
        ComboBoxBackColor = Color.FromArgb(72, 78, 88),
        ComboBoxForeColor = Color.FromArgb(230, 235, 242),
        DataGridBackColor = Color.FromArgb(62, 68, 78),
        DataGridForeColor = Color.FromArgb(210, 215, 222),
        DataGridGridColor = Color.FromArgb(95, 103, 114),
        DataGridHeaderBackColor = Color.FromArgb(50, 55, 64),
        DataGridHeaderForeColor = Color.FromArgb(215, 220, 227),
        DataGridSelectionBackColor = Color.FromArgb(85, 150, 220),
        DataGridSelectionForeColor = Color.FromArgb(28, 32, 38),
        DataGridAlternatingRowColor = Color.FromArgb(56, 61, 71),
        ReadOnlyBackColor = Color.FromArgb(55, 60, 70),
        ReadOnlyForeColor = Color.FromArgb(180, 188, 198)
    };

    public static readonly ThemeColors Custom = new()
    {
        Name = "Personalizado",
        BackColor = Color.FromArgb(214, 224, 222),
        ForeColor = Color.FromArgb(33, 48, 52),
        MenuBackColor = Color.FromArgb(175, 195, 190),
        MenuForeColor = Color.FromArgb(33, 48, 52),
        MenuHighlightColor = Color.FromArgb(56, 103, 115),
        MenuBorderColor = Color.FromArgb(150, 170, 165),
        StatusBackColor = Color.FromArgb(190, 205, 200),
        StatusForeColor = Color.FromArgb(38, 55, 60),
        MdiClientBackColor = Color.FromArgb(195, 210, 207),
        SelectionColor = Color.FromArgb(56, 103, 115),
        SelectionForeColor = Color.FromArgb(235, 242, 240),
        DropDownBackColor = Color.FromArgb(225, 235, 230),
        DropDownBorderColor = Color.FromArgb(155, 175, 170),
        SeparatorColor = Color.FromArgb(148, 168, 163),
        TextBoxBackColor = Color.White,
        TextBoxForeColor = Color.FromArgb(33, 48, 52),
        ComboBoxBackColor = Color.White,
        ComboBoxForeColor = Color.FromArgb(33, 48, 52),
        DataGridBackColor = Color.White,
        DataGridForeColor = Color.FromArgb(33, 48, 52),
        DataGridGridColor = Color.FromArgb(190, 210, 205),
        DataGridHeaderBackColor = Color.FromArgb(200, 216, 212),
        DataGridHeaderForeColor = Color.FromArgb(33, 48, 52),
        DataGridSelectionBackColor = Color.FromArgb(56, 103, 115),
        DataGridSelectionForeColor = Color.FromArgb(235, 242, 240),
        DataGridAlternatingRowColor = Color.FromArgb(230, 238, 235),
        ReadOnlyBackColor = Color.FromArgb(225, 235, 230),
        ReadOnlyForeColor = Color.FromArgb(33, 48, 52)
    };

    public static void ApplyTheme(Form form, ThemeType themeType)
    {
        var theme = GetTheme(themeType);
        EnsureTitleBarHooks(form);
        HookedForms[form] = themeType;
        ApplyDwmTitleBar(form, theme);
        ApplyThemeToForm(form, theme);
        ApplyDwmTitleBarLater(form, theme);
        if (form is Form { IsMdiContainer: true } mdiParent)
            foreach (Form child in mdiParent.MdiChildren)
            {
                EnsureTitleBarHooks(child);
                HookedForms[child] = themeType;
                ApplyDwmTitleBar(child, theme);
                ApplyThemeToForm(child, theme);
                ApplyDwmTitleBarLater(child, theme);
            }
    }

    private static void ApplyThemeToForm(Control control, ThemeColors theme)
    {
        switch (control)
        {
            case Form form:
                form.BackColor = theme.BackColor; form.ForeColor = theme.ForeColor; break;
            case MenuStrip menuStrip:
                menuStrip.BackColor = theme.MenuBackColor; menuStrip.ForeColor = theme.MenuForeColor;
                menuStrip.Renderer = new ThemeMenuRenderer(theme);
                ApplyThemeToMenuItems(menuStrip.Items, theme); break;
            case StatusStrip statusStrip:
                statusStrip.BackColor = theme.StatusBackColor; statusStrip.ForeColor = theme.StatusForeColor;
                if (theme == Dark)
                {
                    foreach (ToolStripItem item in statusStrip.Items)
                    {
                        item.ForeColor = theme.StatusForeColor;
                        item.BackColor = theme.StatusBackColor;
                        if (item is ToolStripStatusLabel label)
                            label.BorderSides = ToolStripStatusLabelBorderSides.None;
                    }
                    HookDarkStatusStripPaint(statusStrip, theme);
                }
                break;
            case ToolStrip toolStrip:
                toolStrip.BackColor = GetToolStripBackColor(theme); toolStrip.ForeColor = GetToolStripForeColor(theme);
                toolStrip.Renderer = new ThemeMenuRenderer(theme);
                ApplyThemeToToolStripItems(toolStrip.Items, theme); break;
            case TextBox textBox:
                textBox.BorderStyle = BorderStyle.FixedSingle;
                if (!textBox.ReadOnly)
                { textBox.BackColor = theme.TextBoxBackColor; textBox.ForeColor = theme.TextBoxForeColor; }
                else
                { textBox.BackColor = theme.ReadOnlyBackColor; textBox.ForeColor = theme.ReadOnlyForeColor; }
                break;
            case ComboBox comboBox:
                comboBox.FlatStyle = FlatStyle.Flat;
                comboBox.BackColor = theme.ComboBoxBackColor; comboBox.ForeColor = theme.ComboBoxForeColor;
                break;
            case GroupBox groupBox:
                groupBox.FlatStyle = FlatStyle.Flat;
                groupBox.BackColor = theme.BackColor; groupBox.ForeColor = theme.ForeColor;
                if (theme == Dark) HookDarkGroupBoxPaint(groupBox, theme);
                break;
            case TabControl tabControl:
                tabControl.BackColor = theme.BackColor; tabControl.ForeColor = theme.ForeColor;
                if (theme == Dark) HookDarkTabControlPaint(tabControl, theme);
                break;
            case TabPage tabPage:
                tabPage.UseVisualStyleBackColor = false;
                tabPage.BackColor = theme.BackColor; tabPage.ForeColor = theme.ForeColor; break;
            case Panel panel:
                panel.BackColor = panel.Tag as string == "GridBorder" && theme == Dark
                    ? theme.MenuBorderColor
                    : theme.BackColor;
                panel.ForeColor = theme.ForeColor; break;
            case Button button:
                button.FlatStyle = FlatStyle.Flat;
                button.BackColor = theme.BackColor; button.ForeColor = theme.ForeColor;
                if (theme == Dark)
                {
                    button.FlatAppearance.BorderColor = theme.MenuBorderColor;
                    button.FlatAppearance.MouseOverBackColor = theme.MenuBackColor;
                    button.FlatAppearance.MouseDownBackColor = theme.DropDownBackColor;
                }
                break;
            case DataGridView dataGrid:
                dataGrid.BorderStyle = BorderStyle.FixedSingle;
                dataGrid.BackgroundColor = theme.DataGridBackColor;
                dataGrid.GridColor = theme.DataGridGridColor;
                if (theme == Dark)
                {
                    dataGrid.BorderStyle = BorderStyle.None;
                    dataGrid.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;
                }
                dataGrid.DefaultCellStyle.BackColor = theme.DataGridBackColor;
                dataGrid.DefaultCellStyle.ForeColor = theme.DataGridForeColor;
                dataGrid.DefaultCellStyle.SelectionBackColor = theme.DataGridSelectionBackColor;
                dataGrid.DefaultCellStyle.SelectionForeColor = theme.DataGridSelectionForeColor;
                dataGrid.ColumnHeadersDefaultCellStyle.BackColor = theme.DataGridHeaderBackColor;
                dataGrid.ColumnHeadersDefaultCellStyle.ForeColor = theme.DataGridHeaderForeColor;
                dataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                dataGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = theme.DataGridHeaderBackColor;
                dataGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = theme.DataGridHeaderForeColor;
                dataGrid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                dataGrid.RowHeadersVisible = false;
                dataGrid.AlternatingRowsDefaultCellStyle.BackColor = theme.DataGridAlternatingRowColor;
                dataGrid.EnableHeadersVisualStyles = false;
                break;
            default:
                if (control is not MdiClient)
                { control.BackColor = theme.BackColor; control.ForeColor = theme.ForeColor; }
                break;
        }
        if (control is MdiClient mdiClient)
        {
            mdiClient.BackColor = theme.MdiClientBackColor;
            if (theme == Dark)
            {
                RemoveNativeMdiClientBorder(mdiClient);
                HookDarkMdiClientPaint(mdiClient, theme);
            }
        }
        foreach (Control child in control.Controls) ApplyThemeToForm(child, theme);
    }

    private static void HookDarkStatusStripPaint(StatusStrip statusStrip, ThemeColors theme)
    {
        if (!DarkStatusStrips.Add(statusStrip))
            return;

        statusStrip.Paint += (_, e) =>
        {
            var colors = GetTheme(LoadTheme());
            if (colors != Dark)
                return;

            using var pen = new Pen(colors.MenuBorderColor);
            e.Graphics.DrawLine(pen, 0, 0, statusStrip.Width, 0);
            foreach (ToolStripItem item in statusStrip.Items)
            {
                if (item.Bounds.Left <= 0)
                    continue;

                e.Graphics.DrawLine(pen, item.Bounds.Left - 2, 3, item.Bounds.Left - 2, statusStrip.Height - 4);
            }
        };

        statusStrip.Disposed += (_, _) => DarkStatusStrips.Remove(statusStrip);
    }

    private static void RemoveNativeMdiClientBorder(MdiClient mdiClient)
    {
        if (!mdiClient.IsHandleCreated)
            return;

        var style = GetWindowLongPtr(mdiClient.Handle, GWL_STYLE);
        var exStyle = GetWindowLongPtr(mdiClient.Handle, GWL_EXSTYLE);
        var newStyle = new nint(style.ToInt64() & ~WS_BORDER);
        var newExStyle = new nint(exStyle.ToInt64() & ~(WS_EX_CLIENTEDGE | WS_EX_WINDOWEDGE | WS_EX_STATICEDGE));

        if (newStyle != style)
            SetWindowLongPtr(mdiClient.Handle, GWL_STYLE, newStyle);
        if (newExStyle != exStyle)
            SetWindowLongPtr(mdiClient.Handle, GWL_EXSTYLE, newExStyle);

        SetWindowPos(mdiClient.Handle, IntPtr.Zero, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);
    }

    private static void HookDarkMdiClientPaint(MdiClient mdiClient, ThemeColors theme)
    {
        if (!DarkMdiClients.Add(mdiClient))
            return;

        RemoveNativeMdiClientBorder(mdiClient);
        try
        {
            mdiClient.BeginInvoke(new Action(() =>
            {
                RemoveNativeMdiClientBorder(mdiClient);
                mdiClient.Invalidate();
            }));
        }
        catch { }

        mdiClient.HandleCreated += (_, _) =>
        {
            RemoveNativeMdiClientBorder(mdiClient);
            try
            {
                mdiClient.BeginInvoke(new Action(() =>
                {
                    RemoveNativeMdiClientBorder(mdiClient);
                    mdiClient.Invalidate();
                }));
            }
            catch { }
        };

        mdiClient.Paint += (_, e) =>
        {
            var colors = GetTheme(LoadTheme());
            if (colors != Dark)
                return;

            using var pen = new Pen(colors.MenuBorderColor);
            e.Graphics.DrawRectangle(pen, 0, 0, mdiClient.Width - 1, mdiClient.Height - 1);
        };

        mdiClient.Disposed += (_, _) => DarkMdiClients.Remove(mdiClient);
    }

    private static void HookDarkGroupBoxPaint(GroupBox groupBox, ThemeColors theme)
    {
        if (!DarkGroupBoxes.Add(groupBox))
            return;

        groupBox.Paint += (_, e) =>
        {
            var colors = GetTheme(LoadTheme());
            if (colors != Dark)
                return;

            e.Graphics.Clear(colors.BackColor);
            var textSize = TextRenderer.MeasureText(groupBox.Text, groupBox.Font);
            var textBounds = new Rectangle(8, 0, textSize.Width, textSize.Height);
            var borderTop = textBounds.Height / 2;
            var borderBounds = new Rectangle(0, borderTop, groupBox.Width - 1, groupBox.Height - borderTop - 1);

            using var borderPen = new Pen(colors.MenuBorderColor);
            e.Graphics.DrawRectangle(borderPen, borderBounds);
            TextRenderer.DrawText(e.Graphics, groupBox.Text, groupBox.Font, textBounds, colors.ForeColor, colors.BackColor);
        };

        groupBox.Disposed += (_, _) => DarkGroupBoxes.Remove(groupBox);
    }

    private static void HookDarkTabControlPaint(TabControl tabControl, ThemeColors theme)
    {
        if (!DarkTabControls.Add(tabControl))
            return;

        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl.Appearance = TabAppearance.FlatButtons;
        tabControl.SizeMode = TabSizeMode.Fixed;
        tabControl.ItemSize = new Size(76, 21);
        foreach (TabPage page in tabControl.TabPages)
            page.UseVisualStyleBackColor = false;

        tabControl.Paint += (_, e) =>
        {
            var colors = GetTheme(LoadTheme());
            if (colors != Dark)
                return;

            var pageBounds = tabControl.DisplayRectangle;
            pageBounds.Inflate(2, 2);

            using var backBrush = new SolidBrush(colors.BackColor);
            e.Graphics.FillRectangle(backBrush, pageBounds);

            using var borderPen = new Pen(colors.MenuBorderColor);
            e.Graphics.DrawRectangle(borderPen, 0, tabControl.ItemSize.Height + 1, tabControl.Width - 1, tabControl.Height - tabControl.ItemSize.Height - 2);
        };

        tabControl.DrawItem += (_, e) =>
        {
            var colors = GetTheme(LoadTheme());
            var isDark = colors == Dark;
            var tabPage = tabControl.TabPages[e.Index];
            var selected = e.Index == tabControl.SelectedIndex;
            var backColor = isDark
                ? selected ? colors.BackColor : colors.MenuBackColor
                : tabPage.BackColor;
            var foreColor = isDark ? colors.ForeColor : tabPage.ForeColor;

            using var backBrush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(backBrush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, tabPage.Text, tabControl.Font, e.Bounds, foreColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (isDark)
            {
                using var borderPen = new Pen(colors.MenuBorderColor);
                e.Graphics.DrawRectangle(borderPen, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
            }
        };

        tabControl.Disposed += (_, _) => DarkTabControls.Remove(tabControl);
    }

    private static void ApplyThemeToMenuItems(ToolStripItemCollection items, ThemeColors theme)
    {
        foreach (ToolStripItem item in items)
        {
            item.BackColor = theme.MenuBackColor; item.ForeColor = theme.MenuForeColor;
            if (item is ToolStripMenuItem menuItem && menuItem.DropDownItems.Count > 0)
                ApplyThemeToMenuItems(menuItem.DropDownItems, theme);
        }
    }

    private static void ApplyThemeToToolStripItems(ToolStripItemCollection items, ThemeColors theme)
    {
        var itemBackColor = GetToolStripButtonBackColor(theme);
        var itemForeColor = GetToolStripForeColor(theme);

        foreach (ToolStripItem item in items)
        {
            item.BackColor = itemBackColor;
            item.ForeColor = itemForeColor;
            if (item is ToolStripButton button)
            {
                button.BackColor = itemBackColor;
                button.ForeColor = itemForeColor;
            }
            if (item is ToolStripDropDownItem dropDownItem && dropDownItem.DropDownItems.Count > 0)
                ApplyThemeToToolStripItems(dropDownItem.DropDownItems, theme);
        }
    }

    internal static Color GetToolStripBackColor(ThemeColors theme) =>
        theme.MenuBackColor;

    internal static Color GetToolStripButtonBackColor(ThemeColors theme) =>
        theme.MenuBackColor;

    internal static Color GetToolStripForeColor(ThemeColors theme) =>
        theme.MenuForeColor;

    public static ThemeColors GetTheme(ThemeType themeType) => themeType switch
    { ThemeType.Dark => Dark, ThemeType.Custom => Custom, _ => Light };

    private static readonly string ThemeFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crisflex_theme.json");

    public static void SaveTheme(ThemeType themeType)
    {
        try { File.WriteAllText(ThemeFilePath, System.Text.Json.JsonSerializer.Serialize(new { TemaSalvo = themeType.ToString() })); }
        catch { }
    }

    public static ThemeType LoadTheme()
    {
        try
        {
            if (!File.Exists(ThemeFilePath)) return ThemeType.Light;
            var data = System.Text.Json.JsonSerializer.Deserialize<ThemeConfig>(File.ReadAllText(ThemeFilePath));
            return data?.TemaSalvo switch { "Dark" => ThemeType.Dark, "Custom" => ThemeType.Custom, _ => ThemeType.Light };
        }
        catch { return ThemeType.Light; }
    }

    private class ThemeConfig { public string TemaSalvo { get; set; } = "Light"; }
}

public class ThemeColors
{
    public string Name { get; init; } = "Desconhecido";
    public Color BackColor { get; init; }
    public Color ForeColor { get; init; }
    public Color MenuBackColor { get; init; }
    public Color MenuForeColor { get; init; }
    public Color MenuHighlightColor { get; init; }
    public Color MenuBorderColor { get; init; }
    public Color DropDownBackColor { get; init; }
    public Color DropDownBorderColor { get; init; }
    public Color SeparatorColor { get; init; }
    public Color SelectionColor { get; init; }
    public Color SelectionForeColor { get; init; }
    public Color StatusBackColor { get; init; }
    public Color StatusForeColor { get; init; }
    public Color MdiClientBackColor { get; init; }
    public Color TextBoxBackColor { get; init; }
    public Color TextBoxForeColor { get; init; }
    public Color ComboBoxBackColor { get; init; }
    public Color ComboBoxForeColor { get; init; }
    public Color DataGridBackColor { get; init; }
    public Color DataGridForeColor { get; init; }
    public Color DataGridGridColor { get; init; }
    public Color DataGridHeaderBackColor { get; init; }
    public Color DataGridHeaderForeColor { get; init; }
    public Color DataGridSelectionBackColor { get; init; }
    public Color DataGridSelectionForeColor { get; init; }
    public Color DataGridAlternatingRowColor { get; init; }
    public Color ReadOnlyBackColor { get; init; }
    public Color ReadOnlyForeColor { get; init; }
}

internal sealed class ThemeMenuRenderer : ToolStripProfessionalRenderer
{
    private readonly ThemeColors _theme;
    public ThemeMenuRenderer(ThemeColors theme) : base(new ThemeColorTable(theme)) { _theme = theme; RoundedEdges = false; }

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        var backColor = e.ToolStrip switch
        {
            ToolStripDropDown => _theme.DropDownBackColor,
            MenuStrip => _theme.MenuBackColor,
            _ => ThemeManager.GetToolStripBackColor(_theme)
        };
        using var b = new SolidBrush(backColor);
        e.Graphics.FillRectangle(b, e.AffectedBounds);
    }

    protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
    {
        var isDark = _theme == ThemeManager.Dark;
        var baseColor = ThemeManager.GetToolStripButtonBackColor(_theme);
        var borderColor = isDark ? Color.FromArgb(100, 108, 120) : _theme.MenuBorderColor;
        var foreColor = ThemeManager.GetToolStripForeColor(_theme);
        var fillColor = e.Item.Selected || e.Item.Pressed ? _theme.MenuHighlightColor : baseColor;

        using var brush = new SolidBrush(fillColor);
        e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.Item.Size));

        using var pen = new Pen(borderColor);
        e.Graphics.DrawRectangle(pen, 0, 0, e.Item.Width - 1, e.Item.Height - 1);

        e.Item.ForeColor = foreColor;
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        if (_theme == ThemeManager.Dark && e.ToolStrip is not MenuStrip)
            e.TextColor = ThemeManager.GetToolStripForeColor(_theme);
        else if (_theme == ThemeManager.Dark)
            e.TextColor = _theme.MenuForeColor;

        base.OnRenderItemText(e);
    }

    protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
    {
        if (_theme == ThemeManager.Dark && e.ToolStrip is MenuStrip && e.Item.Alignment == ToolStripItemAlignment.Right && e.Image is not null)
        {
            using var attributes = new ImageAttributes();
            var image = e.Image;
            var matrix = new ColorMatrix(new[]
            {
                new[] { 0f, 0f, 0f, 0f, 0f },
                new[] { 0f, 0f, 0f, 0f, 0f },
                new[] { 0f, 0f, 0f, 0f, 0f },
                new[] { 0f, 0f, 0f, 1f, 0f },
                new[] { 1f, 1f, 1f, 0f, 1f }
            });
            attributes.SetColorMatrix(matrix);
            e.Graphics.DrawImage(
                image,
                e.ImageRectangle,
                0,
                0,
                image.Width,
                image.Height,
                GraphicsUnit.Pixel,
                attributes);
            return;
        }

        base.OnRenderItemImage(e);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (e.ToolStrip is not MenuStrip && e.Item is ToolStripButton or ToolStripDropDownButton or ToolStripSplitButton)
        {
            var baseColor = ThemeManager.GetToolStripButtonBackColor(_theme);
            var hoverColor = _theme.MenuHighlightColor;
            using var b = new SolidBrush(e.Item.Selected || e.Item.Pressed ? hoverColor : baseColor);
            e.Graphics.FillRectangle(b, new Rectangle(Point.Empty, e.Item.Size));
            e.Item.ForeColor = ThemeManager.GetToolStripForeColor(_theme);
            return;
        }

        if (e.Item.Selected || e.Item.Pressed)
        { using var b = new SolidBrush(_theme.MenuHighlightColor); e.Graphics.FillRectangle(b, new Rectangle(Point.Empty, e.Item.Size)); e.Item.ForeColor = _theme.SelectionForeColor; }
        else
        { using var b = new SolidBrush(_theme.MenuBackColor); e.Graphics.FillRectangle(b, new Rectangle(Point.Empty, e.Item.Size)); e.Item.ForeColor = _theme.MenuForeColor; }
    }
    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    { using var p = new Pen(_theme.SeparatorColor); int y = e.Item.Height / 2; e.Graphics.DrawLine(p, 4, y, e.Item.Width - 4, y); }
    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is MenuStrip)
        {
            using var menuBorderPen = new Pen(_theme.MenuBorderColor);
            e.Graphics.DrawLine(menuBorderPen, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
            return;
        }

        if (e.ToolStrip is ToolStrip { Parent: Form })
            return;

        using var borderPen = new Pen(_theme.MenuBorderColor);
        e.Graphics.DrawRectangle(borderPen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
    }
}

internal sealed class ThemeColorTable : ProfessionalColorTable
{
    private readonly ThemeColors _theme;
    public ThemeColorTable(ThemeColors theme) { _theme = theme; }
    public override Color MenuItemSelected => _theme.MenuHighlightColor;
    public override Color MenuItemSelectedGradientBegin => _theme.MenuHighlightColor;
    public override Color MenuItemSelectedGradientEnd => _theme.MenuHighlightColor;
    public override Color MenuItemPressedGradientBegin => _theme.MenuHighlightColor;
    public override Color MenuItemPressedGradientEnd => _theme.MenuHighlightColor;
    public override Color MenuBorder => _theme.MenuBorderColor;
    public override Color MenuItemBorder => _theme.MenuHighlightColor;
    public override Color ToolStripDropDownBackground => _theme.DropDownBackColor;
    public override Color ImageMarginGradientBegin => _theme.DropDownBackColor;
    public override Color ImageMarginGradientMiddle => _theme.DropDownBackColor;
    public override Color ImageMarginGradientEnd => _theme.DropDownBackColor;
    public override Color MenuStripGradientBegin => _theme.MenuBackColor;
    public override Color MenuStripGradientEnd => _theme.MenuBackColor;
    public override Color CheckBackground => _theme.SelectionColor;
    public override Color CheckPressedBackground => _theme.SelectionColor;
    public override Color CheckSelectedBackground => _theme.SelectionColor;
    public override Color SeparatorDark => _theme.SeparatorColor;
    public override Color SeparatorLight => _theme.SeparatorColor;
    public override Color OverflowButtonGradientBegin => _theme.MenuBackColor;
    public override Color OverflowButtonGradientEnd => _theme.MenuBackColor;
    public override Color OverflowButtonGradientMiddle => _theme.MenuBackColor;
}
