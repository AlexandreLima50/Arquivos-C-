namespace Crisflex.App.Views;

partial class FrmEpFicTec
{
    private System.ComponentModel.IContainer components = null!;

    // Toolbar principal
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;
    private ToolStripButton btnRefresh = null!;

    // Área de Topo — Identificação do Produto
    private Label lblProduto = null!;
    private TextBox txtCdPro = null!, txtDscPro = null!;

    // TabControl Principal (Ficha / Plano de Produção)
    private TabControl tabMain = null!;
    private TabPage tabFicha = null!, tabPlano = null!;

    // ═══ TAB FICHA ═══
    private Label lblNumPeca = null!, lblCliente = null!, lblRazSoc = null!;
    private Label lblTempoProc = null!, lblComprimento = null!;
    private Label lblCavidades = null!, lblPeso = null!, lblLoteEco = null!;
    private Label lblAtivo = null!, lblFerramenta = null!, lblCompostoPadrao = null!;
    private TextBox txtNumPecaPro = null!;
    private ComboBox cbCdCli = null!;
    private TextBox txtRazSocCli = null!;
    private TextBox txtTempoProcPro = null!, txtCompPro = null!;
    private TextBox txtNumCavPro = null!, txtPesLiqUniPro = null!;
    private TextBox txtQtdLotEcoPro = null!, txtIndAtvPro = null!;
    private ComboBox cbCdFer = null!;
    private TextBox txtDscFer = null!;
    private ComboBox cbCdCp = null!;
    private TextBox txtCdCpPro = null!;

    // Frame Composto/Aceleração (sub-grid)
    private Label lblPlanoProdCp = null!, lblCompAcel = null!;
    private ComboBox cbCdPlaProCp = null!;
    private ComboBox cbCdCpPro = null!;
    private TextBox txtDscCpPro = null!;
    private ToolStrip tspProdCp = null!;
    private ToolStripButton btnGravarProdCp = null!, btnLimparProdCp = null!, btnExcluirProdCp = null!;
    private ToolStripButton btnAv1PC = null!, btnAv2PC = null!, btnAv3PC = null!, btnAv4PC = null!;
    private DataGridView grdProdCp = null!;

    // ═══ TAB PLANO DE PRODUÇÃO ═══
    private Label lblPlano = null!;
    private ComboBox cbCdPlaPro = null!;
    private TextBox txtDscPlaPro = null!;

    // Sub-TabControl (Operação / Controle / Revisão / MRP)
    private TabControl tabPlanoSub = null!;
    private TabPage tabOperacao = null!, tabControle = null!, tabRevisao = null!, tabMRP = null!;

    // ═══ TAB OPERAÇÃO ═══
    private ToolStrip tspOperacao = null!;
    private ToolStripButton btnGravarOpe = null!, btnLimparOpe = null!, btnExcluirOpe = null!;
    private ToolStripButton btnAv1O = null!, btnAv2O = null!, btnAv3O = null!, btnAv4O = null!;
    private Label lblOper = null!, lblDscOpe = null!, lblTempo = null!;
    private TextBox txtCdOpe = null!, txtDscOpe = null!, txtTempoOpe = null!;
    private DataGridView grdOperacao = null!;

    // ═══ TAB CONTROLE ═══
    private ToolStrip tspControle = null!;
    private ToolStripButton btnGravarCtl = null!, btnLimparCtl = null!, btnExcluirCtl = null!;
    private ToolStripButton btnAv1C = null!, btnAv2C = null!, btnAv3C = null!, btnAv4C = null!;
    private Label lblNoCtl = null!, lblOpCtl = null!, lblCaract = null!, lblEspec = null!, lblFreq = null!, lblInst = null!;
    private TextBox txtCdIns = null!, txtCdOpeCtl = null!;
    private TextBox txtCaracteristica = null!, txtEspecificacao = null!, txtFrequencia = null!, txtInstrumento = null!;
    private DataGridView grdControle = null!;

    // ═══ TAB REVISÃO ═══
    private ToolStrip tspRevisao = null!;
    private ToolStripButton btnGravarRev = null!, btnLimparRev = null!, btnExcluirRev = null!;
    private ToolStripButton btnAv1R = null!, btnAv2R = null!, btnAv3R = null!, btnAv4R = null!;
    private Label lblRev = null!, lblData = null!, lblDscRev = null!, lblResp = null!;
    private TextBox txtCdRev = null!, txtDtRev = null!, txtDscRev = null!, txtResRev = null!;
    private DataGridView grdRevisao = null!;

    // ═══ TAB MRP ═══
    private ToolStrip tspMRP = null!;
    private ToolStripButton btnGravarMRP = null!, btnLimparMRP = null!, btnExcluirMRP = null!;
    private ToolStripButton btnAv1M = null!, btnAv2M = null!, btnAv3M = null!, btnAv4M = null!;
    private Label lblMatPri = null!, lblDscMatPri = null!, lblQuant = null!;
    private ComboBox cbCdMatPri = null!;
    private TextBox txtDscMatPri = null!, txtQtdMatPri = null!;
    private DataGridView grdMRP = null!;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private static Panel CriarBordaGrid(DataGridView grid)
    {
        var panel = new Panel
        {
            Location = grid.Location,
            Size = grid.Size,
            Padding = new Padding(1),
            BorderStyle = BorderStyle.None,
            Tag = "GridBorder"
        };
        grid.Location = Point.Empty;
        grid.Dock = DockStyle.Fill;
        grid.BorderStyle = BorderStyle.None;
        panel.Controls.Add(grid);
        return panel;
    }

    private void InitializeComponent()
    {
        // Toolbar
        tspToolbar = new ToolStrip();
        btnGravar = new ToolStripButton();
        btnLimpar = new ToolStripButton();
        btnExcluir = new ToolStripButton();
        btnSair = new ToolStripButton();
        btnAv1 = new ToolStripButton();
        btnAv2 = new ToolStripButton();
        btnAv3 = new ToolStripButton();
        btnAv4 = new ToolStripButton();
        btnRefresh = new ToolStripButton();

        // Topo
        lblProduto = new Label();
        txtCdPro = new TextBox();
        txtDscPro = new TextBox();

        // TabControl Principal
        tabMain = new TabControl();
        tabFicha = new TabPage();
        tabPlano = new TabPage();

        // ═══ TAB FICHA ═══
        lblNumPeca = new Label();
        txtNumPecaPro = new TextBox();
        lblCliente = new Label();
        cbCdCli = new ComboBox();
        lblRazSoc = new Label();
        txtRazSocCli = new TextBox();
        lblTempoProc = new Label();
        txtTempoProcPro = new TextBox();
        lblComprimento = new Label();
        txtCompPro = new TextBox();
        lblCavidades = new Label();
        txtNumCavPro = new TextBox();
        lblPeso = new Label();
        txtPesLiqUniPro = new TextBox();
        lblLoteEco = new Label();
        txtQtdLotEcoPro = new TextBox();
        lblAtivo = new Label();
        txtIndAtvPro = new TextBox();
        lblFerramenta = new Label();
        cbCdFer = new ComboBox();
        txtDscFer = new TextBox();
        lblCompostoPadrao = new Label();
        cbCdCp = new ComboBox();
        txtCdCpPro = new TextBox();

        // Frame Produto x Composto
        tspProdCp = new ToolStrip();
        btnGravarProdCp = new ToolStripButton();
        btnLimparProdCp = new ToolStripButton();
        btnExcluirProdCp = new ToolStripButton();
        btnAv1PC = new ToolStripButton();
        btnAv2PC = new ToolStripButton();
        btnAv3PC = new ToolStripButton();
        btnAv4PC = new ToolStripButton();
        lblPlanoProdCp = new Label();
        cbCdPlaProCp = new ComboBox();
        lblCompAcel = new Label();
        cbCdCpPro = new ComboBox();
        txtDscCpPro = new TextBox();
        grdProdCp = new DataGridView();

        // ═══ TAB PLANO DE PRODUÇÃO ═══
        lblPlano = new Label();
        cbCdPlaPro = new ComboBox();
        txtDscPlaPro = new TextBox();
        tabPlanoSub = new TabControl();
        tabOperacao = new TabPage();
        tabControle = new TabPage();
        tabRevisao = new TabPage();
        tabMRP = new TabPage();

        // ═══ TAB OPERAÇÃO ═══
        tspOperacao = new ToolStrip();
        btnGravarOpe = new ToolStripButton();
        btnLimparOpe = new ToolStripButton();
        btnExcluirOpe = new ToolStripButton();
        btnAv1O = new ToolStripButton();
        btnAv2O = new ToolStripButton();
        btnAv3O = new ToolStripButton();
        btnAv4O = new ToolStripButton();
        lblOper = new Label();
        txtCdOpe = new TextBox();
        lblDscOpe = new Label();
        txtDscOpe = new TextBox();
        lblTempo = new Label();
        txtTempoOpe = new TextBox();
        grdOperacao = new DataGridView();

        // ═══ TAB CONTROLE ═══
        tspControle = new ToolStrip();
        btnGravarCtl = new ToolStripButton();
        btnLimparCtl = new ToolStripButton();
        btnExcluirCtl = new ToolStripButton();
        btnAv1C = new ToolStripButton();
        btnAv2C = new ToolStripButton();
        btnAv3C = new ToolStripButton();
        btnAv4C = new ToolStripButton();
        lblNoCtl = new Label();
        txtCdIns = new TextBox();
        lblOpCtl = new Label();
        txtCdOpeCtl = new TextBox();
        lblCaract = new Label();
        txtCaracteristica = new TextBox();
        lblEspec = new Label();
        txtEspecificacao = new TextBox();
        lblFreq = new Label();
        txtFrequencia = new TextBox();
        lblInst = new Label();
        txtInstrumento = new TextBox();
        grdControle = new DataGridView();

        // ═══ TAB REVISÃO ═══
        tspRevisao = new ToolStrip();
        btnGravarRev = new ToolStripButton();
        btnLimparRev = new ToolStripButton();
        btnExcluirRev = new ToolStripButton();
        btnAv1R = new ToolStripButton();
        btnAv2R = new ToolStripButton();
        btnAv3R = new ToolStripButton();
        btnAv4R = new ToolStripButton();
        lblRev = new Label();
        txtCdRev = new TextBox();
        lblData = new Label();
        txtDtRev = new TextBox();
        lblDscRev = new Label();
        txtDscRev = new TextBox();
        lblResp = new Label();
        txtResRev = new TextBox();
        grdRevisao = new DataGridView();

        // ═══ TAB MRP ═══
        tspMRP = new ToolStrip();
        btnGravarMRP = new ToolStripButton();
        btnLimparMRP = new ToolStripButton();
        btnExcluirMRP = new ToolStripButton();
        btnAv1M = new ToolStripButton();
        btnAv2M = new ToolStripButton();
        btnAv3M = new ToolStripButton();
        btnAv4M = new ToolStripButton();
        lblMatPri = new Label();
        cbCdMatPri = new ComboBox();
        lblDscMatPri = new Label();
        txtDscMatPri = new TextBox();
        lblQuant = new Label();
        txtQtdMatPri = new TextBox();
        grdMRP = new DataGridView();

        // Status
        stbBar = new StatusStrip();
        stbLabel = new ToolStripStatusLabel();

        tspToolbar.SuspendLayout();
        tspProdCp.SuspendLayout();
        tspOperacao.SuspendLayout();
        tspControle.SuspendLayout();
        tspRevisao.SuspendLayout();
        tspMRP.SuspendLayout();
        tabMain.SuspendLayout();
        tabPlanoSub.SuspendLayout();
        tabFicha.SuspendLayout();
        tabPlano.SuspendLayout();
        tabOperacao.SuspendLayout();
        tabControle.SuspendLayout();
        tabRevisao.SuspendLayout();
        tabMRP.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdProdCp).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdOperacao).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdControle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdRevisao).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdMRP).BeginInit();
        SuspendLayout();

        // ═══ TOOLBAR PRINCIPAL ═══
        tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        tspToolbar.Items.AddRange([btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4, btnRefresh]);
        tspToolbar.Location = new Point(0, 0);
        tspToolbar.Size = new Size(1100, 25);

        btnGravar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnGravar.Name = "btnGravar"; btnGravar.Text = "Gravar";
        btnLimpar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLimpar.Name = "btnLimpar"; btnLimpar.Text = "Limpar";
        btnExcluir.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnExcluir.Name = "btnExcluir"; btnExcluir.Text = "Excluir";
        btnSair.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSair.Name = "btnSair"; btnSair.Text = "Sair";
        btnAv1.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1.Text = "<<";
        btnAv2.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2.Text = "<";
        btnAv3.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3.Text = ">";
        btnAv4.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4.Text = ">>";
        btnRefresh.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnRefresh.Name = "btnRefresh"; btnRefresh.Text = "Refresh";

        // ═══ TOPO — IDENTIFICAÇÃO DO PRODUTO ═══
        lblProduto.Location = new Point(8, 34);
        lblProduto.Size = new Size(65, 21);
        lblProduto.Text = "Produto :";
        lblProduto.TextAlign = ContentAlignment.MiddleRight;

        txtCdPro.Location = new Point(80, 34);
        txtCdPro.Size = new Size(120, 21);
        txtCdPro.BorderStyle = BorderStyle.FixedSingle;

        txtDscPro.Location = new Point(210, 34);
        txtDscPro.Size = new Size(500, 21);
        txtDscPro.ReadOnly = true;
        txtDscPro.BackColor = Color.FromArgb(72, 78, 88);
        txtDscPro.ForeColor = Color.White;
        txtDscPro.BorderStyle = BorderStyle.FixedSingle;

        // ═══ TAB CONTROL PRINCIPAL ═══
        tabMain.Location = new Point(8, 66);
        tabMain.Size = new Size(1084, 620);
        tabMain.TabPages.AddRange([tabFicha, tabPlano]);

        tabFicha.Text = "Ficha";
        tabPlano.Text = "Plano de Produção";

        // ═══════════════ TAB FICHA ═══════════════
        int x1 = 20, x2 = 260, w1 = 230, h = 21;
        int y = 14;

        // Linha 1
        lblNumPeca.Location = new Point(x1, y); lblNumPeca.Size = new Size(120, h);
        lblNumPeca.Text = "Núm. Peça Cliente :"; lblNumPeca.TextAlign = ContentAlignment.MiddleRight;
        txtNumPecaPro.Location = new Point(x2, y); txtNumPecaPro.Size = new Size(w1, h);
        txtNumPecaPro.BorderStyle = BorderStyle.FixedSingle;

        lblAtivo.Location = new Point(500, y); lblAtivo.Size = new Size(40, h);
        lblAtivo.Text = "Ativo:"; lblAtivo.TextAlign = ContentAlignment.MiddleRight;
        txtIndAtvPro.Location = new Point(546, y); txtIndAtvPro.Size = new Size(30, h);
        txtIndAtvPro.BorderStyle = BorderStyle.FixedSingle;

        int y2 = y + 28;
        // Linha 2
        lblCliente.Location = new Point(x1, y2); lblCliente.Size = new Size(120, h);
        lblCliente.Text = "Código Cliente :"; lblCliente.TextAlign = ContentAlignment.MiddleRight;
        cbCdCli.Location = new Point(x2, y2); cbCdCli.Size = new Size(w1, h);
        cbCdCli.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdCli.FlatStyle = FlatStyle.Flat;

        lblRazSoc.Location = new Point(500, y2); lblRazSoc.Size = new Size(80, h);
        lblRazSoc.Text = "Razão Social :"; lblRazSoc.TextAlign = ContentAlignment.MiddleRight;
        txtRazSocCli.Location = new Point(586, y2); txtRazSocCli.Size = new Size(400, h);
        txtRazSocCli.ReadOnly = true;
        txtRazSocCli.BackColor = Color.FromArgb(72, 78, 88);
        txtRazSocCli.ForeColor = Color.White;
        txtRazSocCli.BorderStyle = BorderStyle.FixedSingle;

        int y3 = y2 + 28;
        // Linha 3
        lblTempoProc.Location = new Point(x1, y3); lblTempoProc.Size = new Size(120, h);
        lblTempoProc.Text = "Tempo Processo :"; lblTempoProc.TextAlign = ContentAlignment.MiddleRight;
        txtTempoProcPro.Location = new Point(x2, y3); txtTempoProcPro.Size = new Size(w1, h);
        txtTempoProcPro.BorderStyle = BorderStyle.FixedSingle;

        lblComprimento.Location = new Point(500, y3); lblComprimento.Size = new Size(80, h);
        lblComprimento.Text = "Comprimento :"; lblComprimento.TextAlign = ContentAlignment.MiddleRight;
        txtCompPro.Location = new Point(586, y3); txtCompPro.Size = new Size(120, h);
        txtCompPro.BorderStyle = BorderStyle.FixedSingle;

        int y4 = y3 + 28;
        // Linha 4
        lblFerramenta.Location = new Point(x1, y4); lblFerramenta.Size = new Size(120, h);
        lblFerramenta.Text = "Ferramenta Padrão :"; lblFerramenta.TextAlign = ContentAlignment.MiddleRight;
        cbCdFer.Location = new Point(x2, y4); cbCdFer.Size = new Size(w1, h);
        cbCdFer.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdFer.FlatStyle = FlatStyle.Flat;
        txtDscFer.Location = new Point(500, y4); txtDscFer.Size = new Size(400, h);
        txtDscFer.ReadOnly = true;
        txtDscFer.BackColor = Color.FromArgb(72, 78, 88);
        txtDscFer.ForeColor = Color.White;
        txtDscFer.BorderStyle = BorderStyle.FixedSingle;

        int y5 = y4 + 28;
        // Linha 5
        lblCavidades.Location = new Point(x1, y5); lblCavidades.Size = new Size(120, h);
        lblCavidades.Text = "Núm. Cavidades :"; lblCavidades.TextAlign = ContentAlignment.MiddleRight;
        txtNumCavPro.Location = new Point(x2, y5); txtNumCavPro.Size = new Size(w1, h);
        txtNumCavPro.ReadOnly = true;
        txtNumCavPro.BackColor = Color.FromArgb(72, 78, 88);
        txtNumCavPro.ForeColor = Color.White;
        txtNumCavPro.BorderStyle = BorderStyle.FixedSingle;

        lblPeso.Location = new Point(500, y5); lblPeso.Size = new Size(80, h);
        lblPeso.Text = "Peso :"; lblPeso.TextAlign = ContentAlignment.MiddleRight;
        txtPesLiqUniPro.Location = new Point(586, y5); txtPesLiqUniPro.Size = new Size(120, h);
        txtPesLiqUniPro.BorderStyle = BorderStyle.FixedSingle;

        int y6 = y5 + 28;
        // Linha 6
        lblLoteEco.Location = new Point(x1, y6); lblLoteEco.Size = new Size(120, h);
        lblLoteEco.Text = "Lote Econômico :"; lblLoteEco.TextAlign = ContentAlignment.MiddleRight;
        txtQtdLotEcoPro.Location = new Point(x2, y6); txtQtdLotEcoPro.Size = new Size(w1, h);
        txtQtdLotEcoPro.BorderStyle = BorderStyle.FixedSingle;

        lblCompostoPadrao.Location = new Point(500, y6); lblCompostoPadrao.Size = new Size(80, h);
        lblCompostoPadrao.Text = "Cód. Composto :"; lblCompostoPadrao.TextAlign = ContentAlignment.MiddleRight;
        cbCdCp.Location = new Point(586, y6); cbCdCp.Size = new Size(200, h);
        cbCdCp.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdCp.FlatStyle = FlatStyle.Flat;

        // Linha extra — CdCpPro
        txtCdCpPro.Location = new Point(790, y6); txtCdCpPro.Size = new Size(120, h);
        txtCdCpPro.BorderStyle = BorderStyle.FixedSingle;

        // ═══ FRAME PRODUTO x COMPOSTO ═══
        int yFrame = y6 + 38;
        tspProdCp.GripStyle = ToolStripGripStyle.Hidden;
        tspProdCp.Items.AddRange([btnGravarProdCp, btnLimparProdCp, btnExcluirProdCp, btnAv1PC, btnAv2PC, btnAv3PC, btnAv4PC]);
        tspProdCp.Location = new Point(6, yFrame);
        tspProdCp.Size = new Size(1060, 25);
        tspProdCp.Dock = DockStyle.None;

        btnGravarProdCp.DisplayStyle = ToolStripItemDisplayStyle.Text; btnGravarProdCp.Text = "Gravar";
        btnLimparProdCp.DisplayStyle = ToolStripItemDisplayStyle.Text; btnLimparProdCp.Text = "Limpar";
        btnExcluirProdCp.DisplayStyle = ToolStripItemDisplayStyle.Text; btnExcluirProdCp.Text = "Excluir";
        btnAv1PC.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1PC.Text = "<<";
        btnAv2PC.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2PC.Text = "<";
        btnAv3PC.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3PC.Text = ">";
        btnAv4PC.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4PC.Text = ">>";

        int yPc = yFrame + 32;
        lblPlanoProdCp.Location = new Point(14, yPc); lblPlanoProdCp.Size = new Size(140, h);
        lblPlanoProdCp.Text = "Plano de Produção :"; lblPlanoProdCp.TextAlign = ContentAlignment.MiddleRight;
        cbCdPlaProCp.Location = new Point(160, yPc); cbCdPlaProCp.Size = new Size(100, h);
        cbCdPlaProCp.DropDownStyle = ComboBoxStyle.DropDownList;
        cbCdPlaProCp.FlatStyle = FlatStyle.Flat;

        lblCompAcel.Location = new Point(280, yPc); lblCompAcel.Size = new Size(140, h);
        lblCompAcel.Text = "Cód. Composto/Acel. :"; lblCompAcel.TextAlign = ContentAlignment.MiddleRight;
        cbCdCpPro.Location = new Point(426, yPc); cbCdCpPro.Size = new Size(160, h);
        cbCdCpPro.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdCpPro.FlatStyle = FlatStyle.Flat;
        txtDscCpPro.Location = new Point(596, yPc); txtDscCpPro.Size = new Size(300, h);
        txtDscCpPro.ReadOnly = true;
        txtDscCpPro.BackColor = Color.FromArgb(72, 78, 88);
        txtDscCpPro.ForeColor = Color.White;
        txtDscCpPro.BorderStyle = BorderStyle.FixedSingle;

        grdProdCp.Location = new Point(14, yPc + 30);
        grdProdCp.Size = new Size(1050, 260);
        grdProdCp.AllowUserToAddRows = false;
        grdProdCp.AllowUserToDeleteRows = false;
        grdProdCp.ReadOnly = true;
        grdProdCp.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdProdCp.RowHeadersVisible = false;
        grdProdCp.BorderStyle = BorderStyle.FixedSingle;
        grdProdCp.AutoGenerateColumns = false;
        var pnlProdCpGrid = CriarBordaGrid(grdProdCp);

        tabFicha.Controls.AddRange([
            lblNumPeca, txtNumPecaPro, lblAtivo, txtIndAtvPro,
            lblCliente, cbCdCli, lblRazSoc, txtRazSocCli,
            lblTempoProc, txtTempoProcPro, lblComprimento, txtCompPro,
            lblFerramenta, cbCdFer, txtDscFer,
            lblCavidades, txtNumCavPro, lblPeso, txtPesLiqUniPro,
            lblLoteEco, txtQtdLotEcoPro, lblCompostoPadrao, cbCdCp, txtCdCpPro,
            tspProdCp, lblPlanoProdCp, cbCdPlaProCp, lblCompAcel, cbCdCpPro, txtDscCpPro, pnlProdCpGrid
        ]);

        // ═══════════════ TAB PLANO DE PRODUÇÃO ═══════════════
        int yPlano = 12;
        lblPlano.Location = new Point(14, yPlano); lblPlano.Size = new Size(140, h);
        lblPlano.Text = "Plano de Produção :"; lblPlano.TextAlign = ContentAlignment.MiddleRight;
        cbCdPlaPro.Location = new Point(160, yPlano); cbCdPlaPro.Size = new Size(100, h);
        cbCdPlaPro.DropDownStyle = ComboBoxStyle.DropDownList;
        cbCdPlaPro.FlatStyle = FlatStyle.Flat;
        txtDscPlaPro.Location = new Point(270, yPlano); txtDscPlaPro.Size = new Size(350, h);
        txtDscPlaPro.ReadOnly = true;
        txtDscPlaPro.BackColor = Color.FromArgb(72, 78, 88);
        txtDscPlaPro.ForeColor = Color.White;
        txtDscPlaPro.BorderStyle = BorderStyle.FixedSingle;

        tabPlanoSub.Location = new Point(8, yPlano + 32);
        tabPlanoSub.Size = new Size(1060, 540);
        tabPlanoSub.TabPages.AddRange([tabOperacao, tabControle, tabRevisao, tabMRP]);

        tabOperacao.Text = "Operação";
        tabControle.Text = "Controle";
        tabRevisao.Text = "Revisão";
        tabMRP.Text = "MRP";

        // ═══ TAB OPERAÇÃO ═══
        tspOperacao.GripStyle = ToolStripGripStyle.Hidden;
        tspOperacao.Items.AddRange([btnGravarOpe, btnLimparOpe, btnExcluirOpe, btnAv1O, btnAv2O, btnAv3O, btnAv4O]);
        tspOperacao.Location = new Point(4, 4);
        tspOperacao.Size = new Size(1052, 25);
        tspOperacao.Dock = DockStyle.None;

        btnGravarOpe.DisplayStyle = ToolStripItemDisplayStyle.Text; btnGravarOpe.Text = "Gravar";
        btnLimparOpe.DisplayStyle = ToolStripItemDisplayStyle.Text; btnLimparOpe.Text = "Limpar";
        btnExcluirOpe.DisplayStyle = ToolStripItemDisplayStyle.Text; btnExcluirOpe.Text = "Excluir";
        btnAv1O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1O.Text = "<<";
        btnAv2O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2O.Text = "<";
        btnAv3O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3O.Text = ">";
        btnAv4O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4O.Text = ">>";

        int yO = 36;
        lblOper.Location = new Point(8, yO); lblOper.Size = new Size(50, h);
        lblOper.Text = "Oper. :"; lblOper.TextAlign = ContentAlignment.MiddleRight;
        txtCdOpe.Location = new Point(64, yO); txtCdOpe.Size = new Size(60, h);
        txtCdOpe.BorderStyle = BorderStyle.FixedSingle;

        lblDscOpe.Location = new Point(134, yO); lblDscOpe.Size = new Size(50, h);
        lblDscOpe.Text = "Desc. :"; lblDscOpe.TextAlign = ContentAlignment.MiddleRight;
        txtDscOpe.Location = new Point(190, yO); txtDscOpe.Size = new Size(740, 40);
        txtDscOpe.Multiline = true;
        txtDscOpe.BorderStyle = BorderStyle.FixedSingle;

        lblTempo.Location = new Point(940, yO); lblTempo.Size = new Size(45, h);
        lblTempo.Text = "Tempo :"; lblTempo.TextAlign = ContentAlignment.MiddleRight;
        txtTempoOpe.Location = new Point(990, yO); txtTempoOpe.Size = new Size(55, h);
        txtTempoOpe.BorderStyle = BorderStyle.FixedSingle;

        grdOperacao.Location = new Point(8, yO + 44);
        grdOperacao.Size = new Size(1040, 430);
        grdOperacao.AllowUserToAddRows = false;
        grdOperacao.AllowUserToDeleteRows = false;
        grdOperacao.ReadOnly = true;
        grdOperacao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdOperacao.RowHeadersVisible = false;
        grdOperacao.BorderStyle = BorderStyle.FixedSingle;
        grdOperacao.AutoGenerateColumns = false;
        var pnlOperacaoGrid = CriarBordaGrid(grdOperacao);

        tabOperacao.Controls.AddRange([tspOperacao, lblOper, txtCdOpe, lblDscOpe, txtDscOpe, lblTempo, txtTempoOpe, pnlOperacaoGrid]);

        // ═══ TAB CONTROLE ═══
        tspControle.GripStyle = ToolStripGripStyle.Hidden;
        tspControle.Items.AddRange([btnGravarCtl, btnLimparCtl, btnExcluirCtl, btnAv1C, btnAv2C, btnAv3C, btnAv4C]);
        tspControle.Location = new Point(4, 4);
        tspControle.Size = new Size(1052, 25);
        tspControle.Dock = DockStyle.None;

        btnGravarCtl.DisplayStyle = ToolStripItemDisplayStyle.Text; btnGravarCtl.Text = "Gravar";
        btnLimparCtl.DisplayStyle = ToolStripItemDisplayStyle.Text; btnLimparCtl.Text = "Limpar";
        btnExcluirCtl.DisplayStyle = ToolStripItemDisplayStyle.Text; btnExcluirCtl.Text = "Excluir";
        btnAv1C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1C.Text = "<<";
        btnAv2C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2C.Text = "<";
        btnAv3C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3C.Text = ">";
        btnAv4C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4C.Text = ">>";

        int yC = 36;
        lblNoCtl.Location = new Point(8, yC); lblNoCtl.Size = new Size(30, h);
        lblNoCtl.Text = "No."; lblNoCtl.TextAlign = ContentAlignment.MiddleRight;
        txtCdIns.Location = new Point(44, yC); txtCdIns.Size = new Size(60, h);
        txtCdIns.BorderStyle = BorderStyle.FixedSingle;

        lblOpCtl.Location = new Point(114, yC); lblOpCtl.Size = new Size(30, h);
        lblOpCtl.Text = "Op."; lblOpCtl.TextAlign = ContentAlignment.MiddleRight;
        txtCdOpeCtl.Location = new Point(150, yC); txtCdOpeCtl.Size = new Size(60, h);
        txtCdOpeCtl.BorderStyle = BorderStyle.FixedSingle;

        lblCaract.Location = new Point(220, yC); lblCaract.Size = new Size(80, h);
        lblCaract.Text = "Característica :"; lblCaract.TextAlign = ContentAlignment.MiddleRight;
        txtCaracteristica.Location = new Point(306, yC); txtCaracteristica.Size = new Size(340, h);
        txtCaracteristica.BorderStyle = BorderStyle.FixedSingle;

        lblEspec.Location = new Point(8, yC + 28); lblEspec.Size = new Size(80, h);
        lblEspec.Text = "Especificação :"; lblEspec.TextAlign = ContentAlignment.MiddleRight;
        txtEspecificacao.Location = new Point(96, yC + 28); txtEspecificacao.Size = new Size(550, h);
        txtEspecificacao.BorderStyle = BorderStyle.FixedSingle;

        lblFreq.Location = new Point(656, yC + 28); lblFreq.Size = new Size(70, h);
        lblFreq.Text = "Frequência :"; lblFreq.TextAlign = ContentAlignment.MiddleRight;
        txtFrequencia.Location = new Point(732, yC + 28); txtFrequencia.Size = new Size(150, h);
        txtFrequencia.BorderStyle = BorderStyle.FixedSingle;

        lblInst.Location = new Point(8, yC + 56); lblInst.Size = new Size(80, h);
        lblInst.Text = "Instrumento :"; lblInst.TextAlign = ContentAlignment.MiddleRight;
        txtInstrumento.Location = new Point(96, yC + 56); txtInstrumento.Size = new Size(550, h);
        txtInstrumento.BorderStyle = BorderStyle.FixedSingle;

        grdControle.Location = new Point(8, yC + 84);
        grdControle.Size = new Size(1040, 390);
        grdControle.AllowUserToAddRows = false;
        grdControle.AllowUserToDeleteRows = false;
        grdControle.ReadOnly = true;
        grdControle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdControle.RowHeadersVisible = false;
        grdControle.BorderStyle = BorderStyle.FixedSingle;
        grdControle.AutoGenerateColumns = false;
        var pnlControleGrid = CriarBordaGrid(grdControle);

        tabControle.Controls.AddRange([tspControle, lblNoCtl, txtCdIns, lblOpCtl, txtCdOpeCtl, lblCaract, txtCaracteristica, lblEspec, txtEspecificacao, lblFreq, txtFrequencia, lblInst, txtInstrumento, pnlControleGrid]);

        // ═══ TAB REVISÃO ═══
        tspRevisao.GripStyle = ToolStripGripStyle.Hidden;
        tspRevisao.Items.AddRange([btnGravarRev, btnLimparRev, btnExcluirRev, btnAv1R, btnAv2R, btnAv3R, btnAv4R]);
        tspRevisao.Location = new Point(4, 4);
        tspRevisao.Size = new Size(1052, 25);
        tspRevisao.Dock = DockStyle.None;

        btnGravarRev.DisplayStyle = ToolStripItemDisplayStyle.Text; btnGravarRev.Text = "Gravar";
        btnLimparRev.DisplayStyle = ToolStripItemDisplayStyle.Text; btnLimparRev.Text = "Limpar";
        btnExcluirRev.DisplayStyle = ToolStripItemDisplayStyle.Text; btnExcluirRev.Text = "Excluir";
        btnAv1R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1R.Text = "<<";
        btnAv2R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2R.Text = "<";
        btnAv3R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3R.Text = ">";
        btnAv4R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4R.Text = ">>";

        int yR = 36;
        lblRev.Location = new Point(8, yR); lblRev.Size = new Size(40, h);
        lblRev.Text = "Rev."; lblRev.TextAlign = ContentAlignment.MiddleRight;
        txtCdRev.Location = new Point(54, yR); txtCdRev.Size = new Size(60, h);
        txtCdRev.BorderStyle = BorderStyle.FixedSingle;

        lblData.Location = new Point(124, yR); lblData.Size = new Size(40, h);
        lblData.Text = "Data :"; lblData.TextAlign = ContentAlignment.MiddleRight;
        txtDtRev.Location = new Point(170, yR); txtDtRev.Size = new Size(120, h);
        txtDtRev.BorderStyle = BorderStyle.FixedSingle;

        lblDscRev.Location = new Point(300, yR); lblDscRev.Size = new Size(60, h);
        lblDscRev.Text = "Descrição :"; lblDscRev.TextAlign = ContentAlignment.MiddleRight;
        txtDscRev.Location = new Point(366, yR); txtDscRev.Size = new Size(500, 40);
        txtDscRev.Multiline = true;
        txtDscRev.BorderStyle = BorderStyle.FixedSingle;

        lblResp.Location = new Point(8, yR + 44); lblResp.Size = new Size(80, h);
        lblResp.Text = "Responsável :"; lblResp.TextAlign = ContentAlignment.MiddleRight;
        txtResRev.Location = new Point(96, yR + 44); txtResRev.Size = new Size(250, h);
        txtResRev.BorderStyle = BorderStyle.FixedSingle;

        grdRevisao.Location = new Point(8, yR + 72);
        grdRevisao.Size = new Size(1040, 400);
        grdRevisao.AllowUserToAddRows = false;
        grdRevisao.AllowUserToDeleteRows = false;
        grdRevisao.ReadOnly = true;
        grdRevisao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdRevisao.RowHeadersVisible = false;
        grdRevisao.BorderStyle = BorderStyle.FixedSingle;
        grdRevisao.AutoGenerateColumns = false;
        var pnlRevisaoGrid = CriarBordaGrid(grdRevisao);

        tabRevisao.Controls.AddRange([tspRevisao, lblRev, txtCdRev, lblData, txtDtRev, lblDscRev, txtDscRev, lblResp, txtResRev, pnlRevisaoGrid]);

        // ═══ TAB MRP ═══
        tspMRP.GripStyle = ToolStripGripStyle.Hidden;
        tspMRP.Items.AddRange([btnGravarMRP, btnLimparMRP, btnExcluirMRP, btnAv1M, btnAv2M, btnAv3M, btnAv4M]);
        tspMRP.Location = new Point(4, 4);
        tspMRP.Size = new Size(1052, 25);
        tspMRP.Dock = DockStyle.None;

        btnGravarMRP.DisplayStyle = ToolStripItemDisplayStyle.Text; btnGravarMRP.Text = "Gravar";
        btnLimparMRP.DisplayStyle = ToolStripItemDisplayStyle.Text; btnLimparMRP.Text = "Limpar";
        btnExcluirMRP.DisplayStyle = ToolStripItemDisplayStyle.Text; btnExcluirMRP.Text = "Excluir";
        btnAv1M.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1M.Text = "<<";
        btnAv2M.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2M.Text = "<";
        btnAv3M.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3M.Text = ">";
        btnAv4M.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4M.Text = ">>";

        int yM = 36;
        lblMatPri.Location = new Point(8, yM); lblMatPri.Size = new Size(100, h);
        lblMatPri.Text = "Matéria Prima :"; lblMatPri.TextAlign = ContentAlignment.MiddleRight;
        cbCdMatPri.Location = new Point(114, yM); cbCdMatPri.Size = new Size(160, h);
        cbCdMatPri.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdMatPri.FlatStyle = FlatStyle.Flat;

        lblDscMatPri.Location = new Point(284, yM); lblDscMatPri.Size = new Size(50, h);
        lblDscMatPri.Text = "Desc. :"; lblDscMatPri.TextAlign = ContentAlignment.MiddleRight;
        txtDscMatPri.Location = new Point(340, yM); txtDscMatPri.Size = new Size(500, h);
        txtDscMatPri.ReadOnly = true;
        txtDscMatPri.BackColor = Color.FromArgb(72, 78, 88);
        txtDscMatPri.ForeColor = Color.White;
        txtDscMatPri.BorderStyle = BorderStyle.FixedSingle;

        lblQuant.Location = new Point(850, yM); lblQuant.Size = new Size(50, h);
        lblQuant.Text = "Quant. :"; lblQuant.TextAlign = ContentAlignment.MiddleRight;
        txtQtdMatPri.Location = new Point(906, yM); txtQtdMatPri.Size = new Size(120, h);
        txtQtdMatPri.BorderStyle = BorderStyle.FixedSingle;

        grdMRP.Location = new Point(8, yM + 30);
        grdMRP.Size = new Size(1040, 440);
        grdMRP.AllowUserToAddRows = false;
        grdMRP.AllowUserToDeleteRows = false;
        grdMRP.ReadOnly = true;
        grdMRP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdMRP.RowHeadersVisible = false;
        grdMRP.BorderStyle = BorderStyle.FixedSingle;
        grdMRP.AutoGenerateColumns = false;
        var pnlMrpGrid = CriarBordaGrid(grdMRP);

        tabMRP.Controls.AddRange([tspMRP, lblMatPri, cbCdMatPri, lblDscMatPri, txtDscMatPri, lblQuant, txtQtdMatPri, pnlMrpGrid]);

        tabPlano.Controls.AddRange([lblPlano, cbCdPlaPro, txtDscPlaPro, tabPlanoSub]);

        // ═══ STATUS ═══
        stbBar.SizingGrip = false;
        stbLabel.Spring = true;
        stbLabel.Text = "Pronto";
        stbLabel.TextAlign = ContentAlignment.MiddleLeft;
        stbBar.Items.Add(stbLabel);

        // ═══ FORM ═══
        Controls.AddRange([
            tspToolbar,
            lblProduto, txtCdPro, txtDscPro,
            tabMain,
            stbBar
        ]);

        ClientSize = new Size(1100, 760);
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
        KeyPreview = true;
        Name = "FrmEpFicTec";
        ShowInTaskbar = false;
        Text = "Ficha Técnica do Produto";

        tspToolbar.ResumeLayout(false);
        tspProdCp.ResumeLayout(false);
        tspOperacao.ResumeLayout(false);
        tspControle.ResumeLayout(false);
        tspRevisao.ResumeLayout(false);
        tspMRP.ResumeLayout(false);
        tabMain.ResumeLayout(false);
        tabPlanoSub.ResumeLayout(false);
        tabFicha.ResumeLayout(false);
        tabFicha.PerformLayout();
        tabPlano.ResumeLayout(false);
        tabPlano.PerformLayout();
        tabOperacao.ResumeLayout(false);
        tabOperacao.PerformLayout();
        tabControle.ResumeLayout(false);
        tabControle.PerformLayout();
        tabRevisao.ResumeLayout(false);
        tabRevisao.PerformLayout();
        tabMRP.ResumeLayout(false);
        tabMRP.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grdProdCp).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdOperacao).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdControle).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdRevisao).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdMRP).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
