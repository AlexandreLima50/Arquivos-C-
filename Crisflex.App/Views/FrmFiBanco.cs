using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

/// <summary>
/// Cadastro de Bancos — migrado do FiBanco.frm (VB6).
/// Tabela: FiBanco. MDI Child com CRUD completo, navegação e ComboBox de Plano de Contas.
/// </summary>
public partial class FrmFiBanco : Form
{
    private readonly BancoRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;

    // Tamanho exato e perfeito do conteúdo útil do módulo de bancos
    private readonly Size _tamanhoJanelaSolta = new Size(760, 360);

    public FrmFiBanco()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        WireUpEvents();
        ApplyTheme();

        // 1. NASCIMENTO BLINDADO: Força a janela a nascer PEQUENA e longe da quina (X=30, Y=30)
        // Isso obriga o cache do Windows a gravar os limites corretos antes de qualquer transição!
        this.WindowState = FormWindowState.Normal;
        this.Size = _tamanhoJanelaSolta;
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(30, 30);

        // 2. O GATILHO DE MÁGICA: Espera a janela aparecer fisicamente na tela (evento Shown)
        // para só então maximizá-la. Isso blinda a barra escura e o tamanho de restauração!
        this.Shown += (sender, e) =>
        {
            this.WindowState = FormWindowState.Maximized;
            this.ApplyTheme();
        };

        Load += (_, _) =>
        {
            _ = CarregarPlanoContas();
            txtCdBan.Focus();
        };
    }

    // REMOVIDO o OnHandleCreated antigo que quebrava o sincronismo do Windows

    private void WireUpEvents()
    {
        btnGravar.Click += (_, _) => Gravar();
        btnLimpar.Click += (_, _) => LimparTela();
        btnExcluir.Click += (_, _) => Excluir();
        btnSair.Click += (_, _) => Close();
        btnAv1.Click += (_, _) => Navegar(-5);
        btnAv2.Click += (_, _) => Navegar(-1);
        btnAv3.Click += (_, _) => Navegar(1);
        btnAv4.Click += (_, _) => Navegar(5);
        txtCdBan.GotFocus += (_, _) => txtCdBan.SelectAll();
        txtCdBan.LostFocus += (_, _) => BuscarBanco();
        txtRazSocBan.GotFocus += (_, _) => txtRazSocBan.SelectAll();
        cbNumCtaBan.LostFocus += (_, _) => BuscarDescricaoConta();
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
        MdiParent = Application.OpenForms.OfType<FrmMdiMain>().FirstOrDefault();
    }

    private async Task CarregarPlanoContas()
    {
        try
        {
            var contas = await Task.Run(() => _repo.ListarPlanoContas());
            cbNumCtaBan.Items.Clear();
            foreach (var c in contas)
                cbNumCtaBan.Items.Add(c.NumCtaRed);
        }
        catch { }
    }

    private void LimparTela()
    {
        txtCdBan.Text = ""; txtRazSocBan.Text = "";
        cbNumCtaBan.Text = ""; txtDscCta.Text = "";
        txtUserName.Text = ""; txtDataHora.Text = "";
        txtStatus.Text = "";
        txtCdBan.Focus();
    }

    private void BuscarBanco()
    {
        if (string.IsNullOrWhiteSpace(txtCdBan.Text)) return;
        try
        {
            var b = _repo.BuscarPorCodigo(txtCdBan.Text.Trim());
            if (b is null) { txtStatus.Text = "Banco não cadastrado"; LimparCampos(); return; }
            Preencher(b);
        }
        catch (Exception ex) { txtStatus.Text = $"Erro: {ex.Message}"; }
    }

    private void Preencher(Banco b)
    {
        txtCdBan.Text = b.CdBan;
        txtRazSocBan.Text = b.RazSocBan ?? "";
        cbNumCtaBan.Text = b.NumCtaBan ?? "";
        if (!string.IsNullOrEmpty(b.NumCtaBan)) BuscarDescricaoConta();
        txtUserName.Text = b.UserName ?? "";
        txtDataHora.Text = b.DataHora?.ToString("dd/MM/yy") ?? "";
        txtStatus.Text = "";
    }

    private void LimparCampos()
    {
        txtRazSocBan.Text = ""; cbNumCtaBan.Text = "";
        txtDscCta.Text = ""; txtUserName.Text = "";
        txtDataHora.Text = "";
    }

    private void BuscarDescricaoConta()
    {
        if (string.IsNullOrWhiteSpace(cbNumCtaBan.Text))
        { txtDscCta.Text = ""; return; }
        try
        {
            var dsc = _repo.BuscarDscConta(cbNumCtaBan.Text.Trim());
            txtDscCta.Text = dsc ?? "";
        }
        catch { txtDscCta.Text = ""; }
    }

    private void Gravar()
    {
        if (!ValidationHelpers.VerificaTela(txtCdBan, "Banco")) return;
        if (string.IsNullOrWhiteSpace(cbNumCtaBan.Text)) { txtStatus.Text = "Conta Contábil é obrigatória"; cbNumCtaBan.Focus(); return; }
        if (!ValidationHelpers.ProcuraVermelho(this)) return;
        try
        {
            var b = new Banco
            {
                CdBan = txtCdBan.Text.Trim(),
                RazSocBan = txtRazSocBan.Text,
                NumCtaBan = cbNumCtaBan.Text,
                UserName = SessionManager.Ini.Usuario
            };
            _repo.Gravar(b);
            txtStatus.Text = "Banco gravado com sucesso.";
            LimparTela();
        }
        catch (Exception ex) { txtStatus.Text = $"Erro ao gravar: {ex.Message}"; }
    }

    private void Excluir()
    {
        if (string.IsNullOrWhiteSpace(txtCdBan.Text)) return;
        try
        {
            _repo.Excluir(txtCdBan.Text.Trim());
            txtStatus.Text = "Banco excluído com sucesso.";
            LimparTela();
        }
        catch (Exception ex) { txtStatus.Text = $"Erro ao excluir: {ex.Message}"; }
    }

    private void Navegar(int passos)
    {
        var cd = txtCdBan.Text;
        if (string.IsNullOrWhiteSpace(cd)) cd = passos > 0 ? "" : "ZZZ";
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(cd, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(cd, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0) Preencher(lista[0]);
            else txtStatus.Text = "Fim da seleção";
        }
        catch { txtStatus.Text = "Não há registros para selecionar"; }
    }

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    private void FrmFiBanco_Load(object sender, EventArgs e)
    {
    }
}
