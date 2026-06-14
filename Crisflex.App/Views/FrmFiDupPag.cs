using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

/// <summary>
/// Duplicatas a Pagar — migrado do FiDupPag.frm (VB6).
/// Tabela: FiDupPag. MDI Child com CRUD completo, navegação e grid de listagem.
/// </summary>
public partial class FrmFiDupPag : Form
{
    private readonly PagarRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Cabeçalho
    private ComboBox cbCdFor = null!;
    private Label lblRazSocFor = null!;
    private TextBox txtNFFor = null!, txtNumBor = null!;

    // Frame Meio - Campos da Duplicata
    private GroupBox fraDados = null!;
    private TextBox txtNumDup = null!, txtDtVen = null!, txtDtEmi = null!;
    private TextBox txtValDup = null!, txtDtPag = null!, txtValPag = null!;
    private TextBox txtObs = null!;
    private ComboBox cbBanco = null!;
    private TextBox txtNumCC = null!;
    private TextBox txtMulta = null!, txtJuros = null!, txtValTot = null!;
    private TextBox txtValTotAcr = null!, txtValAcr = null!;
    private ComboBox cbRecebeBoleto = null!;

    // Grid inferior
    private GroupBox fraGrid = null!;
    private DataGridView grdDuplicatas = null!;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    public FrmFiDupPag()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeForm();
        InitializeToolbar();
        BuildCabecalho();
        BuildFrameDados();
        BuildGrid();
        BuildStatusBar();
        Load += async (_, _) =>
        {
            await CarregarFornecedores();
            await CarregarBancos();
            cbCdFor.Focus();
            CarregarGrid();
        };
    }

    // OnHandleCreated removido — maximização migrada para Shown

    #region Form

    private void InitializeForm()
    {
        SuspendLayout();
        Text = "Duplicatas a Pagar";
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        ShowInTaskbar = false;
        KeyPreview = true;
        ClientSize = new Size(1100, 760);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
        ResumeLayout(false);
        PerformLayout();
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

    #region Cabeçalho (Fornecedor + NF + Pedido)

    private void BuildCabecalho()
    {
        int top = 34;

        Controls.Add(MkLbl(4, top, 80, "Fornecedor :"));
        cbCdFor = new ComboBox { Location = new Point(88, top), Width = 100, Tag = "N", DropDownStyle = ComboBoxStyle.DropDown, FlatStyle = FlatStyle.Flat };
        cbCdFor.LostFocus += (_, _) => BuscarFornecedor();
        Controls.Add(cbCdFor);

        lblRazSocFor = new Label
        {
            Location = new Point(198, top),
            Width = 400,
            Height = 24,
            Text = "",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Tahoma", 9f, FontStyle.Bold)
        };
        Controls.Add(lblRazSocFor);

        Controls.Add(MkLbl(608, top, 35, "NF :"));
        txtNFFor = MkTxt(646, top, 80, 10);
        Controls.Add(txtNFFor);

        Controls.Add(MkLbl(736, top, 55, "Pedido :"));
        txtNumBor = MkTxt(794, top, 80, 10);
        Controls.Add(txtNumBor);
    }

    #endregion

    #region Frame Dados da Duplicata

    private void BuildFrameDados()
    {
        fraDados = new GroupBox
        {
            Text = "Dados da Duplicata",
            Location = new Point(4, 68),
            Size = new Size(1084, 310),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        int y = 24, dy = 40;
        int x1 = 8, x2 = 260, x3 = 520;

        // Linha 0: Duplicata + Dt.Vencto + Dt.Emissão
        txtNumDup = AddCampo(fraDados, "Duplicata :", x1, y, 80, 100, 10);
        txtDtVen = AddCampo(fraDados, "Dt.Vencto :", x2, y, 85, 140, 10);
        txtDtEmi = AddCampo(fraDados, "Dt.Emissão :", x3, y, 90, 140, 10);

        // Linha 1: Valor + Dt.Pagto + Valor Pago
        y += dy;
        txtValDup = AddCampo(fraDados, "Valor Título :", x1, y, 90, 140, 20);
        txtDtPag = AddCampo(fraDados, "Dt.Pagto :", x2, y, 80, 140, 10);
        txtValPag = AddCampo(fraDados, "Valor Pago :", x3, y, 90, 140, 20);

        // Linha 2: Obs + Banco + Conta
        y += dy;
        txtObs = AddCampo(fraDados, "Obs. :", x1, y, 50, 400, 100);

        var lblBanco = new Label { Text = "Banco :", Location = new Point(x3, y), Size = new Size(55, 21), TextAlign = ContentAlignment.MiddleRight };
        cbBanco = new ComboBox { Location = new Point(x3 + 60, y), Width = 180, Tag = "N", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
        fraDados.Controls.AddRange([lblBanco, cbBanco]);

        // Linha 3: Multa + Juros + Valor Total
        y += dy;
        txtMulta = AddCampo(fraDados, "Multa :", x1, y, 55, 120, 20);
        txtJuros = AddCampo(fraDados, "Juros :", x2, y, 55, 120, 20);
        txtValTot = AddCampo(fraDados, "Valor Total :", x3, y, 85, 140, 20);

        // Linha 4: Acréscimo + Total Acréscimo + Recebe Boleto
        y += dy;
        txtValAcr = AddCampo(fraDados, "Acréscimo :", x1, y, 80, 120, 20);
        txtValTotAcr = AddCampo(fraDados, "Total Acrésc. :", x2, y, 100, 140, 20);

        var lblBol = new Label { Text = "Boleto :", Location = new Point(x3, y), Size = new Size(55, 21), TextAlign = ContentAlignment.MiddleRight };
        cbRecebeBoleto = new ComboBox { Location = new Point(x3 + 60, y), Width = 100, Tag = "N", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
        cbRecebeBoleto.Items.AddRange(["", "S", "N"]);
        fraDados.Controls.AddRange([lblBol, cbRecebeBoleto]);

        Controls.Add(fraDados);
    }

    private static TextBox AddCampo(GroupBox parent, string label, int x, int y, int lblW, int txtW, int maxLen)
    {
        var lbl = new Label { Text = label, Location = new Point(x, y), Size = new Size(lblW, 21), TextAlign = ContentAlignment.MiddleRight };
        var txt = new TextBox { Location = new Point(x + lblW + 4, y), Width = txtW, MaxLength = maxLen, BorderStyle = BorderStyle.FixedSingle };
        txt.GotFocus += (_, _) => txt.SelectAll();
        parent.Controls.AddRange([lbl, txt]);
        return txt;
    }

    private static TextBox MkTxt(int x, int y, int w, int max, string? tag = null)
    {
        var t = new TextBox { Location = new Point(x, y), Width = w, MaxLength = max, BorderStyle = BorderStyle.FixedSingle, Tag = tag };
        t.GotFocus += (_, _) => t.SelectAll();
        return t;
    }

    private static Label MkLbl(int x, int y, int w, string text)
    {
        return new Label { Location = new Point(x, y), Width = w, Height = 24, Text = text, TextAlign = ContentAlignment.MiddleRight };
    }

    private async Task CarregarFornecedores()
    {
        try
        {
            var fors = await Task.Run(() => _repo.ListarFornecedores());
            cbCdFor.Items.Clear();
            foreach (var f in fors)
                cbCdFor.Items.Add($"{f.CdFor} - {f.RazSocFor}");
        }
        catch { }
    }

    private async Task CarregarBancos()
    {
        try
        {
            var bancos = await Task.Run(() => _repo.ListarBancos());
            cbBanco.Items.Clear();
            foreach (var b in bancos)
                cbBanco.Items.Add($"{b.CdBan} - {b.RazSocBan}");
        }
        catch { }
    }

    #endregion

    #region Grid

    private void BuildGrid()
    {
        fraGrid = new GroupBox
        {
            Text = "Listagem",
            Location = new Point(4, 386),
            Size = new Size(1084, 290),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        grdDuplicatas = new DataGridView
        {
            Location = new Point(8, 22),
            Size = new Size(1064, 256),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
            BorderStyle = BorderStyle.FixedSingle,
            AutoGenerateColumns = false
        };
        grdDuplicatas.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdFor", HeaderText = "Forn", Width = 60, DataPropertyName = "CdFor" },
            new DataGridViewTextBoxColumn { Name = "RazSocFor", HeaderText = "Razão Social", Width = 280, DataPropertyName = "RazSocFor" },
            new DataGridViewTextBoxColumn { Name = "NumDupPag", HeaderText = "Duplicata", Width = 85, DataPropertyName = "NumDupPag" },
            new DataGridViewTextBoxColumn { Name = "DtVenDupPag", HeaderText = "Vencto", Width = 100, DataPropertyName = "DtVenDupPag", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } },
            new DataGridViewTextBoxColumn { Name = "ValDupPag", HeaderText = "Valor", Width = 100, DataPropertyName = "ValDupPag", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "ValPagDupPag", HeaderText = "Pago", Width = 100, DataPropertyName = "ValPagDupPag", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "DtPgmDupPag", HeaderText = "Dt.Pagto", Width = 100, DataPropertyName = "DtPgmDupPag", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } },
            new DataGridViewTextBoxColumn { Name = "NFFor", HeaderText = "NF", Width = 70, DataPropertyName = "NFFor" },
            new DataGridViewTextBoxColumn { Name = "ObsDupPag", HeaderText = "Obs", Width = 80, DataPropertyName = "ObsDupPag" }
        );
        grdDuplicatas.CellDoubleClick += (_, e) => CarregarDoGrid(e.RowIndex);
        fraGrid.Controls.Add(grdDuplicatas);
        Controls.Add(fraGrid);
    }

    private void CarregarDoGrid(int rowIndex)
    {
        try
        {
            if (rowIndex < 0 || grdDuplicatas.Rows.Count == 0) return;
            var row = grdDuplicatas.Rows[rowIndex];
            if (row?.DataBoundItem is DuplicataPagar dup)
                Preencher(dup);
        }
        catch { }
    }

    #endregion

    #region Status

    private void BuildStatusBar()
    {
        stbBar = new StatusStrip { SizingGrip = false };
        stbLabel = new ToolStripStatusLabel { Spring = true, Text = "Pronto", TextAlign = ContentAlignment.MiddleLeft };
        stbBar.Items.Add(stbLabel);
        Controls.Add(stbBar);
    }

    #endregion

    #region CRUD

    private void CarregarGrid()
    {
        try
        {
            var lista = _repo.ListarTodos();
            grdDuplicatas.DataSource = null;
            grdDuplicatas.DataSource = lista;
            stbLabel.Text = $"{(lista?.Count ?? 0)} registro(s).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarFornecedor()
    {
        var txt = cbCdFor.Text;
        if (string.IsNullOrWhiteSpace(txt)) { lblRazSocFor.Text = ""; return; }
        try
        {
            var cd = txt.Split('-')[0].Trim();
            var raz = _repo.BuscarRazaoFornecedor(cd);
            lblRazSocFor.Text = raz ?? "FORNECEDOR NÃO ENCONTRADO!";
        }
        catch { lblRazSocFor.Text = ""; }
    }

    private void Preencher(DuplicataPagar dup)
    {
        cbCdFor.Text = $"{dup.CdFor} - {dup.RazSocFor}";
        lblRazSocFor.Text = dup.RazSocFor ?? "";
        txtNFFor.Text = dup.NFFor?.ToString() ?? "";
        txtNumBor.Text = dup.NumBor?.ToString() ?? "";
        txtNumDup.Text = dup.NumDupPag;
        txtDtVen.Text = dup.DtVenDupPag.ToString("dd/MM/yyyy");
        txtDtEmi.Text = dup.DtEmiDupPag?.ToString("dd/MM/yyyy") ?? "";
        txtValDup.Text = dup.ValDupPag?.ToString("N2") ?? "";
        txtDtPag.Text = dup.DtPgmDupPag?.ToString("dd/MM/yyyy") ?? "";
        txtValPag.Text = dup.ValPagDupPag?.ToString("N2") ?? "";
        txtObs.Text = dup.ObsDupPag ?? "";
        txtMulta.Text = dup.Multa?.ToString("N2") ?? "";
        txtJuros.Text = dup.JurosAD?.ToString("N2") ?? "";
        txtValTot.Text = dup.ValTotTit?.ToString("N2") ?? "";
        txtValAcr.Text = dup.ValAcr?.ToString("N2") ?? "";
        txtValTotAcr.Text = dup.ValTotAcr?.ToString("N2") ?? "";
        cbRecebeBoleto.Text = dup.RecebeBoleto ?? "";

        if (!string.IsNullOrEmpty(dup.CdBan))
        {
            for (int i = 0; i < cbBanco.Items.Count; i++)
                if (cbBanco.Items[i]!.ToString()!.StartsWith(dup.CdBan))
                { cbBanco.SelectedIndex = i; break; }
        }

        stbLabel.Text = $"Duplicata {dup.NumDupPag} - {dup.RazSocFor}";
    }

    private void LimparTela()
    {
        cbCdFor.Text = ""; lblRazSocFor.Text = "";
        txtNFFor.Text = ""; txtNumBor.Text = "";
        txtNumDup.Text = ""; txtDtVen.Text = ""; txtDtEmi.Text = "";
        txtValDup.Text = ""; txtDtPag.Text = ""; txtValPag.Text = "";
        txtObs.Text = ""; txtMulta.Text = ""; txtJuros.Text = "";
        txtValTot.Text = ""; txtValAcr.Text = ""; txtValTotAcr.Text = "";
        if (cbBanco.Items.Count > 0) cbBanco.SelectedIndex = 0;
        cbRecebeBoleto.Text = "";
        cbCdFor.Focus();
        CarregarGrid();
    }

    private void Gravar()
    {
        var cdForText = cbCdFor.Text;
        if (string.IsNullOrWhiteSpace(cdForText)) { stbLabel.Text = "Fornecedor é obrigatório"; cbCdFor.Focus(); return; }
        var cdFor = cdForText.Split('-')[0].Trim();
        if (string.IsNullOrWhiteSpace(txtNumDup.Text)) { stbLabel.Text = "Duplicata é obrigatória"; txtNumDup.Focus(); return; }
        if (string.IsNullOrWhiteSpace(txtDtVen.Text)) { stbLabel.Text = "Data de Vencto é obrigatória"; txtDtVen.Focus(); return; }
        if (!DateTime.TryParse(txtDtVen.Text, out var dtVen)) { stbLabel.Text = "Data de Vencto invalida"; txtDtVen.Focus(); return; }
        if (!string.IsNullOrWhiteSpace(txtNFFor.Text) && !int.TryParse(txtNFFor.Text, out _)) { stbLabel.Text = "NF invalida"; txtNFFor.Focus(); return; }
        if (!string.IsNullOrWhiteSpace(txtNumBor.Text) && !int.TryParse(txtNumBor.Text, out _)) { stbLabel.Text = "Pedido invalido"; txtNumBor.Focus(); return; }
        if (!string.IsNullOrWhiteSpace(txtDtEmi.Text) && !DateTime.TryParse(txtDtEmi.Text, out _)) { stbLabel.Text = "Data de Emissao invalida"; txtDtEmi.Focus(); return; }
        if (!string.IsNullOrWhiteSpace(txtDtPag.Text) && !DateTime.TryParse(txtDtPag.Text, out _)) { stbLabel.Text = "Data de Pagto invalida"; txtDtPag.Focus(); return; }
        if (!ValidationHelpers.ProcuraVermelho(this)) return;

        int? nfFor = int.TryParse(txtNFFor.Text, out var nfForValor) ? nfForValor : null;
        int? numBor = int.TryParse(txtNumBor.Text, out var numBorValor) ? numBorValor : null;
        DateTime? dtEmi = DateTime.TryParse(txtDtEmi.Text, out var dtEmiValor) ? dtEmiValor : null;
        DateTime? dtPag = DateTime.TryParse(txtDtPag.Text, out var dtPagValor) ? dtPagValor : null;

        try
        {
            var pag = new DuplicataPagar
            {
                CdFor = cdFor,
                NumDupPag = txtNumDup.Text.Trim(),
                DtVenDupPag = dtVen,
                NFFor = nfFor,
                NumBor = numBor,
                DtEmiDupPag = dtEmi,
                DtPgmDupPag = dtPag,
                ValDupPag = DataHelpers.ToNullableDecimal(txtValDup.Text),
                ValPagDupPag = DataHelpers.ToNullableDecimal(txtValPag.Text),
                ObsDupPag = txtObs.Text,
                CdBan = cbBanco.SelectedItem?.ToString()?.Split('-')[0].Trim(),
                NumCC = txtNumCC.Text,
                Multa = DataHelpers.ToNullableDecimal(txtMulta.Text),
                JurosAD = DataHelpers.ToNullableDecimal(txtJuros.Text),
                ValTotTit = DataHelpers.ToNullableDecimal(txtValTot.Text),
                ValTotAcr = DataHelpers.ToNullableDecimal(txtValTotAcr.Text),
                ValAcr = DataHelpers.ToNullableDecimal(txtValAcr.Text),
                RecebeBoleto = cbRecebeBoleto.Text,
                UserName = SessionManager.Ini.Usuario
            };
            _repo.Gravar(pag);
            stbLabel.Text = "Duplicata gravada com sucesso.";
            LimparTela();
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private void Excluir()
    {
        var cdForText = cbCdFor.Text;
        if (string.IsNullOrWhiteSpace(cdForText)) return;
        if (!DateTime.TryParse(txtDtVen.Text, out var dtVen)) return;
        try
        {
            var cdFor = cdForText.Split('-')[0].Trim();
            _repo.Excluir(cdFor, txtNumDup.Text.Trim(), dtVen);
            stbLabel.Text = "Duplicata excluída.";
            LimparTela();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void Navegar(int passos)
    {
        var cd = cbCdFor.Text.Split('-')[0].Trim();
        if (string.IsNullOrWhiteSpace(cd)) cd = passos > 0 ? "" : "ZZZZZ";
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(cd, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(cd == "" ? "ZZZZZ" : cd, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0) Preencher(lista[0]);
            else stbLabel.Text = "Fim da seleção.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    #endregion

    #region Tema

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}
