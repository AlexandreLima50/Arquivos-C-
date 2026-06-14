using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmCmCliente : Form
{
    private readonly ClienteRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Abas
    private Panel tabControl = null!;
    private Panel tabCadastro = null!, tabFormaPagto = null!, tabEmailPedido = null!;

    // ── Tab Cadastro ──
    private TextBox txtCdCli = null!, txtRazSocCli = null!, txtLogradCli = null!;
    private TextBox txtNumLogradCli = null!, txtxCpl = null!, txtBairroCli = null!;
    private TextBox txtCidadeCli = null!, txtCepCli = null!;
    private ComboBox cbUFCli = null!;
    private TextBox txtCGCCli = null!, txtInsEstCli = null!, txtFoneCli = null!;
    private TextBox txtFaxCli = null!, txtTelexCli = null!, txtConCli = null!, txtDDDCli = null!;
    private TextBox txtCodIBGEMunicipio = null!, txtCodBacen = null!, txtSiglaCli = null!, txtIndAtvCli = null!;
    private ComboBox cbTipoDoc = null!, cbIndIEDest = null!;
    private TextBox txtISUF = null!, txtIM = null!;

    // ── Tab Forma Pagto ──
    private TextBox txtLimiteCreditoCli = null!, txtTipoPrazoCli = null!;
    private TextBox txtPrazoCli = null!;
    private TextBox txtOutPrazo1Cli = null!, txtOutPrazo2Cli = null!, txtOutPrazo3Cli = null!;
    private TextBox txtIniSemPrazoCli = null!, txtPgtoSemPrazoCli = null!;
    private TextBox txtTxObsNF1 = null!, txtTxObsNF2 = null!, txtTxObsNF3 = null!, txtTxObsNF4 = null!;
    private TextBox txtNotFisCodIPI = null!, txtBCIPI = null!, txtIndPag = null!, txttPag = null!, txtcEnq = null!;

    // ── Tab Email/Pedido ──
    private TextBox txtCliEmailNFe = null!, txtCliEmailNFeCC = null!, txtNumPedCli = null!;
    private TextBox txtUserName = null!, txtDataHora = null!;

    // Grid + busca
    private GroupBox fraGrid = null!;
    private TextBox txtBusca = null!;
    private Button btnBusca = null!;
    private DataGridView grdClientes = null!;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    // ═══════════════════════════════════════════════════
    public FrmCmCliente()
    {
        _currentTheme = ThemeManager.LoadTheme();

        SuspendLayout();
        Text = "Cadastro de Cliente";
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true; MinimizeBox = true; ControlBox = true;
        ShowInTaskbar = false; KeyPreview = true;
        ClientSize = new Size(1100, 760);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        KeyPress += (_, e) => e.KeyChar = char.ToUpperInvariant(e.KeyChar);
        ResumeLayout(false); PerformLayout();

        BuildToolbar();
        BuildTabControl();
        BuildGrid();
        BuildStatusBar();
        ApplyThemeNow();

        Shown += (_, _) =>
        {
            ApplyThemeNow();
            txtCdCli.Focus();
            CarregarGrid();
        };
    }

    // OnHandleCreated removido — maximização migrada para Shown

    // ══ TEMA ══
    private void ApplyThemeNow()
    {
        _currentTheme = ThemeManager.LoadTheme();
        var th = ThemeManager.GetTheme(_currentTheme);
        BackColor = th.BackColor; ForeColor = th.ForeColor;
        AplicaTemaRecursivo(this, th);
        if (MdiParent is not null)
            foreach (Control c in MdiParent.Controls)
                if (c is MdiClient mc) mc.BackColor = th.MdiClientBackColor;
    }

    private static void AplicaTemaRecursivo(Control pai, ThemeColors th)
    {
        foreach (Control ctrl in pai.Controls)
        {
            switch (ctrl)
            {
                case TextBox tb:
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = tb.ReadOnly ? th.ReadOnlyBackColor : th.TextBoxBackColor;
                    tb.ForeColor = tb.ReadOnly ? th.ReadOnlyForeColor : th.TextBoxForeColor;
                    break;
                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = th.ComboBoxBackColor; cb.ForeColor = th.ComboBoxForeColor;
                    break;
                case Button btn:
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = th.BackColor; btn.ForeColor = th.ForeColor;
                    break;
                case GroupBox gb:
                    gb.FlatStyle = FlatStyle.Flat;
                    gb.BackColor = th.BackColor; gb.ForeColor = th.ForeColor;
                    break;
                case Panel pan:
                    pan.BackColor = pan.Tag as string == "GridBorder" && th == ThemeManager.Dark
                        ? th.MenuBorderColor
                        : th.BackColor;
                    pan.ForeColor = th.ForeColor;
                    break;
                case TabControl tc:
                    tc.BackColor = th.BackColor; tc.ForeColor = th.ForeColor;
                    foreach (TabPage tp in tc.TabPages)
                    { tp.BackColor = th.BackColor; tp.ForeColor = th.ForeColor; AplicaTemaRecursivo(tp, th); }
                    continue;
                case DataGridView dg:
                    dg.BorderStyle = BorderStyle.FixedSingle;
                    if (th == ThemeManager.Dark)
                        dg.BorderStyle = BorderStyle.None;
                    dg.BackgroundColor = th.DataGridBackColor;
                    dg.GridColor = th.DataGridGridColor;
                    dg.DefaultCellStyle.BackColor = th.DataGridBackColor;
                    dg.DefaultCellStyle.ForeColor = th.DataGridForeColor;
                    dg.DefaultCellStyle.SelectionBackColor = th.DataGridSelectionBackColor;
                    dg.DefaultCellStyle.SelectionForeColor = th.DataGridSelectionForeColor;
                    dg.ColumnHeadersDefaultCellStyle.BackColor = th.DataGridHeaderBackColor;
                    dg.ColumnHeadersDefaultCellStyle.ForeColor = th.DataGridHeaderForeColor;
                    dg.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                    dg.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                    dg.RowHeadersVisible = false;
                    dg.AlternatingRowsDefaultCellStyle.BackColor = th.DataGridAlternatingRowColor;
                    dg.EnableHeadersVisualStyles = false;
                    break;
                default:
                    ctrl.BackColor = th.BackColor; ctrl.ForeColor = th.ForeColor;
                    break;
            }
            if (ctrl is not TabControl) AplicaTemaRecursivo(ctrl, th);
        }
    }

    // ══ TOOLBAR ══
    private void BuildToolbar()
    {
        tspToolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Location = new Point(0, 0) };
        btnGravar = Btn("Gravar", Gravar); btnLimpar = Btn("Limpar", LimparTela);
        btnExcluir = Btn("Excluir", Excluir); btnSair = Btn("Sair", Close);
        btnAv1 = Btn("<<", () => Navegar(-5)); btnAv2 = Btn("<", () => Navegar(-1));
        btnAv3 = Btn(">", () => Navegar(1)); btnAv4 = Btn(">>", () => Navegar(5));
        tspToolbar.Items.AddRange([btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4]);
        Controls.Add(tspToolbar);
    }
    private static ToolStripButton Btn(string t, Action a) { var b = new ToolStripButton(t) { DisplayStyle = ToolStripItemDisplayStyle.Text }; b.Click += (_, _) => a(); return b; }

    // ══ TAB CONTROL ══
    private void BuildTabControl()
    {
        tabControl = new Panel { Location = new Point(4, 30), Size = new Size(1080, 410) };
        var btnCadastro = CriarBotaoAba("Cadastro", 0);
        var btnFormaPagto = CriarBotaoAba("Forma de Pagamento", 70);
        var btnEmailPedido = CriarBotaoAba("Email / Pedido", btnFormaPagto.Right);
        var pageArea = new Panel { Location = new Point(0, 24), Size = new Size(1080, 386), Padding = new Padding(1) };

        tabCadastro = CriarPaginaAba();
        tabCadastro.Controls.Add(BuildPainelCadastroFixo());

        tabFormaPagto = CriarPaginaAba();
        tabFormaPagto.Controls.Add(BuildPainelFormaPagto());

        tabEmailPedido = CriarPaginaAba();
        tabEmailPedido.Controls.Add(BuildPainelEmail());
        tabFormaPagto.Visible = false;
        tabEmailPedido.Visible = false;

        pageArea.Controls.Add(tabEmailPedido);
        pageArea.Controls.Add(tabFormaPagto);
        pageArea.Controls.Add(tabCadastro);

        void Selecionar(Panel page, Button selectedButton)
        {
            tabCadastro.Visible = page == tabCadastro;
            tabFormaPagto.Visible = page == tabFormaPagto;
            tabEmailPedido.Visible = page == tabEmailPedido;

            foreach (var button in new[] { btnCadastro, btnFormaPagto, btnEmailPedido })
                button.BackColor = button == selectedButton ? Color.FromArgb(48, 53, 61) : Color.FromArgb(32, 36, 42);
        }

        btnCadastro.Click += (_, _) => Selecionar(tabCadastro, btnCadastro);
        btnFormaPagto.Click += (_, _) => Selecionar(tabFormaPagto, btnFormaPagto);
        btnEmailPedido.Click += (_, _) => Selecionar(tabEmailPedido, btnEmailPedido);

        tabControl.Controls.Add(btnCadastro);
        tabControl.Controls.Add(btnFormaPagto);
        tabControl.Controls.Add(btnEmailPedido);
        tabControl.Controls.Add(pageArea);
        Selecionar(tabCadastro, btnCadastro);

        Controls.Add(tabControl);
    }

    private static Panel CriarPaginaAba()
    {
        return new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(1078, 384),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
    }

    private static Button CriarBotaoAba(string texto, int left)
    {
        var width = Math.Max(70, TextRenderer.MeasureText(texto, SystemFonts.DefaultFont).Width + 18);
        var button = new Button
        {
            Text = texto,
            Location = new Point(left, 0),
            Size = new Size(width, 24),
            FlatStyle = FlatStyle.Flat,
            TabStop = false
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(55, 60, 68);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 53, 61);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 78, 88);
        return button;
    }

    // ── PAINEL CADASTRO (TableLayoutPanel) ──
    private TableLayoutPanel BuildPainelCadastro()
    {
        var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 9, Padding = new Padding(8), AutoScroll = true };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        for (int i = 0; i < 9; i++) p.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        AddRow(p, 0, "Cliente :", out txtCdCli, 100, 5, "S", "Razão Social :", out txtRazSocCli, 400, 80, "S");
        txtCdCli.Leave += (_, _) => BuscarCliente();

        AddRow2(p, 1, "Endereço :", out txtLogradCli, 300, 50, "S", "Número :", out txtNumLogradCli, 80, 10, "S");
        var lblCpl = new Label { Text = "Compl :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(80, 21) };
        p.Controls.Add(lblCpl, 2, 1);
        txtxCpl = MkTxt("txtxCpl", 250, 60, "S");
        p.Controls.Add(txtxCpl, 3, 1);

        AddRow2(p, 2, "Bairro :", out txtBairroCli, 180, 30, "S", "Cidade :", out txtCidadeCli, 180, 60, "S");
        var fl3 = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        cbUFCli = MkCbo("cbUFCli", 65, "N", ["AC","AL","AP","AM","BA","CE","DF","ES","GO","MA","MT","MS","MG","PA","PB","PR","PE","PI","RJ","RN","RS","RO","RR","SC","SP","SE","TO"]);
        var lblCep = new Label { Text = "CEP :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(40, 21) };
        txtCepCli = MkTxt("txtCepCli", 100, 10, "S");
        txtCepCli.Leave += (_, _) => FormatarCep(txtCepCli);
        fl3.Controls.AddRange([cbUFCli, lblCep, txtCepCli]);
        p.Controls.Add(fl3, 3, 2);

        AddRow(p, 3, "CNPJ/CPF :", out txtCGCCli, 200, 18, "S", "I.Est. :", out txtInsEstCli, 200, 15, "S");
        txtCGCCli.Leave += (_, _) => ValidarDocumento();

        AddRow2(p, 4, "DDD :", out txtDDDCli, 55, 5, "S", "Telefone :", out txtFoneCli, 140, 20, "S");
        txtFoneCli.Leave += (_, _) => FormatarTelefone(txtFoneCli);
        var fl5 = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        var lblFax = new Label { Text = "Fax :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(40, 21) };
        txtFaxCli = MkTxt("txtFaxCli", 130, 20, "S");
        txtFaxCli.Leave += (_, _) => FormatarTelefone(txtFaxCli);
        var lblTel2 = new Label { Text = "Tel.2 :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(45, 21) };
        txtTelexCli = MkTxt("txtTelexCli", 130, 20, "S");
        fl5.Controls.AddRange([lblFax, txtFaxCli, lblTel2, txtTelexCli]);
        p.Controls.Add(fl5, 3, 4);

        AddRow2(p, 5, "Contato :", out txtConCli, 180, 20, "N", "Cod.IBGE :", out txtCodIBGEMunicipio, 110, 7, "S");
        var fl6 = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        var lblBacen = new Label { Text = "Cod.Bacen :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(85, 21) };
        txtCodBacen = MkTxt("txtCodBacen", 110, 4, "S");
        fl6.Controls.AddRange([lblBacen, txtCodBacen]);
        p.Controls.Add(fl6, 3, 5);

        AddRowCbo(p, 6, "Tipo Doc :", out cbTipoDoc, 170, "N", ["", "CPF", "CNPJ", "Estrangeiro"], "Tipo Contrib. :", out cbIndIEDest, 260, "N", ["", "1-Contribuinte ICMS", "2-Contribuinte Isento", "3-Não Contribuinte"]);
        cbTipoDoc.SelectedIndexChanged += (_, _) => { txtCGCCli.MaxLength = cbTipoDoc.SelectedIndex == 1 ? 14 : (cbTipoDoc.SelectedIndex == 2 ? 11 : 18); txtCGCCli.Text = ""; };

        AddRow2(p, 7, "Suframa :", out txtISUF, 220, 9, "S", "I.Mun. :", out txtIM, 200, 15, "S");
        var fl8 = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        var lblSigla = new Label { Text = "Sigla :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(50, 21) };
        txtSiglaCli = MkTxt("txtSiglaCli", 55, 4, "S");
        var lblAtivo = new Label { Text = "Ativo :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(50, 21) };
        txtIndAtvCli = MkTxt("txtIndAtvCli", 40, 1, "S");
        fl8.Controls.AddRange([lblSigla, txtSiglaCli, lblAtivo, txtIndAtvCli]);
        p.Controls.Add(fl8, 3, 7);

        return p;
    }

    private Panel BuildPainelCadastroFixo()
    {
        var p = new Panel { Dock = DockStyle.Fill, AutoScroll = false };

        AddLblFixo(p, "Cliente :", 16, 16, 90);
        txtCdCli = AddTxtFixo(p, "txtCdCli", 110, 14, 100, 5, "S");
        txtCdCli.Leave += (_, _) => BuscarCliente();

        AddLblFixo(p, "Razao Social :", 470, 16, 110);
        txtRazSocCli = AddTxtFixo(p, "txtRazSocCli", 590, 14, 400, 80, "S");

        AddLblFixo(p, "Endereco :", 16, 56, 90);
        txtLogradCli = AddTxtFixo(p, "txtLogradCli", 110, 54, 300, 50, "S");

        AddLblFixo(p, "Compl :", 470, 56, 110);
        txtxCpl = AddTxtFixo(p, "txtxCpl", 590, 54, 160, 60, "S");

        AddLblFixo(p, "Numero :", 760, 56, 70);
        txtNumLogradCli = AddTxtFixo(p, "txtNumLogradCli", 835, 54, 90, 10, "S");

        AddLblFixo(p, "Bairro :", 470, 96, 110);
        txtBairroCli = AddTxtFixo(p, "txtBairroCli", 590, 94, 180, 30, "S");

        AddLblFixo(p, "Cidade :", 16, 136, 90);
        txtCidadeCli = AddTxtFixo(p, "txtCidadeCli", 110, 134, 210, 60, "S");

        AddLblFixo(p, "UF :", 330, 136, 35);
        cbUFCli = AddCboFixo(p, "cbUFCli", 370, 134, 65, "N",
            ["AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO"]);

        AddLblFixo(p, "CEP :", 450, 136, 55);
        txtCepCli = AddTxtFixo(p, "txtCepCli", 510, 134, 120, 10, "S");
        txtCepCli.Leave += (_, _) => FormatarCep(txtCepCli);

        AddLblFixo(p, "CNPJ/CPF :", 640, 136, 90);
        txtCGCCli = AddTxtFixo(p, "txtCGCCli", 735, 134, 170, 18, "S");
        txtCGCCli.Leave += (_, _) => ValidarDocumento();

        AddLblFixo(p, "I.Est. :", 16, 176, 90);
        txtInsEstCli = AddTxtFixo(p, "txtInsEstCli", 110, 174, 170, 15, "S");

        AddLblFixo(p, "DDD :", 470, 176, 110);
        txtDDDCli = AddTxtFixo(p, "txtDDDCli", 590, 174, 60, 5, "S");

        AddLblFixo(p, "Telefone :", 16, 216, 90);
        txtFoneCli = AddTxtFixo(p, "txtFoneCli", 110, 214, 170, 20, "S");
        txtFoneCli.Leave += (_, _) => FormatarTelefone(txtFoneCli);

        AddLblFixo(p, "Fax :", 470, 216, 110);
        txtFaxCli = AddTxtFixo(p, "txtFaxCli", 590, 214, 140, 20, "S");
        txtFaxCli.Leave += (_, _) => FormatarTelefone(txtFaxCli);

        AddLblFixo(p, "Tel.2 :", 735, 216, 55);
        txtTelexCli = AddTxtFixo(p, "txtTelexCli", 795, 214, 140, 20, "S");

        AddLblFixo(p, "Contato :", 16, 256, 90);
        txtConCli = AddTxtFixo(p, "txtConCli", 110, 254, 180, 20, "N");

        AddLblFixo(p, "Cod.IBGE :", 470, 256, 110);
        txtCodIBGEMunicipio = AddTxtFixo(p, "txtCodIBGEMunicipio", 590, 254, 110, 7, "S");

        AddLblFixo(p, "Cod.Bacen :", 710, 256, 90);
        txtCodBacen = AddTxtFixo(p, "txtCodBacen", 805, 254, 110, 4, "S");

        AddLblFixo(p, "Tipo Doc :", 16, 296, 90);
        cbTipoDoc = AddCboFixo(p, "cbTipoDoc", 110, 294, 170, "N", ["", "CPF", "CNPJ", "Estrangeiro"]);
        cbTipoDoc.SelectedIndexChanged += (_, _) =>
        {
            txtCGCCli.MaxLength = cbTipoDoc.SelectedIndex == 1 ? 14 : (cbTipoDoc.SelectedIndex == 2 ? 11 : 18);
            txtCGCCli.Text = "";
        };

        AddLblFixo(p, "Tipo Contrib. :", 470, 296, 110);
        cbIndIEDest = AddCboFixo(p, "cbIndIEDest", 590, 294, 260, "N", ["", "1-Contribuinte ICMS", "2-Contribuinte Isento", "3-Nao Contribuinte"]);

        AddLblFixo(p, "Suframa :", 16, 336, 90);
        txtISUF = AddTxtFixo(p, "txtISUF", 110, 334, 220, 9, "S");

        AddLblFixo(p, "I.Mun. :", 470, 336, 110);
        txtIM = AddTxtFixo(p, "txtIM", 590, 334, 200, 15, "S");

        AddLblFixo(p, "Sigla :", 800, 336, 60);
        txtSiglaCli = AddTxtFixo(p, "txtSiglaCli", 865, 334, 70, 4, "S");

        AddLblFixo(p, "Ativo :", 945, 336, 50);
        txtIndAtvCli = AddTxtFixo(p, "txtIndAtvCli", 1000, 334, 50, 1, "S");

        return p;
    }

    // ── PAINEL FORMA DE PAGAMENTO ──
    private TableLayoutPanel BuildPainelFormaPagto()
    {
        var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 8, Padding = new Padding(8), AutoScroll = true };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 8; i++) p.RowStyles.Add(new RowStyle(i >= 1 && i <= 3 ? SizeType.AutoSize : SizeType.Absolute, 42));

        var fl0 = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        p.Controls.Add(new Label { Text = "Limite de Crédito :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(125, 21) }, 0, 0);
        txtLimiteCreditoCli = MkTxt("txtLimiteCreditoCli", 120, 5, "S");
        var lTp = new Label { Text = "Tipo de Pagto :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(110, 21) };
        txtTipoPrazoCli = MkTxt("txtTipoPrazoCli", 120, 5, "S");
        txtPrazoCli = MkTxt("txtPrazoCli", 100, 5, "S"); txtPrazoCli.Visible = false;
        fl0.Controls.AddRange([txtLimiteCreditoCli, lTp, txtTipoPrazoCli, txtPrazoCli]);
        p.Controls.Add(fl0, 1, 0);

        AddGB(p, 1, "Outros Prazos", 990, 70, gb => {
            var fl = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            fl.Controls.Add(new Label { Text = "Prazo 1", TextAlign = ContentAlignment.MiddleRight, Size = new Size(55, 21) });
            txtOutPrazo1Cli = MkTxt("txtOutPrazo1Cli", 160, 5, "S"); fl.Controls.Add(txtOutPrazo1Cli);
            fl.Controls.Add(new Label { Text = "Prazo 2", TextAlign = ContentAlignment.MiddleRight, Size = new Size(55, 21) });
            txtOutPrazo2Cli = MkTxt("txtOutPrazo2Cli", 160, 5, "S"); fl.Controls.Add(txtOutPrazo2Cli);
            fl.Controls.Add(new Label { Text = "Prazo 3", TextAlign = ContentAlignment.MiddleRight, Size = new Size(55, 21) });
            txtOutPrazo3Cli = MkTxt("txtOutPrazo3Cli", 160, 5, "S"); fl.Controls.Add(txtOutPrazo3Cli);
            gb.Controls.Add(fl);
        });

        AddGB(p, 2, "Semana", 600, 90, gb => {
            var fl = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            fl.Controls.Add(new Label { Text = "Começa", TextAlign = ContentAlignment.MiddleRight, Size = new Size(55, 21) });
            txtIniSemPrazoCli = MkTxt("txtIniSemPrazoCli", 100, 5, "S"); fl.Controls.Add(txtIniSemPrazoCli);
            fl.Controls.Add(new Label { Text = "Pagamento", TextAlign = ContentAlignment.MiddleRight, Size = new Size(75, 21) });
            txtPgtoSemPrazoCli = MkTxt("txtPgtoSemPrazoCli", 100, 5, "S"); fl.Controls.Add(txtPgtoSemPrazoCli);
            gb.Controls.Add(fl);
        });

        AddGB(p, 3, "Complemento na NF", 990, 140, gb => {
            var fl = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            var r1 = new FlowLayoutPanel { AutoSize = true, WrapContents = false }; r1.Controls.Add(new Label { Text = "Obs NF1", Size = new Size(60, 21) }); txtTxObsNF1 = MkTxt("txtTxObsNF1", 850, 60); r1.Controls.Add(txtTxObsNF1); fl.Controls.Add(r1);
            var r2 = new FlowLayoutPanel { AutoSize = true, WrapContents = false }; r2.Controls.Add(new Label { Text = "Obs NF2", Size = new Size(60, 21) }); txtTxObsNF2 = MkTxt("txtTxObsNF2", 850, 60); r2.Controls.Add(txtTxObsNF2); fl.Controls.Add(r2);
            var r3 = new FlowLayoutPanel { AutoSize = true, WrapContents = false }; r3.Controls.Add(new Label { Text = "Obs NF3", Size = new Size(60, 21) }); txtTxObsNF3 = MkTxt("txtTxObsNF3", 850, 60); r3.Controls.Add(txtTxObsNF3); fl.Controls.Add(r3);
            gb.Controls.Add(fl);
        });

        var lblIpi = new Label { Text = "CST IPI :", TextAlign = ContentAlignment.MiddleRight, AutoSize = true };
        p.Controls.Add(lblIpi, 0, 4); txtNotFisCodIPI = MkTxt("txtNotFisCodIPI", 350, 10); p.Controls.Add(txtNotFisCodIPI, 1, 4);
        var lblBc = new Label { Text = "Com BC :", TextAlign = ContentAlignment.MiddleRight, AutoSize = true };
        p.Controls.Add(lblBc, 2, 4); txtBCIPI = MkTxt("txtBCIPI", 60, 1); p.Controls.Add(txtBCIPI, 3, 4);

        p.Controls.Add(new Label { Text = "Enquadramento :", TextAlign = ContentAlignment.MiddleRight, AutoSize = true }, 0, 5);
        txtcEnq = MkTxt("txtcEnq", 350, 10, ""); p.Controls.Add(txtcEnq, 1, 5);

        var fl6 = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        p.Controls.Add(new Label { Text = "Ind.Pagam. :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(90, 21) }, 0, 6);
        txtIndPag = MkTxt("txtIndPag", 40, 1, ""); fl6.Controls.Add(txtIndPag);
        fl6.Controls.Add(new Label { Text = "0-Vista 1-Prazo", Size = new Size(120, 21) });
        fl6.Controls.Add(new Label { Text = "Tipo Pagto :", TextAlign = ContentAlignment.MiddleRight, Size = new Size(80, 21) });
        txttPag = MkTxt("txttPag", 300, 10, ""); fl6.Controls.Add(txttPag);
        p.Controls.Add(fl6, 1, 6);

        return p;
    }

    // ── PAINEL EMAIL/PEDIDO ──
    private TableLayoutPanel BuildPainelEmail()
    {
        var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(8), AutoScroll = true };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        p.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        p.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        p.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        p.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        p.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        p.Controls.Add(new Label { Text = "Email NFe :", TextAlign = ContentAlignment.MiddleRight }, 0, 0);
        txtCliEmailNFe = MkTxt("txtCliEmailNFe", 850, 200, ""); txtCliEmailNFe.Multiline = true; txtCliEmailNFe.Height = 70; txtCliEmailNFe.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        p.Controls.Add(txtCliEmailNFe, 1, 0);
        p.Controls.Add(new Label { Text = "CC :", TextAlign = ContentAlignment.MiddleRight }, 0, 1);
        txtCliEmailNFeCC = MkTxt("txtCliEmailNFeCC", 850, 200, ""); txtCliEmailNFeCC.Multiline = true; txtCliEmailNFeCC.Height = 70; txtCliEmailNFeCC.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        p.Controls.Add(txtCliEmailNFeCC, 1, 1);
        p.Controls.Add(new Label { Text = "Pedido :", TextAlign = ContentAlignment.MiddleRight }, 0, 2);
        txtNumPedCli = MkTxt("txtNumPedCli", 600, 20, "N"); p.Controls.Add(txtNumPedCli, 1, 2);
        p.Controls.Add(new Label { Text = "Responsável :", TextAlign = ContentAlignment.MiddleRight }, 0, 3);
        txtUserName = MkTxt("txtUserName", 300, 15, ""); txtUserName.ReadOnly = true; p.Controls.Add(txtUserName, 1, 3);
        p.Controls.Add(new Label { Text = "Data :", TextAlign = ContentAlignment.MiddleRight }, 0, 4);
        txtDataHora = MkTxt("txtDataHora", 300, 10, ""); txtDataHora.ReadOnly = true; p.Controls.Add(txtDataHora, 1, 4);
        return p;
    }

    // ══ HELPERS ══
    private static TextBox MkTxt(string name, int w, int max, string tag = "S")
    { var t = new TextBox { Name = name, Width = w, MaxLength = max, Tag = tag, BorderStyle = BorderStyle.FixedSingle }; t.GotFocus += (_, _) => t.SelectAll(); return t; }
    private static ComboBox MkCbo(string name, int w, string tag, string[] itens)
    { var c = new ComboBox { Name = name, Width = w, Tag = tag, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat }; c.Items.AddRange(itens); return c; }
    private static void AddRow(TableLayoutPanel p, int r, string l1, out TextBox t1, int w1, int m1, string tg1, string l2, out TextBox t2, int w2, int m2, string tg2)
    { p.Controls.Add(new Label { Text = l1, TextAlign = ContentAlignment.MiddleRight, AutoSize = true }, 0, r); t1 = MkTxt("txt" + l1.Replace(" ", "").Replace(":", "").Replace(".", ""), w1, m1, tg1); p.Controls.Add(t1, 1, r); if (!string.IsNullOrEmpty(l2)) { p.Controls.Add(new Label { Text = l2, TextAlign = ContentAlignment.MiddleRight, AutoSize = true }, 2, r); t2 = MkTxt("", w2, m2, tg2); p.Controls.Add(t2, 3, r); } else t2 = null!; }
    private static void AddRow2(TableLayoutPanel p, int r, string l1, out TextBox t1, int w1, int m1, string tg1, string l2, out TextBox t2, int w2, int m2, string tg2)
    { p.Controls.Add(new Label { Text = l1, TextAlign = ContentAlignment.MiddleRight, AutoSize = true }, 0, r); t1 = MkTxt("", w1, m1, tg1); p.Controls.Add(t1, 1, r); p.Controls.Add(new Label { Text = l2, TextAlign = ContentAlignment.MiddleRight, AutoSize = true }, 2, r); t2 = MkTxt("", w2, m2, tg2); p.Controls.Add(t2, 3, r); }
    private static void AddRowCbo(TableLayoutPanel p, int r, string l1, out ComboBox c1, int w1, string tg1, string[] it1, string l2, out ComboBox c2, int w2, string tg2, string[] it2)
    { p.Controls.Add(new Label { Text = l1, TextAlign = ContentAlignment.MiddleRight, AutoSize = true }, 0, r); c1 = MkCbo("", w1, tg1, it1); p.Controls.Add(c1, 1, r); p.Controls.Add(new Label { Text = l2, TextAlign = ContentAlignment.MiddleRight, AutoSize = true }, 2, r); c2 = MkCbo("", w2, tg2, it2); p.Controls.Add(c2, 3, r); }
    private static void AddGB(TableLayoutPanel p, int r, string title, int w, int h, Action<GroupBox> build)
    { var gb = new GroupBox { Text = title, Width = w, Height = h, FlatStyle = FlatStyle.Flat }; build(gb); p.Controls.Add(gb, 1, r); p.SetColumnSpan(gb, p.ColumnCount > 1 ? p.ColumnCount - 1 : 1); }

    // ══ GRID ══
    private static Label AddLblFixo(Control parent, string text, int x, int y, int w)
    {
        var label = new Label { Text = text, Location = new Point(x, y), Size = new Size(w, 21), TextAlign = ContentAlignment.MiddleRight };
        parent.Controls.Add(label);
        return label;
    }

    private static TextBox AddTxtFixo(Control parent, string name, int x, int y, int w, int max, string tag)
    {
        var textBox = MkTxt(name, w, max, tag);
        textBox.Location = new Point(x, y);
        textBox.Size = new Size(w, 23);
        parent.Controls.Add(textBox);
        return textBox;
    }

    private static ComboBox AddCboFixo(Control parent, string name, int x, int y, int w, string tag, string[] itens)
    {
        var comboBox = MkCbo(name, w, tag, itens);
        comboBox.Location = new Point(x, y);
        comboBox.Size = new Size(w, 23);
        parent.Controls.Add(comboBox);
        return comboBox;
    }

    private void BuildGrid()
    {
        fraGrid = new GroupBox { Text = "", Location = new Point(4, 446), Size = new Size(1080, 247), FlatStyle = FlatStyle.Flat, Font = new Font("Tahoma", 8.25f, FontStyle.Bold) };
        var lblBusca = new Label { Text = "Busca :", Location = new Point(8, 18), Size = new Size(50, 21), Font = new Font("Tahoma", 8.25f, FontStyle.Regular) };
        txtBusca = new TextBox { Location = new Point(60, 16), Width = 380, MaxLength = 100, BorderStyle = BorderStyle.FixedSingle };
        btnBusca = new Button { Text = "🔍", Location = new Point(450, 14), Size = new Size(35, 24), FlatStyle = FlatStyle.Flat };
        btnBusca.Click += (_, _) => CarregarGrid();
        grdClientes = new DataGridView { Location = new Point(8, 48), Size = new Size(1060, 190), AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false, Font = new Font("Tahoma", 8.25f, FontStyle.Regular), BorderStyle = BorderStyle.FixedSingle };
        grdClientes.CellClick += GrdCellClick;
        fraGrid.Controls.AddRange([lblBusca, txtBusca, btnBusca, grdClientes]);
        Controls.Add(fraGrid);
    }

    private void GrdCellClick(object? s, DataGridViewCellEventArgs e)
    {
        try
        {
            if (e.RowIndex < 0 || grdClientes.Rows.Count == 0) return;
            var row = grdClientes.Rows[e.RowIndex]; if (row == null) return;
            var cell = row.Cells["CdCli"]; if (cell?.Value == null) return;
            var cod = cell.Value.ToString()!.Trim(); if (string.IsNullOrEmpty(cod)) return;
            var cli = _repo.BuscarPorCodigo(cod); if (cli == null) { stbLabel.Text = "Cliente não encontrado."; return; }
            PreencherTudo(cli);
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private static void TrySet(TextBox? tb, string? v) { if (tb == null) return; try { tb.Text = v ?? ""; } catch { } }
    private static void TrySetCbo(ComboBox? cb, string? v) { if (cb == null || string.IsNullOrEmpty(v)) return; try { cb.SelectedItem = v; } catch { } }

    // ══ STATUS ══
    private void BuildStatusBar()
    { stbBar = new StatusStrip { SizingGrip = false }; stbLabel = new ToolStripStatusLabel { Spring = true, Text = "Pronto", TextAlign = ContentAlignment.MiddleLeft }; stbBar.Items.Add(stbLabel); Controls.Add(stbBar); }

    // ═══════════════════════════ CRUD ═══════════════════════════
    private void CarregarGrid()
    {
        try
        {
            var lista = string.IsNullOrWhiteSpace(txtBusca.Text) ? _repo.ListarTodos() : _repo.Buscar(txtBusca.Text);
            grdClientes.DataSource = null; grdClientes.DataSource = lista;
            if (grdClientes.Columns.Count == 0) return;
            grdClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            foreach (DataGridViewColumn col in grdClientes.Columns) col.Visible = col.Name is "CdCli" or "RazSocCli" or "CGCCli" or "CidadeCli" or "UFCli";
            SafeCol("CdCli", "Código", 70); SafeCol("RazSocCli", "Razão Social", 380); SafeCol("CGCCli", "CNPJ/CPF", 180); SafeCol("CidadeCli", "Cidade", 200); SafeCol("UFCli", "UF", 50);
            stbLabel.Text = $"{(lista?.Count ?? 0)} registro(s).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }
    private void SafeCol(string n, string h, int w) { try { var c = grdClientes.Columns[n]; if (c != null) { c.HeaderText = h; c.Width = w; c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; } } catch { } }

    private void BuscarCliente()
    {
        if (string.IsNullOrWhiteSpace(txtCdCli.Text)) return;
        try { var c = _repo.BuscarPorCodigo(txtCdCli.Text); if (c == null) { MessageBox.Show("Cliente não localizado ...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); LimparTela(); return; } PreencherTudo(c); }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void PreencherTudo(Cliente c)
    {
        TrySet(txtCdCli, c.CdCli); TrySet(txtRazSocCli, c.RazSocCli); TrySet(txtLogradCli, c.LogradCli); TrySet(txtNumLogradCli, c.NumLogradCli);
        TrySet(txtxCpl, c.xCpl); TrySet(txtBairroCli, c.BairroCli); TrySet(txtCidadeCli, c.CidadeCli); TrySet(txtCepCli, c.CepCli);
        TrySetCbo(cbUFCli, c.UFCli); TrySet(txtCGCCli, c.CGCCli); TrySet(txtInsEstCli, c.InsEstCli); TrySet(txtFoneCli, c.FoneCli);
        TrySet(txtFaxCli, c.FaxCli); TrySet(txtTelexCli, c.TelexCli); TrySet(txtConCli, c.ConCli); TrySet(txtDDDCli, c.DDDCli);
        TrySet(txtCodIBGEMunicipio, c.CodIBGEMunicipio); TrySet(txtCodBacen, c.CodBacen); TrySet(txtSiglaCli, c.SiglaCli); TrySet(txtIndAtvCli, c.IndAtvCli);
        TrySetCbo(cbTipoDoc, c.TipoDoc); TrySetCbo(cbIndIEDest, c.IndIEDest); TrySet(txtISUF, c.ISUF); TrySet(txtIM, c.IM);
        TrySet(txtLimiteCreditoCli, c.LimiteCreditoCli?.ToString()); TrySet(txtTipoPrazoCli, c.TipoPrazoCli); TrySet(txtPrazoCli, c.PrazoCli);
        TrySet(txtOutPrazo1Cli, c.OutPrazo1Cli); TrySet(txtOutPrazo2Cli, c.OutPrazo2Cli); TrySet(txtOutPrazo3Cli, c.OutPrazo3Cli);
        TrySet(txtIniSemPrazoCli, c.IniSemPrazoCli); TrySet(txtPgtoSemPrazoCli, c.PgtoSemPrazoCli);
        TrySet(txtTxObsNF1, c.TxObsNF1); TrySet(txtTxObsNF2, c.TxObsNF2); TrySet(txtTxObsNF3, c.TxObsNF3); TrySet(txtTxObsNF4, c.TxObsNF4);
        TrySet(txtNotFisCodIPI, c.NotFisCodIPI); TrySet(txtBCIPI, c.BCIPI); TrySet(txtIndPag, c.IndPag); TrySet(txttPag, c.tPag); TrySet(txtcEnq, c.cEnq);
        TrySet(txtCliEmailNFe, c.TxCliEmailNFe); TrySet(txtCliEmailNFeCC, c.TxCliEmailNFeCC); TrySet(txtNumPedCli, c.TxNumPedCli);
        TrySet(txtUserName, c.UserName); TrySet(txtDataHora, c.DataHora?.ToString("dd/MM/yyyy HH:mm"));
    }

    private void LimparTela()
    {
        foreach (var tp in new[] { tabCadastro, tabFormaPagto, tabEmailPedido }) foreach (Control c in AllCtrls(tp)) if (c is TextBox tb && tb.Name != "txtCdCli") tb.Text = "";
        txtCdCli.Text = ""; txtCdCli.Focus(); CarregarGrid();
    }
    private static IEnumerable<Control> AllCtrls(Control p) { foreach (Control c in p.Controls) { yield return c; if (c is not TabControl) foreach (var f in AllCtrls(c)) yield return f; } }

    private void Gravar()
    {
        if (!ValidationHelpers.VerificaTela(txtCdCli, "Código")) return; if (!ValidationHelpers.VerificaTela(txtRazSocCli, "Razão Social")) return;
        if (!ValidationHelpers.ProcuraVermelho(this)) return; ValidarDocumento(); if (!ValidationHelpers.ProcuraVermelho(this)) return;
        try { var c = LerCliente(); if (_repo.Existe(c.CdCli)) _repo.Atualizar(c); else _repo.Inserir(c); MessageBox.Show("Cliente gravado com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information); LimparTela(); }
        catch (Exception ex) { MessageBox.Show("Erro ao gravar: " + ex.Message, "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
    private void Excluir()
    { if (string.IsNullOrWhiteSpace(txtCdCli.Text)) return; try { _repo.Excluir(txtCdCli.Text); MessageBox.Show("Excluído.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information); LimparTela(); } catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message, "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); } }

    private Cliente LerCliente() => new()
    {
        CdCli = txtCdCli.Text, RazSocCli = txtRazSocCli.Text, LogradCli = txtLogradCli.Text,
        NumLogradCli = txtNumLogradCli.Text, xCpl = txtxCpl.Text, BairroCli = txtBairroCli.Text,
        CidadeCli = txtCidadeCli.Text, UFCli = cbUFCli.SelectedItem?.ToString() ?? "", CepCli = txtCepCli.Text,
        CGCCli = txtCGCCli.Text, InsEstCli = txtInsEstCli.Text, FoneCli = txtFoneCli.Text, FaxCli = txtFaxCli.Text,
        TelexCli = txtTelexCli.Text, ConCli = txtConCli.Text, DDDCli = txtDDDCli.Text,
        CodIBGEMunicipio = txtCodIBGEMunicipio.Text, CodBacen = txtCodBacen.Text, SiglaCli = txtSiglaCli.Text, IndAtvCli = txtIndAtvCli.Text,
        TipoDoc = cbTipoDoc.SelectedItem?.ToString() ?? "", IndIEDest = cbIndIEDest.SelectedItem?.ToString() ?? "",
        ISUF = txtISUF.Text, IM = txtIM.Text,
        LimiteCreditoCli = ParseDec(txtLimiteCreditoCli.Text), TipoPrazoCli = txtTipoPrazoCli.Text, PrazoCli = txtPrazoCli.Text,
        OutPrazo1Cli = txtOutPrazo1Cli.Text, OutPrazo2Cli = txtOutPrazo2Cli.Text, OutPrazo3Cli = txtOutPrazo3Cli.Text,
        IniSemPrazoCli = txtIniSemPrazoCli.Text, PgtoSemPrazoCli = txtPgtoSemPrazoCli.Text,
        TxObsNF1 = txtTxObsNF1.Text, TxObsNF2 = txtTxObsNF2.Text, TxObsNF3 = txtTxObsNF3.Text, TxObsNF4 = txtTxObsNF4.Text,
        NotFisCodIPI = txtNotFisCodIPI.Text, BCIPI = txtBCIPI.Text, IndPag = txtIndPag.Text, tPag = txttPag.Text, cEnq = txtcEnq.Text,
        TxCliEmailNFe = txtCliEmailNFe.Text, TxCliEmailNFeCC = txtCliEmailNFeCC.Text, TxNumPedCli = txtNumPedCli.Text,
        UserName = SessionManager.Ini.Usuario, DataHora = DateTime.Now
    };

    private void Navegar(int passos)
    {
        var cd = string.IsNullOrWhiteSpace(txtCdCli.Text) ? (passos > 0 ? "" : "ZZZZZ") : txtCdCli.Text;
        try { var lista = passos > 0 ? _repo.ListarAPartir(cd, passos > 1 ? passos - 1 : 0) : _repo.ListarAte(cd, passos < -1 ? -passos - 1 : 0); if (lista.Count > 0) { txtCdCli.Text = lista[0].CdCli; BuscarCliente(); } else stbLabel.Text = "Fim da seleção"; }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    private void ValidarDocumento()
    {
        var doc = StringHelpers.SomenteNumeros(txtCGCCli.Text); if (string.IsNullOrEmpty(doc)) return;
        if (doc.Length == 14) { if (DocumentValidators.ValidaCNPJ(doc)) { txtCGCCli.Text = StringHelpers.FormatarCnpj(doc); txtCGCCli.BackColor = SystemColors.Window; } else { txtCGCCli.BackColor = Color.Red; txtCGCCli.ForeColor = Color.White; } }
        else if (doc.Length == 11) { if (DocumentValidators.ValidaCPF(doc)) { txtCGCCli.Text = StringHelpers.FormatarCpf(doc); txtCGCCli.BackColor = SystemColors.Window; } else { txtCGCCli.BackColor = Color.Red; txtCGCCli.ForeColor = Color.White; } }
    }
    private static void FormatarTelefone(TextBox t) { var n = StringHelpers.SomenteNumeros(t.Text); if (n.Length == 10) t.Text = $"({n[..2]}) {n[2..6]}-{n[6..]}"; else if (n.Length == 11) t.Text = $"({n[..2]}) {n[2..7]}-{n[7..]}"; }
    private static void FormatarCep(TextBox t) { var n = StringHelpers.SomenteNumeros(t.Text); if (n.Length == 8) t.Text = $"{n[..5]}-{n[5..]}"; }
    private static decimal? ParseDec(string? s) => string.IsNullOrWhiteSpace(s) ? null : decimal.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : null;
}
