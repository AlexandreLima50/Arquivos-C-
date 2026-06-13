using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;
using Microsoft.Data.SqlClient;

namespace Crisflex.App.Views;

/// <summary>
/// Cadastro de Empresa — migrado do BsEmp.frm (VB6).
/// MDI Child com CRUD completo via Dapper.
/// </summary>
public partial class FrmBsEmp : Form
{
    // Repositório
    private readonly EmpresaRepository _repo = new();

    // Frame principal (FraEmpresa)
    private GroupBox fraEmpresa = null!;
    private Label lblCodigo = null!, lblRazaoSocial = null!, lblNomeFantasia = null!;
    private Label lblLogradouro = null!, lblComplemento = null!, lblNumero = null!, lblBairro = null!;
    private Label lblCidade = null!, lblUF = null!, lblCep = null!, lblCaixaPostal = null!, lblDDD = null!;
    private Label lblTelefone = null!, lblFax = null!, lblCNPJ = null!, lblInscEstadual = null!;
    private Label lblDataOperacao = null!;
    private TextBox txtCodigo = null!, txtRazaoSocial = null!, txtNomeFantasia = null!;
    private TextBox txtLogradouro = null!, txtComplemento = null!, txtNumero = null!, txtBairro = null!;
    private TextBox txtCidade = null!, txtUF = null!, txtCep = null!, txtCaixaPostal = null!;
    private TextBox txtTelefone = null!, txtFax = null!, txtCNPJ = null!, txtInscEstadual = null!;
    private DateTimePicker dtpData = null!;
    private TextBox TxCodIBGE = null!, TxCRT = null!, TxAutXML = null!, TxMode = null!;
    private TextBox TxSerie = null!, TxtpImp = null!, TxtpEmis = null!, TxprocEmi = null!;
    private TextBox TxindFinal = null!, TxindPres = null!, TxindIntermed = null!;
    private TextBox TxcUF = null!, TxcPais = null!, TxxPais = null!;
    private Label Label1 = null!, Label2 = null!, Label4 = null!, Label5 = null!;
    private Label Label6 = null!, Label7 = null!, Label8 = null!, Label9 = null!, Label10 = null!;
    private Label Label11 = null!, Label12 = null!, Label13 = null!, Label14 = null!;

    // Frame de Tributos (Frame1)
    private GroupBox fraTributos = null!;
    private TextBox TxgCBS_pCBS = null!, TxgIBSUF_pIBSUF = null!, TxgIBSMun_pIBSMun = null!;
    private TextBox TxpPIS = null!, TxpCOFINS = null!, TxpTotTrib = null!, TxIS_pIS = null!;

    // Barra de ferramentas
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;

    // Barra de status
    private StatusStrip stbNote = null!;
    private ToolStripStatusLabel stbPanel1 = null!;

    // Grid + busca
    private GroupBox fraGrid = null!;
    private Label lblBusca = null!;
    private TextBox txtBusca = null!;
    private Button btnBusca = null!;
    private DataGridView grdEmpresas = null!;

    // Tema atual
    private ThemeManager.ThemeType _currentTheme;

    public FrmBsEmp()
    {
        _currentTheme = Services.ThemeManager.LoadTheme();
        InitializeForm();
        InitializeToolbar();
        InitializeEmpresaFrame();
        InitializeTributosFrame();
        InitializeGridFrame();
        InitializeStatusBar();
        ApplyTheme();
        // Carrega grid após todos os controles estarem prontos
        WindowState = FormWindowState.Normal;
        Size = new Size(1000, 780);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(30, 30);
        Shown += (_, _) => { WindowState = FormWindowState.Maximized; ApplyTheme(); };
        Load += (_, _) => CarregarGrid();
    }

    #region Inicialização do Form

    private void InitializeForm()
    {
        SuspendLayout();
        Text = "Cadastro de Empresa";
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        ControlBox = true;
        ShowInTaskbar = false;
        KeyPreview = true;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(1000, 780);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);

        // MDI Child
        MdiParent = Application.OpenForms.OfType<FrmMdiMain>().FirstOrDefault();

        // Uppercase automático (equiv Form_KeyPress)
        KeyPress += (_, e) => { e.KeyChar = char.ToUpperInvariant(e.KeyChar); };

        ResumeLayout(false);
        PerformLayout();
        AutoSize = false;
    }

    #endregion

    #region Toolbar

    private void InitializeToolbar()
    {
        tspToolbar = new ToolStrip { Name = "tspToolbar", GripStyle = ToolStripGripStyle.Hidden, Location = new Point(0, 0) };

        btnGravar = new ToolStripButton("Gravar") { Name = "btnGravar", ToolTipText = "Gravar", DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnGravar.Click += (_, _) => Gravar();

        btnLimpar = new ToolStripButton("Limpar") { Name = "btnLimpar", ToolTipText = "Limpar", DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnLimpar.Click += (_, _) => LimparTela();

        btnExcluir = new ToolStripButton("Excluir") { Name = "btnExcluir", ToolTipText = "Excluir", DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnExcluir.Click += (_, _) => Excluir();

        btnSair = new ToolStripButton("Sair") { Name = "btnSair", ToolTipText = "Sair", DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnSair.Click += (_, _) => Close();

        tspToolbar.Items.AddRange([btnGravar, btnLimpar, btnExcluir, btnSair]);
        Controls.Add(tspToolbar);
    }

    #endregion

    #region Frame Empresa (FraEmpresa)

    private void InitializeEmpresaFrame()
    {
        fraEmpresa = new GroupBox
        {
            Text = string.Empty, Location = new Point(8, 40), Size = new Size(660, 460), FlatStyle = FlatStyle.Standard
        };

        int leftLabel = 8, leftField = 95;
        int y = 18, dy = 42;

        // Linha 0: Código
        AddLine(fraEmpresa, ref y, leftLabel, "Código :", "txtCodigo", leftField, 60, 5, out lblCodigo, out txtCodigo);
        txtCodigo.Tag = "S";

        // Linha 1: Razão Social
        AddLine(fraEmpresa, ref y, leftLabel, "Razão Social :", "txtRazaoSocial", leftField, 400, 100, out lblRazaoSocial, out txtRazaoSocial);

        // Linha 2: Nome Fantasia
        AddLine(fraEmpresa, ref y, leftLabel, "Nome Fantasia :", "txtNomeFantasia", leftField, 400, 50, out lblNomeFantasia, out txtNomeFantasia);

        // Linha 3: Logradouro
        AddLine(fraEmpresa, ref y, leftLabel, "Logradouro :", "txtLogradouro", leftField, 400, 50, out lblLogradouro, out txtLogradouro);
        txtLogradouro.KeyDown += (_, e) => { if (e.KeyCode == Keys.F4) MessageBox.Show("Busca CEP será implementada.", "Crisflex"); };

        // Linha 4: Complemento
        AddLine(fraEmpresa, ref y, leftLabel, "Complemento :", "txtComplemento", leftField, 400, 50, out lblComplemento, out txtComplemento);

        // Linha 5: Número + Bairro
        AddLine(fraEmpresa, ref y, leftLabel, "Número :", "txtNumero", leftField, 120, 15, out lblNumero, out txtNumero);
        lblBairro = new Label { Text = "Bairro :", TextAlign = ContentAlignment.MiddleRight, Location = new Point(230, y - dy), Size = new Size(60, 21) };
        txtBairro = new TextBox { Name = "txtBairro", Location = new Point(295, y - dy), Width = 240, MaxLength = 30 };
        fraEmpresa.Controls.AddRange([lblBairro, txtBairro]);

        // Linha 6: Cidade + CEP
        AddLine(fraEmpresa, ref y, leftLabel, "Cidade :", "txtCidade", leftField, 180, 20, out lblCidade, out txtCidade);
        lblCep = new Label { Text = "Cep :", TextAlign = ContentAlignment.MiddleRight, Location = new Point(340, y - dy), Size = new Size(45, 21) };
        txtCep = new TextBox { Name = "txtCep", Location = new Point(390, y - dy), Width = 110, MaxLength = 10 };
        fraEmpresa.Controls.AddRange([lblCep, txtCep]);

        // Linha 7: UF + Cod UF + Caixa Postal
        lblUF = new Label { Text = "UF :", TextAlign = ContentAlignment.MiddleRight, Location = new Point(60, y), Size = new Size(35, 21) };
        txtUF = new TextBox { Name = "txtUF", Location = new Point(95, y), Width = 35, MaxLength = 2 };
        lblDDD = new Label { Text = "cod UF", TextAlign = ContentAlignment.MiddleRight, Location = new Point(140, y), Size = new Size(55, 21) };
        TxcUF = new TextBox { Name = "TxcUF", Location = new Point(195, y), Width = 35, MaxLength = 2 };
        lblCaixaPostal = new Label { Text = "Caixa Postal :", TextAlign = ContentAlignment.MiddleRight, Location = new Point(260, y), Size = new Size(95, 21) };
        txtCaixaPostal = new TextBox { Name = "txtCaixaPostal", Location = new Point(360, y), Width = 130, MaxLength = 10 };
        fraEmpresa.Controls.AddRange([lblUF, txtUF, lblDDD, TxcUF, lblCaixaPostal, txtCaixaPostal]);
        y += dy;

        // Linha 8: Telefone + Fax
        AddLine(fraEmpresa, ref y, leftLabel, "Telefone :", "txtTelefone", leftField, 180, 20, out lblTelefone, out txtTelefone);
        lblFax = new Label { Text = "Fax :", TextAlign = ContentAlignment.MiddleRight, Location = new Point(300, y - dy), Size = new Size(45, 21) };
        txtFax = new TextBox { Name = "txtFax", Location = new Point(350, y - dy), Width = 180, MaxLength = 20 };
        fraEmpresa.Controls.AddRange([lblFax, txtFax]);

        // Linha 9: CNPJ + Insc. Estadual
        AddLine(fraEmpresa, ref y, leftLabel, "CNPJ :", "txtCNPJ", leftField, 180, 18, out lblCNPJ, out txtCNPJ);
        lblInscEstadual = new Label { Text = "Insc. Estadual :", TextAlign = ContentAlignment.MiddleRight, Location = new Point(290, y - dy), Size = new Size(100, 21) };
        txtInscEstadual = new TextBox { Name = "txtInscEstadual", Location = new Point(395, y - dy), Width = 140, MaxLength = 15 };
        fraEmpresa.Controls.AddRange([lblInscEstadual, txtInscEstadual]);

        // Linha 10: Data Operação + IBGE
        lblDataOperacao = new Label { Text = "Data Operação :", TextAlign = ContentAlignment.MiddleRight, Location = new Point(leftLabel, y), Size = new Size(95, 21) };
        dtpData = new DateTimePicker { Name = "dtpData", Location = new Point(leftField, y), Width = 115, Format = DateTimePickerFormat.Short };
        Label1 = new Label { Text = "IBGE Municipio:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(260, y), Size = new Size(105, 21) };
        TxCodIBGE = new TextBox { Name = "TxCodIBGE", Location = new Point(370, y), Width = 120, MaxLength = 10 };
        fraEmpresa.Controls.AddRange([lblDataOperacao, dtpData, Label1, TxCodIBGE]);
        y += dy;

        // Linha 11: Cod Pais + Pais + CRT
        Label13 = new Label { Text = "Cod Pais:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(leftLabel, y), Size = new Size(75, 21) };
        TxcPais = new TextBox { Name = "TxcPais", Location = new Point(95, y), Width = 70, MaxLength = 10 };
        Label14 = new Label { Text = "Pais:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(175, y), Size = new Size(45, 21) };
        TxxPais = new TextBox { Name = "TxxPais", Location = new Point(225, y), Width = 130, MaxLength = 10 };
        Label2 = new Label { Text = "CRT:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(410, y), Size = new Size(40, 21) };
        TxCRT = new TextBox { Name = "TxCRT", Location = new Point(455, y), Width = 35, MaxLength = 2 };
        fraEmpresa.Controls.AddRange([Label13, TxcPais, Label14, TxxPais, Label2, TxCRT]);
        y += dy;

        // Linha 12: AutXML
        Label6 = new Label { Text = "AutXML", TextAlign = ContentAlignment.MiddleRight, Location = new Point(leftLabel, y), Size = new Size(85, 21) };
        TxAutXML = new TextBox { Name = "TxAutXML", Location = new Point(leftField, y), Width = 200, MaxLength = 50 };
        fraEmpresa.Controls.AddRange([Label6, TxAutXML]);
        y += dy;

        // Linha 13: Modelo + Serie
        Label4 = new Label { Text = "Modelo:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(leftLabel, y), Size = new Size(75, 21) };
        TxMode = new TextBox { Name = "TxMode", Location = new Point(95, y), Width = 45, MaxLength = 2 };
        Label5 = new Label { Text = "Serie:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(220, y), Size = new Size(50, 21) };
        TxSerie = new TextBox { Name = "TxSerie", Location = new Point(275, y), Width = 45, MaxLength = 2 };
        fraEmpresa.Controls.AddRange([Label4, TxMode, Label5, TxSerie]);
        y += dy;

        // Linha 14: Tp Impressao + Tp Emissao
        Label7 = new Label { Text = "Tp Impressao", TextAlign = ContentAlignment.MiddleRight, Location = new Point(leftLabel, y), Size = new Size(85, 21) };
        TxtpImp = new TextBox { Name = "TxtpImp", Location = new Point(95, y), Width = 45, MaxLength = 2 };
        Label8 = new Label { Text = "Tp Emissao:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(220, y), Size = new Size(85, 21) };
        TxtpEmis = new TextBox { Name = "TxtpEmis", Location = new Point(310, y), Width = 45, MaxLength = 2 };
        fraEmpresa.Controls.AddRange([Label7, TxtpImp, Label8, TxtpEmis]);
        y += dy;

        // Linha 15: proc Emissao + Consumidor Final
        Label9 = new Label { Text = "proc Emissao", TextAlign = ContentAlignment.MiddleRight, Location = new Point(leftLabel, y), Size = new Size(85, 21) };
        TxprocEmi = new TextBox { Name = "TxprocEmi", Location = new Point(95, y), Width = 45, MaxLength = 2 };
        Label10 = new Label { Text = "Consumidor Final:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(220, y), Size = new Size(115, 21) };
        TxindFinal = new TextBox { Name = "TxindFinal", Location = new Point(340, y), Width = 45, MaxLength = 2 };
        fraEmpresa.Controls.AddRange([Label9, TxprocEmi, Label10, TxindFinal]);
        y += dy;

        // Linha 16: Presença + Intermediador
        Label11 = new Label { Text = "Presença:", TextAlign = ContentAlignment.MiddleRight, Location = new Point(leftLabel, y), Size = new Size(75, 21) };
        TxindPres = new TextBox { Name = "TxindPres", Location = new Point(95, y), Width = 45, MaxLength = 2 };
        Label12 = new Label { Text = "Intermediador", TextAlign = ContentAlignment.MiddleRight, Location = new Point(220, y), Size = new Size(115, 21) };
        TxindIntermed = new TextBox { Name = "TxindIntermed", Location = new Point(340, y), Width = 45, MaxLength = 2 };
        fraEmpresa.Controls.AddRange([Label11, TxindPres, Label12, TxindIntermed]);

        Controls.Add(fraEmpresa);
    }

    #endregion

    #region Frame Tributos (Frame1)

    private void InitializeTributosFrame()
    {
        fraTributos = new GroupBox
        {
            Text = string.Empty, Location = new Point(680, 40), Size = new Size(200, 300), FlatStyle = FlatStyle.Standard
        };

        int xLabel = 8, xField = 100, y = 24;

        AddTributo(fraTributos, "CBS :", "TxgCBS_pCBS", out TxgCBS_pCBS, xLabel, ref y, xField);
        AddTributo(fraTributos, "IBS Estadual :", "TxgIBSUF_pIBSUF", out TxgIBSUF_pIBSUF, xLabel, ref y, xField);
        AddTributo(fraTributos, "IBS Municipal", "TxgIBSMun_pIBSMun", out TxgIBSMun_pIBSMun, xLabel, ref y, xField);
        AddTributo(fraTributos, "PIS :", "TxpPIS", out TxpPIS, xLabel, ref y, xField);
        AddTributo(fraTributos, "COFINS :", "TxpCOFINS", out TxpCOFINS, xLabel, ref y, xField);
        AddTributo(fraTributos, "TRIBUTOS :", "TxpTotTrib", out TxpTotTrib, xLabel, ref y, xField);
        AddTributo(fraTributos, "IS:", "TxIS_pIS", out TxIS_pIS, xLabel, ref y, xField);

        Controls.Add(fraTributos);
    }

    #endregion

    #region Frame Grid + Busca

    private void InitializeGridFrame()
    {
        fraGrid = new GroupBox
        {
            Text = string.Empty, Location = new Point(8, 510), Size = new Size(870, 150), FlatStyle = FlatStyle.Standard,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        lblBusca = new Label { Text = "Busca :", Location = new Point(8, 18), Size = new Size(50, 21), Font = new Font("Tahoma", 8.25f, FontStyle.Regular) };
        txtBusca = new TextBox { Name = "txtBusca", Location = new Point(60, 16), Width = 400, MaxLength = 100 };
        txtBusca.Tag = "S";

        btnBusca = new Button { Text = "🔍", Location = new Point(470, 14), Size = new Size(35, 24), FlatStyle = FlatStyle.Standard };
        btnBusca.Click += (_, _) => CarregarGrid();

        grdEmpresas = new DataGridView
        {
            Name = "grdEmpresas",
            Location = new Point(8, 48),
            Size = new Size(850, 90),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular)
        };
        grdEmpresas.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                var codigo = grdEmpresas.Rows[e.RowIndex].Cells["CdEmp"].Value;
                if (codigo is byte cd && cd > 0)
                {
                    txtCodigo.Text = cd.ToString();
                    BuscarEmpresa();
                }
            }
        };

        fraGrid.Controls.AddRange([lblBusca, txtBusca, btnBusca, grdEmpresas]);
        Controls.Add(fraGrid);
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

    #region Helpers

    private static void AddLine(GroupBox parent, ref int y, int lx, string labelText, string txtName, int tx, int w, int maxLen,
        out Label lbl, out TextBox txt)
    {
        lbl = new Label { Text = labelText, TextAlign = ContentAlignment.MiddleRight, Location = new Point(lx, y), Size = new Size(75, 21) };
        txt = new TextBox { Name = txtName, Location = new Point(tx, y), Width = w, MaxLength = maxLen };
        var captured = txt;
        captured.GotFocus += (_, _) => captured.SelectAll();
        parent.Controls.AddRange([lbl, captured]);
        y += 40;
    }

    private static void AddTributo(GroupBox parent, string label, string name, out TextBox txt, int lx, ref int y, int tx)
    {
        var lbl = new Label { Text = label, TextAlign = ContentAlignment.MiddleRight, Location = new Point(lx, y), Size = new Size(85, 21) };
        txt = new TextBox { Name = name, Location = new Point(tx, y), Width = 65, MaxLength = 5 };
        var captured = txt;
        captured.GotFocus += (_, _) => captured.SelectAll();
        parent.Controls.AddRange([lbl, captured]);
        y += 42;
    }

    #endregion

    #region CRUD

    private void LimparTela()
    {
        foreach (Control c in fraEmpresa.Controls)
            if (c is TextBox tb && tb.Name != "txtCodigo") tb.Text = string.Empty;
        dtpData.Value = DateTime.Now;
        txtCodigo.Text = string.Empty;
        foreach (Control c in fraTributos.Controls)
            if (c is TextBox tb) tb.Text = string.Empty;
        CarregarGrid();
    }

    private void CarregarGrid()
    {
        try
        {
            List<Empresa> lista;
            if (!string.IsNullOrWhiteSpace(txtBusca.Text))
                lista = _repo.BuscarPorNome(txtBusca.Text);
            else
                lista = _repo.ListarTodas();

            grdEmpresas.DataSource = null;
            grdEmpresas.DataSource = lista;

            // Configura colunas visíveis
            if (grdEmpresas.Columns.Count > 0)
            {
                grdEmpresas.Columns["CdEmp"]!.HeaderText = "Código";
                grdEmpresas.Columns["CdEmp"]!.Width = 60;
                grdEmpresas.Columns["CdEmp"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

                grdEmpresas.Columns["NomFanEmp"]!.HeaderText = "Nome Fantasia";
                grdEmpresas.Columns["NomFanEmp"]!.Width = 280;
                grdEmpresas.Columns["NomFanEmp"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

                grdEmpresas.Columns["CGCEmp"]!.HeaderText = "CNPJ";
                grdEmpresas.Columns["CGCEmp"]!.Width = 160;
                grdEmpresas.Columns["CGCEmp"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

                grdEmpresas.Columns["InsEstEmp"]!.HeaderText = "Inscr. Estadual";
                grdEmpresas.Columns["InsEstEmp"]!.Width = 160;
                grdEmpresas.Columns["InsEstEmp"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

                // Coluna RazSocEmp se existir
                if (grdEmpresas.Columns.Contains("RazSocEmp"))
                {
                    grdEmpresas.Columns["RazSocEmp"]!.Visible = true;
                    grdEmpresas.Columns["RazSocEmp"]!.HeaderText = "Razão Social";
                    grdEmpresas.Columns["RazSocEmp"]!.Width = 180;
                    grdEmpresas.Columns["RazSocEmp"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }

                // Esconde colunas extras
                foreach (DataGridViewColumn col in grdEmpresas.Columns)
                    if (col.Name is not ("CdEmp" or "NomFanEmp" or "CGCEmp" or "InsEstEmp" or "RazSocEmp"))
                        col.Visible = false;

                // Desabilita AutoSizeColumnsMode global e usa manual
                grdEmpresas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar grid: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BuscarEmpresa()
    {
        if (!int.TryParse(txtCodigo.Text, out var cdEmp) || cdEmp <= 0) return;

        try
        {
            var emp = _repo.BuscarPorCodigo(cdEmp);
            if (emp is null)
            {
                MessageBox.Show("Empresa não localizada ...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                LimparTela();
                return;
            }

            txtCodigo.Text = emp.CdEmp.ToString();
            txtRazaoSocial.Text = emp.RazSocEmp ?? "";
            txtNomeFantasia.Text = emp.NomFanEmp ?? "";
            txtLogradouro.Text = emp.LogradEmp ?? "";
            txtComplemento.Text = emp.ComplEmp ?? "";
            txtNumero.Text = emp.NumLogradEmp ?? "";
            txtBairro.Text = emp.BairroEmp ?? "";
            txtCidade.Text = emp.CidadeEmp ?? "";
            txtUF.Text = emp.UFEmp ?? "";
            txtCep.Text = emp.CepEmp ?? "";
            txtCaixaPostal.Text = emp.CaixaPostalEmp ?? "";
            txtTelefone.Text = emp.FoneEmp ?? "";
            txtFax.Text = emp.FaxEmp ?? "";
            txtCNPJ.Text = emp.CGCEmp ?? "";
            txtInscEstadual.Text = emp.InsEstEmp ?? "";
            dtpData.Value = emp.DataInicioOperEmp ?? DateTime.Now;
            TxCodIBGE.Text = emp.CodIBGE ?? "";
            TxCRT.Text = emp.CRT ?? "";
            TxAutXML.Text = emp.autXML ?? "";
            TxMode.Text = emp.Mode ?? "";
            TxSerie.Text = emp.Serie ?? "";
            TxtpImp.Text = emp.tpImp ?? "";
            TxtpEmis.Text = emp.tpEmis ?? "";
            TxprocEmi.Text = emp.procEmi ?? "";
            TxindFinal.Text = emp.indFinal ?? "";
            TxindPres.Text = emp.indPres ?? "";
            TxindIntermed.Text = emp.indIntermed ?? "";
            TxcUF.Text = emp.cUF ?? "";
            TxcPais.Text = emp.cPais ?? "";
            TxxPais.Text = emp.xPais ?? "";

            TxgCBS_pCBS.Text = emp.gCBS_pCBS?.ToString("F2") ?? "";
            TxgIBSUF_pIBSUF.Text = emp.gIBSUF_pIBSUF?.ToString("F2") ?? "";
            TxgIBSMun_pIBSMun.Text = emp.gIBSMun_pIBSMun?.ToString("F2") ?? "";
            TxpPIS.Text = emp.pPIS?.ToString("F2") ?? "";
            TxpCOFINS.Text = emp.pCOFINS?.ToString("F2") ?? "";
            TxpTotTrib.Text = emp.pTotTrib?.ToString("F2") ?? "";
            TxIS_pIS.Text = emp.pIS?.ToString("F2") ?? "";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao buscar empresa: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Gravar()
    {
        if (!ValidationHelpers.VerificaTela(txtCodigo, "Código")) return;
        if (!ValidationHelpers.VerificaTela(txtRazaoSocial, "Razão Social")) return;
        if (!ValidationHelpers.VerificaTela(txtNomeFantasia, "Nome Fantasia")) return;
        if (!ValidationHelpers.VerificaTela(txtUF, "UF")) return;
        if (!ValidationHelpers.VerificaTela(txtCNPJ, "CNPJ")) return;
        if (!ValidationHelpers.ProcuraVermelho(this)) return;

        var cnpjLimpo = StringHelpers.SomenteNumeros(txtCNPJ.Text);
        if (!string.IsNullOrEmpty(cnpjLimpo) && cnpjLimpo.Length == 14 && !DocumentValidators.ValidaCNPJ(cnpjLimpo))
        {
            MessageBox.Show("CNPJ inválido por favor verifique...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
        }

        var emp = new Empresa
        {
            CdEmp = byte.TryParse(txtCodigo.Text, out var cd) ? cd : (byte)0,
            RazSocEmp = txtRazaoSocial.Text,
            NomFanEmp = txtNomeFantasia.Text,
            LogradEmp = txtLogradouro.Text,
            ComplEmp = txtComplemento.Text,
            NumLogradEmp = txtNumero.Text,
            BairroEmp = txtBairro.Text,
            CidadeEmp = txtCidade.Text,
            UFEmp = txtUF.Text,
            CepEmp = txtCep.Text,
            CaixaPostalEmp = txtCaixaPostal.Text,
            FoneEmp = txtTelefone.Text,
            FaxEmp = txtFax.Text,
            CGCEmp = txtCNPJ.Text,
            InsEstEmp = txtInscEstadual.Text,
            DataInicioOperEmp = dtpData.Value,
            CodIBGE = TxCodIBGE.Text,
            CRT = TxCRT.Text,
            autXML = TxAutXML.Text,
            Mode = TxMode.Text,
            Serie = TxSerie.Text,
            tpImp = TxtpImp.Text,
            tpEmis = TxtpEmis.Text,
            procEmi = TxprocEmi.Text,
            indFinal = TxindFinal.Text,
            indPres = TxindPres.Text,
            indIntermed = TxindIntermed.Text,
            cUF = TxcUF.Text,
            cPais = TxcPais.Text,
            xPais = TxxPais.Text,
            gCBS_pCBS = ParseDouble(TxgCBS_pCBS.Text),
            gIBSUF_pIBSUF = ParseDouble(TxgIBSUF_pIBSUF.Text),
            gIBSMun_pIBSMun = ParseDouble(TxgIBSMun_pIBSMun.Text),
            pPIS = ParseDouble(TxpPIS.Text),
            pCOFINS = ParseDouble(TxpCOFINS.Text),
            pTotTrib = ParseDouble(TxpTotTrib.Text),
            pIS = ParseDouble(TxIS_pIS.Text)
        };

        try
        {
            if (_repo.Existe(emp.CdEmp))
                _repo.Atualizar(emp);
            else
                _repo.Inserir(emp);

            MessageBox.Show("Empresa gravada com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Não foi possível gravar a empresa\n{ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Excluir()
    {
        if (!ValidationHelpers.VerificaTela(txtCodigo, "Código")) return;
        if (!ValidationHelpers.ProcuraVermelho(this)) return;

        if (!int.TryParse(txtCodigo.Text, out var cdEmp) || cdEmp <= 0) return;

        try
        {
            _repo.Excluir(cdEmp);
            MessageBox.Show("Empresa excluída com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Empresa não pode ser excluída.\n{ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static double? ParseDouble(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        text = text.Replace(',', '.');
        return double.TryParse(text, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var val) ? val : null;
    }

    #endregion

    #region Tema

    private void ApplyTheme()
    {
        Services.ThemeManager.ApplyTheme(this, _currentTheme);
    }

    #endregion
}