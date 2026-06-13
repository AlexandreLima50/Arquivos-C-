namespace Crisflex.App.Views;

partial class FrmBsUndMed
{
    private System.ComponentModel.IContainer components = null!;

    private ToolStrip tspToolbar = null!;
    private ToolStripButton btGravar = null!, btLimpar = null!, btExcluir = null!, btSair = null!;
    private ToolStripButton btAv1 = null!, btAv2 = null!, btAv3 = null!, btAv4 = null!;
    private Label lblCodigo = null!, lblDescricao = null!, lblResponsavel = null!, lblData = null!;
    private TextBox txtCdUndMed = null!, txtDscUndMed = null!, txtUserName = null!, txtDataHora = null!, txtStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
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
        this.lblCodigo = new Label();
        this.txtCdUndMed = new TextBox();
        this.lblDescricao = new Label();
        this.txtDscUndMed = new TextBox();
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

        this.btGravar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btGravar.Text = "Gravar";
        this.btLimpar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btLimpar.Text = "Limpar";
        this.btExcluir.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btExcluir.Text = "Excluir";
        this.btSair.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btSair.Text = "Sair";
        this.btAv1.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv1.Text = "<<";
        this.btAv2.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv2.Text = "<";
        this.btAv3.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv3.Text = ">";
        this.btAv4.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this.btAv4.Text = ">>";

        this.tspToolbar.Items.AddRange(new ToolStripItem[] {
            this.btGravar, this.btLimpar, this.btExcluir, this.btSair,
            this.btAv2, this.btAv3, this.btAv1, this.btAv4 });

        // lblCodigo
        this.lblCodigo.Text = "Unidade Medida";
        this.lblCodigo.Location = new Point(8, 36);
        this.lblCodigo.Size = new Size(100, 21);
        this.lblCodigo.TextAlign = ContentAlignment.MiddleRight;

        // txtCdUndMed
        this.txtCdUndMed.Location = new Point(120, 36);
        this.txtCdUndMed.Width = 80;
        this.txtCdUndMed.MaxLength = 5;
        this.txtCdUndMed.Tag = "S";

        // lblDescricao
        this.lblDescricao.Text = "Descrição";
        this.lblDescricao.Location = new Point(8, 72);
        this.lblDescricao.Size = new Size(100, 21);
        this.lblDescricao.TextAlign = ContentAlignment.MiddleRight;

        // txtDscUndMed
        this.txtDscUndMed.Location = new Point(120, 72);
        this.txtDscUndMed.Width = 260;
        this.txtDscUndMed.MaxLength = 30;

        // lblResponsavel
        this.lblResponsavel.Text = "Responsável";
        this.lblResponsavel.Location = new Point(8, 108);
        this.lblResponsavel.Size = new Size(100, 21);
        this.lblResponsavel.TextAlign = ContentAlignment.MiddleRight;

        // txtUserName
        this.txtUserName.Location = new Point(120, 108);
        this.txtUserName.Width = 150;
        this.txtUserName.ReadOnly = true;
        this.txtUserName.BackColor = SystemColors.Control;

        // lblData
        this.lblData.Text = "Data";
        this.lblData.Location = new Point(8, 144);
        this.lblData.Size = new Size(100, 21);
        this.lblData.TextAlign = ContentAlignment.MiddleRight;

        // txtDataHora
        this.txtDataHora.Location = new Point(120, 144);
        this.txtDataHora.Width = 150;
        this.txtDataHora.ReadOnly = true;
        this.txtDataHora.BackColor = SystemColors.Control;

        // txtStatus
        this.txtStatus.Location = new Point(8, 180);
        this.txtStatus.Width = 380;
        this.txtStatus.ReadOnly = true;
        this.txtStatus.BackColor = Color.LightGray;
        this.txtStatus.Tag = "NL";
        this.txtStatus.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);

        // Form
        this.Text = "Unidade de Medida";
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.MaximizeBox = true;
        this.MinimizeBox = true;
        this.ControlBox = true;
        this.ShowInTaskbar = false;
        this.KeyPreview = true;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(460, 260);
        this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular);

        this.Controls.Add(this.tspToolbar);
        this.Controls.Add(this.lblCodigo);
        this.Controls.Add(this.txtCdUndMed);
        this.Controls.Add(this.lblDescricao);
        this.Controls.Add(this.txtDscUndMed);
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