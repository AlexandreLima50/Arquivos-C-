using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

/// <summary>
/// Duplicatas a Receber — migrado do FiDupRec.frm (VB6).
/// Tabela: FiDupRec. MDI Child com CRUD completo, navegação e grid de listagem.
/// </summary>
public partial class FrmFiDupRec : Form
{
    private readonly ReceberRepository _repo = new();
    private readonly ClienteRepository _cliRepo = new();
    private ThemeManager.ThemeType _currentTheme;

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Cabeçalho
    private TextBox txtNF = null!, txtDtEmi = null!;
    private TextBox txtCdCli = null!;
    private Label lblRazSocCli = null!;

    // Frame Meio - Campos da Duplicata
    private GroupBox fraDados = null!;
    private TextBox txtDtVen = null!, txtNumDup = null!;
    private TextBox txtValDup = null!, txtDtPag = null!, txtValPag = null!;
    private TextBox txtObs = null!;
    private ComboBox cbBanco = null!;
    private ComboBox cbCobranca = null!;
    private TextBox txtNumCC = null!;

    // Grid inferior
    private GroupBox fraGrid = null!;
    private DataGridView grdDuplicatas = null!;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    public FrmFiDupRec()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeForm();
        InitializeToolbar();
        BuildCabecalho();
        BuildFrameDados();
        BuildGrid();
        BuildStatusBar();
        ApplyTheme();
        WindowState = FormWindowState.Normal;
        Size = new Size(1100, 760);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(30, 30);
        Shown += (_, _) => { WindowState = FormWindowState.Maximized; ApplyTheme(); };
        Load += async (_, _) =>
        {
            await CarregarBancos();
            txtNF.Focus();
            CarregarGrid();
        };
    }

    // OnHandleCreated removido — maximização migrada para Shown

    #region Form

    private void InitializeForm()
    {
        SuspendLayout();
        Text = "Duplicatas a Receber";
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        ShowInTaskbar = false;
        KeyPreview = true;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(1100, 760);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        MdiParent = Application.OpenForms.OfType<FrmMdiMain>().FirstOrDefault();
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

    #region Cabeçalho (NF + Cliente)

    private void BuildCabecalho()
    {
        int top = 34;

        // Linha 0: NF + Dt.Emissão + Cliente
        Controls.Add(MkLbl(4, top, 30, "NF :"));
        txtNF = MkTxt(38, top, 80, 10, "S");
        txtNF.LostFocus += (_, _) => BuscarDuplicata();
        Controls.Add(txtNF);

        Controls.Add(MkLbl(130, top, 85, "Dt.Emissão :"));
        txtDtEmi = MkTxt(218, top, 100, 10);
        Controls.Add(txtDtEmi);

        Controls.Add(MkLbl(330, top, 55, "Cliente :"));
        txtCdCli = MkTxt(388, top, 80, 5, "S");
        txtCdCli.LostFocus += (_, _) => BuscarCliente();
        Controls.Add(txtCdCli);

        lblRazSocCli = new Label
        {
            Location = new Point(478, top),
            Width = 600,
            Height = 24,
            Text = "",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Tahoma", 9f, FontStyle.Bold)
        };
        Controls.Add(lblRazSocCli);
    }

    #endregion

    #region Frame Dados da Duplicata

    private void BuildFrameDados()
    {
        fraDados = new GroupBox
        {
            Text = "Dados da Duplicata",
            Location = new Point(4, 68),
            Size = new Size(1084, 170),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        int y = 24, dy = 40;
        int x1 = 8, x2 = 260, x3 = 520;

        // Linha 0: Dt.Vencto + Duplicata + Valor a Receber
        txtDtVen = AddCampo(fraDados, "Dt.Vencto :", x1, y, 95, 140, 10);
        txtNumDup = AddCampo(fraDados, "Duplicata :", x2, y, 85, 100, 10);
        txtValDup = AddCampo(fraDados, "Valor a Rec. :", x3, y, 100, 140, 20);

        // Linha 1: Dt.Pagto + Valor Pago + Obs
        y += dy;
        txtDtPag = AddCampo(fraDados, "Dt.Pagto :", x1, y, 80, 140, 10);
        txtValPag = AddCampo(fraDados, "Valor Pago :", x2, y, 90, 140, 20);
        txtObs = AddCampo(fraDados, "Obs. :", x3, y, 50, 400, 100);

        // Linha 2: Banco + Cobrança + Conta
        y += dy;
        var lblBanco = new Label { Text = "Banco :", Location = new Point(x1, y), Size = new Size(60, 21), TextAlign = ContentAlignment.MiddleRight };
        cbBanco = new ComboBox { Location = new Point(x1 + 65, y), Width = 200, Tag = "N", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
        fraDados.Controls.AddRange([lblBanco, cbBanco]);

        var lblCob = new Label { Text = "Cobrança :", Location = new Point(x2, y), Size = new Size(75, 21), TextAlign = ContentAlignment.MiddleRight };
        cbCobranca = new ComboBox { Location = new Point(x2 + 80, y), Width = 100, Tag = "N", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
        cbCobranca.Items.AddRange(["", "CART", "CHEQ", "DEP", "BORD"]);
        fraDados.Controls.AddRange([lblCob, cbCobranca]);

        var lblCC = new Label { Text = "Conta :", Location = new Point(x3, y), Size = new Size(50, 21), TextAlign = ContentAlignment.MiddleRight };
        txtNumCC = new TextBox { Location = new Point(x3 + 55, y), Width = 180, MaxLength = 10, BorderStyle = BorderStyle.FixedSingle };
        txtNumCC.GotFocus += (_, _) => txtNumCC.SelectAll();
        fraDados.Controls.AddRange([lblCC, txtNumCC]);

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

    private static TextBox MkTxtIn(Control parent, int x, int y, int w, int max)
    {
        var t = new TextBox { Location = new Point(x, y), Width = w, MaxLength = max, BorderStyle = BorderStyle.FixedSingle };
        t.GotFocus += (_, _) => t.SelectAll();
        parent.Controls.Add(t);
        return t;
    }

    private TextBox MkTxt(int x, int y, int w, int max, string? tag = null)
    {
        var t = new TextBox { Location = new Point(x, y), Width = w, MaxLength = max, BorderStyle = BorderStyle.FixedSingle, Tag = tag };
        t.GotFocus += (_, _) => t.SelectAll();
        return t;
    }

    private static Label MkLbl(int x, int y, int w, string text)
    {
        return new Label { Location = new Point(x, y), Width = w, Height = 24, Text = text, TextAlign = ContentAlignment.MiddleRight };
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
        catch { /* Silencioso */ }
    }

    #endregion

    #region Grid

    private void BuildGrid()
    {
        fraGrid = new GroupBox
        {
            Text = "Listagem",
            Location = new Point(4, 246),
            Size = new Size(1084, 430),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        grdDuplicatas = new DataGridView
        {
            Location = new Point(8, 22),
            Size = new Size(1064, 396),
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
            new DataGridViewTextBoxColumn { Name = "NF", HeaderText = "NF", Width = 70, DataPropertyName = "NF" },
            new DataGridViewTextBoxColumn { Name = "DtVenDupRec", HeaderText = "Vencto", Width = 100, DataPropertyName = "DtVenDupRec", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } },
            new DataGridViewTextBoxColumn { Name = "NumDupRec", HeaderText = "Duplicata", Width = 85, DataPropertyName = "NumDupRec" },
            new DataGridViewTextBoxColumn { Name = "CdCli", HeaderText = "Cliente", Width = 65, DataPropertyName = "CdCli" },
            new DataGridViewTextBoxColumn { Name = "RazSocCli", HeaderText = "Razão Social", Width = 320, DataPropertyName = "RazSocCli" },
            new DataGridViewTextBoxColumn { Name = "ValDupRec", HeaderText = "Valor", Width = 100, DataPropertyName = "ValDupRec", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "ValRecDupRec", HeaderText = "Recebido", Width = 100, DataPropertyName = "ValRecDupRec", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "DtRecDupRec", HeaderText = "Dt.Pagto", Width = 100, DataPropertyName = "DtRecDupRec", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } },
            new DataGridViewTextBoxColumn { Name = "ObsDupRec", HeaderText = "Obs", Width = 80, DataPropertyName = "ObsDupRec" }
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
            if (row?.DataBoundItem is DuplicataReceber dup)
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

    private void BuscarDuplicata()
    {
        if (string.IsNullOrWhiteSpace(txtNF.Text)) return;
        if (!int.TryParse(txtNF.Text, out var nf)) return;
        if (string.IsNullOrWhiteSpace(txtDtVen.Text)) return;
        if (!DateTime.TryParse(txtDtVen.Text, out var dtVen)) return;
        try
        {
            var dup = _repo.BuscarPorChave(nf, dtVen, txtNumDup.Text.Trim());
            if (dup is null) { stbLabel.Text = "Duplicata não encontrada."; LimparCamposMeio(); return; }
            Preencher(dup);
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarCliente()
    {
        if (string.IsNullOrWhiteSpace(txtCdCli.Text)) { lblRazSocCli.Text = ""; return; }
        try
        {
            var c = _cliRepo.BuscarPorCodigo(txtCdCli.Text.Trim());
            lblRazSocCli.Text = c?.RazSocCli ?? "CLIENTE NÃO ENCONTRADO!";
        }
        catch { lblRazSocCli.Text = ""; }
    }

    private void Preencher(DuplicataReceber dup)
    {
        txtNF.Text = dup.NF.ToString();
        txtDtEmi.Text = dup.DtEmiDupRec?.ToString("dd/MM/yyyy") ?? "";
        txtCdCli.Text = dup.CdCli ?? "";
        lblRazSocCli.Text = dup.RazSocCli ?? "";
        txtDtVen.Text = dup.DtVenDupRec.ToString("dd/MM/yyyy");
        txtNumDup.Text = dup.NumDupRec;
        txtValDup.Text = dup.ValDupRec?.ToString("N2") ?? "";
        txtDtPag.Text = dup.DtRecDupRec?.ToString("dd/MM/yyyy") ?? "";
        txtValPag.Text = dup.ValRecDupRec?.ToString("N2") ?? "";
        txtObs.Text = dup.ObsDupRec ?? "";
        txtNumCC.Text = dup.NumCC ?? "";

        // Seleciona banco no combo
        if (!string.IsNullOrEmpty(dup.CdBan))
        {
            for (int i = 0; i < cbBanco.Items.Count; i++)
                if (cbBanco.Items[i]!.ToString()!.StartsWith(dup.CdBan))
                { cbBanco.SelectedIndex = i; break; }
        }
        if (!string.IsNullOrEmpty(dup.TpCobranca))
            cbCobranca.Text = dup.TpCobranca;

        stbLabel.Text = $"Duplicata {dup.NumDupRec} - NF {dup.NF}";
    }

    private void LimparTela()
    {
        txtNF.Text = ""; txtDtEmi.Text = ""; txtCdCli.Text = ""; lblRazSocCli.Text = "";
        txtDtVen.Text = ""; txtNumDup.Text = ""; txtValDup.Text = ""; txtDtPag.Text = "";
        txtValPag.Text = ""; txtObs.Text = ""; txtNumCC.Text = "";
        if (cbBanco.Items.Count > 0) cbBanco.SelectedIndex = 0;
        cbCobranca.Text = "";
        txtNF.Focus();
        CarregarGrid();
    }

    private void LimparCamposMeio()
    {
        txtDtVen.Text = ""; txtNumDup.Text = ""; txtValDup.Text = "";
        txtDtPag.Text = ""; txtValPag.Text = ""; txtObs.Text = ""; txtNumCC.Text = "";
    }

    private void Gravar()
    {
        if (!ValidationHelpers.VerificaTela(txtNF, "NF")) return;
        if (!ValidationHelpers.VerificaTela(txtCdCli, "Cliente")) return;
        if (string.IsNullOrWhiteSpace(txtDtVen.Text)) { stbLabel.Text = "Data de Vencto é obrigatória"; txtDtVen.Focus(); return; }
        if (!ValidationHelpers.ProcuraVermelho(this)) return;

        try
        {
            var rec = new DuplicataReceber
            {
                NF = int.Parse(txtNF.Text),
                DtVenDupRec = DateTime.Parse(txtDtVen.Text),
                NumDupRec = txtNumDup.Text.Trim(),
                DtEmiDupRec = string.IsNullOrWhiteSpace(txtDtEmi.Text) ? null : DateTime.Parse(txtDtEmi.Text),
                DtRecDupRec = string.IsNullOrWhiteSpace(txtDtPag.Text) ? null : DateTime.Parse(txtDtPag.Text),
                ValDupRec = ParseDec(txtValDup.Text),
                ValRecDupRec = ParseDec(txtValPag.Text),
                ObsDupRec = txtObs.Text,
                CdCli = txtCdCli.Text.Trim(),
                CdBan = cbBanco.SelectedItem?.ToString()?.Split('-')[0].Trim(),
                TpCobranca = cbCobranca.Text,
                NumCC = txtNumCC.Text,
                UserName = SessionManager.Ini.Usuario
            };
            _repo.Gravar(rec);
            stbLabel.Text = "Duplicata gravada com sucesso.";
            LimparTela();
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private void Excluir()
    {
        if (!int.TryParse(txtNF.Text, out var nf)) return;
        if (!DateTime.TryParse(txtDtVen.Text, out var dtVen)) return;
        try
        {
            _repo.Excluir(nf, dtVen, txtNumDup.Text.Trim());
            stbLabel.Text = "Duplicata excluída.";
            LimparTela();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void Navegar(int passos)
    {
        int nf = int.TryParse(txtNF.Text, out var n) ? n : 0;
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(nf, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(nf == 0 ? 999999 : nf, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0) Preencher(lista[0]);
            else stbLabel.Text = "Fim da seleção.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    private static decimal? ParseDec(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : decimal.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : null;

    #endregion

    #region Tema

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}