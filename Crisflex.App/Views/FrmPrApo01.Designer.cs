namespace Crisflex.App.Views;

partial class FrmPrApo01
{
    private System.ComponentModel.IContainer components = null!;

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnNovo = null!, btnGravar = null!, btnLimpar = null!;
    private ToolStripButton btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Identificação do Apontamento
    private Label lblNumApo = null!, lblDtApo = null!;
    private Label lblChapa = null!, lblNomeFunc = null!;
    private TextBox txtNumApo = null!, txtDtApo = null!;
    private TextBox txtChapa = null!, txtNomeFunc = null!;

    // Meio - Dados do Processo
    private Label lblCdPro = null!, lblDscPro = null!;
    private Label lblLote = null!, lblCdOperacao = null!;
    private Label lblCdSet = null!, lblPrateleira = null!;
    private Label lblQtdProd = null!;
    private TextBox txtCdPro = null!, txtDscPro = null!;
    private TextBox txtLoteProducao = null!;
    private TextBox txtCdOperacao = null!, txtDscOperacao = null!;
    private TextBox txtCdSet = null!, txtDscSet = null!;
    private TextBox txtPrateleiraCod = null!;
    private TextBox txtQtdProd = null!;

    // Rodapé - Grade e Totalizadores
    private GroupBox fraGrid = null!;
    private DataGridView grdApontamentos = null!;
    private Label lblTotPecas = null!, lblTotPeso = null!;
    private TextBox txtTotPecas = null!, txtTotPeso = null!;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // Toolbar
        tspToolbar = new ToolStrip();
        btnNovo = new ToolStripButton();
        btnGravar = new ToolStripButton();
        btnLimpar = new ToolStripButton();
        btnExcluir = new ToolStripButton();
        btnSair = new ToolStripButton();
        btnAv1 = new ToolStripButton();
        btnAv2 = new ToolStripButton();
        btnAv3 = new ToolStripButton();
        btnAv4 = new ToolStripButton();

        // Topo
        lblNumApo = new Label();
        txtNumApo = new TextBox();
        lblDtApo = new Label();
        txtDtApo = new TextBox();
        lblChapa = new Label();
        txtChapa = new TextBox();
        lblNomeFunc = new Label();
        txtNomeFunc = new TextBox();

        // Meio
        lblCdPro = new Label();
        txtCdPro = new TextBox();
        lblDscPro = new Label();
        txtDscPro = new TextBox();
        lblLote = new Label();
        txtLoteProducao = new TextBox();
        lblCdOperacao = new Label();
        txtCdOperacao = new TextBox();
        txtDscOperacao = new TextBox();
        lblCdSet = new Label();
        txtCdSet = new TextBox();
        txtDscSet = new TextBox();
        lblPrateleira = new Label();
        txtPrateleiraCod = new TextBox();
        lblQtdProd = new Label();
        txtQtdProd = new TextBox();

        // Rodapé - Grid
        fraGrid = new GroupBox();
        grdApontamentos = new DataGridView();
        lblTotPecas = new Label();
        txtTotPecas = new TextBox();
        lblTotPeso = new Label();
        txtTotPeso = new TextBox();

        // Status
        stbBar = new StatusStrip();
        stbLabel = new ToolStripStatusLabel();

        tspToolbar.SuspendLayout();
        fraGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdApontamentos).BeginInit();
        SuspendLayout();

        // ═══ TOOLBAR ═══
        tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        tspToolbar.Items.AddRange([btnNovo, btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4]);
        tspToolbar.Location = new Point(0, 0);
        tspToolbar.Name = "tspToolbar";
        tspToolbar.Size = new Size(1100, 25);
        tspToolbar.TabIndex = 0;

        btnNovo.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnNovo.Name = "btnNovo"; btnNovo.Text = "Novo";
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

        // ═══ LINHA 1: Nº Lançamento + Data ═══
        lblNumApo.Location = new Point(8, 34);
        lblNumApo.Size = new Size(110, 24);
        lblNumApo.Text = "Nº Lançamento :";
        lblNumApo.TextAlign = ContentAlignment.MiddleRight;

        txtNumApo.Location = new Point(124, 34);
        txtNumApo.Size = new Size(120, 24);
        txtNumApo.ReadOnly = true;
        txtNumApo.TextAlign = HorizontalAlignment.Right;
        txtNumApo.BackColor = Color.FromArgb(72, 78, 88);
        txtNumApo.ForeColor = Color.White;
        txtNumApo.BorderStyle = BorderStyle.FixedSingle;

        lblDtApo.Location = new Point(340, 34);
        lblDtApo.Size = new Size(80, 24);
        lblDtApo.Text = "Data :";
        lblDtApo.TextAlign = ContentAlignment.MiddleRight;

        txtDtApo.Location = new Point(426, 34);
        txtDtApo.Size = new Size(160, 24);
        txtDtApo.BorderStyle = BorderStyle.FixedSingle;

        // ═══ LINHA 2: Chapa (Funcionário) + Nome ═══
        int y = 74;
        lblChapa.Location = new Point(8, y);
        lblChapa.Size = new Size(110, 24);
        lblChapa.Text = "Chapa (Operador) :";
        lblChapa.TextAlign = ContentAlignment.MiddleRight;

        txtChapa.Location = new Point(124, y);
        txtChapa.Size = new Size(120, 24);
        txtChapa.TextAlign = HorizontalAlignment.Right;
        txtChapa.BorderStyle = BorderStyle.FixedSingle;

        lblNomeFunc.Location = new Point(254, y);
        lblNomeFunc.Size = new Size(50, 24);
        lblNomeFunc.Text = "Nome :";
        lblNomeFunc.TextAlign = ContentAlignment.MiddleRight;

        txtNomeFunc.Location = new Point(310, y);
        txtNomeFunc.Size = new Size(450, 24);
        txtNomeFunc.ReadOnly = true;
        txtNomeFunc.BackColor = Color.FromArgb(72, 78, 88);
        txtNomeFunc.ForeColor = Color.White;
        txtNomeFunc.BorderStyle = BorderStyle.FixedSingle;

        // ═══ LINHA 3: Produto + Descrição ═══
        y += 40;
        lblCdPro.Location = new Point(8, y);
        lblCdPro.Size = new Size(110, 24);
        lblCdPro.Text = "Produto :";
        lblCdPro.TextAlign = ContentAlignment.MiddleRight;

        txtCdPro.Location = new Point(124, y);
        txtCdPro.Size = new Size(120, 24);
        txtCdPro.BorderStyle = BorderStyle.FixedSingle;

        lblDscPro.Location = new Point(254, y);
        lblDscPro.Size = new Size(50, 24);
        lblDscPro.Text = "Desc. :";
        lblDscPro.TextAlign = ContentAlignment.MiddleRight;

        txtDscPro.Location = new Point(310, y);
        txtDscPro.Size = new Size(450, 24);
        txtDscPro.ReadOnly = true;
        txtDscPro.BackColor = Color.FromArgb(72, 78, 88);
        txtDscPro.ForeColor = Color.White;
        txtDscPro.BorderStyle = BorderStyle.FixedSingle;

        // ═══ LINHA 4: Lote + Operação ═══
        y += 40;
        lblLote.Location = new Point(8, y);
        lblLote.Size = new Size(110, 24);
        lblLote.Text = "Lote :";
        lblLote.TextAlign = ContentAlignment.MiddleRight;

        txtLoteProducao.Location = new Point(124, y);
        txtLoteProducao.Size = new Size(120, 24);
        txtLoteProducao.TextAlign = HorizontalAlignment.Right;
        txtLoteProducao.BorderStyle = BorderStyle.FixedSingle;

        lblCdOperacao.Location = new Point(280, y);
        lblCdOperacao.Size = new Size(80, 24);
        lblCdOperacao.Text = "Operação :";
        lblCdOperacao.TextAlign = ContentAlignment.MiddleRight;

        txtCdOperacao.Location = new Point(366, y);
        txtCdOperacao.Size = new Size(80, 24);
        txtCdOperacao.BorderStyle = BorderStyle.FixedSingle;

        txtDscOperacao.Location = new Point(456, y);
        txtDscOperacao.Size = new Size(304, 24);
        txtDscOperacao.ReadOnly = true;
        txtDscOperacao.BackColor = Color.FromArgb(72, 78, 88);
        txtDscOperacao.ForeColor = Color.White;
        txtDscOperacao.BorderStyle = BorderStyle.FixedSingle;

        // ═══ LINHA 5: Setor + Prateleira ═══
        y += 40;
        lblCdSet.Location = new Point(8, y);
        lblCdSet.Size = new Size(110, 24);
        lblCdSet.Text = "Setor :";
        lblCdSet.TextAlign = ContentAlignment.MiddleRight;

        txtCdSet.Location = new Point(124, y);
        txtCdSet.Size = new Size(80, 24);
        txtCdSet.BorderStyle = BorderStyle.FixedSingle;

        txtDscSet.Location = new Point(214, y);
        txtDscSet.Size = new Size(260, 24);
        txtDscSet.ReadOnly = true;
        txtDscSet.BackColor = Color.FromArgb(72, 78, 88);
        txtDscSet.ForeColor = Color.White;
        txtDscSet.BorderStyle = BorderStyle.FixedSingle;

        lblPrateleira.Location = new Point(500, y);
        lblPrateleira.Size = new Size(80, 24);
        lblPrateleira.Text = "Prateleira :";
        lblPrateleira.TextAlign = ContentAlignment.MiddleRight;

        txtPrateleiraCod.Location = new Point(586, y);
        txtPrateleiraCod.Size = new Size(174, 24);
        txtPrateleiraCod.BorderStyle = BorderStyle.FixedSingle;

        // ═══ LINHA 6: Quantidade ═══
        y += 40;
        lblQtdProd.Location = new Point(8, y);
        lblQtdProd.Size = new Size(110, 24);
        lblQtdProd.Text = "Quantidade :";
        lblQtdProd.TextAlign = ContentAlignment.MiddleRight;

        txtQtdProd.Location = new Point(124, y);
        txtQtdProd.Size = new Size(160, 24);
        txtQtdProd.TextAlign = HorizontalAlignment.Right;
        txtQtdProd.BorderStyle = BorderStyle.FixedSingle;

        // ═══ RODAPÉ - GRID ═══
        y += 46;
        fraGrid.Text = "Apontamentos do Dia";
        fraGrid.Location = new Point(8, y);
        fraGrid.Size = new Size(1080, 340);
        fraGrid.FlatStyle = FlatStyle.Flat;
        fraGrid.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

        grdApontamentos.Location = new Point(8, 22);
        grdApontamentos.Size = new Size(1062, 268);
        grdApontamentos.AllowUserToAddRows = false;
        grdApontamentos.AllowUserToDeleteRows = false;
        grdApontamentos.ReadOnly = true;
        grdApontamentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdApontamentos.RowHeadersVisible = false;
        grdApontamentos.BorderStyle = BorderStyle.FixedSingle;
        grdApontamentos.AutoGenerateColumns = false;

        // Totalizadores abaixo do grid
        lblTotPecas.Location = new Point(220, 298);
        lblTotPecas.Size = new Size(110, 24);
        lblTotPecas.Text = "Total Peças :";
        lblTotPecas.TextAlign = ContentAlignment.MiddleRight;
        lblTotPecas.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

        txtTotPecas.Location = new Point(336, 298);
        txtTotPecas.Size = new Size(140, 24);
        txtTotPecas.ReadOnly = true;
        txtTotPecas.TextAlign = HorizontalAlignment.Right;
        txtTotPecas.BackColor = Color.FromArgb(72, 78, 88);
        txtTotPecas.ForeColor = Color.White;
        txtTotPecas.BorderStyle = BorderStyle.FixedSingle;
        txtTotPecas.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

        lblTotPeso.Location = new Point(520, 298);
        lblTotPeso.Size = new Size(110, 24);
        lblTotPeso.Text = "Peso Total (kg) :";
        lblTotPeso.TextAlign = ContentAlignment.MiddleRight;
        lblTotPeso.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

        txtTotPeso.Location = new Point(636, 298);
        txtTotPeso.Size = new Size(140, 24);
        txtTotPeso.ReadOnly = true;
        txtTotPeso.TextAlign = HorizontalAlignment.Right;
        txtTotPeso.BackColor = Color.FromArgb(72, 78, 88);
        txtTotPeso.ForeColor = Color.White;
        txtTotPeso.BorderStyle = BorderStyle.FixedSingle;
        txtTotPeso.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

        fraGrid.Controls.AddRange([
            grdApontamentos, lblTotPecas, txtTotPecas, lblTotPeso, txtTotPeso
        ]);

        // ═══ STATUS ═══
        stbBar.SizingGrip = false;
        stbLabel.Spring = true;
        stbLabel.Text = "Pronto";
        stbLabel.TextAlign = ContentAlignment.MiddleLeft;
        stbBar.Items.Add(stbLabel);

        // ═══ FORM ═══
        Controls.AddRange([
            tspToolbar,
            lblNumApo, txtNumApo, lblDtApo, txtDtApo,
            lblChapa, txtChapa, lblNomeFunc, txtNomeFunc,
            lblCdPro, txtCdPro, lblDscPro, txtDscPro,
            lblLote, txtLoteProducao,
            lblCdOperacao, txtCdOperacao, txtDscOperacao,
            lblCdSet, txtCdSet, txtDscSet,
            lblPrateleira, txtPrateleiraCod,
            lblQtdProd, txtQtdProd,
            fraGrid,
            stbBar
        ]);

        ClientSize = new Size(1100, 680);
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
        KeyPreview = true;
        Name = "FrmPrApo01";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lançamento de Produção";

        tspToolbar.ResumeLayout(false);
        fraGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grdApontamentos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}