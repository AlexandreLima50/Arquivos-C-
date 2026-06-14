namespace Crisflex.App.Views;

partial class FrmPrPlan01
{
    private System.ComponentModel.IContainer components = null!;

    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnProcessar = null!, btnLimpar = null!, btnSair = null!, btnPedidos = null!;
    private Label lblCliente = null!, lblRazSocCli = null!, lblProduto = null!, lblDscPro = null!;
    private Label lblNumPeca = null!, lblDtIni = null!, lblDtFim = null!, lblSubProcesso = null!;
    private Label lblChapa = null!, lblCarregamento = null!;
    private ComboBox cbCdCli = null!, cbCdPro = null!, cbNumPecaPro = null!, cbChapa = null!;
    private TextBox txtRazSocCli = null!, txtDscPro = null!, txtDtPrevIni = null!, txtDtPrevFim = null!;
    private TextBox txtSubProcesso = null!, txtSubProcessoDsc = null!, txtNomeFunc = null!;
    private CheckBox chkProgramado = null!, chkProduzido = null!;
    private RadioButton rbDtPedido = null!, rbCliente = null!, rbSemData = null!, rbComData = null!;
    private GroupBox fraOrdenado = null!, fraOpcoes = null!, fraPcp = null!;
    private Button btnExtrudado = null!, btnPrensado = null!, btnCorte = null!, btnMaqCorte = null!;
    private Button btnColagem = null!, btnAplFita = null!, btnInspPrens = null!;
    private TabControl tabPlanejamento = null!;
    private TabPage tabPedidos = null!, tabPrPlan = null!;
    private Panel pnlPedidoGrid = null!, pnlPlanejamentoGrid = null!;
    private DataGridView grdPedido = null!, grdPlanejamento = null!;
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tspToolbar = new ToolStrip();
        btnProcessar = new ToolStripButton();
        btnLimpar = new ToolStripButton();
        btnSair = new ToolStripButton();
        btnPedidos = new ToolStripButton();
        lblCliente = new Label();
        cbCdCli = new ComboBox();
        lblRazSocCli = new Label();
        txtRazSocCli = new TextBox();
        lblProduto = new Label();
        cbCdPro = new ComboBox();
        lblDscPro = new Label();
        txtDscPro = new TextBox();
        lblNumPeca = new Label();
        cbNumPecaPro = new ComboBox();
        lblDtIni = new Label();
        txtDtPrevIni = new TextBox();
        lblDtFim = new Label();
        txtDtPrevFim = new TextBox();
        lblSubProcesso = new Label();
        txtSubProcesso = new TextBox();
        txtSubProcessoDsc = new TextBox();
        lblChapa = new Label();
        cbChapa = new ComboBox();
        txtNomeFunc = new TextBox();
        chkProgramado = new CheckBox();
        chkProduzido = new CheckBox();
        fraOrdenado = new GroupBox();
        rbDtPedido = new RadioButton();
        rbCliente = new RadioButton();
        fraOpcoes = new GroupBox();
        rbSemData = new RadioButton();
        rbComData = new RadioButton();
        fraPcp = new GroupBox();
        btnExtrudado = new Button();
        btnPrensado = new Button();
        btnCorte = new Button();
        btnMaqCorte = new Button();
        btnColagem = new Button();
        btnAplFita = new Button();
        btnInspPrens = new Button();
        lblCarregamento = new Label();
        tabPlanejamento = new TabControl();
        tabPedidos = new TabPage();
        pnlPedidoGrid = new Panel();
        grdPedido = new DataGridView();
        tabPrPlan = new TabPage();
        pnlPlanejamentoGrid = new Panel();
        grdPlanejamento = new DataGridView();
        stbBar = new StatusStrip();
        stbLabel = new ToolStripStatusLabel();

        tspToolbar.SuspendLayout();
        fraOrdenado.SuspendLayout();
        fraOpcoes.SuspendLayout();
        fraPcp.SuspendLayout();
        tabPlanejamento.SuspendLayout();
        tabPedidos.SuspendLayout();
        pnlPedidoGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdPedido).BeginInit();
        tabPrPlan.SuspendLayout();
        pnlPlanejamentoGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdPlanejamento).BeginInit();
        stbBar.SuspendLayout();
        SuspendLayout();

        tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        tspToolbar.Items.AddRange([btnProcessar, btnPedidos, btnLimpar, btnSair]);
        tspToolbar.Location = new Point(0, 0);
        tspToolbar.Name = "tspToolbar";
        tspToolbar.Size = new Size(1200, 25);
        tspToolbar.TabIndex = 0;

        btnProcessar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnProcessar.Name = "btnProcessar";
        btnProcessar.Text = "Processar";

        btnPedidos.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnPedidos.Name = "btnPedidos";
        btnPedidos.Text = "Pedidos";

        btnLimpar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLimpar.Name = "btnLimpar";
        btnLimpar.Text = "Limpar";

        btnSair.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSair.Name = "btnSair";
        btnSair.Text = "Sair";

        lblCliente.Location = new Point(8, 36);
        lblCliente.Size = new Size(78, 22);
        lblCliente.Text = "Cliente :";
        lblCliente.TextAlign = ContentAlignment.MiddleRight;

        cbCdCli.Location = new Point(92, 36);
        cbCdCli.Size = new Size(92, 23);
        cbCdCli.Name = "cbCdCli";

        lblRazSocCli.Location = new Point(190, 36);
        lblRazSocCli.Size = new Size(82, 22);
        lblRazSocCli.Text = "Razao Social :";
        lblRazSocCli.TextAlign = ContentAlignment.MiddleRight;

        txtRazSocCli.Location = new Point(278, 36);
        txtRazSocCli.Size = new Size(330, 23);
        txtRazSocCli.Name = "txtRazSocCli";
        txtRazSocCli.ReadOnly = true;
        txtRazSocCli.BorderStyle = BorderStyle.FixedSingle;

        lblDtIni.Location = new Point(620, 36);
        lblDtIni.Size = new Size(75, 22);
        lblDtIni.Text = "Dt.Inicial :";
        lblDtIni.TextAlign = ContentAlignment.MiddleRight;

        txtDtPrevIni.Location = new Point(700, 36);
        txtDtPrevIni.Size = new Size(92, 23);
        txtDtPrevIni.Name = "txtDtPrevIni";
        txtDtPrevIni.BorderStyle = BorderStyle.FixedSingle;

        lblDtFim.Location = new Point(800, 36);
        lblDtFim.Size = new Size(68, 22);
        lblDtFim.Text = "Dt.Final :";
        lblDtFim.TextAlign = ContentAlignment.MiddleRight;

        txtDtPrevFim.Location = new Point(874, 36);
        txtDtPrevFim.Size = new Size(92, 23);
        txtDtPrevFim.Name = "txtDtPrevFim";
        txtDtPrevFim.BorderStyle = BorderStyle.FixedSingle;

        lblProduto.Location = new Point(8, 70);
        lblProduto.Size = new Size(78, 22);
        lblProduto.Text = "Produto :";
        lblProduto.TextAlign = ContentAlignment.MiddleRight;

        cbCdPro.Location = new Point(92, 70);
        cbCdPro.Size = new Size(116, 23);
        cbCdPro.Name = "cbCdPro";

        lblDscPro.Location = new Point(214, 70);
        lblDscPro.Size = new Size(58, 22);
        lblDscPro.Text = "Desc. :";
        lblDscPro.TextAlign = ContentAlignment.MiddleRight;

        txtDscPro.Location = new Point(278, 70);
        txtDscPro.Size = new Size(330, 23);
        txtDscPro.Name = "txtDscPro";
        txtDscPro.ReadOnly = true;
        txtDscPro.BorderStyle = BorderStyle.FixedSingle;

        lblNumPeca.Location = new Point(620, 70);
        lblNumPeca.Size = new Size(75, 22);
        lblNumPeca.Text = "Num.Peca :";
        lblNumPeca.TextAlign = ContentAlignment.MiddleRight;

        cbNumPecaPro.Location = new Point(700, 70);
        cbNumPecaPro.Size = new Size(160, 23);
        cbNumPecaPro.Name = "cbNumPecaPro";

        chkProgramado.Location = new Point(884, 72);
        chkProgramado.Size = new Size(105, 20);
        chkProgramado.Name = "chkProgramado";
        chkProgramado.Text = "Programado";
        chkProgramado.Checked = true;

        chkProduzido.Location = new Point(1002, 72);
        chkProduzido.Size = new Size(90, 20);
        chkProduzido.Name = "chkProduzido";
        chkProduzido.Text = "Produzido";

        lblSubProcesso.Location = new Point(8, 104);
        lblSubProcesso.Size = new Size(78, 22);
        lblSubProcesso.Text = "SubProc. :";
        lblSubProcesso.TextAlign = ContentAlignment.MiddleRight;

        txtSubProcesso.Location = new Point(92, 104);
        txtSubProcesso.Size = new Size(80, 23);
        txtSubProcesso.Name = "txtSubProcesso";
        txtSubProcesso.BorderStyle = BorderStyle.FixedSingle;

        txtSubProcessoDsc.Location = new Point(182, 104);
        txtSubProcessoDsc.Size = new Size(260, 23);
        txtSubProcessoDsc.Name = "txtSubProcessoDsc";
        txtSubProcessoDsc.ReadOnly = true;
        txtSubProcessoDsc.BorderStyle = BorderStyle.FixedSingle;

        lblChapa.Location = new Point(454, 104);
        lblChapa.Size = new Size(70, 22);
        lblChapa.Text = "Chapa :";
        lblChapa.TextAlign = ContentAlignment.MiddleRight;

        cbChapa.Location = new Point(530, 104);
        cbChapa.Size = new Size(86, 23);
        cbChapa.Name = "cbChapa";

        txtNomeFunc.Location = new Point(622, 104);
        txtNomeFunc.Size = new Size(180, 23);
        txtNomeFunc.Name = "txtNomeFunc";
        txtNomeFunc.ReadOnly = true;
        txtNomeFunc.BorderStyle = BorderStyle.FixedSingle;

        fraOrdenado.Location = new Point(816, 100);
        fraOrdenado.Size = new Size(178, 46);
        fraOrdenado.Name = "fraOrdenado";
        fraOrdenado.Text = "Ordenado Por";

        rbDtPedido.Location = new Point(10, 18);
        rbDtPedido.Size = new Size(78, 20);
        rbDtPedido.Name = "rbDtPedido";
        rbDtPedido.Text = "Dt Pedido";
        rbDtPedido.Checked = true;

        rbCliente.Location = new Point(94, 18);
        rbCliente.Size = new Size(70, 20);
        rbCliente.Name = "rbCliente";
        rbCliente.Text = "Cliente";

        fraOrdenado.Controls.Add(rbDtPedido);
        fraOrdenado.Controls.Add(rbCliente);

        fraOpcoes.Location = new Point(1006, 100);
        fraOpcoes.Size = new Size(160, 46);
        fraOpcoes.Name = "fraOpcoes";
        fraOpcoes.Text = "Opcao";

        rbSemData.Location = new Point(8, 18);
        rbSemData.Size = new Size(75, 20);
        rbSemData.Name = "rbSemData";
        rbSemData.Text = "Sem Data";

        rbComData.Location = new Point(84, 18);
        rbComData.Size = new Size(78, 20);
        rbComData.Name = "rbComData";
        rbComData.Text = "Com Data";
        rbComData.Checked = true;

        fraOpcoes.Controls.Add(rbSemData);
        fraOpcoes.Controls.Add(rbComData);

        fraPcp.Location = new Point(8, 152);
        fraPcp.Size = new Size(1160, 64);
        fraPcp.Name = "fraPcp";
        fraPcp.Text = "PCP";

        btnExtrudado.Location = new Point(10, 24);
        btnExtrudado.Size = new Size(92, 28);
        btnExtrudado.Name = "btnExtrudado";
        btnExtrudado.Text = "Extrudado";

        btnPrensado.Location = new Point(108, 24);
        btnPrensado.Size = new Size(92, 28);
        btnPrensado.Name = "btnPrensado";
        btnPrensado.Text = "Prensado";

        btnCorte.Location = new Point(206, 24);
        btnCorte.Size = new Size(82, 28);
        btnCorte.Name = "btnCorte";
        btnCorte.Text = "Corte";

        btnMaqCorte.Location = new Point(294, 24);
        btnMaqCorte.Size = new Size(92, 28);
        btnMaqCorte.Name = "btnMaqCorte";
        btnMaqCorte.Text = "Maq Corte";

        btnColagem.Location = new Point(392, 24);
        btnColagem.Size = new Size(90, 28);
        btnColagem.Name = "btnColagem";
        btnColagem.Text = "Colagem";

        btnAplFita.Location = new Point(488, 24);
        btnAplFita.Size = new Size(82, 28);
        btnAplFita.Name = "btnAplFita";
        btnAplFita.Text = "Apl.Fita";

        btnInspPrens.Location = new Point(576, 24);
        btnInspPrens.Size = new Size(116, 28);
        btnInspPrens.Name = "btnInspPrens";
        btnInspPrens.Text = "Insp.Prensados";

        lblCarregamento.Location = new Point(720, 26);
        lblCarregamento.Size = new Size(200, 22);
        lblCarregamento.Name = "lblCarregamento";
        lblCarregamento.TextAlign = ContentAlignment.MiddleLeft;

        fraPcp.Controls.Add(btnExtrudado);
        fraPcp.Controls.Add(btnPrensado);
        fraPcp.Controls.Add(btnCorte);
        fraPcp.Controls.Add(btnMaqCorte);
        fraPcp.Controls.Add(btnColagem);
        fraPcp.Controls.Add(btnAplFita);
        fraPcp.Controls.Add(btnInspPrens);
        fraPcp.Controls.Add(lblCarregamento);

        tabPlanejamento.Location = new Point(8, 224);
        tabPlanejamento.Size = new Size(1160, 450);
        tabPlanejamento.Name = "tabPlanejamento";
        tabPlanejamento.Controls.Add(tabPedidos);
        tabPlanejamento.Controls.Add(tabPrPlan);

        tabPedidos.Location = new Point(4, 24);
        tabPedidos.Size = new Size(1152, 422);
        tabPedidos.Name = "tabPedidos";
        tabPedidos.Text = "Pedidos";
        tabPedidos.UseVisualStyleBackColor = false;

        pnlPedidoGrid.Location = new Point(6, 6);
        pnlPedidoGrid.Size = new Size(1140, 410);
        pnlPedidoGrid.Name = "pnlPedidoGrid";
        pnlPedidoGrid.Tag = "GridBorder";
        pnlPedidoGrid.BorderStyle = BorderStyle.None;
        pnlPedidoGrid.Padding = new Padding(1);

        grdPedido.Dock = DockStyle.Fill;
        grdPedido.Name = "grdPedido";
        grdPedido.AllowUserToAddRows = false;
        grdPedido.AllowUserToDeleteRows = false;
        grdPedido.AutoGenerateColumns = false;
        grdPedido.ReadOnly = true;
        grdPedido.RowHeadersVisible = false;
        grdPedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdPedido.MultiSelect = false;
        grdPedido.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grdPedido.BorderStyle = BorderStyle.None;

        pnlPedidoGrid.Controls.Add(grdPedido);
        tabPedidos.Controls.Add(pnlPedidoGrid);

        tabPrPlan.Location = new Point(4, 24);
        tabPrPlan.Size = new Size(1152, 422);
        tabPrPlan.Name = "tabPrPlan";
        tabPrPlan.Text = "PrPlan";
        tabPrPlan.UseVisualStyleBackColor = false;

        pnlPlanejamentoGrid.Location = new Point(6, 6);
        pnlPlanejamentoGrid.Size = new Size(1140, 410);
        pnlPlanejamentoGrid.Name = "pnlPlanejamentoGrid";
        pnlPlanejamentoGrid.Tag = "GridBorder";
        pnlPlanejamentoGrid.BorderStyle = BorderStyle.None;
        pnlPlanejamentoGrid.Padding = new Padding(1);

        grdPlanejamento.Dock = DockStyle.Fill;
        grdPlanejamento.Name = "grdPlanejamento";
        grdPlanejamento.AllowUserToAddRows = false;
        grdPlanejamento.AllowUserToDeleteRows = false;
        grdPlanejamento.AutoGenerateColumns = false;
        grdPlanejamento.ReadOnly = true;
        grdPlanejamento.RowHeadersVisible = false;
        grdPlanejamento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdPlanejamento.MultiSelect = false;
        grdPlanejamento.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grdPlanejamento.BorderStyle = BorderStyle.None;

        pnlPlanejamentoGrid.Controls.Add(grdPlanejamento);
        tabPrPlan.Controls.Add(pnlPlanejamentoGrid);

        stbBar.Items.AddRange([stbLabel]);
        stbBar.Location = new Point(0, 697);
        stbBar.Name = "stbBar";
        stbBar.Size = new Size(1200, 22);
        stbBar.TabIndex = 40;

        stbLabel.Name = "stbLabel";
        stbLabel.Text = "Pronto";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 719);
        Controls.Add(tabPlanejamento);
        Controls.Add(fraPcp);
        Controls.Add(fraOpcoes);
        Controls.Add(fraOrdenado);
        Controls.Add(txtNomeFunc);
        Controls.Add(cbChapa);
        Controls.Add(lblChapa);
        Controls.Add(txtSubProcessoDsc);
        Controls.Add(txtSubProcesso);
        Controls.Add(lblSubProcesso);
        Controls.Add(chkProduzido);
        Controls.Add(chkProgramado);
        Controls.Add(cbNumPecaPro);
        Controls.Add(lblNumPeca);
        Controls.Add(txtDscPro);
        Controls.Add(lblDscPro);
        Controls.Add(cbCdPro);
        Controls.Add(lblProduto);
        Controls.Add(txtDtPrevFim);
        Controls.Add(lblDtFim);
        Controls.Add(txtDtPrevIni);
        Controls.Add(lblDtIni);
        Controls.Add(txtRazSocCli);
        Controls.Add(lblRazSocCli);
        Controls.Add(cbCdCli);
        Controls.Add(lblCliente);
        Controls.Add(stbBar);
        Controls.Add(tspToolbar);
        Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
        KeyPreview = true;
        Name = "FrmPrPlan01";
        ShowInTaskbar = false;
        Text = "Planejamento Producao";

        tspToolbar.ResumeLayout(false);
        tspToolbar.PerformLayout();
        fraOrdenado.ResumeLayout(false);
        fraOpcoes.ResumeLayout(false);
        fraPcp.ResumeLayout(false);
        tabPlanejamento.ResumeLayout(false);
        tabPedidos.ResumeLayout(false);
        pnlPedidoGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grdPedido).EndInit();
        tabPrPlan.ResumeLayout(false);
        pnlPlanejamentoGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grdPlanejamento).EndInit();
        stbBar.ResumeLayout(false);
        stbBar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
