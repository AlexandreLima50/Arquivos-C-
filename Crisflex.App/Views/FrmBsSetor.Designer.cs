namespace Crisflex.App.Views;

partial class FrmBsSetor
{
    private System.ComponentModel.IContainer components = null!;

    private ToolStrip tspToolbar = null!;
    private ToolStripButton btGravar = null!, btLimpar = null!, btExcluir = null!, btSair = null!;
    private ToolStripButton btAv1 = null!, btAv2 = null!, btAv3 = null!, btAv4 = null!;
    private Label lblEmpresa = null!, lblSetor = null!, lblDescricao = null!, lblResponsavel = null!, lblData = null!, lblDias = null!;
    private TextBox txtCdEmp = null!, txtNomeEmp = null!, txtCdSet = null!, txtDscSet = null!;
    private TextBox txtUserName = null!, txtDataHora = null!, txtSetDayPrg = null!, txtStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.tspToolbar = new ToolStrip();
        this.btGravar = new ToolStripButton();
        this.btLimpar = new ToolStripButton();
        this.btExcluir = new ToolStripButton();
        this.btSair = new ToolStripButton();
        this.btAv1 = new ToolStripButton();
        this.btAv2 = new ToolStripButton();
        this.btAv3 = new ToolStripButton();
        this.btAv4 = new ToolStripButton();
        this.lblEmpresa = new Label();
        this.txtCdEmp = new TextBox();
        this.txtNomeEmp = new TextBox();
        this.lblSetor = new Label();
        this.txtCdSet = new TextBox();
        this.lblDescricao = new Label();
        this.txtDscSet = new TextBox();
        this.lblDias = new Label();
        this.txtSetDayPrg = new TextBox();
        this.lblResponsavel = new Label();
        this.txtUserName = new TextBox();
        this.lblData = new Label();
        this.txtDataHora = new TextBox();
        this.txtStatus = new TextBox();
        this.tspToolbar.SuspendLayout();
        this.SuspendLayout();

        // tspToolbar
        this.tspToolbar.Name = "tspToolbar";
        this.tspToolbar.GripStyle = ToolStripGripStyle.Hidden;
        this.tspToolbar.Location = new Point(0, 0);

        // btGravar
        this.btGravar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btGravar.Text = "Gravar";

        // btLimpar
        this.btLimpar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btLimpar.Text = "Limpar";

        // btExcluir
        this.btExcluir.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btExcluir.Text = "Excluir";

        // btSair
        this.btSair.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btSair.Text = "Sair";

        // btAv1
        this.btAv1.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv1.Text = "<<";

        // btAv2
        this.btAv2.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv2.Text = "<";

        // btAv3
        this.btAv3.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv3.Text = ">";

        // btAv4
        this.btAv4.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv4.Text = ">>";

        this.tspToolbar.Items.AddRange(new ToolStripItem[] {
            this.btGravar, this.btLimpar, this.btExcluir, this.btSair,
            this.btAv1, this.btAv2, this.btAv3, this.btAv4 });

        // lblEmpresa
        this.lblEmpresa.Text = "Empresa";
        this.lblEmpresa.Location = new Point(8, 36);
        this.lblEmpresa.Size = new Size(100, 21);
        this.lblEmpresa.TextAlign = ContentAlignment.MiddleRight;

        // txtCdEmp
        this.txtCdEmp.Location = new Point(120, 36);
        this.txtCdEmp.Width = 50;
        this.txtCdEmp.ReadOnly = true;
        this.txtCdEmp.BackColor = SystemColors.Control;

        // txtNomeEmp
        this.txtNomeEmp.Location = new Point(180, 36);
        this.txtNomeEmp.Width = 200;
        this.txtNomeEmp.ReadOnly = true;
        this.txtNomeEmp.BackColor = SystemColors.Control;

        // lblSetor
        this.lblSetor.Text = "Setor";
        this.lblSetor.Location = new Point(8, 72);
        this.lblSetor.Size = new Size(100, 21);
        this.lblSetor.TextAlign = ContentAlignment.MiddleRight;

        // txtCdSet
        this.txtCdSet.Location = new Point(120, 72);
        this.txtCdSet.Width = 100;
        this.txtCdSet.MaxLength = 10;
        this.txtCdSet.Tag = "S";

        // lblDescricao
        this.lblDescricao.Text = "Descrição";
        this.lblDescricao.Location = new Point(8, 108);
        this.lblDescricao.Size = new Size(100, 21);
        this.lblDescricao.TextAlign = ContentAlignment.MiddleRight;

        // txtDscSet
        this.txtDscSet.Location = new Point(120, 108);
        this.txtDscSet.Width = 350;
        this.txtDscSet.MaxLength = 50;

        // lblDias
        this.lblDias.Text = "Dias Programação";
        this.lblDias.Location = new Point(8, 144);
        this.lblDias.Size = new Size(110, 21);
        this.lblDias.TextAlign = ContentAlignment.MiddleRight;

        // txtSetDayPrg
        this.txtSetDayPrg.Location = new Point(120, 144);
        this.txtSetDayPrg.Width = 60;
        this.txtSetDayPrg.MaxLength = 10;
        this.txtSetDayPrg.Tag = "S";

        // lblResponsavel
        this.lblResponsavel.Text = "Responsável";
        this.lblResponsavel.Location = new Point(8, 180);
        this.lblResponsavel.Size = new Size(100, 21);
        this.lblResponsavel.TextAlign = ContentAlignment.MiddleRight;

        // txtUserName
        this.txtUserName.Location = new Point(120, 180);
        this.txtUserName.Width = 150;
        this.txtUserName.ReadOnly = true;
        this.txtUserName.BackColor = SystemColors.Control;

        // lblData
        this.lblData.Text = "Data";
        this.lblData.Location = new Point(8, 216);
        this.lblData.Size = new Size(100, 21);
        this.lblData.TextAlign = ContentAlignment.MiddleRight;

        // txtDataHora
        this.txtDataHora.Location = new Point(120, 216);
        this.txtDataHora.Width = 150;
        this.txtDataHora.ReadOnly = true;
        this.txtDataHora.BackColor = SystemColors.Control;

        // txtStatus
        this.txtStatus.Location = new Point(8, 252);
        this.txtStatus.Width = 400;
        this.txtStatus.ReadOnly = true;
        this.txtStatus.BackColor = Color.LightGray;
        this.txtStatus.Tag = "NL";
        this.txtStatus.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);

        // Form
        this.Text = "Cadastro de Setores";
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.MaximizeBox = true;
        this.MinimizeBox = true;
        this.ControlBox = true;
        this.ShowInTaskbar = false;
        this.KeyPreview = true;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(520, 300);
        this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular);

        this.Controls.Add(this.tspToolbar);
        this.Controls.Add(this.lblEmpresa);
        this.Controls.Add(this.txtCdEmp);
        this.Controls.Add(this.txtNomeEmp);
        this.Controls.Add(this.lblSetor);
        this.Controls.Add(this.txtCdSet);
        this.Controls.Add(this.lblDescricao);
        this.Controls.Add(this.txtDscSet);
        this.Controls.Add(this.lblDias);
        this.Controls.Add(this.txtSetDayPrg);
        this.Controls.Add(this.lblResponsavel);
        this.Controls.Add(this.txtUserName);
        this.Controls.Add(this.lblData);
        this.Controls.Add(this.txtDataHora);
        this.Controls.Add(this.txtStatus);

        this.tspToolbar.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
        this.AutoSize = true;
        this.AutoSizeMode = AutoSizeMode.GrowOnly;
    }
}