using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmBsSetor : Form
{
    private readonly SetorRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;

    public FrmBsSetor()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        WireUpEvents();
        ApplyTheme();
        WindowState = FormWindowState.Normal;
        Size = new Size(520, 300);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(30, 30);
        Shown += (_, _) => { WindowState = FormWindowState.Maximized; ApplyTheme(); };
        Load += (_, _) => LoadEmpresa();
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
        txtCdSet.GotFocus += (_, _) => txtCdSet.SelectAll();
        txtCdSet.LostFocus += (_, _) => BuscarSetor();
        txtDscSet.GotFocus += (_, _) => txtDscSet.SelectAll();
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
        MdiParent = Application.OpenForms.OfType<FrmMdiMain>().FirstOrDefault();
    }

    private void LoadEmpresa()
    {
        try
        {
            var repo = new EmpresaRepository();
            var emps = repo.ListarTodas();
            if (emps.Count > 0 && byte.TryParse(txtCdEmp.Text, out var cd) && emps.Any(e => e.CdEmp == cd))
                return;
            if (emps.Count > 0)
            {
                var emp = emps[0];
                txtCdEmp.Text = emp.CdEmp.ToString();
                txtNomeEmp.Text = emp.NomFanEmp ?? emp.RazSocEmp ?? "";
            }
        }
        catch { }
    }

    private void BuscarSetor()
    {
        if (!byte.TryParse(txtCdEmp.Text, out var cdEmp) || string.IsNullOrWhiteSpace(txtCdSet.Text)) return;
        try
        {
            var s = _repo.BuscarPorCodigo(cdEmp, txtCdSet.Text);
            if (s is null) { LimparCampos(); txtStatus.Text = "Setor não cadastrado"; return; }
            txtCdEmp.Text = s.CdEmp.ToString();
            txtCdSet.Text = s.CdSet;
            txtDscSet.Text = s.DscSet ?? "";
            txtUserName.Text = s.UserName ?? "";
            txtDataHora.Text = s.DataHora?.ToString("dd/MM/yy") ?? "";
            txtSetDayPrg.Text = s.SetDayPrg?.ToString() ?? "";
            txtStatus.Text = "";
            LoadEmpresa();
        }
        catch (Exception ex) { txtStatus.Text = $"Erro: {ex.Message}"; }
    }

    private void Navegar(int passos)
    {
        if (!byte.TryParse(txtCdEmp.Text, out var cdEmp)) return;
        try
        {
            var lista = _repo.ListarPorEmpresa(cdEmp);
            if (lista.Count == 0) { txtStatus.Text = "Fim da seleção"; return; }
            int idx = string.IsNullOrWhiteSpace(txtCdSet.Text) ? (passos > 0 ? -1 : lista.Count)
                : lista.FindIndex(s => s.CdSet == txtCdSet.Text);
            idx += passos;
            if (idx < 0) idx = 0;
            if (idx >= lista.Count) idx = lista.Count - 1;
            txtCdSet.Text = lista[idx].CdSet;
            BuscarSetor();
        }
        catch { txtStatus.Text = "Não há registros para selecionar"; }
    }

    private void Gravar()
    {
        if (!ValidationHelpers.VerificaTela(txtCdSet, "Setor")) return;
        if (!ValidationHelpers.ProcuraVermelho(this)) return;
        if (!byte.TryParse(txtCdEmp.Text, out var cdEmp)) return;
        try
        {
            _repo.Gravar(new Setor
            {
                CdEmp = cdEmp, CdSet = txtCdSet.Text.Trim(), DscSet = txtDscSet.Text,
                UserName = SessionManager.Ini.Usuario,
                SetDayPrg = byte.TryParse(txtSetDayPrg.Text, out var d) ? d : null
            });
            MessageBox.Show("Setor gravado com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpar();
        }
        catch (Exception ex) { MessageBox.Show($"Erro ao gravar: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Excluir()
    {
        if (string.IsNullOrWhiteSpace(txtCdSet.Text)) return;
        if (!byte.TryParse(txtCdEmp.Text, out var cdEmp)) return;
        try
        {
            _repo.Excluir(cdEmp, txtCdSet.Text);
            MessageBox.Show("Setor excluído com sucesso...", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpar();
        }
        catch (Exception ex) { MessageBox.Show($"Erro: {ex.Message}", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Limpar()
    {
        txtCdSet.Tag = ""; txtCdEmp.Tag = "";
        foreach (var c in new TextBox[] { txtCdSet, txtDscSet, txtUserName, txtDataHora, txtSetDayPrg, txtStatus })
            c.Text = string.Empty;
        txtCdSet.Focus();
        LoadEmpresa();
    }

    private void LimparCampos()
    {
        txtDscSet.Text = txtUserName.Text = txtDataHora.Text = "";
    }

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);
}