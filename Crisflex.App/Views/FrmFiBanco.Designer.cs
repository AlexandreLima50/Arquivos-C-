namespace Crisflex.App.Views;

partial class FrmFiBanco
{
    private System.ComponentModel.IContainer components = null!;

    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;
    private TextBox txtCdBan = null!, txtRazSocBan = null!;
    private ComboBox cbNumCtaBan = null!;
    private TextBox txtDscCta = null!;
    private TextBox txtUserName = null!, txtDataHora = null!;
    private TextBox txtStatus = null!;
    private Label lblCodigo = null!, lblNome = null!, lblConta = null!, lblResp = null!, lblData = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tspToolbar = new ToolStrip();
        btnGravar = new ToolStripButton();
        btnLimpar = new ToolStripButton();
        btnExcluir = new ToolStripButton();
        btnSair = new ToolStripButton();
        btnAv1 = new ToolStripButton();
        btnAv2 = new ToolStripButton();
        btnAv3 = new ToolStripButton();
        btnAv4 = new ToolStripButton();
        lblCodigo = new Label();
        txtCdBan = new TextBox();
        lblNome = new Label();
        txtRazSocBan = new TextBox();
        lblConta = new Label();
        cbNumCtaBan = new ComboBox();
        txtDscCta = new TextBox();
        lblResp = new Label();
        txtUserName = new TextBox();
        lblData = new Label();
        txtDataHora = new TextBox();
        txtStatus = new TextBox();
        tspToolbar.SuspendLayout();
        SuspendLayout();
        // 
        // tspToolbar
        // 
        tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        tspToolbar.Items.AddRange(new ToolStripItem[] { btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4 });
        tspToolbar.Location = new Point(0, 0);
        tspToolbar.Name = "tspToolbar";
        tspToolbar.Size = new Size(740, 25);
        tspToolbar.TabIndex = 0;
        // 
        // btnGravar
        // 
        btnGravar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnGravar.Name = "btnGravar";
        btnGravar.Size = new Size(45, 22);
        btnGravar.Text = "Gravar";
        // 
        // btnLimpar
        // 
        btnLimpar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLimpar.Name = "btnLimpar";
        btnLimpar.Size = new Size(48, 22);
        btnLimpar.Text = "Limpar";
        // 
        // btnExcluir
        // 
        btnExcluir.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnExcluir.Name = "btnExcluir";
        btnExcluir.Size = new Size(45, 22);
        btnExcluir.Text = "Excluir";
        // 
        // btnSair
        // 
        btnSair.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSair.Name = "btnSair";
        btnSair.Size = new Size(30, 22);
        btnSair.Text = "Sair";
        // 
        // btnAv1
        // 
        btnAv1.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnAv1.Name = "btnAv1";
        btnAv1.Size = new Size(27, 22);
        btnAv1.Text = "<<";
        // 
        // btnAv2
        // 
        btnAv2.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnAv2.Name = "btnAv2";
        btnAv2.Size = new Size(23, 22);
        btnAv2.Text = "<";
        // 
        // btnAv3
        // 
        btnAv3.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnAv3.Name = "btnAv3";
        btnAv3.Size = new Size(23, 22);
        btnAv3.Text = ">";
        // 
        // btnAv4
        // 
        btnAv4.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnAv4.Name = "btnAv4";
        btnAv4.Size = new Size(27, 22);
        btnAv4.Text = ">>";
        // 
        // lblCodigo
        // 
        lblCodigo.Location = new Point(8, 36);
        lblCodigo.Name = "lblCodigo";
        lblCodigo.Size = new Size(100, 21);
        lblCodigo.TabIndex = 1;
        lblCodigo.Text = "Banco";
        lblCodigo.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtCdBan
        // 
        txtCdBan.Location = new Point(120, 36);
        txtCdBan.MaxLength = 3;
        txtCdBan.Name = "txtCdBan";
        txtCdBan.Size = new Size(100, 21);
        txtCdBan.TabIndex = 2;
        txtCdBan.Tag = "S";
        // 
        // lblNome
        // 
        lblNome.Location = new Point(230, 36);
        lblNome.Name = "lblNome";
        lblNome.Size = new Size(40, 21);
        lblNome.TabIndex = 3;
        lblNome.Text = "Nome";
        lblNome.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtRazSocBan
        // 
        txtRazSocBan.Location = new Point(275, 36);
        txtRazSocBan.MaxLength = 50;
        txtRazSocBan.Name = "txtRazSocBan";
        txtRazSocBan.Size = new Size(450, 21);
        txtRazSocBan.TabIndex = 4;
        // 
        // lblConta
        // 
        lblConta.Location = new Point(8, 72);
        lblConta.Name = "lblConta";
        lblConta.Size = new Size(100, 21);
        lblConta.TabIndex = 5;
        lblConta.Text = "Conta Contábil";
        lblConta.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cbNumCtaBan
        // 
        cbNumCtaBan.Location = new Point(120, 72);
        cbNumCtaBan.Name = "cbNumCtaBan";
        cbNumCtaBan.Size = new Size(100, 21);
        cbNumCtaBan.TabIndex = 6;
        cbNumCtaBan.Tag = "N";
        // 
        // txtDscCta
        // 
        txtDscCta.BackColor = SystemColors.Control;
        txtDscCta.Location = new Point(230, 72);
        txtDscCta.Name = "txtDscCta";
        txtDscCta.ReadOnly = true;
        txtDscCta.Size = new Size(495, 21);
        txtDscCta.TabIndex = 7;
        txtDscCta.Tag = "NL";
        // 
        // lblResp
        // 
        lblResp.Location = new Point(8, 108);
        lblResp.Name = "lblResp";
        lblResp.Size = new Size(100, 21);
        lblResp.TabIndex = 8;
        lblResp.Text = "Responsável";
        lblResp.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtUserName
        // 
        txtUserName.BackColor = SystemColors.Control;
        txtUserName.Location = new Point(120, 108);
        txtUserName.Name = "txtUserName";
        txtUserName.ReadOnly = true;
        txtUserName.Size = new Size(150, 21);
        txtUserName.TabIndex = 9;
        txtUserName.Tag = "N";
        // 
        // lblData
        // 
        lblData.Location = new Point(300, 108);
        lblData.Name = "lblData";
        lblData.Size = new Size(40, 21);
        lblData.TabIndex = 10;
        lblData.Text = "Data";
        lblData.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtDataHora
        // 
        txtDataHora.BackColor = SystemColors.Control;
        txtDataHora.Location = new Point(345, 108);
        txtDataHora.Name = "txtDataHora";
        txtDataHora.ReadOnly = true;
        txtDataHora.Size = new Size(150, 21);
        txtDataHora.TabIndex = 11;
        txtDataHora.Tag = "N";
        // 
        // txtStatus
        // 
        txtStatus.BackColor = Color.LightGray;
        txtStatus.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
        txtStatus.Location = new Point(8, 152);
        txtStatus.Name = "txtStatus";
        txtStatus.ReadOnly = true;
        txtStatus.Size = new Size(720, 21);
        txtStatus.TabIndex = 12;
        txtStatus.Tag = "NL";
        // 
        // FrmFiBanco
        // 
        AutoSize = true;
        ClientSize = new Size(740, 300);
        ControlBox = true;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Controls.Add(tspToolbar);
        Controls.Add(lblCodigo);
        Controls.Add(txtCdBan);
        Controls.Add(lblNome);
        Controls.Add(txtRazSocBan);
        Controls.Add(lblConta);
        Controls.Add(cbNumCtaBan);
        Controls.Add(txtDscCta);
        Controls.Add(lblResp);
        Controls.Add(txtUserName);
        Controls.Add(lblData);
        Controls.Add(txtDataHora);
        Controls.Add(txtStatus);
        Font = new Font("Tahoma", 8.25F);
        KeyPreview = true;
        Name = "FrmFiBanco";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Cadastro de Bancos";
        Load += FrmFiBanco_Load;
        tspToolbar.ResumeLayout(false);
        tspToolbar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}