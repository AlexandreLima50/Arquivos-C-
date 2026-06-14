using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

/// <summary>
/// Cadastro de Produtos — migrado do CmProduto.frm (VB6).
/// MDI Child com CRUD completo, navegação, busca híbrida e ComboBox de Unidade de Medida.
/// </summary>
public partial class FrmCmProduto : Form
{
    private readonly ProdutoRepository _repo = new();
    private readonly UnidadeMedidaRepository _undRepo = new();
    private ThemeManager.ThemeType _currentTheme;

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Frame Cadastro
    private GroupBox fraProduto = null!;

    // Campos
    private TextBox txtSubProcesso = null!, txtCdPro = null!, txtDscPro = null!;
    private TextBox txtNumPecaPro = null!, txtIndAtvPro = null!;
    private ComboBox cbCdUndMed = null!;
    private ComboBox cbCdCliPro = null!, cbCdGrpPro = null!;
    private ComboBox cbCdClaFisPro = null!, cbNumCtaPro = null!;
    private ComboBox cbCdFer = null!, cbCdCpPro = null!, cbTipo = null!;
    private TextBox txtPesLiqUniPro = null!, txtPesBruUniPro = null!;
    private TextBox txtCompPro = null!, txtNumCavPro = null!;
    private TextBox txtPreVenPro = null!, txtAliICMPro = null!, txtAliIPIPro = null!;
    private TextBox txtCdBarraPro = null!, txtQtdePorEmbalagem = null!;
    private TextBox txtDesenvolv = null!, txtPreRebarba = null!;
    private TextBox txtPreVenProDol = null!;
    private Label lblDscUndMed = null!, lblDscCli = null!, lblDscGrpPro = null!;
    private Label lblDscClaFis = null!, lblDscCta = null!, lblDscFer = null!;
    private Label lblUsuario = null!, lblDtUltVenPro = null!, lblDtPriVenPro = null!, lblPrePriVenPro = null!;

    // Grid + busca
    private GroupBox fraGrid = null!;
    private TextBox txtBusca = null!;
    private Button btnBusca = null!;
    private DataGridView grdProdutos = null!;

    // Status
    private StatusStrip stbNote = null!;
    private ToolStripStatusLabel stbPanel1 = null!;

    public FrmCmProduto()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeForm();
        InitializeToolbar();
        InitializeProdutoFrame();
        InitializeGridFrame();
        InitializeStatusBar();
        Load += async (_, _) =>
        {
            await CarregarUnidadesMedida();
            txtCdPro.Focus();
            CarregarGrid();
        };
    }

    #region Form

    private void InitializeForm()
    {
        SuspendLayout();
        Text = "Cadastro de Produto";
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true; MinimizeBox = true; ControlBox = true;
        ShowInTaskbar = false; KeyPreview = true;
        ClientSize = new Size(1100, 760);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        KeyPress += (_, e) => { e.KeyChar = char.ToUpperInvariant(e.KeyChar); };
        ResumeLayout(false); PerformLayout();
        AutoSize = false;
    }

    #endregion

    #region Toolbar

    private void InitializeToolbar()
    {
        tspToolbar = new ToolStrip { Name = "tspToolbar", GripStyle = ToolStripGripStyle.Hidden, Location = new Point(0, 0) };
        btnGravar = MkBtn("Gravar", Gravar);
        btnLimpar = MkBtn("Limpar", () => LimparTela());
        btnExcluir = MkBtn("Excluir", Excluir);
        btnSair = MkBtn("Sair", () => Close());
        btnAv1 = MkBtn("<<", () => Navegar(-5));
        btnAv2 = MkBtn("<", () => Navegar(-1));
        btnAv3 = MkBtn(">", () => Navegar(1));
        btnAv4 = MkBtn(">>", () => Navegar(5));
        tspToolbar.Items.AddRange([btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4]);
        Controls.Add(tspToolbar);
    }

    private static ToolStripButton MkBtn(string text, Action action)
    {
        var b = new ToolStripButton(text) { DisplayStyle = ToolStripItemDisplayStyle.Text };
        b.Click += (_, _) => action();
        return b;
    }

    #endregion

    #region Frame Produto

    private void InitializeProdutoFrame()
    {
        fraProduto = new GroupBox
        {
            Text = "Cadastro", Location = new Point(4, 32), Size = new Size(1080, 520),
            FlatStyle = FlatStyle.Standard
        };

        int lxL = 6, lxF = 110, y = 10, dy = 22;

        // Linha 0: SubProcesso + Produto
        AddLine(fraProduto, "Produto :", out _, out txtCdPro, lxL, lxF, ref y, 140, 10, "S");
        // SubProcesso + descrição ao lado
        var lblSub = Lbl(fraProduto, "SubProcesso :", 260, y - dy);
        txtSubProcesso = Txt("txtSubProcesso", 370, y - dy, 60, 5, "S");
        var capturedSub = txtSubProcesso;
        capturedSub.GotFocus += (_, _) => capturedSub.SelectAll();
        fraProduto.Controls.AddRange([lblSub, capturedSub]);

        // Linha 1: Descrição
        AddLine(fraProduto, "Descrição :", out _, out txtDscPro, lxL, lxF, ref y, 600, 50, "N");

        // Linha 2: Ativo + Num.Peça Cliente
        LblAt(fraProduto, "Ativo :", lxL, y); txtIndAtvPro = Txt("txtIndAtvPro", lxF, y, 100, 1, "S"); txtIndAtvPro.ReadOnly = true; txtIndAtvPro.BackColor = SystemColors.Control;
        LblAt(fraProduto, "Num.Peça Cliente :", 320, y); txtNumPecaPro = Txt("txtNumPecaPro", 475, y, 260, 20, "S"); y += dy;

        // Linha 3: Cliente
        LblAt(fraProduto, "Cliente :", lxL, y); cbCdCliPro = Cbo("cbCdCliPro", lxF, y, 200, "N");
        lblDscCli = LblRO(fraProduto, "", 320, y, 415);
        y += dy;

        // Linha 4: Unidade Medida (ComboBox populado do banco)
        LblAt(fraProduto, "Unid.Medida :", lxL, y);
        cbCdUndMed = new ComboBox { Name = "cbCdUndMed", Location = new Point(lxF, y), Width = 200, Tag = "N", DropDownStyle = ComboBoxStyle.DropDownList };
        cbCdUndMed.DisplayMember = nameof(UnidadeMedida.CdUndMed);
        cbCdUndMed.ValueMember = nameof(UnidadeMedida.CdUndMed);
        ConfigurarComboEscuro(cbCdUndMed);
        cbCdUndMed.SelectedIndexChanged += (_, _) =>
        {
            if (cbCdUndMed.SelectedItem is UnidadeMedida um) lblDscUndMed.Text = um.DscUndMed ?? "";
        };
        fraProduto.Controls.Add(cbCdUndMed);
        lblDscUndMed = LblRO(fraProduto, "", 320, y, 415);
        y += dy;

        // Linha 5: Grupo
        LblAt(fraProduto, "Grupo :", lxL, y); cbCdGrpPro = Cbo("cbCdGrpPro", lxF, y, 200, "N");
        lblDscGrpPro = LblRO(fraProduto, "", 320, y, 415);
        y += dy;

        // Linha 6: Classificação Fiscal
        LblAt(fraProduto, "Classif.Fiscal :", lxL, y); cbCdClaFisPro = Cbo("cbCdClaFisPro", lxF, y, 200, "N");
        lblDscClaFis = LblRO(fraProduto, "", 320, y, 415);
        y += dy;

        // Linha 7: Conta Contábil
        LblAt(fraProduto, "Conta Contábil :", lxL, y); cbNumCtaPro = Cbo("cbNumCtaPro", lxF, y, 200, "N");
        lblDscCta = LblRO(fraProduto, "", 320, y, 415);
        y += dy;

        // Linha 8: Matriz/Molde
        LblAt(fraProduto, "Matriz/Molde :", lxL, y); cbCdFer = Cbo("cbCdFer", lxF, y, 200, "N");
        lblDscFer = LblRO(fraProduto, "", 320, y, 415);
        y += dy;

        // Linha 9: No.Cavidades + Comprimento
        LblAt(fraProduto, "No.Cavidades :", lxL, y); txtNumCavPro = Txt("txtNumCavPro", lxF, y, 150, 15, "S"); txtNumCavPro.ReadOnly = true; txtNumCavPro.BackColor = SystemColors.Control;
        LblAt(fraProduto, "Comprimento :", 340, y); txtCompPro = Txt("txtCompPro", 475, y, 250, 15, "S"); y += dy;

        // Linha 10: Peso Borracha + Peso Peça
        LblAt(fraProduto, "Peso Borracha :", lxL, y); txtPesLiqUniPro = Txt("txtPesLiqUniPro", lxF, y, 150, 15, "S");
        LblAt(fraProduto, "Peso Peça :", 340, y); txtPesBruUniPro = Txt("txtPesBruUniPro", 475, y, 250, 15, "S"); y += dy;

        // Linha 11: Composto + Preço de Venda
        LblAt(fraProduto, "Composto :", lxL, y); cbCdCpPro = Cbo("cbCdCpPro", lxF, y, 200, "N");
        LblAt(fraProduto, "Preço de Venda :", 340, y); txtPreVenPro = Txt("txtPreVenPro", 475, y, 250, 20, "S"); y += dy;

        // Linha 12: Alíq. ICMS + Alíq. IPI
        LblAt(fraProduto, "Alíq. ICMS :", lxL, y); txtAliICMPro = Txt("txtAliICMPro", lxF, y, 150, 20, "S");
        LblAt(fraProduto, "Alíq. IPI :", 340, y); txtAliIPIPro = Txt("txtAliIPIPro", 475, y, 250, 20, "S"); y += dy;

        // Linha 13: Cód. Barra + Data Ult.Venda
        LblAt(fraProduto, "Cód. Barra :", lxL, y); txtCdBarraPro = Txt("txtCdBarraPro", lxF, y, 150, 20, "S");
        LblAt(fraProduto, "Data Ult.Venda :", 340, y); lblDtUltVenPro = LblRO(fraProduto, "", 475, y, 250); y += dy;

        // Linha 14: Qtd.p/Embal + Atualizado
        LblAt(fraProduto, "Qtd.p/Embal :", lxL, y); txtQtdePorEmbalagem = Txt("txtQtdePorEmbalagem", lxF, y, 150, 20, "S"); txtQtdePorEmbalagem.ReadOnly = true; txtQtdePorEmbalagem.BackColor = SystemColors.Control;
        LblAt(fraProduto, "Atualizado :", 340, y);
        lblUsuario = new Label { Text = "", Location = new Point(475, y), Size = new Size(250, 21), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        fraProduto.Controls.Add(lblUsuario);
        y += dy;

        // Linha 15: Tipo
        LblAt(fraProduto, "Tipo :", lxL, y);
        cbTipo = new ComboBox { Name = "cbTipo", Location = new Point(lxF, y), Width = 250, Tag = "N", DropDownStyle = ComboBoxStyle.DropDownList };
        cbTipo.Items.AddRange(["nenhum", "1-Mat.Prima", "2-Semi Acabado", "3-Diversos", "4-Produto Acabado"]);
        cbTipo.SelectedIndex = 0;
        fraProduto.Controls.Add(cbTipo);
        var lblTipoInfo = new Label { Text = "1 Mat.Prima 2 Semi Acabado 3 Diversos 4 Produto Acabado", Location = new Point(370, y), Size = new Size(370, 21), Font = new Font("Tahoma", 7f) };
        fraProduto.Controls.Add(lblTipoInfo);
        y += dy;

        // Linha 16: Desenvolv + Preço Rebarba
        LblAt(fraProduto, "Desenvolv. :", lxL, y); txtDesenvolv = Txt("txtDesenvolv", lxF, y, 70, 1, "S"); txtDesenvolv.Text = "S";
        var lblSn = new Label { Text = "S/N", Location = new Point(185, y), Size = new Size(40, 21) };
        fraProduto.Controls.Add(lblSn);
        LblAt(fraProduto, "Preço de Rebarba :", 340, y); txtPreRebarba = Txt("txtPreRebarba", 475, y, 250, 20, "S"); y += dy;

        // Linha 17: Dt.Pri.Venda + Preço Pri.Venda
        LblAt(fraProduto, "Dt.Pri.Venda :", lxL, y); lblDtPriVenPro = LblRO(fraProduto, "", lxF, y, 150);
        LblAt(fraProduto, "Preço Pri.Venda :", 340, y); lblPrePriVenPro = LblRO(fraProduto, "", 475, y, 250); y += dy;

        // Linha 18: Preço Venda Dolar
        LblAt(fraProduto, "Preço Venda Dolar :", lxL, y); txtPreVenProDol = Txt("txtPreVenProDol", lxF, y, 150, 10, "N");

        cbCdCliPro.LostFocus += (_, _) => BuscarDescricaoCliente();
        cbCdGrpPro.LostFocus += (_, _) => BuscarDescricaoGrupo();
        cbCdClaFisPro.LostFocus += (_, _) => BuscarDescricaoClassificacaoFiscal();
        cbNumCtaPro.LostFocus += (_, _) => BuscarDescricaoContaContabil();
        cbCdFer.LostFocus += (_, _) => BuscarDescricaoFerramenta();

        Controls.Add(fraProduto);
    }

    private async Task CarregarUnidadesMedida()
    {
        try
        {
            var unidades = await Task.Run(() => _undRepo.ListarTodas());
            cbCdUndMed.Items.Clear();
            foreach (var u in unidades)
                cbCdUndMed.Items.Add(u);
            if (cbCdUndMed.Items.Count > 0)
                cbCdUndMed.SelectedIndex = 0;
        }
        catch { /* Silencioso */ }
    }

    #endregion

    #region Helpers de controle

    private static void AddLine(Control parent, string label, out Label lbl, out TextBox txt, int lxL, int lxF, ref int y, int w, int maxLen, string tag = "S")
    {
        lbl = new Label { Text = label, TextAlign = ContentAlignment.MiddleRight, Location = new Point(lxL, y), Size = new Size(100, 21) };
        txt = new TextBox { Name = label.Replace(" ", "").Replace(":", ""), Location = new Point(lxF, y), Width = w, MaxLength = maxLen, Tag = tag };
        var captured = txt;
        captured.GotFocus += (_, _) => captured.SelectAll();
        parent.Controls.AddRange([lbl, captured]);
        y += 28;
    }

    private static void LblAt(Control parent, string text, int x, int y)
    {
        var lbl = new Label { Text = text, TextAlign = ContentAlignment.MiddleRight, Location = new Point(x, y), Size = new Size(105, 21) };
        parent.Controls.Add(lbl);
    }

    private static TextBox Txt(string name, int x, int y, int w, int maxLen, string tag = "S")
    {
        var t = new TextBox { Name = name, Location = new Point(x, y), Width = w, MaxLength = maxLen, Tag = tag };
        t.GotFocus += (_, _) => t.SelectAll();
        return t;
    }

    private static ComboBox Cbo(string name, int x, int y, int w, string tag)
    {
        var c = new ComboBox { Name = name, Location = new Point(x, y), Width = w, Tag = tag, DropDownStyle = ComboBoxStyle.DropDown };
        return c;
    }

    private static Label LblRO(Control parent, string text, int x, int y, int w)
    {
        var lbl = new Label { Text = text, Location = new Point(x, y), Size = new Size(w, 21), BackColor = Color.White, ForeColor = Color.Black, BorderStyle = BorderStyle.FixedSingle };
        parent.Controls.Add(lbl);
        return lbl;
    }

    private static Label Lbl(Control parent, string text, int x, int y)
    {
        var lbl = new Label { Text = text, TextAlign = ContentAlignment.MiddleRight, Location = new Point(x, y), Size = new Size(105, 21) };
        return lbl;
    }

    private static void ConfigurarComboEscuro(ComboBox combo)
    {
        combo.DrawMode = DrawMode.OwnerDrawFixed;
        combo.DrawItem += (_, e) =>
        {
            e.DrawBackground();
            if (e.Index < 0) return;
            var selected = combo.Items[e.Index];
            var text = selected is UnidadeMedida und ? und.CdUndMed : selected?.ToString() ?? "";
            using var brush = new SolidBrush(e.ForeColor);
            e.Graphics.DrawString(text, e.Font ?? combo.Font, brush, e.Bounds);
            e.DrawFocusRectangle();
        };
    }

    #endregion

    #region Grid + Busca

    private void InitializeGridFrame()
    {
        fraGrid = new GroupBox { Text = "", Location = new Point(4, 558), Size = new Size(1080, 150), FlatStyle = FlatStyle.Standard, Font = new Font("Tahoma", 8.25f, FontStyle.Bold) };

        var lblBusca = new Label { Text = "Busca :", Location = new Point(8, 18), Size = new Size(50, 21), Font = new Font("Tahoma", 8.25f, FontStyle.Regular) };
        txtBusca = new TextBox { Name = "txtBusca", Location = new Point(60, 16), Width = 350, MaxLength = 100 };
        btnBusca = new Button { Text = "🔍", Location = new Point(420, 14), Size = new Size(35, 24), FlatStyle = FlatStyle.Standard };
        btnBusca.Click += (_, _) => CarregarGrid();

        grdProdutos = new DataGridView
        {
            Name = "grdProdutos", Location = new Point(8, 48), Size = new Size(1060, 92),
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false, Font = new Font("Tahoma", 8.25f, FontStyle.Regular)
        };
        grdProdutos.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                var cod = grdProdutos.Rows[e.RowIndex].Cells["CdPro"].Value;
                if (cod is string cd && !string.IsNullOrEmpty(cd)) { txtCdPro.Text = cd; BuscarProduto(); }
            }
        };

        fraGrid.Controls.AddRange([lblBusca, txtBusca, btnBusca, grdProdutos]);
        Controls.Add(fraGrid);
    }

    #endregion

    #region Buscas auxiliares

    private void BuscarDescricaoCliente()
    {
        var codigo = cbCdCliPro.Text.Trim();
        lblDscCli.Text = string.IsNullOrWhiteSpace(codigo) ? "" : _repo.BuscarRazaoSocialCliente(codigo) ?? "";
    }

    private void BuscarDescricaoGrupo()
    {
        var codigo = cbCdGrpPro.Text.Trim();
        lblDscGrpPro.Text = string.IsNullOrWhiteSpace(codigo) ? "" : _repo.BuscarDescricaoGrupo(codigo) ?? "";
    }

    private void BuscarDescricaoClassificacaoFiscal()
    {
        var codigo = cbCdClaFisPro.Text.Trim();
        lblDscClaFis.Text = string.IsNullOrWhiteSpace(codigo) ? "" : _repo.BuscarDescricaoClassificacaoFiscal(codigo) ?? "";
    }

    private void BuscarDescricaoContaContabil()
    {
        var codigo = cbNumCtaPro.Text.Trim();
        lblDscCta.Text = string.IsNullOrWhiteSpace(codigo) ? "" : _repo.BuscarDescricaoContaContabil(codigo) ?? "";
    }

    private void BuscarDescricaoFerramenta()
    {
        var codigo = cbCdFer.Text.Trim();
        if (string.IsNullOrWhiteSpace(codigo))
        {
            lblDscFer.Text = "";
            return;
        }

        var ferramenta = _repo.BuscarFerramenta(codigo);
        lblDscFer.Text = ferramenta?.DscFer ?? "";
        if (ferramenta?.NumCavFer is not null)
            txtNumCavPro.Text = ferramenta.Value.NumCavFer?.ToString() ?? "";
    }

    #endregion

    #region StatusBar

    private void InitializeStatusBar()
    {
        stbNote = new StatusStrip { Name = "stbNote", SizingGrip = false };
        stbPanel1 = new ToolStripStatusLabel { Name = "stbPanel1", Spring = true, Text = "Pronto", TextAlign = ContentAlignment.MiddleLeft };
        stbNote.Items.Add(stbPanel1);
        Controls.Add(stbNote);
    }

    #endregion

    #region CRUD

    private void LimparTela()
    {
        foreach (Control c in fraProduto.Controls)
            if (c is TextBox tb && tb.Name != "txtCdPro") tb.Text = "";
        txtCdPro.Text = ""; txtDesenvolv.Text = "S";
        lblDscUndMed.Text = lblDscCli.Text = lblDscGrpPro.Text = "";
        lblDscClaFis.Text = lblDscCta.Text = lblDscFer.Text = "";
        lblUsuario.Text = lblDtUltVenPro.Text = lblDtPriVenPro.Text = lblPrePriVenPro.Text = "";
        if (cbTipo.Items.Count > 0) cbTipo.SelectedIndex = 0;
        txtCdPro.Focus(); CarregarGrid();
    }

    private void CarregarGrid()
    {
        try
        {
            List<Produto> lista = !string.IsNullOrWhiteSpace(txtBusca.Text)
                ? _repo.Buscar(txtBusca.Text) : _repo.ListarTodos();
            grdProdutos.DataSource = null;
            grdProdutos.DataSource = lista;
            if (grdProdutos.Columns.Count > 0)
            {
                grdProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                ConfigCol(grdProdutos, "CdPro", "Produto", 100);
                ConfigCol(grdProdutos, "DscPro", "Descrição", 380);
                ConfigCol(grdProdutos, "CdUndMed", "Und.", 60);
                ConfigCol(grdProdutos, "PreVenPro", "Preço Venda", 100);
                ConfigCol(grdProdutos, "IndAtvPro", "Ativo", 50);
                foreach (DataGridViewColumn col in grdProdutos.Columns)
                    if (col.Name is not ("CdPro" or "DscPro" or "CdUndMed" or "PreVenPro" or "IndAtvPro"))
                        col.Visible = false;
            }
        }
        catch (Exception ex) { stbPanel1.Text = $"Erro: {ex.Message}"; }
    }

    private static void ConfigCol(DataGridView dg, string name, string header, int w)
    {
        if (dg.Columns.Contains(name))
        { dg.Columns[name]!.HeaderText = header; dg.Columns[name]!.Width = w; dg.Columns[name]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }
    }

    private void BuscarProduto()
    {
        if (string.IsNullOrWhiteSpace(txtCdPro.Text)) return;
        try
        {
            var p = _repo.BuscarPorCodigo(txtCdPro.Text);
            if (p is null) { MessageBox.Show("Produto não localizado ...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); LimparTela(); return; }
            PreencherCampos(p);
        }
        catch (Exception ex) { stbPanel1.Text = $"Erro: {ex.Message}"; }
    }

    private void PreencherCampos(Produto p)
    {
        txtCdPro.Text = p.CdPro;
        txtSubProcesso.Text = p.SubProcesso.ToString();
        txtDscPro.Text = p.DscPro ?? "";
        txtNumPecaPro.Text = p.NumPecaPro ?? "";
        txtIndAtvPro.Text = p.IndAtvPro ?? "";
        txtPesLiqUniPro.Text = p.PesLiqUniPro?.ToString("F4") ?? "";
        txtPesBruUniPro.Text = p.PesBruUniPro?.ToString("F4") ?? "";
        txtCompPro.Text = p.CompPro?.ToString("F2") ?? "";
        txtNumCavPro.Text = "";
        txtPreVenPro.Text = p.PreVenPro?.ToString("F2") ?? "";
        txtAliICMPro.Text = p.AliICMPro?.ToString("F2") ?? "";
        txtAliIPIPro.Text = p.AliIPIPro?.ToString("F2") ?? "";
        txtCdBarraPro.Text = p.CdBarraPro ?? "";
        txtQtdePorEmbalagem.Text = p.QtdePorEmbalagem?.ToString("F2") ?? "";
        txtDesenvolv.Text = p.Desenvolvimento ?? "S";
        txtPreRebarba.Text = p.PreRebarba?.ToString("F2") ?? "";
        txtPreVenProDol.Text = p.PreVenProDol?.ToString("F2") ?? "";
        lblUsuario.Text = p.UserName ?? "";
        lblDtUltVenPro.Text = p.DtUltVenPro?.ToString("dd/MM/yy") ?? "";

        // ComboBox Unidade de Medida
        if (!string.IsNullOrEmpty(p.CdUndMed))
        {
            for (int i = 0; i < cbCdUndMed.Items.Count; i++)
            {
                if (cbCdUndMed.Items[i] is UnidadeMedida um && um.CdUndMed == p.CdUndMed)
                { cbCdUndMed.SelectedIndex = i; break; }
            }
        }

        // Outros combos simples
        if (cbCdCliPro.Items.Count == 0) { cbCdCliPro.Items.Add(p.CdCliPro ?? ""); cbCdCliPro.SelectedIndex = 0; }
        else if (!string.IsNullOrEmpty(p.CdCliPro)) { cbCdCliPro.Text = p.CdCliPro; }
        if (cbCdGrpPro.Items.Count == 0) { cbCdGrpPro.Items.Add(p.CdGrpPro ?? ""); cbCdGrpPro.SelectedIndex = 0; }
        else if (!string.IsNullOrEmpty(p.CdGrpPro)) { cbCdGrpPro.Text = p.CdGrpPro; }
        if (cbCdClaFisPro.Items.Count == 0) { cbCdClaFisPro.Items.Add(p.CdClaFisPro ?? ""); cbCdClaFisPro.SelectedIndex = 0; }
        else if (!string.IsNullOrEmpty(p.CdClaFisPro)) { cbCdClaFisPro.Text = p.CdClaFisPro; }
        if (cbNumCtaPro.Items.Count == 0) { cbNumCtaPro.Items.Add(p.NumCtaPro ?? ""); cbNumCtaPro.SelectedIndex = 0; }
        else if (!string.IsNullOrEmpty(p.NumCtaPro)) { cbNumCtaPro.Text = p.NumCtaPro; }
        if (cbCdFer.Items.Count == 0) { cbCdFer.Items.Add(p.CdFerPro ?? ""); cbCdFer.SelectedIndex = 0; }
        else if (!string.IsNullOrEmpty(p.CdFerPro)) { cbCdFer.Text = p.CdFerPro; }
        if (cbCdCpPro.Items.Count == 0) { cbCdCpPro.Items.Add(p.CdCpPro ?? ""); cbCdCpPro.SelectedIndex = 0; }
        else if (!string.IsNullOrEmpty(p.CdCpPro)) { cbCdCpPro.Text = p.CdCpPro; }

        BuscarDescricaoCliente();
        BuscarDescricaoGrupo();
        BuscarDescricaoClassificacaoFiscal();
        BuscarDescricaoContaContabil();
        BuscarDescricaoFerramenta();
    }

    private Produto LerCampos()
    {
        return new Produto
        {
            SubProcesso = int.TryParse(txtSubProcesso.Text, out var sp) ? sp : 0,
            CdPro = txtCdPro.Text,
            DscPro = txtDscPro.Text,
            NumPecaPro = txtNumPecaPro.Text,
            IndAtvPro = txtIndAtvPro.Text,
            CdCliPro = cbCdCliPro.Text,
            CdUndMed = cbCdUndMed.SelectedItem is UnidadeMedida um ? um.CdUndMed : cbCdUndMed.Text,
            CdGrpPro = cbCdGrpPro.Text,
            PesLiqUniPro = ParseDouble(txtPesLiqUniPro.Text),
            CompPro = ParseDouble(txtCompPro.Text),
            CdFerPro = cbCdFer.Text,
            CdCpPro = cbCdCpPro.Text,
            CdClaFisPro = cbCdClaFisPro.Text,
            NumCtaPro = cbNumCtaPro.Text,
            PesBruUniPro = ParseDouble(txtPesBruUniPro.Text),
            PreVenPro = ParseDouble(txtPreVenPro.Text),
            AliICMPro = ParseDouble(txtAliICMPro.Text),
            AliIPIPro = ParseDouble(txtAliIPIPro.Text),
            QtdePorEmbalagem = ParseDouble(txtQtdePorEmbalagem.Text),
            CdBarraPro = txtCdBarraPro.Text,
            Desenvolvimento = txtDesenvolv.Text,
            PreRebarba = ParseDouble(txtPreRebarba.Text),
            PreVenProDol = ParseDouble(txtPreVenProDol.Text),
            UserName = SessionManager.Ini.Usuario
        };
    }

    private void Gravar()
    {
        if (!ValidationHelpers.VerificaTela(txtCdPro, "Produto")) return;
        if (!ValidationHelpers.ProcuraVermelho(this)) return;
        if (cbTipo.SelectedItem?.ToString() == "nenhum")
        { MessageBox.Show("Por favor selecione o Tipo de Produto", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }

        try
        {
            var p = LerCampos();
            _repo.Gravar(p, cbTipo.SelectedItem?.ToString() ?? "");
            MessageBox.Show("Produto gravado com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
        }
        catch (Exception ex) { MessageBox.Show($"Erro ao gravar: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Excluir()
    {
        if (string.IsNullOrWhiteSpace(txtCdPro.Text)) return;
        try
        {
            _repo.Excluir(txtCdPro.Text);
            MessageBox.Show("Produto excluído com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
        }
        catch (Exception ex) { MessageBox.Show($"Erro: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Navegar(int passos)
    {
        var cdPro = txtCdPro.Text;
        if (string.IsNullOrWhiteSpace(cdPro)) cdPro = passos > 0 ? "" : "ZZZZZZZZZZ";
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(cdPro, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(cdPro, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0) { txtCdPro.Text = lista[0].CdPro; BuscarProduto(); }
            else stbPanel1.Text = "Fim da seleção";
        }
        catch { stbPanel1.Text = "Não há registros para selecionar"; }
    }

    private static double? ParseDouble(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : double.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : null;

    #endregion

    #region Tema

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}
