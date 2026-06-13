namespace Crisflex.App.Views;

partial class FrmRcImportarXML
{
    private System.ComponentModel.IContainer components = null!;

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnImportarXML = null!, btnGravar = null!, btnLimpar = null!;
    private ToolStripButton btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Cabeçalho NF
    private Label lblNF = null!, lblChave = null!, lblDtEmi = null!, lblDtEnt = null!;
    private TextBox txtNF = null!, txtChaveNFe = null!, txtDtEmiNF = null!, txtDtEntNF = null!;
    private Label lblCNPJ = null!, lblRazSoc = null!, lblIE = null!;
    private TextBox txtCNPJFor = null!, txtRazSocFor = null!, txtIeFor = null!;
    private Label lblPath = null!;
    private TextBox txtCaminho = null!;
    private Button btnProcuraArquivo = null!;

    // Meio - Grade de Itens
    private GroupBox fraItens = null!;
    private DataGridView grdItens = null!;

    // Rodapé - Totais
    private Label lblVProd = null!, lblVICMS = null!, lblVIPI = null!, lblVNF = null!;
    private TextBox txtVProd = null!, txtVICMS = null!, txtVIPI = null!, txtVNF = null!;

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
        btnImportarXML = new ToolStripButton();
        btnGravar = new ToolStripButton();
        btnLimpar = new ToolStripButton();
        btnExcluir = new ToolStripButton();
        btnSair = new ToolStripButton();
        btnAv1 = new ToolStripButton();
        btnAv2 = new ToolStripButton();
        btnAv3 = new ToolStripButton();
        btnAv4 = new ToolStripButton();

        // Topo
        lblNF = new Label(); txtNF = new TextBox();
        lblChave = new Label(); txtChaveNFe = new TextBox();
        lblDtEmi = new Label(); txtDtEmiNF = new TextBox();
        lblDtEnt = new Label(); txtDtEntNF = new TextBox();
        lblCNPJ = new Label(); txtCNPJFor = new TextBox();
        lblRazSoc = new Label(); txtRazSocFor = new TextBox();
        lblIE = new Label(); txtIeFor = new TextBox();
        lblPath = new Label(); txtCaminho = new TextBox();
        btnProcuraArquivo = new Button();

        // Grid
        fraItens = new GroupBox();
        grdItens = new DataGridView();

        // Totais
        lblVProd = new Label(); txtVProd = new TextBox();
        lblVICMS = new Label(); txtVICMS = new TextBox();
        lblVIPI = new Label(); txtVIPI = new TextBox();
        lblVNF = new Label(); txtVNF = new TextBox();

        // Status
        stbBar = new StatusStrip();
        stbLabel = new ToolStripStatusLabel();

        tspToolbar.SuspendLayout();
        fraItens.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdItens).BeginInit();
        SuspendLayout();

        // ═══ TOOLBAR ═══
        tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        tspToolbar.Items.AddRange([btnImportarXML, btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4]);
        tspToolbar.Location = new Point(0, 0);
        tspToolbar.Name = "tspToolbar";
        tspToolbar.Size = new Size(1100, 25);
        tspToolbar.TabIndex = 0;

        btnImportarXML.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnImportarXML.Name = "btnImportarXML"; btnImportarXML.Text = "Importar XML";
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

        // ═══ TOPO - PATH ═══
        lblPath.Location = new Point(8, 34);
        lblPath.Size = new Size(70, 24);
        lblPath.Text = "Path :";
        lblPath.TextAlign = ContentAlignment.MiddleRight;

        txtCaminho.Location = new Point(84, 34);
        txtCaminho.Size = new Size(800, 24);
        txtCaminho.BorderStyle = BorderStyle.FixedSingle;
        txtCaminho.Tag = "S";

        btnProcuraArquivo.Location = new Point(894, 34);
        btnProcuraArquivo.Size = new Size(30, 24);
        btnProcuraArquivo.Text = "...";
        btnProcuraArquivo.FlatStyle = FlatStyle.Flat;
        btnProcuraArquivo.UseVisualStyleBackColor = true;

        // ═══ TOPO - LINHA 1: NF + Chave ═══
        int y1 = 70;
        lblNF.Location = new Point(8, y1); lblNF.Size = new Size(70, 24);
        lblNF.Text = "NF :"; lblNF.TextAlign = ContentAlignment.MiddleRight;
        txtNF.Location = new Point(84, y1); txtNF.Size = new Size(90, 24);
        txtNF.BorderStyle = BorderStyle.FixedSingle; txtNF.TextAlign = HorizontalAlignment.Right;

        lblChave.Location = new Point(190, y1); lblChave.Size = new Size(55, 24);
        lblChave.Text = "Chave :"; lblChave.TextAlign = ContentAlignment.MiddleRight;
        txtChaveNFe.Location = new Point(250, y1); txtChaveNFe.Size = new Size(450, 24);
        txtChaveNFe.BorderStyle = BorderStyle.FixedSingle;

        lblDtEmi.Location = new Point(710, y1); lblDtEmi.Size = new Size(70, 24);
        lblDtEmi.Text = "Dt.Emissão:"; lblDtEmi.TextAlign = ContentAlignment.MiddleRight;
        txtDtEmiNF.Location = new Point(786, y1); txtDtEmiNF.Size = new Size(126, 24);
        txtDtEmiNF.BorderStyle = BorderStyle.FixedSingle;

        // ═══ TOPO - LINHA 2: Dt.Entrada + CNPJ ═══
        int y2 = y1 + 34;
        lblDtEnt.Location = new Point(8, y2); lblDtEnt.Size = new Size(70, 24);
        lblDtEnt.Text = "Dt.Entrada:"; lblDtEnt.TextAlign = ContentAlignment.MiddleRight;
        txtDtEntNF.Location = new Point(84, y2); txtDtEntNF.Size = new Size(126, 24);
        txtDtEntNF.BorderStyle = BorderStyle.FixedSingle;

        lblCNPJ.Location = new Point(220, y2); lblCNPJ.Size = new Size(55, 24);
        lblCNPJ.Text = "CNPJ :"; lblCNPJ.TextAlign = ContentAlignment.MiddleRight;
        txtCNPJFor.Location = new Point(280, y2); txtCNPJFor.Size = new Size(160, 24);
        txtCNPJFor.BorderStyle = BorderStyle.FixedSingle;

        lblRazSoc.Location = new Point(450, y2); lblRazSoc.Size = new Size(55, 24);
        lblRazSoc.Text = "Razão :"; lblRazSoc.TextAlign = ContentAlignment.MiddleRight;
        txtRazSocFor.Location = new Point(510, y2); txtRazSocFor.Size = new Size(350, 24);
        txtRazSocFor.BorderStyle = BorderStyle.FixedSingle;

        lblIE.Location = new Point(870, y2); lblIE.Size = new Size(35, 24);
        lblIE.Text = "IE :"; lblIE.TextAlign = ContentAlignment.MiddleRight;
        txtIeFor.Location = new Point(910, y2); txtIeFor.Size = new Size(160, 24);
        txtIeFor.BorderStyle = BorderStyle.FixedSingle;

        // ═══ GRID DE ITENS ═══
        fraItens.Text = "Itens da Nota Fiscal";
        fraItens.Location = new Point(8, y2 + 40);
        fraItens.Size = new Size(1080, 340);
        fraItens.FlatStyle = FlatStyle.Flat;
        fraItens.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

        grdItens.Location = new Point(8, 22);
        grdItens.Size = new Size(1062, 308);
        grdItens.AllowUserToAddRows = false;
        grdItens.AllowUserToDeleteRows = false;
        grdItens.ReadOnly = true;
        grdItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdItens.RowHeadersVisible = false;
        grdItens.BorderStyle = BorderStyle.FixedSingle;
        grdItens.AutoGenerateColumns = false;
        fraItens.Controls.Add(grdItens);

        // ═══ TOTAIS ═══
        int yT = fraItens.Bottom + 10;
        lblVProd.Location = new Point(8, yT); lblVProd.Size = new Size(100, 24);
        lblVProd.Text = "Valor Produtos :"; lblVProd.TextAlign = ContentAlignment.MiddleRight;
        txtVProd.Location = new Point(114, yT); txtVProd.Size = new Size(140, 24);
        txtVProd.ReadOnly = true; txtVProd.TextAlign = HorizontalAlignment.Right;
        txtVProd.BackColor = Color.FromArgb(72, 78, 88); txtVProd.ForeColor = Color.White;
        txtVProd.BorderStyle = BorderStyle.FixedSingle;

        lblVICMS.Location = new Point(270, yT); lblVICMS.Size = new Size(70, 24);
        lblVICMS.Text = "ICMS :"; lblVICMS.TextAlign = ContentAlignment.MiddleRight;
        txtVICMS.Location = new Point(346, yT); txtVICMS.Size = new Size(130, 24);
        txtVICMS.ReadOnly = true; txtVICMS.TextAlign = HorizontalAlignment.Right;
        txtVICMS.BackColor = Color.FromArgb(72, 78, 88); txtVICMS.ForeColor = Color.White;
        txtVICMS.BorderStyle = BorderStyle.FixedSingle;

        lblVIPI.Location = new Point(492, yT); lblVIPI.Size = new Size(50, 24);
        lblVIPI.Text = "IPI :"; lblVIPI.TextAlign = ContentAlignment.MiddleRight;
        txtVIPI.Location = new Point(548, yT); txtVIPI.Size = new Size(130, 24);
        txtVIPI.ReadOnly = true; txtVIPI.TextAlign = HorizontalAlignment.Right;
        txtVIPI.BackColor = Color.FromArgb(72, 78, 88); txtVIPI.ForeColor = Color.White;
        txtVIPI.BorderStyle = BorderStyle.FixedSingle;

        lblVNF.Location = new Point(700, yT); lblVNF.Size = new Size(60, 24);
        lblVNF.Text = "Total NF :"; lblVNF.TextAlign = ContentAlignment.MiddleRight;
        txtVNF.Location = new Point(766, yT); txtVNF.Size = new Size(160, 24);
        txtVNF.ReadOnly = true; txtVNF.TextAlign = HorizontalAlignment.Right;
        txtVNF.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        txtVNF.BackColor = Color.FromArgb(72, 78, 88); txtVNF.ForeColor = Color.White;
        txtVNF.BorderStyle = BorderStyle.FixedSingle;

        // ═══ STATUS ═══
        stbBar.SizingGrip = false;
        stbLabel.Spring = true;
        stbLabel.Text = "Pronto";
        stbLabel.TextAlign = ContentAlignment.MiddleLeft;
        stbBar.Items.Add(stbLabel);

        // ═══ FORM ═══
        Controls.AddRange([
            tspToolbar,
            lblPath, txtCaminho, btnProcuraArquivo,
            lblNF, txtNF, lblChave, txtChaveNFe, lblDtEmi, txtDtEmiNF,
            lblDtEnt, txtDtEntNF, lblCNPJ, txtCNPJFor, lblRazSoc, txtRazSocFor, lblIE, txtIeFor,
            fraItens,
            lblVProd, txtVProd, lblVICMS, txtVICMS, lblVIPI, txtVIPI, lblVNF, txtVNF,
            stbBar
        ]);

        ClientSize = new Size(1100, 680);
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
        KeyPreview = true;
        Name = "FrmRcImportarXML";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Importar XML - Entrada NF-e";

        tspToolbar.ResumeLayout(false);
        fraItens.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grdItens).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}