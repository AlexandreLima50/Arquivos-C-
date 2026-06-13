using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmBsUndMed : Form
{
    private readonly UnidadeMedidaRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;

    public FrmBsUndMed()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        WireUpEvents();
        ApplyTheme();
        WindowState = FormWindowState.Normal;
        Size = new Size(460, 260);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(30, 30);
        Shown += (_, _) => { WindowState = FormWindowState.Maximized; ApplyTheme(); };
        Load += (_, _) => txtCdUndMed.Focus();
    }

    private void WireUpEvents()
    {
        btGravar.Click += (_, _) => Gravar();
        btLimpar.Click += (_, _) => Limpar();
        btExcluir.Click += (_, _) => Excluir();
        btSair.Click += (_, _) => Close();
        btAv1.Click += (_, _) => Navegar(-5);
        btAv2.Click += (_, _) => Navegar(-1);
        btAv3.Click += (_, _) => Navegar(1);
        btAv4.Click += (_, _) => Navegar(5);
        txtCdUndMed.GotFocus += (_, _) => txtCdUndMed.SelectAll();
        txtCdUndMed.LostFocus += (_, _) => Buscar();
        txtDscUndMed.GotFocus += (_, _) => txtDscUndMed.SelectAll();
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
        MdiParent = Application.OpenForms.OfType<FrmMdiMain>().FirstOrDefault();
    }

    private void Buscar()
    {
        if (string.IsNullOrWhiteSpace(txtCdUndMed.Text)) return;
        try
        {
            var und = _repo.BuscarPorCodigo(txtCdUndMed.Text.Trim());
            if (und is null) { LimparCampos(); txtStatus.Text = "Unidade não cadastrada"; return; }
            txtCdUndMed.Text = und.CdUndMed;
            txtDscUndMed.Text = und.DscUndMed ?? "";
            txtUserName.Text = und.UserName ?? "";
            txtDataHora.Text = und.DataHora?.ToString("dd/MM/yy") ?? "";
            txtStatus.Text = "";
        }
        catch (Exception ex) { txtStatus.Text = $"Erro: {ex.Message}"; }
    }

    private void Navegar(int passos)
    {
        try
        {
            var lista = _repo.ListarTodas();
            if (lista.Count == 0) { txtStatus.Text = "Não há registros"; return; }
            int idx = string.IsNullOrWhiteSpace(txtCdUndMed.Text) ? (passos > 0 ? -1 : lista.Count)
                : lista.FindIndex(u => u.CdUndMed == txtCdUndMed.Text.Trim());
            idx += passos;
            if (idx < 0) idx = 0;
            if (idx >= lista.Count) idx = lista.Count - 1;
            txtCdUndMed.Text = lista[idx].CdUndMed;
            Buscar();
        }
        catch { txtStatus.Text = "Não há registros para selecionar"; }
    }

    private void Gravar()
    {
        if (!ValidationHelpers.VerificaTela(txtCdUndMed, "Unidade de Medida")) return;
        if (!ValidationHelpers.ProcuraVermelho(this)) return;
        try
        {
            _repo.Gravar(new UnidadeMedida
            {
                CdUndMed = txtCdUndMed.Text.Trim(), DscUndMed = txtDscUndMed.Text,
                UserName = SessionManager.Ini.Usuario
            });
            MessageBox.Show("Unidade gravada com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpar();
        }
        catch (Exception ex) { MessageBox.Show($"Erro ao gravar: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Excluir()
    {
        if (string.IsNullOrWhiteSpace(txtCdUndMed.Text)) return;
        try
        {
            _repo.Excluir(txtCdUndMed.Text.Trim());
            MessageBox.Show("Unidade excluída com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpar();
        }
        catch (Exception ex) { MessageBox.Show($"Erro: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Limpar()
    {
        txtCdUndMed.Tag = "";
        foreach (var c in new TextBox[] { txtCdUndMed, txtDscUndMed, txtUserName, txtDataHora, txtStatus })
            c.Text = string.Empty;
        txtCdUndMed.Focus();
    }

    private void LimparCampos() { txtDscUndMed.Text = txtUserName.Text = txtDataHora.Text = ""; }
    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);
}