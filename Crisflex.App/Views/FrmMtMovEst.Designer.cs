namespace Crisflex.App.Views;

partial class FrmMtMovEst
{
    private System.ComponentModel.IContainer components = null!;

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnNovoLanc = null!, btnGravar = null!, btnLimpar = null!;
    private ToolStripButton btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Identificação
    private Label lblMP = null!, lblSaldo = null!;
    private ComboBox cbCdMatPri = null!;
    private TextBox txtDscMatPri = null!, txtSldEst = null!;

    // Meio - Dados da Movimentação
    private Label lblLancamento = null!, lblDtMov = null!, lblTpMov = null!;
    private Label lblQtdMov = null!, lblRAS = null!, lblObs = null!;
    private TextBox txtNumLanEst = null!, txtDtMov = null!, txtDscTpMov = null!;
    private TextBox txtQtdMov = null!, txtNumRAS = null!, txtObsMov = null!;
    private ComboBox cbCdTpMov = null!;

    // Grade inferior
    private GroupBox fraGrid = null!;
    private DataGridView grdMovEst = null!;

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
        btnNovoLanc = new ToolStripButton();
        btnGravar = new ToolStripButton();
        btnLimpar = new ToolStripButton();
        btnExcluir = new ToolStripButton();
        btnSair = new ToolStripButton();
        btnAv1 = new ToolStripButton();
        btnAv2 = new ToolStripButton();
        btnAv3 = new ToolStripButton();
        btnAv4 = new ToolStripButton();

        // Topo
        lblMP = new Label();
        cbCdMatPri = new ComboBox();
        txtDscMatPri = new TextBox();
        lblSaldo = new Label();
        txtSldEst = new TextBox();

        // Meio
        lblLancamento = new Label();
        txtNumLanEst = new TextBox();
        lblDtMov = new Label();
        txtDtMov = new TextBox();
        lblTpMov = new Label();
        cbCdTpMov = new ComboBox();
        txtDscTpMov = new TextBox();
        lblQtdMov = new Label();
        txtQtdMov = new TextBox();
        lblRAS = new Label();
        txtNumRAS = new TextBox();
        lblObs = new Label();
        txtObsMov = new TextBox();

        // Grid
        fraGrid = new GroupBox();
        grdMovEst = new DataGridView();

        // Status
        stbBar = new StatusStrip();
        stbLabel = new ToolStripStatusLabel();

        tspToolbar.SuspendLayout();
        fraGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdMovEst).BeginInit();
        SuspendLayout();

        // ═══ TOOLBAR ═══
        tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        tspToolbar.Items.AddRange([btnNovoLanc, btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4]);
        tspToolbar.Location = new Point(0, 0);
        tspToolbar.Name = "tspToolbar";
        tspToolbar.Size = new Size(1100, 25);
        tspToolbar.TabIndex = 0;

        btnNovoLanc.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnNovoLanc.Name = "btnNovoLanc"; btnNovoLanc.Text = "Novo";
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

        // ═══ TOPO - MATÉRIA PRIMA ═══
        lblMP.Location = new Point(8, 34);
        lblMP.Size = new Size(120, 24);
        lblMP.Text = "MP/Semi Acabado :";
        lblMP.TextAlign = ContentAlignment.MiddleRight;

        cbCdMatPri.Location = new Point(134, 34);
        cbCdMatPri.Size = new Size(160, 24);
        cbCdMatPri.DropDownStyle = ComboBoxStyle.DropDown;
        cbCdMatPri.FlatStyle = FlatStyle.Flat;
        cbCdMatPri.Tag = "N";

        txtDscMatPri.Location = new Point(304, 34);
        txtDscMatPri.Size = new Size(450, 24);
        txtDscMatPri.ReadOnly = true;
        txtDscMatPri.BackColor = Color.FromArgb(72, 78, 88);
        txtDscMatPri.ForeColor = Color.White;
        txtDscMatPri.BorderStyle = BorderStyle.FixedSingle;

        // ═══ LINHA SALDO ═══
        lblSaldo.Location = new Point(8, 68);
        lblSaldo.Size = new Size(120, 24);
        lblSaldo.Text = "Saldo Estoque :";
        lblSaldo.TextAlign = ContentAlignment.MiddleRight;

        txtSldEst.Location = new Point(134, 68);
        txtSldEst.Size = new Size(160, 24);
        txtSldEst.ReadOnly = true;
        txtSldEst.TextAlign = HorizontalAlignment.Right;
        txtSldEst.BackColor = Color.FromArgb(72, 78, 88);
        txtSldEst.ForeColor = Color.White;
        txtSldEst.BorderStyle = BorderStyle.FixedSingle;

        // ═══ MEIO - DADOS DA MOVIMENTAÇÃO ═══
        int yM = 108;

        lblLancamento.Location = new Point(8, yM);
        lblLancamento.Size = new Size(120, 24);
        lblLancamento.Text = "Lançamento :";
        lblLancamento.TextAlign = ContentAlignment.MiddleRight;

        txtNumLanEst.Location = new Point(134, yM);
        txtNumLanEst.Size = new Size(120, 24);
        txtNumLanEst.ReadOnly = true;
        txtNumLanEst.TextAlign = HorizontalAlignment.Right;
        txtNumLanEst.BackColor = Color.FromArgb(72, 78, 88);
        txtNumLanEst.ForeColor = Color.White;
        txtNumLanEst.BorderStyle = BorderStyle.FixedSingle;

        lblDtMov.Location = new Point(300, yM);
        lblDtMov.Size = new Size(110, 24);
        lblDtMov.Text = "Dt. Movimento :";
        lblDtMov.TextAlign = ContentAlignment.MiddleRight;

        txtDtMov.Location = new Point(416, yM);
        txtDtMov.Size = new Size(160, 24);
        txtDtMov.BorderStyle = BorderStyle.FixedSingle;

        // Linha TpMov
        yM += 40;
        lblTpMov.Location = new Point(8, yM);
        lblTpMov.Size = new Size(120, 24);
        lblTpMov.Text = "Tipo Movimento :";
        lblTpMov.TextAlign = ContentAlignment.MiddleRight;

        cbCdTpMov.Location = new Point(134, yM);
        cbCdTpMov.Size = new Size(120, 24);
        cbCdTpMov.DropDownStyle = ComboBoxStyle.DropDownList;
        cbCdTpMov.FlatStyle = FlatStyle.Flat;
        cbCdTpMov.Tag = "N";

        txtDscTpMov.Location = new Point(264, yM);
        txtDscTpMov.Size = new Size(600, 24);
        txtDscTpMov.ReadOnly = true;
        txtDscTpMov.BackColor = Color.FromArgb(72, 78, 88);
        txtDscTpMov.ForeColor = Color.White;
        txtDscTpMov.BorderStyle = BorderStyle.FixedSingle;

        // Linha Qtd + RAS
        yM += 40;
        lblQtdMov.Location = new Point(8, yM);
        lblQtdMov.Size = new Size(120, 24);
        lblQtdMov.Text = "Quantidade :";
        lblQtdMov.TextAlign = ContentAlignment.MiddleRight;

        txtQtdMov.Location = new Point(134, yM);
        txtQtdMov.Size = new Size(160, 24);
        txtQtdMov.TextAlign = HorizontalAlignment.Right;
        txtQtdMov.BorderStyle = BorderStyle.FixedSingle;

        lblRAS.Location = new Point(320, yM);
        lblRAS.Size = new Size(120, 24);
        lblRAS.Text = "No. Rastreamento :";
        lblRAS.TextAlign = ContentAlignment.MiddleRight;

        txtNumRAS.Location = new Point(446, yM);
        txtNumRAS.Size = new Size(160, 24);
        txtNumRAS.TextAlign = HorizontalAlignment.Right;
        txtNumRAS.BorderStyle = BorderStyle.FixedSingle;

        // Linha Obs
        yM += 40;
        lblObs.Location = new Point(8, yM);
        lblObs.Size = new Size(120, 24);
        lblObs.Text = "Observação :";
        lblObs.TextAlign = ContentAlignment.MiddleRight;

        txtObsMov.Location = new Point(134, yM);
        txtObsMov.Size = new Size(730, 24);
        txtObsMov.MaxLength = 50;
        txtObsMov.BorderStyle = BorderStyle.FixedSingle;

        // ═══ GRID ═══
        fraGrid.Text = "Histórico de Movimentação";
        fraGrid.Location = new Point(8, yM + 40);
        fraGrid.Size = new Size(1080, 394);
        fraGrid.FlatStyle = FlatStyle.Flat;
        fraGrid.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

        grdMovEst.Location = new Point(8, 22);
        grdMovEst.Size = new Size(1062, 362);
        grdMovEst.AllowUserToAddRows = false;
        grdMovEst.AllowUserToDeleteRows = false;
        grdMovEst.ReadOnly = true;
        grdMovEst.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdMovEst.RowHeadersVisible = false;
        grdMovEst.BorderStyle = BorderStyle.FixedSingle;
        grdMovEst.AutoGenerateColumns = false;
        fraGrid.Controls.Add(grdMovEst);

        // ═══ STATUS ═══
        stbBar.SizingGrip = false;
        stbLabel.Spring = true;
        stbLabel.Text = "Pronto";
        stbLabel.TextAlign = ContentAlignment.MiddleLeft;
        stbBar.Items.Add(stbLabel);

        // ═══ FORM ═══
        Controls.AddRange([
            tspToolbar,
            lblMP, cbCdMatPri, txtDscMatPri,
            lblSaldo, txtSldEst,
            lblLancamento, txtNumLanEst, lblDtMov, txtDtMov,
            lblTpMov, cbCdTpMov, txtDscTpMov,
            lblQtdMov, txtQtdMov, lblRAS, txtNumRAS,
            lblObs, txtObsMov,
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
        Name = "FrmMtMovEst";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Movimento de Estoque";

        tspToolbar.ResumeLayout(false);
        fraGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grdMovEst).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}