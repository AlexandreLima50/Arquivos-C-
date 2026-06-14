namespace Crisflex.App.Views;

partial class FrmEpPlaCom
{
    private System.ComponentModel.IContainer components = null!;

    // Toolbar principal
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;
    private ToolStripButton btnRefresh = null!;

    // Topo - Plano + Composto
    private Label lblPlano = null!, lblDscPlano = null!;
    private ComboBox cbCdPlaPro = null!;
    private TextBox txtDscPlaPro = null!;
    private Label lblComposto = null!, lblDscCp = null!;
    private ComboBox cbCdCp = null!;
    private TextBox txtDscCp = null!, txtPesoCp = null!;

    // TabControl para Fórmula / Operação / Controle / Revisão
    private TabControl tabMain = null!;
    private TabPage tabFormula = null!, tabOperacao = null!, tabControle = null!, tabRevisao = null!;

    // ═══ TAB FÓRMULA ═══
    private ToolStrip tspFormula = null!;
    private ToolStripButton btnGravarFormula = null!, btnLimparFormula = null!, btnExcluirFormula = null!;
    private ToolStripButton btnAv1F = null!, btnAv2F = null!, btnAv3F = null!, btnAv4F = null!;
    private Label lblNo = null!, lblMP = null!, lblDesc = null!, lblPeso = null!, lblTol = null!, lblPesoAcum = null!;
    private TextBox txtNControle = null!;
    private ComboBox cbCdMatPri = null!;
    private TextBox txtDscMatPri = null!, txtPesoFormula = null!, txtTolFormula = null!;
    private DataGridView grdFormula = null!;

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

        // Topo - Plano
        lblPlano = new Label();
        cbCdPlaPro = new ComboBox();
        lblDscPlano = new Label();
        txtDscPlaPro = new TextBox();

        // Topo - Composto
        lblComposto = new Label();
        cbCdCp = new ComboBox();
        lblDscCp = new Label();
        txtDscCp = new TextBox();
        txtPesoCp = new TextBox();

        // TabControl
        tabMain = new TabControl();
        tabFormula = new TabPage();
        tabOperacao = new TabPage();
        tabControle = new TabPage();
        tabRevisao = new TabPage();

        // ═══ TAB FÓRMULA ═══
        tspFormula = new ToolStrip();
        btnGravarFormula = new ToolStripButton();
        btnLimparFormula = new ToolStripButton();
        btnExcluirFormula = new ToolStripButton();
        btnAv1F = new ToolStripButton();
        btnAv2F = new ToolStripButton();
        btnAv3F = new ToolStripButton();
        btnAv4F = new ToolStripButton();
        lblNo = new Label();
        txtNControle = new TextBox();
        lblMP = new Label();
        cbCdMatPri = new ComboBox();
        lblDesc = new Label();
        txtDscMatPri = new TextBox();
        lblPeso = new Label();
        txtPesoFormula = new TextBox();
        lblTol = new Label();
        txtTolFormula = new TextBox();
        lblPesoAcum = new Label();
        grdFormula = new DataGridView();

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

        // Status
        stbBar = new StatusStrip();
        stbLabel = new ToolStripStatusLabel();

        tspToolbar.SuspendLayout();
        tspFormula.SuspendLayout();
        tspOperacao.SuspendLayout();
        tspControle.SuspendLayout();
        tspRevisao.SuspendLayout();
        tabMain.SuspendLayout();
        tabFormula.SuspendLayout();
        tabOperacao.SuspendLayout();
        tabControle.SuspendLayout();
        tabRevisao.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdFormula).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdOperacao).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdControle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdRevisao).BeginInit();
        SuspendLayout();

        // ═══ TOOLBAR PRINCIPAL ═══
        tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        tspToolbar.Items.AddRange([btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4, btnRefresh]);
        tspToolbar.Location = new Point(0, 0);
        tspToolbar.Name = "tspToolbar";
        tspToolbar.Size = new Size(1120, 25);
        tspToolbar.TabIndex = 0;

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

        // ═══ TOPO - PLANO ═══
        lblPlano.Location = new Point(8, 34);
        lblPlano.Size = new Size(70, 21);
        lblPlano.Text = "Plano Prod. :";
        lblPlano.TextAlign = ContentAlignment.MiddleRight;

        cbCdPlaPro.Location = new Point(84, 34);
        cbCdPlaPro.Size = new Size(80, 21);
        cbCdPlaPro.DropDownStyle = ComboBoxStyle.DropDownList;
        cbCdPlaPro.FlatStyle = FlatStyle.Flat;
        cbCdPlaPro.Tag = "N";

        lblDscPlano.Location = new Point(174, 34);
        lblDscPlano.Size = new Size(50, 21);
        lblDscPlano.Text = "Desc. :";
        lblDscPlano.TextAlign = ContentAlignment.MiddleRight;

        txtDscPlaPro.Location = new Point(230, 34);
        txtDscPlaPro.Size = new Size(350, 21);
        txtDscPlaPro.ReadOnly = true;
        txtDscPlaPro.BackColor = Color.FromArgb(72, 78, 88);
        txtDscPlaPro.ForeColor = Color.White;
        txtDscPlaPro.BorderStyle = BorderStyle.FixedSingle;

        // ═══ TOPO - COMPOSTO ═══
        lblComposto.Location = new Point(8, 68);
        lblComposto.Size = new Size(70, 21);
        lblComposto.Text = "Composto :";
        lblComposto.TextAlign = ContentAlignment.MiddleRight;

        cbCdCp.Location = new Point(84, 68);
        cbCdCp.Size = new Size(140, 21);
        cbCdCp.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdCp.FlatStyle = FlatStyle.Flat;
        cbCdCp.Tag = "N";

        lblDscCp.Location = new Point(234, 68);
        lblDscCp.Size = new Size(50, 21);
        lblDscCp.Text = "Desc. :";
        lblDscCp.TextAlign = ContentAlignment.MiddleRight;

        txtDscCp.Location = new Point(290, 68);
        txtDscCp.Size = new Size(420, 21);
        txtDscCp.ReadOnly = true;
        txtDscCp.BackColor = Color.FromArgb(72, 78, 88);
        txtDscCp.ForeColor = Color.White;
        txtDscCp.BorderStyle = BorderStyle.FixedSingle;

        txtPesoCp.Location = new Point(720, 68);
        txtPesoCp.Size = new Size(120, 21);
        txtPesoCp.ReadOnly = true;
        txtPesoCp.BackColor = Color.FromArgb(72, 78, 88);
        txtPesoCp.ForeColor = Color.White;
        txtPesoCp.BorderStyle = BorderStyle.FixedSingle;
        txtPesoCp.TextAlign = HorizontalAlignment.Right;

        // ═══ TAB CONTROL ═══
        tabMain.Location = new Point(8, 100);
        tabMain.Size = new Size(1104, 540);
        tabMain.TabPages.AddRange([tabFormula, tabOperacao, tabControle, tabRevisao]);

        tabFormula.Text = "Fórmula";
        tabOperacao.Text = "Operação";
        tabControle.Text = "Controle";
        tabRevisao.Text = "Revisão";

        // ═══════════════ TAB FÓRMULA ═══════════════
        tspFormula.GripStyle = ToolStripGripStyle.Hidden;
        tspFormula.Items.AddRange([btnGravarFormula, btnLimparFormula, btnExcluirFormula, btnAv1F, btnAv2F, btnAv3F, btnAv4F]);
        tspFormula.Location = new Point(4, 4);
        tspFormula.Size = new Size(1096, 25);
        tspFormula.Dock = DockStyle.None;

        btnGravarFormula.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnGravarFormula.Text = "Gravar";
        btnLimparFormula.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLimparFormula.Text = "Limpar";
        btnExcluirFormula.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnExcluirFormula.Text = "Excluir";
        btnAv1F.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1F.Text = "<<";
        btnAv2F.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2F.Text = "<";
        btnAv3F.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3F.Text = ">";
        btnAv4F.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4F.Text = ">>";

        int yF = 36;
        lblNo.Location = new Point(8, yF); lblNo.Size = new Size(30, 21);
        lblNo.Text = "No."; lblNo.TextAlign = ContentAlignment.MiddleRight;
        txtNControle.Location = new Point(44, yF); txtNControle.Size = new Size(60, 21);
        txtNControle.Tag = "N"; txtNControle.BorderStyle = BorderStyle.FixedSingle;

        lblMP.Location = new Point(114, yF); lblMP.Size = new Size(60, 21);
        lblMP.Text = "MP/SA :"; lblMP.TextAlign = ContentAlignment.MiddleRight;
        cbCdMatPri.Location = new Point(180, yF); cbCdMatPri.Size = new Size(140, 21);
        cbCdMatPri.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdMatPri.FlatStyle = FlatStyle.Flat;
        cbCdMatPri.Tag = "N";

        lblDesc.Location = new Point(330, yF); lblDesc.Size = new Size(50, 21);
        lblDesc.Text = "Desc. :"; lblDesc.TextAlign = ContentAlignment.MiddleRight;
        txtDscMatPri.Location = new Point(386, yF); txtDscMatPri.Size = new Size(310, 21);
        txtDscMatPri.ReadOnly = true;
        txtDscMatPri.BackColor = Color.FromArgb(72, 78, 88);
        txtDscMatPri.ForeColor = Color.White;
        txtDscMatPri.BorderStyle = BorderStyle.FixedSingle;

        lblPeso.Location = new Point(706, yF); lblPeso.Size = new Size(55, 21);
        lblPeso.Text = "Peso :"; lblPeso.TextAlign = ContentAlignment.MiddleRight;
        txtPesoFormula.Location = new Point(766, yF); txtPesoFormula.Size = new Size(100, 21);
        txtPesoFormula.BorderStyle = BorderStyle.FixedSingle;
        txtPesoFormula.TextAlign = HorizontalAlignment.Right;

        lblTol.Location = new Point(876, yF); lblTol.Size = new Size(60, 21);
        lblTol.Text = "Tol. :"; lblTol.TextAlign = ContentAlignment.MiddleRight;
        txtTolFormula.Location = new Point(942, yF); txtTolFormula.Size = new Size(80, 21);
        txtTolFormula.BorderStyle = BorderStyle.FixedSingle;

        lblPesoAcum.Location = new Point(876, 6); lblPesoAcum.Size = new Size(150, 21);
        lblPesoAcum.Text = "Peso Acum.: 0,0000";
        lblPesoAcum.TextAlign = ContentAlignment.MiddleLeft;

        grdFormula.Location = new Point(8, yF + 30);
        grdFormula.Size = new Size(1080, 430);
        grdFormula.AllowUserToAddRows = false;
        grdFormula.AllowUserToDeleteRows = false;
        grdFormula.ReadOnly = true;
        grdFormula.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdFormula.RowHeadersVisible = false;
        grdFormula.BorderStyle = BorderStyle.FixedSingle;
        grdFormula.AutoGenerateColumns = false;
        var pnlFormulaGrid = CriarBordaGrid(grdFormula);

        tabFormula.Controls.AddRange([tspFormula, lblNo, txtNControle, lblMP, cbCdMatPri, lblDesc, txtDscMatPri, lblPeso, txtPesoFormula, lblTol, txtTolFormula, lblPesoAcum, pnlFormulaGrid]);

        // ═══════════════ TAB OPERAÇÃO ═══════════════
        tspOperacao.GripStyle = ToolStripGripStyle.Hidden;
        tspOperacao.Items.AddRange([btnGravarOpe, btnLimparOpe, btnExcluirOpe, btnAv1O, btnAv2O, btnAv3O, btnAv4O]);
        tspOperacao.Location = new Point(4, 4);
        tspOperacao.Size = new Size(1096, 25);
        tspOperacao.Dock = DockStyle.None;

        btnGravarOpe.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnGravarOpe.Text = "Gravar";
        btnLimparOpe.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLimparOpe.Text = "Limpar";
        btnExcluirOpe.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnExcluirOpe.Text = "Excluir";
        btnAv1O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1O.Text = "<<";
        btnAv2O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2O.Text = "<";
        btnAv3O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3O.Text = ">";
        btnAv4O.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4O.Text = ">>";

        int yO = 36;
        lblOper.Location = new Point(8, yO); lblOper.Size = new Size(40, 21);
        lblOper.Text = "Oper:"; lblOper.TextAlign = ContentAlignment.MiddleRight;
        txtCdOpe.Location = new Point(54, yO); txtCdOpe.Size = new Size(60, 21);
        txtCdOpe.Tag = "N"; txtCdOpe.BorderStyle = BorderStyle.FixedSingle;

        lblDscOpe.Location = new Point(124, yO); lblDscOpe.Size = new Size(50, 21);
        lblDscOpe.Text = "Desc. :"; lblDscOpe.TextAlign = ContentAlignment.MiddleRight;
        txtDscOpe.Location = new Point(180, yO); txtDscOpe.Size = new Size(780, 40);
        txtDscOpe.Multiline = true;
        txtDscOpe.BorderStyle = BorderStyle.FixedSingle;

        lblTempo.Location = new Point(970, yO); lblTempo.Size = new Size(45, 21);
        lblTempo.Text = "Tempo:"; lblTempo.TextAlign = ContentAlignment.MiddleRight;
        txtTempoOpe.Location = new Point(1020, yO); txtTempoOpe.Size = new Size(70, 21);
        txtTempoOpe.BorderStyle = BorderStyle.FixedSingle;

        grdOperacao.Location = new Point(8, yO + 44);
        grdOperacao.Size = new Size(1080, 420);
        grdOperacao.AllowUserToAddRows = false;
        grdOperacao.AllowUserToDeleteRows = false;
        grdOperacao.ReadOnly = true;
        grdOperacao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdOperacao.RowHeadersVisible = false;
        grdOperacao.BorderStyle = BorderStyle.FixedSingle;
        grdOperacao.AutoGenerateColumns = false;
        var pnlOperacaoGrid = CriarBordaGrid(grdOperacao);

        tabOperacao.Controls.AddRange([tspOperacao, lblOper, txtCdOpe, lblDscOpe, txtDscOpe, lblTempo, txtTempoOpe, pnlOperacaoGrid]);

        // ═══════════════ TAB CONTROLE ═══════════════
        tspControle.GripStyle = ToolStripGripStyle.Hidden;
        tspControle.Items.AddRange([btnGravarCtl, btnLimparCtl, btnExcluirCtl, btnAv1C, btnAv2C, btnAv3C, btnAv4C]);
        tspControle.Location = new Point(4, 4);
        tspControle.Size = new Size(1096, 25);
        tspControle.Dock = DockStyle.None;

        btnGravarCtl.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnGravarCtl.Text = "Gravar";
        btnLimparCtl.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLimparCtl.Text = "Limpar";
        btnExcluirCtl.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnExcluirCtl.Text = "Excluir";
        btnAv1C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1C.Text = "<<";
        btnAv2C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2C.Text = "<";
        btnAv3C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3C.Text = ">";
        btnAv4C.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4C.Text = ">>";

        int yC = 36;
        lblNoCtl.Location = new Point(8, yC); lblNoCtl.Size = new Size(30, 21);
        lblNoCtl.Text = "No."; lblNoCtl.TextAlign = ContentAlignment.MiddleRight;
        txtCdIns.Location = new Point(44, yC); txtCdIns.Size = new Size(60, 21);
        txtCdIns.Tag = "N"; txtCdIns.BorderStyle = BorderStyle.FixedSingle;

        lblOpCtl.Location = new Point(114, yC); lblOpCtl.Size = new Size(30, 21);
        lblOpCtl.Text = "Op."; lblOpCtl.TextAlign = ContentAlignment.MiddleRight;
        txtCdOpeCtl.Location = new Point(150, yC); txtCdOpeCtl.Size = new Size(60, 21);
        txtCdOpeCtl.BorderStyle = BorderStyle.FixedSingle;

        lblCaract.Location = new Point(220, yC); lblCaract.Size = new Size(80, 21);
        lblCaract.Text = "Característica:"; lblCaract.TextAlign = ContentAlignment.MiddleRight;
        txtCaracteristica.Location = new Point(306, yC); txtCaracteristica.Size = new Size(350, 21);
        txtCaracteristica.BorderStyle = BorderStyle.FixedSingle;

        lblEspec.Location = new Point(8, yC + 28); lblEspec.Size = new Size(80, 21);
        lblEspec.Text = "Especificação:"; lblEspec.TextAlign = ContentAlignment.MiddleRight;
        txtEspecificacao.Location = new Point(96, yC + 28); txtEspecificacao.Size = new Size(560, 21);
        txtEspecificacao.BorderStyle = BorderStyle.FixedSingle;

        lblFreq.Location = new Point(666, yC + 28); lblFreq.Size = new Size(70, 21);
        lblFreq.Text = "Frequência:"; lblFreq.TextAlign = ContentAlignment.MiddleRight;
        txtFrequencia.Location = new Point(742, yC + 28); txtFrequencia.Size = new Size(150, 21);
        txtFrequencia.BorderStyle = BorderStyle.FixedSingle;

        lblInst.Location = new Point(8, yC + 56); lblInst.Size = new Size(80, 21);
        lblInst.Text = "Instrumento:"; lblInst.TextAlign = ContentAlignment.MiddleRight;
        txtInstrumento.Location = new Point(96, yC + 56); txtInstrumento.Size = new Size(560, 21);
        txtInstrumento.BorderStyle = BorderStyle.FixedSingle;

        grdControle.Location = new Point(8, yC + 84);
        grdControle.Size = new Size(1080, 380);
        grdControle.AllowUserToAddRows = false;
        grdControle.AllowUserToDeleteRows = false;
        grdControle.ReadOnly = true;
        grdControle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdControle.RowHeadersVisible = false;
        grdControle.BorderStyle = BorderStyle.FixedSingle;
        grdControle.AutoGenerateColumns = false;
        var pnlControleGrid = CriarBordaGrid(grdControle);

        tabControle.Controls.AddRange([tspControle, lblNoCtl, txtCdIns, lblOpCtl, txtCdOpeCtl, lblCaract, txtCaracteristica, lblEspec, txtEspecificacao, lblFreq, txtFrequencia, lblInst, txtInstrumento, pnlControleGrid]);

        // ═══════════════ TAB REVISÃO ═══════════════
        tspRevisao.GripStyle = ToolStripGripStyle.Hidden;
        tspRevisao.Items.AddRange([btnGravarRev, btnLimparRev, btnExcluirRev, btnAv1R, btnAv2R, btnAv3R, btnAv4R]);
        tspRevisao.Location = new Point(4, 4);
        tspRevisao.Size = new Size(1096, 25);
        tspRevisao.Dock = DockStyle.None;

        btnGravarRev.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnGravarRev.Text = "Gravar";
        btnLimparRev.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLimparRev.Text = "Limpar";
        btnExcluirRev.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnExcluirRev.Text = "Excluir";
        btnAv1R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv1R.Text = "<<";
        btnAv2R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv2R.Text = "<";
        btnAv3R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv3R.Text = ">";
        btnAv4R.DisplayStyle = ToolStripItemDisplayStyle.Text; btnAv4R.Text = ">>";

        int yR = 36;
        lblRev.Location = new Point(8, yR); lblRev.Size = new Size(40, 21);
        lblRev.Text = "Rev."; lblRev.TextAlign = ContentAlignment.MiddleRight;
        txtCdRev.Location = new Point(54, yR); txtCdRev.Size = new Size(60, 21);
        txtCdRev.Tag = "N"; txtCdRev.BorderStyle = BorderStyle.FixedSingle;

        lblData.Location = new Point(124, yR); lblData.Size = new Size(40, 21);
        lblData.Text = "Data:"; lblData.TextAlign = ContentAlignment.MiddleRight;
        txtDtRev.Location = new Point(170, yR); txtDtRev.Size = new Size(120, 21);
        txtDtRev.BorderStyle = BorderStyle.FixedSingle;

        lblDscRev.Location = new Point(300, yR); lblDscRev.Size = new Size(60, 21);
        lblDscRev.Text = "Descrição:"; lblDscRev.TextAlign = ContentAlignment.MiddleRight;
        txtDscRev.Location = new Point(366, yR); txtDscRev.Size = new Size(500, 40);
        txtDscRev.Multiline = true;
        txtDscRev.BorderStyle = BorderStyle.FixedSingle;

        lblResp.Location = new Point(8, yR + 44); lblResp.Size = new Size(80, 21);
        lblResp.Text = "Responsável:"; lblResp.TextAlign = ContentAlignment.MiddleRight;
        txtResRev.Location = new Point(96, yR + 44); txtResRev.Size = new Size(250, 21);
        txtResRev.BorderStyle = BorderStyle.FixedSingle;

        grdRevisao.Location = new Point(8, yR + 72);
        grdRevisao.Size = new Size(1080, 390);
        grdRevisao.AllowUserToAddRows = false;
        grdRevisao.AllowUserToDeleteRows = false;
        grdRevisao.ReadOnly = true;
        grdRevisao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdRevisao.RowHeadersVisible = false;
        grdRevisao.BorderStyle = BorderStyle.FixedSingle;
        grdRevisao.AutoGenerateColumns = false;
        var pnlRevisaoGrid = CriarBordaGrid(grdRevisao);

        tabRevisao.Controls.AddRange([tspRevisao, lblRev, txtCdRev, lblData, txtDtRev, lblDscRev, txtDscRev, lblResp, txtResRev, pnlRevisaoGrid]);

        // ═══ STATUS ═══
        stbBar.SizingGrip = false;
        stbLabel.Spring = true;
        stbLabel.Text = "Pronto";
        stbLabel.TextAlign = ContentAlignment.MiddleLeft;
        stbBar.Items.Add(stbLabel);

        // ═══ FORM ═══
        Controls.AddRange([
            tspToolbar,
            lblPlano, cbCdPlaPro, lblDscPlano, txtDscPlaPro,
            lblComposto, cbCdCp, lblDscCp, txtDscCp, txtPesoCp,
            tabMain,
            stbBar
        ]);

        ClientSize = new Size(1120, 680);
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
        KeyPreview = true;
        Name = "FrmEpPlaCom";
        ShowInTaskbar = false;
        Text = "Plano de Produção - Composto / Aceleração";

        tspToolbar.ResumeLayout(false);
        tspFormula.ResumeLayout(false);
        tspOperacao.ResumeLayout(false);
        tspControle.ResumeLayout(false);
        tspRevisao.ResumeLayout(false);
        tabMain.ResumeLayout(false);
        tabFormula.ResumeLayout(false);
        tabFormula.PerformLayout();
        tabOperacao.ResumeLayout(false);
        tabOperacao.PerformLayout();
        tabControle.ResumeLayout(false);
        tabControle.PerformLayout();
        tabRevisao.ResumeLayout(false);
        tabRevisao.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grdFormula).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdOperacao).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdControle).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdRevisao).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
